using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

#if IS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml.Controls;
#endif

namespace Uno.Toolkit.UI;

/// <summary>
/// Produces the response for a request to the app origin. Mirrors <c>WebViewManager.TryGetResponseContent</c>.
/// </summary>
/// <returns><c>true</c> when the request is within the app origin and a response (possibly a 404) was produced.</returns>
internal delegate bool StaticContentResponder(
	string requestUri,
	bool allowFallbackOnHostPage,
	out int statusCode,
	out string statusMessage,
	out Stream content,
	out IDictionary<string, string> headers);

/// <summary>
/// Serves the static content of a <see cref="BlazorWebView"/> (host page, <c>_framework/blazor.webview.js</c>,
/// static web assets) from an http(s) origin the web view can navigate to.
/// </summary>
/// <remarks>
/// <para>
/// Blazor requires a real http(s) origin: <c>&lt;base href="/"&gt;</c>, <c>fetch()</c> of framework files and
/// <c>history.pushState()</c> routing all break on the <c>file://</c> URLs Uno's
/// <c>SetVirtualHostNameToFolderMapping</c> produces on Android, iOS and macOS.
/// </para>
/// <para>
/// Uno's <c>CoreWebView2.WebResourceRequested</c> cannot answer requests with custom content yet
/// (<c>CoreWebView2Environment.CreateWebResourceResponse</c> is not implemented), so each platform uses the
/// best mechanism available today. Once Uno implements custom responses, a single implementation built on
/// <c>WebResourceRequested</c> (as MAUI does on Windows) can replace these.
/// </para>
/// </remarks>
internal interface IBlazorContentServer : IDisposable
{
	/// <summary>
	/// Gets the origin content is served from. Always ends with a slash.
	/// </summary>
	Uri AppBaseUri { get; }

	/// <summary>
	/// Starts serving content for <paramref name="webView"/>. Called once its <c>CoreWebView2</c> is ready and
	/// before the first navigation to <see cref="AppBaseUri"/>.
	/// </summary>
	/// <param name="webView">The web view to serve.</param>
	/// <param name="responder">Produces responses for requests within <see cref="AppBaseUri"/>.</param>
	/// <param name="shouldCancelNavigation">
	/// Decides whether a top-level navigation must be cancelled, for servers that take over the platform's
	/// navigation callbacks and therefore stop <c>CoreWebView2.NavigationStarting</c> from being raised.
	/// </param>
	Task StartAsync(WebView2 webView, StaticContentResponder responder, Func<Uri, bool> shouldCancelNavigation);
}

internal static class BlazorContentServer
{
	public static IBlazorContentServer Create(ILogger logger)
	{
#if __ANDROID__
		return new AndroidInterceptingContentServer(logger);
#else
		if (OperatingSystem.IsBrowser())
		{
			throw new PlatformNotSupportedException("Blazor Hybrid is not available on WebAssembly; BlazorWebView loads its FallbackSource instead.");
		}

		return new LoopbackContentServer(logger);
#endif
	}

	/// <summary>
	/// Whether the request is for a page (no file extension) within <paramref name="baseUri"/>, in which case
	/// the host page is served for unknown paths to support deep links into the Blazor router.
	/// </summary>
	public static bool IsBaseOfPage(this Uri baseUri, string? uriString)
	{
		if (string.IsNullOrWhiteSpace(uriString) || !Uri.TryCreate(uriString, UriKind.Absolute, out var uri))
		{
			return false;
		}

		if (Path.HasExtension(uri.GetComponents(UriComponents.Path, UriFormat.Unescaped)))
		{
			return false;
		}

		return baseUri.IsBaseOf(uri);
	}

	public static string RemovePossibleQueryString(string? url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}

		var index = url.IndexOfAny(['?', '#']);
		return index == -1 ? url : url.Substring(0, index);
	}
}
