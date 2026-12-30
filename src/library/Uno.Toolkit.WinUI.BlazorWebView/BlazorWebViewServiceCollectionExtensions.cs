using Microsoft.Extensions.DependencyInjection.Extensions;
using Uno.Toolkit.UI;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers the services a <see cref="BlazorWebView"/> needs.
/// </summary>
public static class BlazorWebViewServiceCollectionExtensions
{
	/// <summary>
	/// Adds the services a <see cref="BlazorWebView"/> needs to host Razor components.
	/// </summary>
	/// <param name="services">The service collection the Razor components resolve their services from.</param>
	/// <returns>The same <paramref name="services"/>, for chaining.</returns>
	public static IServiceCollection AddUnoBlazorWebView(this IServiceCollection services)
	{
		services.AddBlazorWebView();
		services.TryAddSingleton(new BlazorWebViewDeveloperTools(Enabled: false));
		services.TryAddSingleton<BlazorWebViewMarkerService>();

		return services;
	}

	/// <summary>
	/// Enables the platform's developer tools for the web views hosting Blazor content.
	/// </summary>
	/// <remarks>
	/// <c>WebView2</c> reads <c>Uno.UI.FeatureConfiguration.WebView2.EnableDevTools</c> when its native web view is
	/// created, so call this before any <see cref="BlazorWebView"/> is loaded.
	/// </remarks>
	/// <param name="services">The service collection the Razor components resolve their services from.</param>
	/// <returns>The same <paramref name="services"/>, for chaining.</returns>
	public static IServiceCollection AddBlazorWebViewDeveloperTools(this IServiceCollection services)
	{
#if HAS_UNO
		global::Uno.UI.FeatureConfiguration.WebView2.EnableDevTools = true;
#endif
		return services.AddSingleton(new BlazorWebViewDeveloperTools(Enabled: true));
	}
}
