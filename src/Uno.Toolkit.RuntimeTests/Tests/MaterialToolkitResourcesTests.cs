using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.UI.Material;
using Uno.UI.RuntimeTests;

#if IS_WINUI
using Microsoft.UI.Xaml;
#else
using Windows.UI.Xaml;
#endif

// These tests cover the [Deprecated] dictionaries on purpose: they still ship and must keep loading.
#pragma warning disable CS0618

namespace Uno.Toolkit.RuntimeTests.Tests;

[TestClass]
[RunsOnUIThread]
public class MaterialToolkitResourcesTests
{
	// A key that only exists in the v2 (Material Design 3) style set.
	private const string V2OnlyStyleKey = "MaterialAssistChipStyle";

	// A key of the removed v1 (Material Design 2) style set, which no v2 style reuses.
	private const string RemovedV1StyleKey = "MaterialFilledActionChipStyle";

	[TestMethod]
	public void MaterialToolkitResourcesV2_Loads_V2_Styles()
	{
		var resources = new MaterialToolkitResourcesV2();

		AssertHasStyle(resources, V2OnlyStyleKey);
	}

	[TestMethod]
	public void MaterialToolkitResources_Loads_V2_Styles()
	{
		var resources = new MaterialToolkitResources();

		AssertHasStyle(resources, V2OnlyStyleKey);
	}

	[TestMethod]
	[DataRow(nameof(MaterialToolkitTheme))]
	[DataRow(nameof(MaterialToolkitResources))]
	[DataRow(nameof(MaterialToolkitResourcesV2))]
	public void When_MaterialStylesLoaded_V1_Styles_AreGone(string dictionaryName)
	{
		ResourceDictionary resources = dictionaryName switch
		{
			nameof(MaterialToolkitTheme) => new MaterialToolkitTheme(),
			nameof(MaterialToolkitResources) => new MaterialToolkitResources(),
			_ => new MaterialToolkitResourcesV2(),
		};

		// The same lookup must find a v2 style, or the absence below would prove nothing.
		AssertHasStyle(resources, V2OnlyStyleKey);
		Assert.IsFalse(resources.TryGetValue(RemovedV1StyleKey, out _), $"'{RemovedV1StyleKey}' should be gone with the v1 styles.");
	}

	private static void AssertHasStyle(ResourceDictionary resources, string key)
	{
		Assert.IsTrue(resources.TryGetValue(key, out var value), $"'{key}' was not found.");
		Assert.IsInstanceOfType(value, typeof(Style));
	}
}
