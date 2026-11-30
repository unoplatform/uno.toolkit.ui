using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;
#if IS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#else
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
#endif
using Windows.UI;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Verifies the Material 3 Expressive Card and bottom TabBar of the toolkit's v3 styles. The color keys are
/// StaticResource aliases, which resolve against the app's theme, so each test asserts the version the head
/// runs (both CI legs run them).
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class MaterialExpressiveToolkitControlsTests
{
	[TestMethod]
	[DataRow("MaterialFilledCardStyle", "Background", "SurfaceContainerHighestColor", "SurfaceColor")]
	[DataRow("MaterialElevatedCardStyle", "Background", "SurfaceContainerLowColor", "SurfaceColor")]
	[DataRow("MaterialOutlinedCardStyle", "BorderBrush", "OutlineVariantColor", "OutlineColor")]
	public async Task When_CardRendered_Then_ItUsesTheVersionColors(string styleKey, string property, string v3Color, string v2Color)
	{
		var card = new Card { HeaderContent = "Header", Style = (Style)Application.Current.Resources[styleKey] };
		await UnitTestUIContentHelperEx.SetContentAndWait(card);

		var brush = (property == "Background" ? card.Background : card.BorderBrush) as SolidColorBrush;
		Assert.IsNotNull(brush, $"{styleKey} {property} should be a SolidColorBrush");

		var expected = MaterialThemeVersion.IsExpressive ? v3Color : v2Color;
		Assert.AreEqual((Color)Application.Current.Resources[expected], brush.Color, $"{styleKey} {property} should be {expected}");
	}

	[TestMethod]
	public async Task When_BottomTabBarRendered_Then_ItIsTheVersionHeightAndContainer()
	{
		var tabBar = new TabBar { Style = (Style)Application.Current.Resources["MaterialBottomTabBarStyle"] };
		foreach (var label in new[] { "Home", "Search", "Profile" })
		{
			tabBar.Items.Add(new TabBarItem { Content = label, Icon = new SymbolIcon(Symbol.Home) });
		}
		var host = new Grid { Width = 360 };
		host.Children.Add(tabBar);
		await UnitTestUIContentHelperEx.SetContentAndWait(host);

		var v3 = MaterialThemeVersion.IsExpressive;
		Assert.AreEqual(v3 ? 64 : 80, tabBar.ActualHeight, 0.5, "md.comp.nav-bar.container.height is 64; v2 keeps 80");

		var background = tabBar.Background as SolidColorBrush;
		Assert.IsNotNull(background, "The bottom TabBar background should be a SolidColorBrush");
		Assert.AreEqual((Color)Application.Current.Resources[v3 ? "SurfaceContainerColor" : "SurfaceColor"], background.Color, "Bottom TabBar container");
	}
}
