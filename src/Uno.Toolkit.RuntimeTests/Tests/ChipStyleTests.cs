using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.Toolkit.UI.Material;
using Uno.Toolkit.UI.Simple;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

[TestClass]
[RunsOnUIThread]
public sealed class ChipStyleTests
{
	private const string RemoveButtonName = "PART_RemoveButton";

	[TestCleanup]
	public async Task Cleanup()
	{
		UnitTestsUIContentHelper.Content = null;
		await UnitTestsUIContentHelper.WaitForIdle();
	}

	[TestMethod]
	[DataRow("Material", "FilterChipStyle")]
	[DataRow("Material", "ElevatedFilterChipStyle")]
	[DataRow("Simple", "FilterChipStyle")]
	[DataRow("Simple", "ElevatedFilterChipStyle")]
	public async Task When_FilterChipStyle_RemoveButtonIsHiddenByDefault(string designSystem, string styleKey)
	{
		var theme = CreateTheme(designSystem);
		var chip = new Chip
		{
			Content = "Groceries",
			Style = GetStyle(theme, designSystem, styleKey),
		};

		await Load(theme, chip);

		var removeButton = Find<Button>(chip, RemoveButtonName);
		Assert.IsNotNull(removeButton, $"{designSystem} {styleKey} must provide {RemoveButtonName}.");
		Assert.IsFalse(chip.CanRemove, $"{designSystem} {styleKey} must default CanRemove to false.");
		Assert.AreEqual(Visibility.Collapsed, removeButton.Visibility, $"{designSystem} {styleKey} must hide the remove button by default.");
	}

	[TestMethod]
	[DataRow("Material", "FilterChipStyle")]
	[DataRow("Material", "ElevatedFilterChipStyle")]
	[DataRow("Simple", "FilterChipStyle")]
	[DataRow("Simple", "ElevatedFilterChipStyle")]
	public async Task When_FilterChipStyleWithExplicitCanRemove_RemoveButtonIsShown(string designSystem, string styleKey)
	{
		var theme = CreateTheme(designSystem);
		var chip = new Chip
		{
			Content = "Groceries",
			CanRemove = true,
			Style = GetStyle(theme, designSystem, styleKey),
		};

		await Load(theme, chip);

		var removeButton = Find<Button>(chip, RemoveButtonName);
		Assert.IsNotNull(removeButton, $"{designSystem} {styleKey} must provide {RemoveButtonName}.");
		Assert.IsTrue(chip.CanRemove, $"{designSystem} {styleKey} must honor an explicit CanRemove=True.");
		Assert.AreEqual(Visibility.Visible, removeButton.Visibility, $"{designSystem} {styleKey} must show the remove button when CanRemove=True.");
		Assert.IsTrue(removeButton.ActualWidth > 0, "The remove button must be laid out when CanRemove=True.");
	}

	[TestMethod]
	[DataRow("Material", "AssistChipStyle", "AssistChipGroupStyle", false)]
	[DataRow("Material", "ElevatedAssistChipStyle", "ElevatedAssistChipGroupStyle", false)]
	[DataRow("Material", "FilterChipStyle", "FilterChipGroupStyle", false)]
	[DataRow("Material", "ElevatedFilterChipStyle", "ElevatedFilterChipGroupStyle", false)]
	[DataRow("Material", "InputChipStyle", "InputChipGroupStyle", true)]
	[DataRow("Material", "SuggestionChipStyle", "SuggestionChipGroupStyle", false)]
	[DataRow("Material", "ElevatedSuggestionChipStyle", "ElevatedSuggestionChipGroupStyle", false)]
	[DataRow("Simple", "AssistChipStyle", "AssistChipGroupStyle", false)]
	[DataRow("Simple", "ElevatedAssistChipStyle", "ElevatedAssistChipGroupStyle", false)]
	[DataRow("Simple", "FilterChipStyle", "FilterChipGroupStyle", false)]
	[DataRow("Simple", "ElevatedFilterChipStyle", "ElevatedFilterChipGroupStyle", false)]
	[DataRow("Simple", "InputChipStyle", "InputChipGroupStyle", true)]
	[DataRow("Simple", "SuggestionChipStyle", "SuggestionChipGroupStyle", false)]
	[DataRow("Simple", "ElevatedSuggestionChipStyle", "ElevatedSuggestionChipGroupStyle", false)]
	public async Task When_ChipVariantStyle_CanRemoveMatchesGroupStyle(
		string designSystem,
		string chipStyleKey,
		string groupStyleKey,
		bool expectedCanRemove)
	{
		var theme = CreateTheme(designSystem);
		var standaloneChip = new Chip
		{
			Content = "Filter",
			Style = GetStyle(theme, designSystem, chipStyleKey),
		};
		var groupChip = new Chip { Content = "Filter" };
		var group = new ChipGroup
		{
			Style = GetStyle(theme, designSystem, groupStyleKey),
		};
		group.Items.Add(groupChip);

		await Load(theme, new StackPanel { Children = { standaloneChip, group } });

		var expectedVisibility = expectedCanRemove ? Visibility.Visible : Visibility.Collapsed;
		var standaloneRemove = Find<Button>(standaloneChip, RemoveButtonName);
		var groupRemove = Find<Button>(groupChip, RemoveButtonName);
		Assert.IsNotNull(standaloneRemove);
		Assert.IsNotNull(groupRemove);
		Assert.AreEqual(expectedCanRemove, standaloneChip.CanRemove, $"{designSystem} {chipStyleKey} CanRemove");
		Assert.AreEqual(expectedCanRemove, group.CanRemove, $"{designSystem} {groupStyleKey} CanRemove");
		Assert.AreEqual(expectedCanRemove, groupChip.CanRemove, $"{designSystem} {groupStyleKey} container CanRemove");
		Assert.AreEqual(expectedVisibility, standaloneRemove.Visibility, $"{designSystem} {chipStyleKey} remove button visibility");
		Assert.AreEqual(expectedVisibility, groupRemove.Visibility, $"{designSystem} {groupStyleKey} remove button visibility");
	}

