using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Uno.Extensions;

#if IS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
#endif

namespace Uno.Toolkit.UI;

/// <summary>
/// Hosts Razor components (Blazor Hybrid) in an Uno Platform app. The components run in the app's .NET process
/// and render into an embedded <see cref="WebView2"/>, like .NET MAUI's <c>BlazorWebView</c>.
/// </summary>
/// <remarks>
/// <para>
/// The app head must use the Razor SDK on top of the Uno SDK (<c>&lt;Sdk Name="Microsoft.NET.Sdk.Razor" /&gt;</c>), so
/// that the host page and static web assets are packaged with the app, and register the services with
/// <see cref="BlazorWebViewServiceCollectionExtensions.AddUnoBlazorWebView"/>.
/// </para>
/// <para>
/// On WebAssembly the app already runs in a browser and Blazor Hybrid is not available: the control loads
/// <see cref="FallbackSource"/> instead, typically a published Blazor WebAssembly app served next to the Uno app.
/// </para>
/// </remarks>
public partial class BlazorWebView : UserControl
{
	/// <summary>
	/// The host page used when <see cref="HostPage"/> is not set.
	/// </summary>
	public const string DefaultHostPage = "wwwroot/index.html";

	/// <summary>
	/// The Blazor start path used when <see cref="StartPath"/> is not set.
	/// </summary>
	public const string DefaultStartPath = "/";

	private const string FallbackMissingMessage =
		"Blazor Hybrid is not available on WebAssembly. Set <code>BlazorWebView.FallbackSource</code> to the address of a published Blazor WebAssembly app.";

	private const string WindowsAppSdkNotSupportedMessage =
		"BlazorWebView does not support the Windows App SDK target yet. Use the Uno Platform desktop target.";

	private static readonly Lazy<IServiceProvider> s_fallbackServices = new(
		() => new ServiceCollection().AddUnoBlazorWebView().BuildServiceProvider());

	private readonly WebView2 _webView;
	private readonly JSComponentConfigurationStore _jsComponents = new();
	private IBlazorWebViewHost? _host;
	private Task? _startTask;
	private int _generation;
	private ILogger _logger = typeof(BlazorWebView).Log();

	/// <summary>
	/// Initializes a new instance of the <see cref="BlazorWebView"/> class.
	/// </summary>
	public BlazorWebView()
	{
		RootComponents = new RootComponentsCollection(_jsComponents);
		RootComponents.CollectionChanged += OnRootComponentsCollectionChanged;

		_webView = new WebView2
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
		};
		Content = _webView;

		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
	}

	/// <summary>
	/// Gets or sets the services used by the Razor components of every <see cref="BlazorWebView"/> that does not set
	/// <see cref="Services"/>. The provider must have been configured with
	/// <see cref="BlazorWebViewServiceCollectionExtensions.AddUnoBlazorWebView"/>. When neither is set, a provider with
	/// only the BlazorWebView services is used.
	/// </summary>
	public static IServiceProvider? DefaultServices { get; set; }

	/// <summary>
	/// Gets whether Razor components run in-process (Blazor Hybrid) on the current platform. When <c>false</c>, the
	/// control loads <see cref="FallbackSource"/> instead (WebAssembly).
	/// </summary>
	public static bool IsHybridSupported =>
#if WINDOWS
		false;
#else
		!OperatingSystem.IsBrowser();
