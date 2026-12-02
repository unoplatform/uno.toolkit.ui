using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView;

namespace Uno.Toolkit.UI;

/// <summary>
/// Describes a root component that can be added to a <see cref="BlazorWebView"/>.
/// </summary>
public class RootComponent
{
	/// <summary>
	/// Gets or sets the CSS selector string that specifies where in the document the component should be placed.
	/// This must be unique among the root components within the <see cref="BlazorWebView"/>.
	/// </summary>
	public string? Selector { get; set; }

	/// <summary>
	/// Gets or sets the type of the root component. This type must implement <see cref="IComponent"/>.
	/// </summary>
	/// <remarks>
	/// In XAML, set it to the type name, as for <c>Style.TargetType</c>: <c>ComponentType="local:Main"</c>.
	/// The type must come from a referenced assembly: the XAML generator cannot see components that the Razor
	/// compiler generates in the same project. Set those from code instead.
	/// </remarks>
	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
	public Type? ComponentType { get; set; }

	/// <summary>
	/// Gets or sets an optional dictionary of parameters to pass to the root component.
	/// </summary>
	public IDictionary<string, object?>? Parameters { get; set; }

	internal Task AddToWebViewManagerAsync(WebViewManager webViewManager)
	{
		// As a characteristic of XAML, non-default constructors are not available, so validate that the required
		// properties were set instead of letting the renderer fail with a harder to understand error.
		var selector = EnsureSelector();
		if (ComponentType is null)
		{
			throw new InvalidOperationException($"{nameof(RootComponent)} requires a value for its {nameof(ComponentType)} property, but no value was set.");
		}

		var parameterView = Parameters is null ? ParameterView.Empty : ParameterView.FromDictionary(Parameters);
		return webViewManager.AddRootComponentAsync(ComponentType, selector, parameterView);
	}

	internal Task RemoveFromWebViewManagerAsync(WebViewManager webViewManager)
		=> webViewManager.RemoveRootComponentAsync(EnsureSelector());

	private string EnsureSelector()
		=> string.IsNullOrWhiteSpace(Selector)
			? throw new InvalidOperationException($"{nameof(RootComponent)} requires a value for its {nameof(Selector)} property, but no value was set.")
			: Selector;
}

/// <summary>
/// The root components of a <see cref="BlazorWebView"/>, which also holds the configuration used to add,
/// remove and update root components from JavaScript.
/// </summary>
public class RootComponentsCollection : ObservableCollection<RootComponent>, IJSComponentConfiguration
{
	internal RootComponentsCollection(JSComponentConfigurationStore jsComponents)
	{
		JSComponents = jsComponents;
	}

	/// <inheritdoc />
	public JSComponentConfigurationStore JSComponents { get; }
}
