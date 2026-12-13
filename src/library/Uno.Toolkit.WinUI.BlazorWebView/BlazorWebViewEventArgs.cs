using System;

#if IS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml.Controls;
#endif

namespace Uno.Toolkit.UI;

/// <summary>
/// Provides data for <see cref="BlazorWebView.BlazorWebViewInitializing"/>, raised before the
/// <see cref="BlazorWebView"/> initializes its <see cref="WebView2"/>.
/// </summary>
public class BlazorWebViewInitializingEventArgs : EventArgs
{
}

/// <summary>
/// Provides data for <see cref="BlazorWebView.BlazorWebViewInitialized"/>, raised after the
/// <see cref="BlazorWebView"/> initialized its <see cref="WebView2"/> and before any component is rendered.
/// </summary>
public class BlazorWebViewInitializedEventArgs : EventArgs
{
	internal BlazorWebViewInitializedEventArgs(WebView2 webView, Uri appBaseUri)
	{
		WebView = webView;
		AppBaseUri = appBaseUri;
	}

	/// <summary>
	/// Gets the <see cref="WebView2"/> hosting the content. The platform's native web view can be reached
	/// through its <c>WebViewTemplateRoot</c> content presenter.
	/// </summary>
	public WebView2 WebView { get; }

	/// <summary>
	/// Gets the origin the content is served from, for instance <c>https://0.0.0.1/</c> on Android.
	/// </summary>
	public Uri AppBaseUri { get; }
}
