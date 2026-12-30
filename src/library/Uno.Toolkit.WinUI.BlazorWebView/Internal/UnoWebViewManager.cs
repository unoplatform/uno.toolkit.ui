using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Microsoft.Web.WebView2.Core;

#if IS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml.Controls;
#endif

namespace Uno.Toolkit.UI;

/// <summary>
/// A <see cref="WebViewManager"/> that renders Razor components into Uno's <see cref="WebView2"/>.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Static content is served by an <see cref="IBlazorContentServer"/> from an http(s) origin.</item>
/// <item>JS -&gt; .NET messages arrive through <see cref="CoreWebView2.WebMessageReceived"/>.</item>
/// <item>.NET -&gt; JS messages are delivered with <see cref="CoreWebView2.ExecuteScriptAsync"/>, since Uno does not
/// implement <c>PostWebMessageAsString</c>.</item>
/// <item>The JS side of that bridge is prepended to <c>_framework/blazor.webview.js</c> when it is served, because Uno
/// does not implement <c>AddScriptToExecuteOnDocumentCreatedAsync</c> either. As a bonus, host pages written for
/// .NET MAUI work unchanged.</item>
/// </list>
/// </remarks>
internal sealed partial class UnoWebViewManager : WebViewManager, IBlazorWebViewHost
{
	// Bound the size of a single ExecuteScriptAsync call when several messages are flushed together.
	private const int MaxBatchedScriptLength = 4 * 1024 * 1024;


	private readonly WebView2 _webView;
	private readonly IBlazorContentServer _contentServer;
	private readonly Uri _appBaseUri;
	private readonly Action<UrlLoadingEventArgs> _urlLoading;
	private readonly ILogger _logger;
	private readonly string _messageToken;
	private readonly ConcurrentQueue<string> _outgoing = new();
	// The root components registered with the WebViewManager. Only accessed on the dispatcher.
	private readonly List<RootComponent> _rootComponents = [];
	// Updates of the root components, chained so they apply in order. Only accessed on the UI thread.
	private Task _rootComponentsUpdate = Task.CompletedTask;
	private int _flushScheduled;
	private CoreWebView2? _coreWebView;
	private volatile bool _disposed;

	public UnoWebViewManager(
		WebView2 webView,
		IBlazorContentServer contentServer,
		IServiceProvider services,
		Dispatcher dispatcher,
		IFileProvider fileProvider,
		JSComponentConfigurationStore jsComponents,
		string hostPageRelativePath,
		Action<UrlLoadingEventArgs> urlLoading,
		ILogger logger)
		: base(services, dispatcher, contentServer.AppBaseUri, fileProvider, jsComponents, hostPageRelativePath)
	{
		_webView = webView ?? throw new ArgumentNullException(nameof(webView));
		_contentServer = contentServer;
		_appBaseUri = contentServer.AppBaseUri;
		_urlLoading = urlLoading;
		_logger = logger;
		_messageToken = BlazorWebViewBridge.CreateMessageToken();
	}

	public Uri AppBaseUri => _appBaseUri;

	/// <summary>
	/// Hooks the web view up. Must run on the UI thread after <c>WebView2.EnsureCoreWebView2Async()</c>.
	/// </summary>
	public async Task AttachAsync()
	{
		var coreWebView = _webView.CoreWebView2;
		_coreWebView = coreWebView;

		coreWebView.WebMessageReceived += OnWebMessageReceived;
		coreWebView.NavigationStarting += OnNavigationStarting;
		coreWebView.NewWindowRequested += OnNewWindowRequested;

		await _contentServer.StartAsync(_webView, TryGetContent, ShouldCancelNavigation);
	}

	/// <inheritdoc />
	protected override void NavigateCore(Uri absoluteUri)
	{
		_ = Dispatcher.InvokeAsync(() =>
		{
			if (!_disposed)
			{
				if (_logger.IsEnabled(LogLevel.Debug))
				{
					_logger.LogDebug("Navigating to {Uri}", absoluteUri);
				}
				_coreWebView?.Navigate(absoluteUri.AbsoluteUri);
			}
		});
	}