	[TestMethod]
	[DataRow("Material", "FilterChipStyle", "FilterChipGroupStyle")]
	[DataRow("Material", "ElevatedFilterChipStyle", "ElevatedFilterChipGroupStyle")]
	[DataRow("Simple", "FilterChipStyle", "FilterChipGroupStyle")]
	[DataRow("Simple", "ElevatedFilterChipStyle", "ElevatedFilterChipGroupStyle")]
	public async Task When_FilterChipStyle_WidthMatchesChipInFilterChipGroup(
		string designSystem,
		string chipStyleKey,
		string groupStyleKey)
	{
		var theme = CreateTheme(designSystem);
		var standaloneChip = new Chip
		{
			Content = "Groceries",
			HorizontalAlignment = HorizontalAlignment.Left,
			Style = GetStyle(theme, designSystem, chipStyleKey),
		};
		var groupChip = new Chip { Content = "Groceries" };
		var group = new ChipGroup
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Style = GetStyle(theme, designSystem, groupStyleKey),
		};
		group.Items.Add(groupChip);

		await Load(theme, new StackPanel { Children = { standaloneChip, group } });

		Assert.IsTrue(groupChip.ActualWidth > 0, "The grouped chip must be laid out.");
		Assert.AreEqual(
			groupChip.ActualWidth,
			standaloneChip.ActualWidth,
			0.5,
			$"{designSystem} standalone {chipStyleKey} width must match {groupStyleKey}.");
	}

	private static ResourceDictionary CreateTheme(string designSystem)
		=> designSystem == "Material" ? new MaterialToolkitTheme() : new SimpleToolkitTheme();

	// Resolve the design-system-prefixed style key directly: in Debug, unprefixed StaticResource aliases
	// in _Common.xaml only resolve when that design system is loaded in Application.Current.Resources.
	private static Style GetStyle(ResourceDictionary theme, string designSystem, string unprefixedKey)
	{
		Assert.IsTrue(theme.ContainsKey(unprefixedKey), $"{designSystem} theme must define alias '{unprefixedKey}'.");
		var prefixedKey = $"{designSystem}{unprefixedKey}";
		Assert.IsTrue(theme.TryGetValue(prefixedKey, out var value) && value is Style, $"{designSystem} theme must define style '{prefixedKey}'.");
		return (Style)value;
	}

	private static async Task Load(ResourceDictionary theme, FrameworkElement content)
	{
		var root = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
		};
		root.Resources.MergedDictionaries.Add(new ToolkitResources());
		root.Resources.MergedDictionaries.Add(theme);
		root.Children.Add(content);

		await UnitTestUIContentHelperEx.SetContentAndWait(root);
	}

	private static T? Find<T>(FrameworkElement owner, string name) where T : FrameworkElement
		=> owner.GetDescendants().OfType<T>().FirstOrDefault(x => x.Name == name);
}
