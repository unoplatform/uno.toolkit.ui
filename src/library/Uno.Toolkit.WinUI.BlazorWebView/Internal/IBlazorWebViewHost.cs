using System;
using System.Collections.Specialized;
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
	/// Adds or removes root components after the app started.
	/// </summary>
	void OnRootComponentsChanged(NotifyCollectionChangedEventArgs e);
}
