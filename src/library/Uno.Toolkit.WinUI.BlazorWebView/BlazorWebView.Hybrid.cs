using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Uno.Extensions;

namespace Uno.Toolkit.UI;

public partial class BlazorWebView
{
	private async Task StartHybridAsync(int generation)
	{
		var services = Services ?? DefaultServices ?? s_fallbackServices.Value;
		if (services.GetService<BlazorWebViewMarkerService>() is null)
		{
			throw new InvalidOperationException(
				"Unable to find the required services. Add them by calling " +
				$"'{nameof(IServiceCollection)}.{nameof(BlazorWebViewServiceCollectionExtensions.AddUnoBlazorWebView)}' in the application startup code.");
		}

		_logger = services.GetService<ILoggerFactory>()?.CreateLogger<BlazorWebView>() ?? typeof(BlazorWebView).Log();

		// As in .NET MAUI, the host page is at the root of the content folder.
		var hostPage = (string.IsNullOrWhiteSpace(HostPage) ? DefaultHostPage : HostPage).Replace('\\', '/');
		var contentRootDir = Path.GetDirectoryName(hostPage)?.Replace('\\', '/') ?? string.Empty;
		var hostPageRelativePath = Path.GetRelativePath(contentRootDir.Length == 0 ? "." : contentRootDir, hostPage).Replace('\\', '/');

		BlazorWebViewInitializing?.Invoke(this, new BlazorWebViewInitializingEventArgs());

		await _webView.EnsureCoreWebView2Async();

		var manager = new UnoWebViewManager(
			_webView,
			BlazorContentServer.Create(_logger),
			services,
			new UnoBlazorDispatcher(DispatcherQueue),
			CreateFileProvider(contentRootDir),
			_jsComponents,
			hostPageRelativePath,
			RaiseUrlLoading,
			_logger);

		await manager.AttachAsync();

		if (generation != _generation)
		{
			// Unloaded while starting.
			await manager.DisposeAsync();
			return;
		}

		_host = manager;

		BlazorWebViewInitialized?.Invoke(this, new BlazorWebViewInitializedEventArgs(_webView, manager.AppBaseUri));

		foreach (var rootComponent in RootComponents)
		{
			if (_logger.IsEnabled(LogLevel.Debug))
			{
				_logger.LogDebug("Adding root component {Type} at {Selector}", rootComponent.ComponentType, rootComponent.Selector);
			}

			// The page isn't loaded yet, so this completes synchronously.
			await rootComponent.AddToWebViewManagerAsync(manager);
		}

		if (_logger.IsEnabled(LogLevel.Debug))
		{
			_logger.LogDebug("Starting initial navigation to {StartPath}", StartPath);
		}

		manager.Navigate(StartPath);
	}
}
