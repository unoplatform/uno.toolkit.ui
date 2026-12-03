using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Uno.Toolkit.UI;

/// <summary>
/// A running Blazor app hosted by a <see cref="BlazorWebView"/>.
/// </summary>
internal interface IBlazorWebViewHost : IAsyncDisposable
{
	/// <summary>
	/// Calls <paramref name="workItem"/> with the scoped services of the Razor components.
	/// </summary>
	/// <returns><c>true</c> if <paramref name="workItem"/> was called.</returns>
	Task<bool> TryDispatchAsync(Action<IServiceProvider> workItem);

	/// <summary>
	/// Brings the rendered root components in line with <paramref name="rootComponents"/> after the app started.
	/// Must be called on the UI thread.
	/// </summary>
	/// <param name="rootComponents">A snapshot of <see cref="BlazorWebView.RootComponents"/>.</param>
	void OnRootComponentsChanged(IReadOnlyList<RootComponent> rootComponents);
}
