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

		var manager = await CreateAttachedManagerAsync(contentRootDir, hostPageRelativePath, services);

		if (generation != _generation)
		{
			// Unloaded while starting.
			await manager.DisposeAsync();
			return;
		}

		_host = manager;

		BlazorWebViewInitialized?.Invoke(this, new BlazorWebViewInitializedEventArgs(_webView, manager.AppBaseUri));

		// The page isn't loaded yet, so this only registers the components.
		await manager.UpdateRootComponentsAsync([.. RootComponents]);

		if (_logger.IsEnabled(LogLevel.Debug))
		{
			_logger.LogDebug("Starting initial navigation to {StartPath}", StartPath);
		}

		manager.Navigate(StartPath);
	}

	private async Task<UnoWebViewManager> CreateAttachedManagerAsync(string contentRootDir, string hostPageRelativePath, IServiceProvider services)
	{
		// The loopback content server listens as soon as it is created: until the manager is attached and handed to
		// the caller, this method owns the server, then the manager (which disposes the server).
		var contentServer = BlazorContentServer.Create(_logger);
		UnoWebViewManager? manager = null;
		var attached = false;
		try
		{
			manager = new UnoWebViewManager(
				_webView,
				contentServer,
				services,
				new UnoBlazorDispatcher(DispatcherQueue),
				CreateFileProvider(contentRootDir),
				_jsComponents,
				hostPageRelativePath,
				RaiseUrlLoading,
				_logger);

			await manager.AttachAsync();
			attached = true;
			return manager;
		}
		finally
		{
			if (!attached)
			{
				if (manager is null)
				{
					contentServer.Dispose();
				}
				else
				{
					// Also removes the web view event handlers AttachAsync may have added.
					await manager.DisposeAsync();
				}
			}
		}
	}
}
