using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Android.Graphics;
using Android.Net.Http;
using Android.Runtime;
using Android.Webkit;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using AWebView = Android.Webkit.WebView;

namespace Uno.Toolkit.UI;

/// <summary>
/// Serves Blazor content from <c>https://0.0.0.1/</c> by intercepting requests in the native Android
/// <see cref="AWebView"/>, which is what .NET MAUI's BlazorWebView does. No real network traffic is involved.
/// </summary>
/// <remarks>
/// The interception happens in a <see cref="WebViewClient"/> that wraps the one Uno installed, so Uno keeps
/// raising <c>NavigationStarting</c>, <c>NavigationCompleted</c>, history and error events. Reading the current
/// client requires API 26; on older devices the wrapper runs standalone and handles navigation itself.
/// </remarks>
internal sealed class AndroidInterceptingContentServer : IBlazorContentServer
{
	// Using an IP address means the WebView doesn't wait for DNS resolution. This isn't real HTTP traffic:
	// every request within this origin is intercepted.
	private static readonly Uri AppOrigin = new("https://0.0.0.1/");

	private readonly ILogger _logger;
	private BlazorWebViewClient? _client;

	public AndroidInterceptingContentServer(ILogger logger)
	{
		_logger = logger;
	}

	public Uri AppBaseUri => AppOrigin;

	public async Task StartAsync(WebView2 webView, StaticContentResponder responder, Func<Uri, bool> shouldCancelNavigation)
	{
		await webView.EnsureCoreWebView2Async();

		if (VisualTreeHelper.GetChildrenCount(webView) == 0
			|| VisualTreeHelper.GetChild(webView, 0) is not ContentPresenter { Content: AWebView nativeWebView })
		{
			throw new InvalidOperationException("Unable to find the native Android WebView inside WebView2; its template may have been replaced.");
		}

		WebViewClient? unoClient = OperatingSystem.IsAndroidVersionAtLeast(26) ? nativeWebView.WebViewClient : null;
		if (unoClient is null)
		{
			_logger.LogWarning(
				"Running on Android API {Api}: the WebView2 navigation events will not be raised for the BlazorWebView.",
				(int)Android.OS.Build.VERSION.SdkInt);
		}

		_client = new BlazorWebViewClient(unoClient, AppOrigin, responder, shouldCancelNavigation, _logger);
		nativeWebView.SetWebViewClient(_client);
	}

	public void Dispose()
	{
		_client?.Detach();
		_client = null;
	}

	// The overrides below forward platform callbacks; Android only invokes each one on API levels that define it.
#pragma warning disable CA1416
	private sealed class BlazorWebViewClient : WebViewClient
	{
		private WebViewClient? _inner;
		private readonly Uri _appOrigin;
		private StaticContentResponder? _responder;
		private Func<Uri, bool>? _shouldCancelNavigation;
		private readonly ILogger? _logger;

		public BlazorWebViewClient(WebViewClient? inner, Uri appOrigin, StaticContentResponder responder, Func<Uri, bool> shouldCancelNavigation, ILogger logger)
		{
			_inner = inner;
			_appOrigin = appOrigin;
			_responder = responder;
			_shouldCancelNavigation = shouldCancelNavigation;
			_logger = logger;
		}

		// Called when the .NET peer was collected and Java recreates it; fields are then unset.
		private BlazorWebViewClient(IntPtr javaReference, JniHandleOwnership transfer)
			: base(javaReference, transfer)
		{
			_appOrigin = AppOrigin;
		}

		public void Detach()
		{
			_responder = null;
			_shouldCancelNavigation = null;
		}

		public override WebResourceResponse? ShouldInterceptRequest(AWebView? view, IWebResourceRequest? request)
		{
			var url = request?.Url?.ToString();
			if (url is not null && _responder is { } responder && _appOrigin.IsBaseOf(new Uri(url)))
			{
				var allowFallbackOnHostPage = request!.IsForMainFrame || _appOrigin.IsBaseOfPage(url);
				var requestUri = BlazorContentServer.RemovePossibleQueryString(url);

				if (responder(requestUri, allowFallbackOnHostPage, out var statusCode, out var statusMessage, out var content, out var headers))
				{
					headers.TryGetValue("Content-Type", out var contentType);
					return new WebResourceResponse(contentType ?? "application/octet-stream", "UTF-8", statusCode, statusMessage, headers, content);
				}
			}

			return _inner is not null
				? _inner.ShouldInterceptRequest(view, request)
				: base.ShouldInterceptRequest(view, request);
		}

		public override bool ShouldOverrideUrlLoading(AWebView? view, IWebResourceRequest? request)
		{
			if (_inner is not null)
			{
				return _inner.ShouldOverrideUrlLoading(view, request);
			}

			return Uri.TryCreate(request?.Url?.ToString(), UriKind.Absolute, out var uri)
				&& (_shouldCancelNavigation?.Invoke(uri) ?? false);
		}

#pragma warning disable CS0672, CS0618, CA1422 // Uno's client overrides the deprecated overloads; forward them as well.
		public override bool ShouldOverrideUrlLoading(AWebView? view, string? url)
		{
			if (_inner is not null)
			{
				return _inner.ShouldOverrideUrlLoading(view, url);
			}

			return Uri.TryCreate(url, UriKind.Absolute, out var uri)
				&& (_shouldCancelNavigation?.Invoke(uri) ?? false);
		}

		public override void OnReceivedError(AWebView? view, [GeneratedEnum] ClientError errorCode, string? description, string? failingUrl)
		{
			if (_inner is not null)
			{
				_inner.OnReceivedError(view, errorCode, description, failingUrl);
			}
			else
			{
				base.OnReceivedError(view, errorCode, description, failingUrl);
			}
		}
#pragma warning restore CS0672, CS0618, CA1422

		public override void OnReceivedError(AWebView? view, IWebResourceRequest? request, WebResourceError? error)
		{
			if (_inner is not null)
			{
				_inner.OnReceivedError(view, request, error);
			}
			else
			{
				base.OnReceivedError(view, request, error);
			}
		}

		public override void OnReceivedHttpError(AWebView? view, IWebResourceRequest? request, WebResourceResponse? errorResponse)
		{
			if (_inner is not null)
			{
				_inner.OnReceivedHttpError(view, request, errorResponse);
			}
			else
			{
				base.OnReceivedHttpError(view, request, errorResponse);
			}
		}

		public override void OnReceivedSslError(AWebView? view, SslErrorHandler? handler, SslError? error)
		{
			if (_inner is not null)
			{
				_inner.OnReceivedSslError(view, handler, error);
			}
			else
			{
				base.OnReceivedSslError(view, handler, error);
			}
		}

		public override void OnPageStarted(AWebView? view, string? url, Bitmap? favicon)
		{
			if (_inner is not null)
			{
				_inner.OnPageStarted(view, url, favicon);
			}
			else
			{
				base.OnPageStarted(view, url, favicon);
			}
		}

		public override void OnPageFinished(AWebView? view, string? url)
		{
			if (_inner is not null)
			{
				_inner.OnPageFinished(view, url);
			}
			else
			{
				base.OnPageFinished(view, url);
			}
		}

		public override void DoUpdateVisitedHistory(AWebView? view, string? url, bool isReload)
		{
			if (_inner is not null)
			{
				_inner.DoUpdateVisitedHistory(view, url, isReload);
			}
			else
			{
				base.DoUpdateVisitedHistory(view, url, isReload);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_inner = null;
				Detach();
			}

			base.Dispose(disposing);
		}
	}
}
#pragma warning restore CA1416
