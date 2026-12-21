using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.Toolkit.UI.Material;
using Uno.Toolkit.UI.Simple;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Covers the implicit <see cref="CardContentControl"/> style of the Material and Simple design systems,
/// scoped to the test root so the host app's design system does not supply it.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class CardContentControlDefaultStyleTests
{
	private static class StyleKeys
	{
		// The prefixed keys: an unprefixed alias only resolves once its theme is in the app resources.
		public const string MaterialFilled = "MaterialFilledCardContentControlStyle";
		public const string MaterialOutlined = "MaterialOutlinedCardContentControlStyle";
		public const string MaterialElevated = "MaterialElevatedCardContentControlStyle";
		public const string SimpleFilled = "SimpleFilledCardContentControlStyle";
		public const string SimpleOutlined = "SimpleOutlinedCardContentControlStyle";
		public const string SimpleElevated = "SimpleElevatedCardContentControlStyle";
	}

	[TestCleanup]
	public async Task Cleanup()
	{
		UnitTestsUIContentHelper.Content = null;
		await UnitTestsUIContentHelper.WaitForIdle();
	}

	[TestMethod]
	[DataRow("Material", StyleKeys.MaterialFilled)]
	[DataRow("Simple", StyleKeys.SimpleFilled)]
	public async Task When_NoStyle_CardIsDrawnAsFilled(string designSystem, string filledStyleKey)
	{
		var theme = CreateTheme(designSystem);
		var unstyledCard = new CardContentControl { Content = "Card" };
		var filledCard = new CardContentControl { Content = "Card", Style = (Style)theme[filledStyleKey] };
		var root = new Grid { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
		root.Resources.MergedDictionaries.Add(theme);
		root.Children.Add(new StackPanel { Children = { unstyledCard, filledCard } });

		await UnitTestUIContentHelperEx.SetContentAndWait(root);

		Assert.IsTrue(unstyledCard.GetTemplateRoot() is Grid { Name: "GridRoot" }, "The template root must be the Grid named GridRoot.");
		Assert.IsTrue(unstyledCard.ActualWidth > 0 && unstyledCard.ActualHeight > 0, "A card without a Style must be laid out.");
		AssertSameVisualTree(filledCard, unstyledCard);
		Assert.AreEqual(filledCard.CornerRadius, unstyledCard.CornerRadius, "CornerRadius");
		Assert.AreEqual(filledCard.BorderThickness, unstyledCard.BorderThickness, "BorderThickness");
		Assert.AreEqual(ColorOf(filledCard.Background), ColorOf(unstyledCard.Background), "Background");
	}

	[TestMethod]
	[DataRow("Material", StyleKeys.MaterialOutlined)]
	[DataRow("Material", StyleKeys.MaterialElevated)]
	[DataRow("Simple", StyleKeys.SimpleOutlined)]
	[DataRow("Simple", StyleKeys.SimpleElevated)]
	public void When_DesignSystemLoaded_ImplicitStyleSetsOnlyWhatTheOtherCardStylesSet(string designSystem, string otherStyleKey)
	{
		// On Uno the implicit style sits under an explicit one, so a property it sets reaches every card whose own style leaves it unset.
		var theme = CreateTheme(designSystem);
		Assert.IsTrue(theme.TryGetValue(typeof(CardContentControl), out var value) && value is Style, $"{designSystem} must define an implicit CardContentControl style.");
		var setByOtherStyle = SetProperties((Style)theme[otherStyleKey]);
		// The Material elevated template draws no border.
		if (otherStyleKey == StyleKeys.MaterialElevated)
		{
			setByOtherStyle.Add(Control.BorderBrushProperty);
		}

		var leaked = SetProperties((Style)value)
			.Where(x => !setByOtherStyle.Contains(x))
			.Select(x => x.ToString() ?? "?")
			.ToArray();

		Assert.AreEqual(0, leaked.Length, $"The implicit CardContentControl style sets {string.Join(", ", leaked)}, which {otherStyleKey} leaves unset.");
	}

	private static ResourceDictionary CreateTheme(string designSystem)
		=> designSystem == "Material" ? new MaterialToolkitTheme() : new SimpleToolkitTheme();

	private static HashSet<DependencyProperty> SetProperties(Style style)
	{
		var properties = new HashSet<DependencyProperty>();
		for (var current = (Style?)style; current is not null; current = current.BasedOn)
		{
			properties.UnionWith(current.Setters.OfType<Setter>()
				.Select(setter => setter.Property)
				.OfType<DependencyProperty>());
		}

		return properties;
	}

	private static void AssertSameVisualTree(DependencyObject expected, DependencyObject actual)
	{
		Assert.AreEqual(expected.GetType(), actual.GetType(), "Visual type");
		Assert.AreEqual((expected as FrameworkElement)?.Name, (actual as FrameworkElement)?.Name, "Element name");

		var childCount = VisualTreeHelper.GetChildrenCount(expected);
		Assert.AreEqual(childCount, VisualTreeHelper.GetChildrenCount(actual), $"Child count of {expected.GetType().Name}");
		for (var i = 0; i < childCount; i++)
		{
			AssertSameVisualTree(VisualTreeHelper.GetChild(expected, i), VisualTreeHelper.GetChild(actual, i));
		}
	}

	private static Windows.UI.Color ColorOf(Brush? brush)
	{
		Assert.IsInstanceOfType<SolidColorBrush>(brush, "The card background must be a solid brush.");
		return ((SolidColorBrush)brush).Color;
	}
}
