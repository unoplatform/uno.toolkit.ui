using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;
using Windows.Foundation;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Covers the default (Fluent) NavigationBar style shipped by <see cref="ToolkitResources"/>,
/// scoped to the test root so the host app's design system does not supply the implicit style.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class NavigationBarDefaultStyleTests
{
	private const string TitleHostName = "ContentControl";
	private const string Title = "Page title";
	private const string BackGlyph = "\uE72B";

	// WinUI metrics: CommandBar compact height, NavigationView back button, Subtitle text.
	private const double BarHeight = 48;
	private const double BackButtonWidth = 40;
	private const double BackButtonHeight = 36;
	private const double TitleFontSize = 20;
	private const double BarWidth = 480;
	private const double CommandBarGutter = 6;

	[TestCleanup]
	public async Task Cleanup()
	{
		UnitTestsUIContentHelper.Content = null;
		await UnitTestsUIContentHelper.WaitForIdle();
	}

	[TestMethod]
	public async Task When_TitleOnly_TitleIsLeftAlignedAndVerticallyCentered()
	{
		var navBar = new NavigationBar { Content = Title };

		await Load(navBar);

		var title = Bounds(TitleText(navBar), navBar);
		Assert.AreEqual(BarHeight, navBar.ActualHeight, 0.5, "Bar height");
		Assert.IsTrue(title.Left < BarWidth / 4, $"The title must start at the left, but starts at {title.Left}.");
		Assert.IsTrue(title.Left >= 12, $"The title needs a left inset, but starts at {title.Left}.");
		Assert.AreEqual(navBar.ActualHeight / 2, title.Top + title.Height / 2, 1.5, "Title vertical centre");
	}

	[TestMethod]
	public async Task When_Templated_TitleUsesSubtitleTypography()
	{
		var navBar = new NavigationBar { Content = Title };

		await Load(navBar);

		var text = TitleText(navBar);
		Assert.AreEqual(TitleFontSize, text.FontSize, "Font size");
		Assert.AreEqual(FontWeights.SemiBold.Weight, text.FontWeight.Weight, "Font weight");
	}

	[TestMethod]
	public async Task When_MainCommandShown_BackButtonHasFluentMetrics()
	{
		var navBar = new NavigationBar { Content = Title, MainCommandMode = MainCommandMode.Action };

		await Load(navBar);

		var button = navBar.MainCommand;
		Assert.IsNotNull(button);
		Assert.AreEqual(Visibility.Visible, button.Visibility);
		var bounds = Bounds(button, navBar);
		Assert.AreEqual(BackButtonWidth, bounds.Width, 0.5, "Width");
		Assert.AreEqual(BackButtonHeight, bounds.Height, 0.5, "Height");
		Assert.AreEqual(navBar.ActualHeight / 2, bounds.Top + bounds.Height / 2, 1, "Back button vertical centre");

		var title = Bounds(TitleText(navBar), navBar);
		Assert.IsTrue(title.Left >= bounds.Right, $"The title ({title.Left}) must start after the back button ({bounds.Right}).");

		var glyph = button.GetDescendants().OfType<TextBlock>().FirstOrDefault(x => x.Text == BackGlyph);
		Assert.IsNotNull(glyph, "Without an Icon, the main command must show the back glyph.");
		Assert.IsTrue(glyph.ActualWidth > 0 && glyph.ActualHeight > 0, "The back glyph must be laid out.");
	}

	[TestMethod]
	public async Task When_MainCommandIsDisabled_ItLooksDisabled()
	{
		var navBar = new NavigationBar { Content = Title, MainCommandMode = MainCommandMode.Action };
		await Load(navBar);
		var enabled = ColorOf(IconPresenter(navBar.MainCommand).Foreground);

		navBar.MainCommand.IsEnabled = false;
		await UnitTestsUIContentHelper.WaitForIdle();
		var disabled = ColorOf(IconPresenter(navBar.MainCommand).Foreground);
		navBar.MainCommand.IsEnabled = true;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreNotEqual(enabled, disabled, "Disabled");
		Assert.AreEqual(enabled, ColorOf(IconPresenter(navBar.MainCommand).Foreground), "Re-enabled");
	}

	[TestMethod]
	public async Task When_NoOverflowCommands_OverflowButtonIsHidden()
	{
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(new AppBarButton { Icon = new SymbolIcon(Symbol.Add), Label = "Add" });

		await Load(navBar);

		var more = navBar.GetDescendants().OfType<Button>().FirstOrDefault(x => x.Name == "MoreButton");
		Assert.IsNotNull(more, "MoreButton");
		Assert.AreEqual(Visibility.Collapsed, more.Visibility);
	}

	[TestMethod]
	public async Task When_NavigationBarFontSizeIsSet_TitleUsesIt()
	{
		var navBar = new NavigationBar { Content = Title, FontSize = 28 };

		await Load(navBar);

		Assert.AreEqual(28d, TitleText(navBar).FontSize);
	}

	[TestMethod]
	public async Task When_NavigationBarHeightIsOverriddenInScope_BarFollowsAndCommandsStayCentered()
	{
		var command = new AppBarButton { Icon = new SymbolIcon(Symbol.Add) };
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(command);
		var scope = new Grid { Children = { navBar } };
		scope.Resources["NavigationBarHeight"] = 56d;

		await Load(scope);

		Assert.AreEqual(56d, navBar.ActualHeight, 0.5, "Bar height");
		var bounds = Bounds(command, navBar);
		Assert.AreEqual(28d, bounds.Top + bounds.Height / 2, 1, "Command vertical centre");
		var title = Bounds(TitleText(navBar), navBar);
		Assert.AreEqual(28d, title.Top + title.Height / 2, 1.5, "Title vertical centre");
	}

#if HAS_UNO // SafeArea is not supported on WinAppSDK
	[TestMethod]
	[RequiresFullWindow] // the inset only applies to a bar at the top of the window
	public async Task When_SafeAreaInsetIsApplied_BarGrowsAndContentStaysBelowIt()
	{
		const double TopInset = 24;
		var command = new AppBarButton { Icon = new SymbolIcon(Symbol.Add) };
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(command);

		await Load(navBar, topInset: TopInset);

		Assert.AreEqual(TopInset + BarHeight, navBar.ActualHeight, 0.5, "Bar height");
		var bounds = Bounds(command, navBar);
		Assert.AreEqual(TopInset + BarHeight / 2, bounds.Top + bounds.Height / 2, 1, "Command vertical centre");
		var title = Bounds(TitleText(navBar), navBar);
		Assert.AreEqual(TopInset + BarHeight / 2, title.Top + title.Height / 2, 1.5, "Title vertical centre");
	}
#endif

	[TestMethod]
	public async Task When_MainCommandIconIsUIElement_ItIsRendered()
	{
		var icon = new SymbolIcon(Symbol.Cancel);
		var navBar = new NavigationBar
		{
			Content = Title,
			MainCommandMode = MainCommandMode.Action,
			MainCommand = new AppBarButton { Icon = icon },
		};

		await Load(navBar);

		Assert.IsTrue(icon.ActualWidth > 0 && icon.ActualHeight > 0, "The main command icon must be laid out.");
		Assert.IsFalse(navBar.MainCommand.GetDescendants().OfType<TextBlock>().Any(x => x.Text == BackGlyph), "An explicit Icon must replace the back glyph, not sit next to it.");
		var bounds = Bounds(icon, navBar.MainCommand);
		Assert.IsTrue(bounds.Left >= 0 && bounds.Right <= navBar.MainCommand.ActualWidth, $"The icon ({bounds}) must sit inside the button.");
	}

	[TestMethod]
	public async Task When_ContentAlignmentIsCenter_TitleIsCenteredInTheBar()
	{
		var navBar = new NavigationBar
		{
			Content = Title,
			MainCommandMode = MainCommandMode.Action,
			HorizontalContentAlignment = HorizontalAlignment.Center,
		};
		navBar.PrimaryCommands.Add(new AppBarButton { Icon = new SymbolIcon(Symbol.Add), Label = "Add" });

		await Load(navBar);

		var title = Bounds(TitleText(navBar), navBar);
		// The CommandBar template keeps a 6px gutter at the right edge, so the title centres in the bar minus that gutter.
		Assert.AreEqual(navBar.ActualWidth / 2, title.Left + title.Width / 2, CommandBarGutter / 2 + 0.5);
	}

	[TestMethod]
	public async Task When_PrimaryCommandsSet_TheyAreVerticallyCentered()
	{
		var command = new AppBarButton { Icon = new SymbolIcon(Symbol.Add), Label = "Add" };
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(command);

		await Load(navBar);

		var bounds = Bounds(command, navBar);
		Assert.IsTrue(bounds.Width > 0, "The primary command must be laid out.");
		Assert.IsTrue(bounds.Left > navBar.ActualWidth / 2, "Primary commands sit at the right.");
		Assert.AreEqual(navBar.ActualHeight / 2, bounds.Top + bounds.Height / 2, 1, "Primary command vertical centre");
	}

	[TestMethod]
	public async Task When_PrimaryCommandHasLabel_BarStaysCompact()
	{
		var command = new AppBarButton { Icon = new SymbolIcon(Symbol.Add), Label = "Add" };
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(command);

		await Load(navBar);

		Assert.AreEqual(BarHeight, navBar.ActualHeight, 0.5, "Bar height");
		Assert.IsTrue(Bounds(command, navBar).Height <= BarHeight + 0.5, "The command must fit the bar.");
	}

	[TestMethod]
	public async Task When_RightToLeft_LayoutIsMirrored()
	{
		// Back button and title lead, so they sit at the left in LTR and at the right in RTL. A lone primary command trails them.
		var ltr = await RightShareOfInk(FlowDirection.LeftToRight);
		var rtl = await RightShareOfInk(FlowDirection.RightToLeft);

		Assert.IsTrue(ltr < 0.5, $"In LTR the back button and title must be at the left, but {ltr:P0} of the ink is at the right.");
		Assert.IsTrue(rtl > 0.5, $"In RTL the back button and title must be at the right, but only {rtl:P0} of the ink is at the right.");

		static async Task<double> RightShareOfInk(FlowDirection flowDirection)
		{
			var navBar = new NavigationBar { Content = Title, MainCommandMode = MainCommandMode.Action };
			navBar.PrimaryCommands.Add(new AppBarButton { Icon = new SymbolIcon(Symbol.Add) });
			var root = await Load(navBar, flowDirection: flowDirection);
			return await InkHelper.RightShare(root);
		}
	}

	[TestMethod]
	public async Task When_RightToLeftAndTitleIsCentered_TitleIsCenteredInTheBar()
	{
		var navBar = new NavigationBar { Content = Title, MainCommandMode = MainCommandMode.Action, HorizontalContentAlignment = HorizontalAlignment.Center };

		await Load(navBar, flowDirection: FlowDirection.RightToLeft);

		var title = Bounds(TitleText(navBar), navBar);
		Assert.AreEqual(navBar.ActualWidth / 2, title.Left + title.Width / 2, CommandBarGutter / 2 + 0.5);
	}

	[TestMethod]
	public async Task When_PrimaryCommandHasIconAndLabel_InnerCommandBarKeepsLabelsCollapsed()
	{
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(new AppBarButton { Icon = new SymbolIcon(Symbol.Add), Label = "Add" });

		await Load(navBar);

		var commandBar = navBar.GetDescendants().OfType<CommandBar>().FirstOrDefault();
		Assert.IsNotNull(commandBar, "The inner CommandBar was not found.");
		Assert.AreEqual(CommandBarDefaultLabelPosition.Collapsed, commandBar.DefaultLabelPosition);
	}

	[TestMethod]
	public async Task When_DefaultLabelPositionIsSet_InnerCommandBarFollows()
	{
		var navBar = new NavigationBar { Content = Title, DefaultLabelPosition = NavigationBarDefaultLabelPosition.Right };

		await Load(navBar);

		var commandBar = navBar.GetDescendants().OfType<CommandBar>().FirstOrDefault();
		Assert.IsNotNull(commandBar, "The inner CommandBar was not found.");
		Assert.AreEqual(CommandBarDefaultLabelPosition.Right, commandBar.DefaultLabelPosition);
	}

	[TestMethod]
	public async Task When_PrimaryCommandHasOnlyALabel_TheLabelIsNotShown()
	{
		// Documents the icon-only convention of the primary commands: a command needs an Icon to be visible.
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(new AppBarButton { Label = "LabelOnlyCommand" });

		await Load(navBar);

		var shown = navBar.GetDescendants().OfType<TextBlock>().Any(x => x.Text == "LabelOnlyCommand" && x.ActualWidth > 0 && x.Visibility == Visibility.Visible);
		Assert.IsFalse(shown, "Primary command labels are hidden to keep the bar compact.");
	}

	[TestMethod]
	public async Task When_PrimaryCommandIsAButtonInAContainer_ItsTextIsShownInTheBar()
	{
		// The way to get a text command, since AppBarButton labels are hidden.
		var navBar = new NavigationBar { Content = Title };
		navBar.PrimaryCommands.Add(new AppBarElementContainer { Content = new Button { Content = "Done" } });

		await Load(navBar);

		var done = navBar.GetDescendants().OfType<TextBlock>().FirstOrDefault(x => x.Text == "Done");
		Assert.IsNotNull(done, "The button text was not found.");
		Assert.IsTrue(done.ActualWidth > 0 && Bounds(done, navBar).Bottom <= BarHeight + 0.5, "The text must be laid out inside the bar.");
		Assert.AreEqual(BarHeight, navBar.ActualHeight, 0.5, "Bar height");
	}

	[TestMethod]
	public void When_ToolkitResourcesLoaded_ImplicitNavigationBarStyleSetsOnlyKnownProperties()
	{
		// On Uno the implicit NavigationBar style sits under every explicit design-system style. The first group is what it set
		// before the Fluent style. The second is new: Material v1 sets the title and glyph fonts on its own template parts and
		// its command bar sets its own alignment, and Material v2 defines its own implicit style, so none of them reach a
		// design-system bar. A property outside both groups would, so it has to go in the template instead.
		// DefaultLabelPosition is the exception: it does reach design-system bars, but their command templates have no label states.
		var setBeforeFluent = new[]
		{
			Control.BackgroundProperty, Control.ForegroundProperty, FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty,
			NavigationBar.OverflowButtonVisibilityProperty, NavigationBar.IsDynamicOverflowEnabledProperty, NavigationBar.MainCommandStyleProperty,
			SafeArea.InsetsProperty, Control.TemplateProperty,
		};
		var addedByFluent = new[]
		{
			Control.HorizontalContentAlignmentProperty, Control.VerticalContentAlignmentProperty, Control.FontFamilyProperty, Control.FontSizeProperty,
			NavigationBar.DefaultLabelPositionProperty,
		};
		var resources = new ToolkitResources();
		Assert.IsTrue(resources.TryGetValue(typeof(NavigationBar), out var value) && value is Style, "ToolkitResources must define an implicit NavigationBar style.");

		for (var style = (Style?)value; style is not null; style = style.BasedOn)
		{
			var unknown = style.Setters.OfType<Setter>()
				.Where(x => !setBeforeFluent.Contains(x.Property) && !addedByFluent.Contains(x.Property))
				.Select(x => x.Property?.ToString() ?? "?")
				.ToArray();
			Assert.AreEqual(0, unknown.Length, $"The implicit NavigationBar style (or one it is based on) now also sets {string.Join(", ", unknown)}.");
		}
	}

	[TestMethod]
	public void When_ToolkitResourcesLoaded_HighContrastBrushesResolve()
	{
		var unresolved = ThemeDictionaryHelper.FindUnresolvedBrushes(new ToolkitResources(), "HighContrast", minimumCount: 14, "NavigationBar");

		Assert.AreEqual(0, unresolved.Count, $"These NavigationBar High Contrast keys do not resolve to a brush: {string.Join(", ", unresolved)}");
	}

	[TestMethod]
	public async Task When_ThemeChanges_TitleColorFollows()
	{
		var navBar = new NavigationBar { Content = Title };
		await Load(navBar, ElementTheme.Light);
		var light = ColorOf(TitleText(navBar).Foreground);

		((FrameworkElement)navBar.Parent).RequestedTheme = ElementTheme.Dark;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreNotEqual(light, ColorOf(TitleText(navBar).Foreground));
	}

	[TestMethod]
	public async Task When_ResourcesOverriddenInScope_TitleUsesThem()
	{
		var navBar = new NavigationBar { Content = Title };
		var scope = new Grid { Children = { navBar } };
		scope.Resources["NavigationBarFontSize"] = 28d;

		await Load(scope);

		Assert.AreEqual(28d, TitleText(navBar).FontSize);
	}

	[TestMethod]
	[DataRow("Default")]
	[DataRow("Light")]
	[DataRow("HighContrast")]
	public void When_ToolkitResourcesLoaded_NavigationBarBrushesExistPerTheme(string theme)
	{
		var keys = ThemeKeys(new ToolkitResources(), theme).ToHashSet();

		foreach (var key in new[]
		{
			"NavigationBarBackground", "NavigationBarForeground",
			"NavigationBarMainCommandForeground", "NavigationBarMainCommandForegroundPointerOver", "NavigationBarMainCommandForegroundPressed", "NavigationBarMainCommandForegroundDisabled",
			"NavigationBarMainCommandBackground", "NavigationBarMainCommandBackgroundPointerOver", "NavigationBarMainCommandBackgroundPressed", "NavigationBarMainCommandBackgroundDisabled",
		})
		{
			Assert.IsTrue(keys.Contains(key), $"'{key}' is missing from the '{theme}' theme dictionary.");
		}
	}

	private static async Task<Grid> Load(FrameworkElement content, ElementTheme theme = ElementTheme.Light, FlowDirection flowDirection = FlowDirection.LeftToRight, double topInset = 0)
	{
		var root = new Grid { RequestedTheme = theme, FlowDirection = flowDirection, Background = new SolidColorBrush(Microsoft.UI.Colors.White), Width = BarWidth, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
		root.Resources.MergedDictionaries.Add(new ToolkitResources());
		root.Children.Add(content);

		// The style pads the bar below the status bar, whose height depends on the device: use a known inset instead.
		var navBar = content as NavigationBar ?? content.GetDescendants().OfType<NavigationBar>().Single();
		SafeArea.SetSafeAreaOverride(navBar, new Thickness(0, topInset, 0, 0));

		await UnitTestUIContentHelperEx.SetContentAndWait(root);
		return root;
	}

	private static TextBlock TitleText(NavigationBar navBar)
	{
		var host = navBar.GetDescendants().OfType<ContentControl>().FirstOrDefault(x => x.Name == TitleHostName);
		Assert.IsNotNull(host, "The title host was not found.");
		var text = host.GetDescendants().OfType<TextBlock>().FirstOrDefault(x => x.Text == Title);
		Assert.IsNotNull(text, "The title text was not found.");
		return text;
	}

	private static ContentPresenter IconPresenter(AppBarButton button)
	{
		var presenter = button.GetDescendants().OfType<ContentPresenter>().FirstOrDefault(x => x.Name == "IconPresenter");
		Assert.IsNotNull(presenter, "The main command icon presenter was not found.");
		return presenter;
	}

	private static Rect Bounds(FrameworkElement element, UIElement relativeTo)
		=> element.TransformToVisual(relativeTo).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));

	private static Windows.UI.Color ColorOf(Brush? brush)
	{
		Assert.IsInstanceOfType<SolidColorBrush>(brush, "Expected a solid brush.");
		return ((SolidColorBrush)brush).Color;
	}

	private static IEnumerable<string> ThemeKeys(ResourceDictionary dictionary, string theme)
	{
		if (dictionary.ThemeDictionaries.TryGetValue(theme, out var themed) && themed is ResourceDictionary themeDictionary)
		{
			foreach (var key in themeDictionary.Keys.OfType<string>())
			{
				yield return key;
			}
		}

		foreach (var merged in dictionary.MergedDictionaries)
		{
			foreach (var key in ThemeKeys(merged, theme))
			{
				yield return key;
			}
		}
	}
}
