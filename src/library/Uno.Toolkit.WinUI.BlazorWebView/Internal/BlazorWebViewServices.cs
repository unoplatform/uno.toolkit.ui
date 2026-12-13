namespace Uno.Toolkit.UI;

/// <summary>
/// Marks that <c>AddUnoBlazorWebView</c> was called on the service collection.
/// </summary>
internal sealed class BlazorWebViewMarkerService
{
}

/// <summary>
/// Whether developer tools are enabled for the web views hosting Blazor content.
/// </summary>
internal sealed record BlazorWebViewDeveloperTools(bool Enabled);