	/// <inheritdoc />
	protected override void SendMessage(string message)
	{
		if (_disposed)
		{
			return;
		}

		// Blazor relies on messages arriving in order. Queue them and flush on the UI thread, so a message sent
		// inline from the UI thread can never overtake one that was queued from another thread.
		_outgoing.Enqueue(message);

		if (Interlocked.Exchange(ref _flushScheduled, 1) == 0)
		{
			if (Dispatcher.CheckAccess())
			{
				FlushOutgoing();
			}
			else
			{
				_ = Dispatcher.InvokeAsync(FlushOutgoing);
			}
		}
	}

	private void FlushOutgoing()
	{
		Volatile.Write(ref _flushScheduled, 0);

		var coreWebView = _coreWebView;
		if (_disposed || coreWebView is null)
		{
			_outgoing.Clear();
			return;
		}

		var script = new StringBuilder();
		while (_outgoing.TryDequeue(out var message))
		{
			script
				.Append("window.__unoBlazorWebView.receive(")
				.Append(JsonSerializer.Serialize(message, BridgeJsonContext.Default.String))
				.Append(");");

			if (script.Length >= MaxBatchedScriptLength)
			{
				Execute(coreWebView, script.ToString());
				script.Clear();
			}
		}

		if (script.Length > 0)
		{
			Execute(coreWebView, script.ToString());
		}
	}

	private void Execute(CoreWebView2 coreWebView, string script)
	{
		try
		{
			coreWebView
				.ExecuteScriptAsync(script)
				.AsTask()
				.ContinueWith(
					t => _logger.LogError(t.Exception, "Failed to deliver a message to the BlazorWebView"),
					CancellationToken.None,
					TaskContinuationOptions.OnlyOnFaulted,
					TaskScheduler.Default);
		}
		catch (Exception ex) when (_disposed)
		{
			_logger.LogDebug(ex, "Ignoring a message sent while the BlazorWebView was being disposed");
		}
	}

	private void OnWebMessageReceived(CoreWebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
	{
		string? message;
		try
		{
			message = args.TryGetWebMessageAsString();
		}
		catch (ArgumentException)
		{
			// Not a string, so not a Blazor message; the app may be using the same channel for its own messages.
			return;
		}

		if (message is null || !message.StartsWith(_messageToken, StringComparison.Ordinal))
		{
			return;
		}

		// The token is only known to the blazor.webview.js we served, so the message comes from our own document.
		MessageReceived(_appBaseUri, message.Substring(_messageToken.Length));
	}

	private void OnNavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		if (Uri.TryCreate(args.Uri, UriKind.Absolute, out var uri) && ShouldCancelNavigation(uri))
		{
			args.Cancel = true;
		}
	}

	private bool ShouldCancelNavigation(Uri uri)
	{
		// about:blank is Uno's initial document, data: is NavigateToString.
		if (uri.Scheme is "about" or "data")
		{
			return false;
		}

		var callbackArgs = UrlLoadingEventArgs.CreateWithDefaultLoadingStrategy(uri, _appBaseUri);
		_urlLoading(callbackArgs);

		if (_logger.IsEnabled(LogLevel.Debug))
		{
			_logger.LogDebug("Navigation to {Uri} uses strategy {Strategy}", uri, callbackArgs.UrlLoadingStrategy);
		}

		if (callbackArgs.UrlLoadingStrategy == UrlLoadingStrategy.OpenExternally)
		{
			LaunchExternally(uri);
		}

		return callbackArgs.UrlLoadingStrategy != UrlLoadingStrategy.OpenInWebView;
	}

	private void OnNewWindowRequested(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs args)
	{
		// Links with target="_blank" always open in the system browser, as in .NET MAUI.
		if (Uri.TryCreate(args.Uri, UriKind.Absolute, out var uri))
		{
			LaunchExternally(uri);
			args.Handled = true;
		}
	}

