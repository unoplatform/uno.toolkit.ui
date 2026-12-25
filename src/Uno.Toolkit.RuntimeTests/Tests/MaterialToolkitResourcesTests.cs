using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.UI.Material;
using Uno.UI.RuntimeTests;

#if IS_WINUI
using Microsoft.UI.Xaml;
#else
using Windows.UI.Xaml;
#endif

// These tests cover the [Deprecated] MaterialToolkitResources on purpose: it still ships and must keep loading.
#pragma warning disable CS0618

namespace Uno.Toolkit.RuntimeTests.Tests;

[TestClass]
[RunsOnUIThread]
public class MaterialToolkitResourcesTests
{
	// A key of the Material (Material Design 3) style set.
	private const string MaterialStyleKey = "MaterialAssistChipStyle";

	// A key of the removed Material Design 2 style set, which no current style reuses.
	private const string RemovedMaterialDesign2StyleKey = "MaterialFilledActionChipStyle";

	[TestMethod]
	public void MaterialToolkitResources_Loads_Material_Styles()
	{
		var resources = new MaterialToolkitResources();

		AssertHasStyle(resources, MaterialStyleKey);
	}

	[TestMethod]
	[DataRow(nameof(MaterialToolkitTheme))]
	[DataRow(nameof(MaterialToolkitResources))]
	public void When_MaterialStylesLoaded_MaterialDesign2_Styles_AreGone(string dictionaryName)
	{
		ResourceDictionary resources = dictionaryName == nameof(MaterialToolkitTheme)
			? new MaterialToolkitTheme()
			: new MaterialToolkitResources();

		// The same lookup must find a current style, or the absence below would prove nothing.
		AssertHasStyle(resources, MaterialStyleKey);
		Assert.IsFalse(resources.TryGetValue(RemovedMaterialDesign2StyleKey, out _), $"'{RemovedMaterialDesign2StyleKey}' should be gone with the Material Design 2 styles.");
	}

	private static void AssertHasStyle(ResourceDictionary resources, string key)
	{
		Assert.IsTrue(resources.TryGetValue(key, out var value), $"'{key}' was not found.");
		Assert.IsInstanceOfType(value, typeof(Style));
	}
}
