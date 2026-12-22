using System;
using Uno.Material;
using Windows.Foundation.Metadata;

#if IS_WINUI
using Microsoft.UI.Xaml;
#else
using Windows.UI.Xaml;
#endif

namespace Uno.Toolkit.UI.Material
{
	/// <summary>
	/// Material (Material Design 3) styles for the controls in the Uno.Toolkit.UI library.
	/// </summary>
	[Deprecated("Resource initialization for the Toolkit Material theme should now be done using the MaterialToolkitTheme class instead.", DeprecationType.Deprecate, 3)]
	public sealed class MaterialToolkitResources : ResourceDictionary
	{
		private const string PackageName = "Uno.Toolkit.WinUI.Material";

		/// <summary>
		/// Initializes the dictionary with the Material toolkit styles and the Material fonts and colors they use.
		/// </summary>
		public MaterialToolkitResources()
		{
			Source = new Uri($"ms-appx:///{PackageName}/Generated/mergedpages.xaml");

			MergedDictionaries.Add(new MaterialFonts());
			MergedDictionaries.Add(new MaterialColors());
		}
	}
}