	private void LaunchExternally(Uri uri)
	{
		if (_logger.IsEnabled(LogLevel.Debug))
		{
			_logger.LogDebug("Launching {Uri} externally", uri);
		}
		_ = Dispatcher.InvokeAsync(async () =>
		{
			try
			{
				await Windows.System.Launcher.LaunchUriAsync(uri);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Unable to launch {Uri}", uri);
			}
		});
	}

	/// <inheritdoc />
	public void OnRootComponentsChanged(IReadOnlyList<RootComponent> rootComponents)
		=> _ = UpdateRootComponentsAndLogAsync(rootComponents);

	private async Task UpdateRootComponentsAndLogAsync(IReadOnlyList<RootComponent> rootComponents)
	{
		try
		{
			await UpdateRootComponentsAsync(rootComponents);
		}
		catch (Exception ex)
		{
			// Raised from a collection change: there is no caller to report the failure to.
			_logger.LogError(ex, "Failed to update the root components of the BlazorWebView");
		}
	}

	/// <summary>
	/// Adds and removes root components so the rendered ones are <paramref name="rootComponents"/>. Must be called on
	/// the UI thread; updates apply in the order they are requested.
	/// </summary>
	public Task UpdateRootComponentsAsync(IReadOnlyList<RootComponent> rootComponents)
		=> _rootComponentsUpdate = UpdateRootComponentsAfterAsync(_rootComponentsUpdate, rootComponents);

	private async Task UpdateRootComponentsAfterAsync(Task previous, IReadOnlyList<RootComponent> rootComponents)
	{
		// A failed update was reported to its own caller; it does not prevent later ones.
		await previous.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

		await Dispatcher.InvokeAsync(async () =>
		{
			if (_disposed)
			{
				return;
			}

			// Remove first: WebViewManager rejects a selector that is still registered, as when a component is
			// replaced by another one for the same selector.
			foreach (var item in _rootComponents.Except(rootComponents).ToArray())
			{
				_rootComponents.Remove(item);
				await item.RemoveFromWebViewManagerAsync(this);
			}

			foreach (var item in rootComponents.Except(_rootComponents).ToArray())
			{
				if (_logger.IsEnabled(LogLevel.Debug))
				{
					_logger.LogDebug("Adding root component {Type} at {Selector}", item.ComponentType, item.Selector);
				}

				await item.AddToWebViewManagerAsync(this);
				_rootComponents.Add(item);
			}
		});
	}

	/// <summary>
	/// Serves static content, injecting the bridge around <c>_framework/blazor.webview.js</c>.
	/// May run on any thread.
	/// </summary>
	private bool TryGetContent(string requestUri, bool allowFallbackOnHostPage, out int statusCode, out string statusMessage, out Stream content, out IDictionary<string, string> headers)
	{
		if (!TryGetResponseContent(requestUri, allowFallbackOnHostPage, out statusCode, out statusMessage, out content, out headers))
		{
			return false;
		}

		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("Serving {Uri} ({StatusCode})", requestUri, statusCode);
		}

		if (statusCode == 200 && BlazorWebViewBridge.IsBridgedScript(_appBaseUri, requestUri))
		{
			content = BlazorWebViewBridge.Wrap(content, _messageToken);
			headers = BlazorWebViewBridge.WithBridgedScriptHeaders(headers);
		}

		return true;
	}

	/// <inheritdoc />
	protected override async ValueTask DisposeAsyncCore()
	{
		_disposed = true;

		if (_coreWebView is { } coreWebView)
		{
			coreWebView.WebMessageReceived -= OnWebMessageReceived;
			coreWebView.NavigationStarting -= OnNavigationStarting;
			coreWebView.NewWindowRequested -= OnNewWindowRequested;
		}

		_outgoing.Clear();
		try
		{
			await base.DisposeAsyncCore();
		}
		finally
		{
			// Components or scoped services that fail to dispose must not keep the listener (and this control) alive.
			_contentServer.Dispose();
		}
	}

	[JsonSerializable(typeof(string))]
	private sealed partial class BridgeJsonContext : JsonSerializerContext
	{
	}
}
