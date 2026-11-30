using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Material;
using Uno.Themes;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI.Material;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Verifies the Material v3 opt-in: <see cref="MaterialExpressiveToolkitTheme"/> loads the toolkit's
/// v3 styles over the Material v3 style set, while <see cref="MaterialToolkitTheme"/> stays on v2.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class MaterialExpressiveToolkitThemeTests
{
	[TestMethod]
	[DataRow(false, "MaterialToolkitStyles", "v2")]
	[DataRow(true, "MaterialExpressiveToolkitStyles", "v3")]
	public void When_ThemeCreated_Then_ItLoadsItsVersionStyleSet(bool isExpressive, string stylesFile, string version)
	{
		MaterialTheme theme = isExpressive ? new MaterialExpressiveToolkitTheme() : new MaterialToolkitTheme();

		Assert.AreEqual(isExpressive, theme is MaterialExpressiveTheme);
		StringAssert.EndsWith(theme.Source?.OriginalString, $"/Themes/{stylesFile}.xaml");
		Assert.IsTrue(
			theme.MergedDictionaries.OfType<SemanticResources>()
				.Any(d => d.Source?.OriginalString.EndsWith($"/Styles/Controls/{version}/SemanticStyles.xaml") == true),
			$"The Material {version} semantic aliases should be merged as SemanticResources");
	}

	[TestMethod]
	public void When_HeadStarted_Then_AppThemeMatchesSelectedVersion()
	{
		// Guards the CI leg that runs this suite on v3: if the version selection stopped reaching the
		// app theme, every app-level test would silently run on v2 again.
		var theme = Application.Current.Resources.MergedDictionaries.OfType<MaterialTheme>().SingleOrDefault();

		Assert.IsNotNull(theme, "The Material sample head should merge one toolkit Material theme");
		Assert.AreEqual(
			MaterialThemeVersion.IsExpressive,
			theme is MaterialExpressiveToolkitTheme,
			$"{MaterialThemeVersion.EnvironmentVariable}={Environment.GetEnvironmentVariable(MaterialThemeVersion.EnvironmentVariable)} but the app theme is {theme.GetType().Name}");
	}
}