#endif

	#region DependencyProperty: HostPage

	/// <summary>
	/// Identifies the <see cref="HostPage"/> dependency property.
	/// </summary>
	public static DependencyProperty HostPageProperty { get; } = DependencyProperty.Register(
		nameof(HostPage),
		typeof(string),
		typeof(BlazorWebView),
		new PropertyMetadata(DefaultHostPage));

	/// <summary>
	/// Gets or sets the path of the HTML page hosting the components, relative to the app package
	/// (<see cref="DefaultHostPage"/> by default). Its folder is the content root static files are served from.
	/// </summary>
	public string? HostPage
	{
		get => (string?)GetValue(HostPageProperty);
		set => SetValue(HostPageProperty, value);
	}

	#endregion

	#region DependencyProperty: StartPath

	/// <summary>
	/// Identifies the <see cref="StartPath"/> dependency property.
	/// </summary>
	public static DependencyProperty StartPathProperty { get; } = DependencyProperty.Register(
		nameof(StartPath),
		typeof(string),
		typeof(BlazorWebView),
		new PropertyMetadata(DefaultStartPath));

	/// <summary>
	/// Gets or sets the path the Blazor router navigates to once the components are loaded.
	/// </summary>
	public string StartPath
	{
		get => (string)GetValue(StartPathProperty);
		set => SetValue(StartPathProperty, value);
	}

	#endregion

	#region DependencyProperty: FallbackSource

	/// <summary>
	/// Identifies the <see cref="FallbackSource"/> dependency property.
	/// </summary>
	public static DependencyProperty FallbackSourceProperty { get; } = DependencyProperty.Register(
		nameof(FallbackSource),
		typeof(string),
		typeof(BlazorWebView),
		new PropertyMetadata(default(string)));

	/// <summary>
	/// Gets or sets the address loaded where Blazor Hybrid is not available (WebAssembly), typically a published
	/// Blazor WebAssembly app. Relative addresses are resolved against the document hosting the Uno app.
	/// </summary>
	public string? FallbackSource
	{
		get => (string?)GetValue(FallbackSourceProperty);
		set => SetValue(FallbackSourceProperty, value);
	}

	#endregion

	/// <summary>
	/// Gets or sets the services available to the Razor components. Defaults to <see cref="DefaultServices"/>.
	/// </summary>
	public IServiceProvider? Services { get; set; }

	/// <summary>
	/// Gets the root components to render.
	/// </summary>
	public RootComponentsCollection RootComponents { get; }

	/// <summary>
	/// Gets the <see cref="WebView2"/> rendering the content.
	/// </summary>
	public WebView2 WebView => _webView;

	/// <summary>
	/// Raised when the content navigates to a URL, for instance through a link. Lets the app decide whether the URL
	/// opens in the web view, in another app, or not at all. Not raised on WebAssembly, where the fallback page
	/// handles its own links.
	/// </summary>
	public event EventHandler<UrlLoadingEventArgs>? UrlLoading;

	/// <summary>
	/// Raised before the web view is initialized.
	/// </summary>
	public event EventHandler<BlazorWebViewInitializingEventArgs>? BlazorWebViewInitializing;

	/// <summary>
	/// Raised after the web view is initialized and before any component is rendered.
	/// </summary>
	public event EventHandler<BlazorWebViewInitializedEventArgs>? BlazorWebViewInitialized;

	/// <summary>
	/// Calls <paramref name="workItem"/> with the scoped services of the Razor components, for instance to use the
	/// <see cref="NavigationManager"/> from native UI.
	/// </summary>
	/// <param name="workItem">The work to run on the components' dispatcher.</param>
	/// <returns><c>true</c> if <paramref name="workItem"/> was called; <c>false</c> if Blazor is not running.</returns>
	public virtual async Task<bool> TryDispatchAsync(Action<IServiceProvider> workItem)
	{
		ArgumentNullException.ThrowIfNull(workItem);

		return _host is { } host && await host.TryDispatchAsync(workItem);
	}

	/// <summary>
	/// Creates the file provider static content is read from. Override to serve content from somewhere else.
	/// </summary>
	/// <param name="contentRootDir">The content root, relative to the app package (the folder of <see cref="HostPage"/>).</param>
	/// <returns>The provider of the host page and static web assets.</returns>
	public virtual IFileProvider CreateFileProvider(string contentRootDir) => CreatePlatformFileProvider(contentRootDir);

	private partial IFileProvider CreatePlatformFileProvider(string contentRootDir);

	private void OnLoaded(object sender, RoutedEventArgs e) => _startTask ??= StartAsync(++_generation);

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		// Like a .NET MAUI handler being disconnected: dispose the components and the content server.
		// The control starts over if it is loaded again.
		_startTask = null;
		_generation++;

		var host = _host;
		_host = null;
		if (host is not null)
		{
			_ = DisposeHostAsync(host);
		}
	}

	private async Task DisposeHostAsync(IBlazorWebViewHost host)
	{
		try
		{
			await host.DisposeAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to dispose the BlazorWebView");
		}
	}

	private async Task StartAsync(int generation)
	{
		try
		{
#if WINDOWS
			await ShowMessageAsync(WindowsAppSdkNotSupportedMessage);
#else
			if (OperatingSystem.IsBrowser())
			{
				await StartFallbackAsync();
			}
			else
			{
				await StartHybridAsync(generation);
			}
#endif
		}
		catch (OperationCanceledException)
		{
			// Unloaded while starting.
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to start the BlazorWebView");
		}
	}

	private async Task StartFallbackAsync()
	{
		BlazorWebViewInitializing?.Invoke(this, new BlazorWebViewInitializingEventArgs());

		if (string.IsNullOrWhiteSpace(FallbackSource))
		{
			await ShowMessageAsync(FallbackMissingMessage);
			return;
		}

		if (!BrowserDocument.TryGetTopLevelBaseUri(out var documentBase))
		{
			// The address is answered by the Uno app itself when a server falls back to the app's index.html for
			// unknown paths: the app would then host itself in an endless chain of frames.
			_logger.LogError("BlazorWebView is running inside a frame; not loading FallbackSource '{Source}' to avoid recursion.", FallbackSource);
			return;
		}

		await _webView.EnsureCoreWebView2Async();

		var source = new Uri(documentBase, FallbackSource);
		BlazorWebViewInitialized?.Invoke(this, new BlazorWebViewInitializedEventArgs(_webView, new Uri(source, "./")));
		_webView.Source = source;
	}

	private async Task ShowMessageAsync(string message)
	{
		await _webView.EnsureCoreWebView2Async();
		_webView.NavigateToString($"<html><body style=\"font-family:sans-serif\"><p>{message}</p></body></html>");
	}

	private void OnRootComponentsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		// Before the app starts, the root components are read when it starts. The whole collection is passed rather
		// than the change, as Reset (Clear) does not carry the removed items.
		=> _host?.OnRootComponentsChanged([.. RootComponents]);

	private void RaiseUrlLoading(UrlLoadingEventArgs args) => UrlLoading?.Invoke(this, args);
}
