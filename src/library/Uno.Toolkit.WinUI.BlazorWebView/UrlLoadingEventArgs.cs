using System;

namespace Uno.Toolkit.UI;

/// <summary>
/// How a <see cref="BlazorWebView"/> loads a URL requested by a link (<c>&lt;a&gt;</c>) in its content.
/// Links with <c>target="_blank"</c> always open in the default browser and do not raise
/// <see cref="BlazorWebView.UrlLoading"/>.
/// </summary>
public enum UrlLoadingStrategy
{
	/// <summary>
	/// Loads the URL with the app the system picks. Default for URLs outside the app origin.
	/// </summary>
	OpenExternally,

	/// <summary>
	/// Loads the URL in the <see cref="BlazorWebView"/>. Default for URLs within the app origin.
	/// Do not use it for external links unless they are fully trusted.
	/// </summary>
	OpenInWebView,

	/// <summary>
	/// Cancels the navigation.
	/// </summary>
	CancelLoad,
}

/// <summary>
/// Provides data for <see cref="BlazorWebView.UrlLoading"/>, raised when content in a <see cref="BlazorWebView"/>
/// navigates to a URL, for instance through a link.
/// </summary>
public class UrlLoadingEventArgs : EventArgs
{
	internal static UrlLoadingEventArgs CreateWithDefaultLoadingStrategy(Uri urlToLoad, Uri appOriginUri)
		=> new(
			urlToLoad,
			appOriginUri.IsBaseOf(urlToLoad) ? UrlLoadingStrategy.OpenInWebView : UrlLoadingStrategy.OpenExternally);

	private UrlLoadingEventArgs(Uri url, UrlLoadingStrategy urlLoadingStrategy)
	{
		Url = url;
		UrlLoadingStrategy = urlLoadingStrategy;
	}

	/// <summary>
	/// Gets the URL to load.
	/// </summary>
	public Uri Url { get; }

	/// <summary>
	/// Gets or sets how the URL is loaded. Defaults to <see cref="UrlLoadingStrategy.OpenInWebView"/> for a URL
	/// within the app origin, and to <see cref="UrlLoadingStrategy.OpenExternally"/> otherwise.
	/// </summary>
	public UrlLoadingStrategy UrlLoadingStrategy { get; set; }
}
