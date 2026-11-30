using Uno.Material;

#if IS_WINUI
using Microsoft.UI.Xaml;
#else
using Windows.UI.Xaml;
#endif

namespace Uno.Toolkit.UI.Material
{
	/// <summary>
	/// Material v3 styles for the controls in the Uno.Toolkit.UI library, on top of the Material v3
	/// style set of <see cref="MaterialExpressiveTheme"/>. Opt in by merging this theme instead of
	/// <see cref="MaterialToolkitTheme"/>; style and lightweight-styling keys are shared with v2.
	/// </summary>
	public class MaterialExpressiveToolkitTheme : MaterialExpressiveTheme
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="MaterialExpressiveToolkitTheme"/> class.
		/// </summary>
		public MaterialExpressiveToolkitTheme() : this(colorOverride: null, fontOverride: null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="MaterialExpressiveToolkitTheme"/> class with
		/// optional color and font overrides.
		/// </summary>
		/// <param name="colorOverride">Color resources that override the default palette.</param>
		/// <param name="fontOverride">Font resources that override the default typography.</param>
		public MaterialExpressiveToolkitTheme(ResourceDictionary? colorOverride = null, ResourceDictionary? fontOverride = null)
			: base(colorOverride, fontOverride)
		{
		}

		/// <summary>
		/// The combined, static control styles for the Material v3 toolkit theme: the Material v3 base
		/// styles, the toolkit base styles and the toolkit Material v3 styles, applied once via
		/// <see cref="ResourceDictionary.Source"/>.
		/// </summary>
		protected override string DefaultStylesSource => "ms-appx:///Uno.Toolkit.WinUI.Material/Themes/MaterialExpressiveToolkitStyles.xaml";
	}
}
