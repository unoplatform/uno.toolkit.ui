using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.Toolkit.UI.Material;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Covers the default (Fluent) Divider style shipped by <see cref="ToolkitResources"/>,
/// scoped to the test root so the host app's design system does not supply the implicit style or the Divider keys.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class DividerTests
{
	private const string SubHeaderTextBlockName = "SubHeaderTextBlock";
	private const double LineHeight = 1;
	private const double SubHeaderFontSize = 12;

	[TestCleanup]
	public async Task Cleanup()
	{
		UnitTestsUIContentHelper.Content = null;
		await UnitTestsUIContentHelper.WaitForIdle();
	}

	[TestMethod]
	[DataRow(ElementTheme.Light, 0x0F, 0x00)] // WinUI DividerStrokeColorDefault, Light: #0F000000
	[DataRow(ElementTheme.Dark, 0x15, 0xFF)] // WinUI DividerStrokeColorDefault, Dark: #15FFFFFF
	public async Task When_NoStyle_LineUsesFluentDividerStroke(ElementTheme theme, int alpha, int rgb)
	{
		var divider = new Divider();

		await Load(divider, theme);

		var line = divider.GetDescendants().OfType<Rectangle>().SingleOrDefault();
		Assert.IsNotNull(line, "A Divider without a Style must get the toolkit template.");
		Assert.AreEqual(LineHeight, line.ActualHeight, "Line height");
		var expected = Windows.UI.Color.FromArgb((byte)alpha, (byte)rgb, (byte)rgb, (byte)rgb);
		Assert.AreEqual(expected, ColorOf(line.Fill), "Line fill");
		Assert.AreEqual(Visibility.Collapsed, GetSubHeader(divider).Visibility, "An empty subheader must not take space.");
	}

	[TestMethod]
	[DataRow(ElementTheme.Light)]
	[DataRow(ElementTheme.Dark)]
	public async Task When_NoStyle_SubHeaderUsesFluentSecondaryText(ElementTheme theme)
	{
		var divider = new Divider { SubHeader = "Section" };
		// Resolves the WinUI brush in the same themed scope, since the host app supplies it.
		var probe = (TextBlock)XamlReader.Load(
			"""<TextBlock xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Foreground="{ThemeResource TextFillColorSecondaryBrush}" />""");

		await Load(new StackPanel { Children = { divider, probe } }, theme);

		var subHeader = GetSubHeader(divider);
		Assert.AreEqual(SubHeaderFontSize, subHeader.FontSize, "Font size");
		Assert.AreEqual(ColorOf(probe.Foreground), ColorOf(subHeader.Foreground), "Subheader foreground");
	}

	[TestMethod]
	public async Task When_NoStyle_SubHeaderVisibilityFollowsText()
	{
		var divider = new Divider { SubHeader = "Section" };

		await Load(divider);

		var subHeader = GetSubHeader(divider);
		Assert.AreEqual(Visibility.Visible, subHeader.Visibility, "Set before the template is applied");
		Assert.AreEqual("Section", subHeader.Text);

		divider.SubHeader = string.Empty;
		await UnitTestsUIContentHelper.WaitForIdle();
		Assert.AreEqual(Visibility.Collapsed, subHeader.Visibility, "Cleared");

		divider.SubHeader = "Again";
		await UnitTestsUIContentHelper.WaitForIdle();
		Assert.AreEqual(Visibility.Visible, subHeader.Visibility, "Set again");
	}

	[TestMethod]
	public async Task When_DividerForegroundOverriddenInScope_LineUsesIt()
	{
		var color = Microsoft.UI.Colors.Red;
		var divider = new Divider();
		var scope = new Grid { Children = { divider } };
		scope.Resources["DividerForeground"] = new SolidColorBrush(color);

		await Load(scope);

		Assert.AreEqual(color, ColorOf(divider.GetDescendants().OfType<Rectangle>().Single().Fill));
	}

	[TestMethod]
	public void When_ToolkitResourcesLoaded_ImplicitDividerStyleSetsOnlyKnownProperties()
	{
		// On Uno the implicit Divider style sits under every explicit design-system style (Material v1/v2, Simple), which set only
		// Foreground, SubHeaderForeground and Template. So IsTabStop=False also reaches those dividers (intended: a divider is not
		// focusable). Any other property would too, so it has to go in the template instead.
		var known = new[]
		{
			Control.ForegroundProperty, Divider.SubHeaderForegroundProperty, Control.IsTabStopProperty, Control.TemplateProperty,
		};
		var resources = new ToolkitResources();
		Assert.IsTrue(resources.TryGetValue(typeof(Divider), out var value) && value is Style, "ToolkitResources must define an implicit Divider style.");

		for (var style = (Style?)value; style is not null; style = style.BasedOn)
		{
			var unknown = style.Setters.OfType<Setter>()
				.Where(x => !known.Contains(x.Property))
				.Select(x => x.Property?.ToString() ?? "?")
				.ToArray();
			Assert.AreEqual(0, unknown.Length, $"The implicit Divider style (or one it is based on) now also sets {string.Join(", ", unknown)}.");
		}
	}

	[TestMethod]
	public async Task When_MaterialToolkitTheme_MaterialKeysWinOverBase()
	{
		// The base style declares the same lightweight-styling keys; the design-system layer must still win.
		var theme = new MaterialToolkitTheme();
		var divider = new Divider();
		var root = new Grid { Width = 300, Children = { divider } };
		root.Resources.MergedDictionaries.Add(theme);

		await UnitTestUIContentHelperEx.SetContentAndWait(root);

		var expected = ((SolidColorBrush)theme["OutlineVariantBrush"]).Color;
		Assert.AreEqual(expected, ((SolidColorBrush)divider.Foreground).Color, "DividerForeground");
	}

	private static async Task<Grid> Load(FrameworkElement content, ElementTheme theme = ElementTheme.Light)
	{
		var root = new Grid { RequestedTheme = theme, Width = 300, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
		root.Resources.MergedDictionaries.Add(new ToolkitResources());
		root.Children.Add(content);

		await UnitTestUIContentHelperEx.SetContentAndWait(root);
		return root;
	}

	private static TextBlock GetSubHeader(Divider divider) =>
		divider.GetDescendants().OfType<TextBlock>().Single(x => x.Name == SubHeaderTextBlockName);

	private static Windows.UI.Color ColorOf(Brush? brush)
	{
		Assert.IsInstanceOfType<SolidColorBrush>(brush, "Expected a solid brush.");
		return ((SolidColorBrush)brush).Color;
	}
}
