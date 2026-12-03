#if !__ANDROID__
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

#if IS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml.Controls;
#endif

namespace Uno.Toolkit.UI;

/// <summary>
/// Serves Blazor content from <c>http://127.0.0.1:{port}/</c> with an in-process HTTP listener.
/// </summary>
/// <remarks>
/// <para>
/// Used where the native web view cannot be told to answer requests itself through Uno's public API:
/// WKWebView (iOS, Mac Catalyst, macOS) only accepts custom URL scheme handlers when its configuration is
/// created, and Uno creates that configuration internally; WebKitGTK and WebView2 on Skia desktop are
/// likewise only reachable through Uno internals.
/// </para>
/// <para>
/// The listener is bound to the loopback interface on a random port and rejects requests whose
/// <c>Host</c> header is not exactly that endpoint, which defeats DNS rebinding. Blazor IPC does not travel
/// over HTTP (it uses the WebView2 message channel), so the listener only ever exposes the app's static files.
/// </para>
/// </remarks>
[UnsupportedOSPlatform("browser")]
internal sealed class LoopbackContentServer : IBlazorContentServer
{
	private readonly ILogger _logger;
	private readonly CancellationTokenSource _cts = new();
	private HttpListener? _listener;
	private StaticContentResponder? _responder;
	private string _expectedHost = string.Empty;

	public LoopbackContentServer(ILogger logger)
	{
		_logger = logger;
		AppBaseUri = Start();
	}

	public Uri AppBaseUri { get; }

	public Task StartAsync(WebView2 webView, StaticContentResponder responder, Func<Uri, bool> shouldCancelNavigation)
	{
		// Navigation keeps flowing through CoreWebView2.NavigationStarting, so shouldCancelNavigation is not needed.
		_responder = responder;
		return Task.CompletedTask;
	}

	private Uri Start()
	{
		Exception? lastError = null;

		for (var attempt = 0; attempt < 10; attempt++)
		{
			var port = GetAvailablePort();
			var prefix = $"http://127.0.0.1:{port}/";
			var listener = new HttpListener();
			listener.Prefixes.Add(prefix);

			try
			{
				listener.Start();
			}
			catch (Exception ex) when (ex is HttpListenerException or SocketException)
			{
				// The port was taken between probing and binding; try another one.
				lastError = ex;
				listener.Close();
				continue;
			}

			_listener = listener;
			_expectedHost = $"127.0.0.1:{port}";
			_ = AcceptLoopAsync(listener, _cts.Token);

			if (_logger.IsEnabled(LogLevel.Debug))
			{
				_logger.LogDebug("Serving BlazorWebView content from {Prefix}", prefix);
			}
			return new Uri(prefix);
		}

		throw new InvalidOperationException("Unable to start the BlazorWebView content server on the loopback interface.", lastError);
	}

	private static int GetAvailablePort()
	{
		using var probe = new TcpListener(IPAddress.Loopback, 0);
		probe.Start();
		return ((IPEndPoint)probe.LocalEndpoint).Port;
	}

	private async Task AcceptLoopAsync(HttpListener listener, CancellationToken ct)
	{
		while (!ct.IsCancellationRequested && listener.IsListening)
		{
			HttpListenerContext context;
			try
			{
				context = await listener.GetContextAsync().ConfigureAwait(false);
			}
			catch (Exception) when (ct.IsCancellationRequested || !listener.IsListening)
			{
				return;
			}
			catch (HttpListenerException ex)
			{
				// A single connection failed (e.g. reset by the web view); keep accepting the others.
				_logger.LogWarning(ex, "BlazorWebView content server failed to accept a request");
				continue;
			}

			_ = Task.Run(() => HandleAsync(context), ct);
		}
	}

	private async Task HandleAsync(HttpListenerContext context)
	{
		var request = context.Request;
		var response = context.Response;

		try
		{
			if (!string.Equals(request.Headers["Host"], _expectedHost, StringComparison.OrdinalIgnoreCase))
			{
				response.StatusCode = (int)HttpStatusCode.Forbidden;
				return;
			}

			var isHead = string.Equals(request.HttpMethod, "HEAD", StringComparison.OrdinalIgnoreCase);
			if (!isHead && !string.Equals(request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
			{
				response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
				return;
			}

			var responder = _responder;
			if (responder is null || request.Url is null)
			{
				response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
				return;
			}

			var requestUri = request.Url.AbsoluteUri;

			// Prefer the browser's own description of the request; it tells documents from fetch()/subresources.
			var fetchDest = request.Headers["Sec-Fetch-Dest"];
			var allowFallbackOnHostPage = fetchDest is not null
				? string.Equals(fetchDest, "document", StringComparison.OrdinalIgnoreCase)
				: AppBaseUri.IsBaseOfPage(requestUri);

			requestUri = BlazorContentServer.RemovePossibleQueryString(requestUri);

			if (!responder(requestUri, allowFallbackOnHostPage, out var statusCode, out var statusMessage, out var content, out var headers))
			{
				response.StatusCode = (int)HttpStatusCode.NotFound;
				return;
			}

			using (content)
			{
				response.StatusCode = statusCode;
				response.StatusDescription = statusMessage;
				foreach (var (name, value) in headers)
				{
					if (string.Equals(name, "Content-Type", StringComparison.OrdinalIgnoreCase))
					{
						response.ContentType = value;
					}
					else
					{
						response.Headers[name] = value;
					}
				}

				if (content.CanSeek)
				{
					response.ContentLength64 = content.Length - content.Position;
				}

				if (!isHead)
				{
					await content.CopyToAsync(response.OutputStream, _cts.Token).ConfigureAwait(false);
				}
			}
		}
		catch (Exception ex) when (ex is HttpListenerException or IOException or ObjectDisposedException or OperationCanceledException)
		{
			// The web view went away or cancelled the request (e.g. navigation); nothing to report.
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "BlazorWebView content server failed to serve {Url}", request.Url);
			TrySetStatus(response, HttpStatusCode.InternalServerError);
		}
		finally
		{
			try
			{
				response.Close();
			}
			catch (Exception)
			{
				// Already closed by the client.
			}
		}
	}

	private static void TrySetStatus(HttpListenerResponse response, HttpStatusCode status)
	{
		try
		{
			response.StatusCode = (int)status;
		}
		catch (InvalidOperationException)
		{
			// Headers were already sent.
		}
	}

	public void Dispose()
	{
		_cts.Cancel();
		try
		{
			_listener?.Close();
		}
		catch (ObjectDisposedException)
		{
		}

		_cts.Dispose();
	}
}
#endif
