using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;
using Windows.Foundation;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Covers the default (Fluent) TabBar styles shipped by <see cref="ToolkitResources"/>,
/// scoped to the test root so the host app's design system does not supply the implicit styles.
/// The host app may still override the WinUI brushes these styles use, so colors are only compared with each other.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class TabBarDefaultStyleTests
{
	private const string TopStyle = "DefaultTopTabBarStyle";
	private const string SegmentedStyle = "DefaultSegmentedTabBarStyle";
	private const string BottomStyle = "DefaultBottomTabBarStyle";
	private const string VerticalStyle = "DefaultVerticalTabBarStyle";
	private const string IconPresenterName = "Icon";
	private const string ContentPresenterName = "ContentPresenter";
	private const string BaseDefaultStyle = "DefaultTabBarStyle";
	private const string SelectionIndicatorName = "SelectionIndicator";

	// The height TabBar had before the Fluent top styles; they must be more compact than a bottom bar.
	private const double BottomBarHeight = 64;

	[TestCleanup]
	public async Task Cleanup()
	{
		UnitTestsUIContentHelper.Content = null;
		await UnitTestsUIContentHelper.WaitForIdle();
	}

	[TestMethod]
	[DataRow(TopStyle)]
	[DataRow(VerticalStyle)]
	public async Task When_ItemSelected_OnlyThatItemHasTheIndicator(string styleKey)
	{
		var tabBar = CreateTabBar(selectedIndex: 1);

		await Load(tabBar, styleKey);

		for (var i = 0; i < 3; i++)
		{
			var item = Item(tabBar, i);
			var pill = Find<Border>(item, SelectionIndicatorName);
			Assert.AreEqual(i == 1 ? 1d : 0d, pill.Opacity, $"Selection indicator of item {i}");
			var bounds = Bounds(pill, item);
			Assert.IsTrue(bounds.Left >= 0 && bounds.Right <= item.ActualWidth && bounds.Top >= 0 && bounds.Bottom <= item.ActualHeight, $"The indicator ({bounds}) must sit inside item {i}.");
		}

		tabBar.SelectedIndex = 2;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreEqual(0d, Find<Border>(Item(tabBar, 1), SelectionIndicatorName).Opacity, "Deselected item");
		Assert.AreEqual(1d, Find<Border>(Item(tabBar, 2), SelectionIndicatorName).Opacity, "Newly selected item");
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(BaseDefaultStyle)]
	[DataRow(BottomStyle)]
	public async Task When_BottomStyle_SelectedItemIsShownInTheAccentColor(string? styleKey)
	{
		var tabBar = CreateTabBar(selectedIndex: 1);

		await Load(tabBar, styleKey);

		var selected = ForegroundOf(Item(tabBar, 1));
		Assert.AreNotEqual(selected, ForegroundOf(Item(tabBar, 0)), "The selected item must look different from the others.");
		Assert.AreEqual(ForegroundOf(Item(tabBar, 0)), ForegroundOf(Item(tabBar, 2)), "Unselected items look the same.");
		Assert.AreEqual(0, tabBar.GetDescendants().OfType<Border>().Count(x => x.Name == SelectionIndicatorName), "A bottom bar marks the selection with color, not with a pill.");

		tabBar.SelectedIndex = 2;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreEqual(selected, ForegroundOf(Item(tabBar, 2)), "The newly selected item takes the selected look.");
		Assert.AreEqual(ForegroundOf(Item(tabBar, 0)), ForegroundOf(Item(tabBar, 1)), "The deselected item goes back to the unselected look.");
	}

	[TestMethod]
	public async Task When_SegmentedStyle_OnlyTheSelectedSegmentIsRaised()
	{
		var tabBar = CreateTabBar(selectedIndex: 1);

		await Load(tabBar, SegmentedStyle);

		for (var i = 0; i < 3; i++)
		{
			Assert.AreEqual(i == 1 ? 1d : 0d, Find<Border>(Item(tabBar, i), "SelectedPlate").Opacity, $"Plate of segment {i}");
		}
		Assert.AreEqual(0, tabBar.GetDescendants().OfType<FrameworkElement>().Count(x => x.Name == SelectionIndicatorName), "A segmented bar has one selection visual: the plate.");
	}

	[TestMethod]
	public async Task When_PaddingIsSet_IndicatorStaysCenteredOnItem()
	{
		var tabBar = CreateTabBar(selectedIndex: 2);
		tabBar.Padding = new Thickness(24, 0, 0, 0);

		await Load(tabBar, TopStyle);

		var item = Item(tabBar, 2);
		var pill = Bounds(Find<Border>(item, SelectionIndicatorName), tabBar);
		var cell = Bounds(item, tabBar);
		Assert.AreEqual(cell.Left + cell.Width / 2, pill.Left + pill.Width / 2, 0.5);
	}

	[TestMethod]
	public async Task When_SelectionIndicatorContentIsSet_ItIsDisplayed()
	{
		var custom = new Border { Background = new SolidColorBrush(Microsoft.UI.Colors.Purple) };
		var tabBar = CreateTabBar(selectedIndex: 0);
		tabBar.SelectionIndicatorContent = custom;

		await Load(tabBar, styleKey: null);

		Assert.IsTrue(tabBar.GetDescendants().Contains(custom), "The consumer's indicator must be in the visual tree.");
		Assert.IsTrue(custom.ActualWidth > 0 && custom.ActualHeight > 0, "The consumer's indicator must be laid out.");
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(-1)]
	public async Task When_SelectionIsRejected_CustomIndicatorFollowsAcceptedSelection(int initialIndex)
	{
		var indicator = new Border();
		var tabBar = CreateTabBar(selectedIndex: initialIndex);
		((TabBarItem)tabBar.Items[0]).IsSelectable = false;
		tabBar.SelectionIndicatorContent = indicator;
		tabBar.SelectionIndicatorTransitionMode = IndicatorTransitionMode.Snap;
		var root = await Load(tabBar, BottomStyle);
		var presenter = tabBar.GetDescendants().OfType<TabBarSelectionIndicatorPresenter>().Single(x => x.Visibility == Visibility.Visible);

		tabBar.SelectedIndex = 0;
		root.Children.Add(new Border());
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.IsFalse(Item(tabBar, 0).IsSelected);
		if (initialIndex < 0)
		{
			Assert.IsNull(tabBar.SelectedItem);
			Assert.AreEqual(0d, presenter.Opacity);
		}
		else
		{
			var selected = Item(tabBar, initialIndex);
			Assert.AreSame(selected, tabBar.SelectedItem);
			Assert.IsTrue(selected.IsSelected);
			Assert.AreEqual(1d, presenter.Opacity);
			Assert.AreEqual(Bounds(selected, tabBar).X, Bounds(indicator, tabBar).X, 0.5);
		}

		tabBar.SelectedIndex = 2;
		await UnitTestsUIContentHelper.WaitForIdle();
		Assert.AreEqual(1d, presenter.Opacity);
		Assert.AreEqual(Bounds(Item(tabBar, 2), tabBar).X, Bounds(indicator, tabBar).X, 0.5);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public async Task When_UnrelatedLayoutChanges_CustomIndicatorReusesContainer(bool useItemTemplate)
	{
		var indicator = new Border();
		var tabBar = new CountingTabBar { SelectionIndicatorContent = indicator };
		if (useItemTemplate)
		{
			tabBar.ItemTemplate = XamlHelper.LoadXaml<DataTemplate>("""
				<DataTemplate>
					<utu:TabBarItem Content="{Binding}" />
				</DataTemplate>
				""");
			tabBar.Items.Add("Home");
		}
		else
		{
			tabBar.Items.Add(new TabBarItem { Content = "Home" });
		}
		tabBar.SelectedIndex = 0;
		var root = await Load(tabBar, TopStyle);
		Assert.IsTrue(indicator.ActualWidth > 0);
		var initialCount = tabBar.ContainerChecks;

		for (var i = 0; i < 5; i++)
		{
			root.Children.Add(new Border());
			await UnitTestsUIContentHelper.WaitForIdle();
		}

		Assert.AreEqual(initialCount, tabBar.ContainerChecks, "Unrelated layouts should reuse the selected container.");
	}

	[TestMethod]
	public async Task When_ItemTemplateChanges_CustomIndicatorFollowsReplacementAtSameIndex()
	{
		var indicator = new Border();
		var tabBar = new TabBar
		{
			SelectionIndicatorContent = indicator,
			ItemsSource = new[] { "Home" },
			SelectedIndex = 0,
		};
		await Load(tabBar, TopStyle);
		var original = Item(tabBar, 0);
		Assert.AreEqual(original.ActualWidth, indicator.ActualWidth, 0.5);

		tabBar.ItemTemplate = XamlHelper.LoadXaml<DataTemplate>("""
			<DataTemplate>
				<utu:TabBarItem Width="180" Content="{Binding}" />
			</DataTemplate>
			""");
		await UnitTestsUIContentHelper.WaitForIdle();

		var replacement = Item(tabBar, 0);
		Assert.AreNotSame(original, replacement);
		Assert.AreNotEqual(original.ActualWidth, replacement.ActualWidth);
		Assert.AreEqual(replacement.ActualWidth, indicator.ActualWidth, 0.5);
	}

	private sealed partial class CountingTabBar : TabBar
	{
		public int ContainerChecks { get; private set; }

		// Uno calls this for both direct and generated containers on every ContainerFromIndex lookup.
		protected override bool IsItemItsOwnContainerOverride(object? item)
		{
			ContainerChecks++;
			return base.IsItemItsOwnContainerOverride(item);
		}
	}

	[TestMethod]
	[DataRow(TopStyle, FlowDirection.LeftToRight)]
	[DataRow(TopStyle, FlowDirection.RightToLeft)]
	[DataRow(VerticalStyle, FlowDirection.LeftToRight)]
	[DataRow(BottomStyle, FlowDirection.LeftToRight)]
	public async Task When_CustomIndicator_FollowsSelectedItemBounds(string styleKey, FlowDirection direction)
	{
		var indicator = new Border();
		var tabBar = CreateTabBar(selectedIndex: 2);
		tabBar.SelectionIndicatorContent = indicator;
		tabBar.SelectionIndicatorTransitionMode = IndicatorTransitionMode.Snap;
		tabBar.Padding = new Thickness(12, 8, 4, 2);
		if (styleKey == VerticalStyle)
		{
			tabBar.Height = 280;
			((TabBarItem)tabBar.Items[2]).Height = 72;
		}

		await Load(tabBar, styleKey, flowDirection: direction);
		AssertIndicatorBounds();

		tabBar.SelectedIndex = 1;
		await UnitTestsUIContentHelper.WaitForIdle();
		AssertIndicatorBounds();

		Item(tabBar, 0).Visibility = Visibility.Collapsed;
		await UnitTestsUIContentHelper.WaitForIdle();
		AssertIndicatorBounds();

		if (styleKey == TopStyle)
		{
			tabBar.ItemsPanelRoot.HorizontalAlignment = HorizontalAlignment.Center;
			await UnitTestsUIContentHelper.WaitForIdle();
			AssertIndicatorBounds();
		}

		void AssertIndicatorBounds()
		{
			var expected = Bounds(Item(tabBar, tabBar.SelectedIndex), tabBar);
			var actual = Bounds(indicator, tabBar);
			Assert.AreEqual(expected.Width, actual.Width, 0.5, "Width");
			Assert.AreEqual(expected.Height, actual.Height, 0.5, "Height");
			Assert.AreEqual(expected.X, actual.X, 0.5, "Left");
			Assert.AreEqual(expected.Y, actual.Y, 0.5, "Top");
		}
	}

	[TestMethod]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	public async Task When_TopStyle_IconSitsBesideLabel(string styleKey)
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, styleKey);

		var item = Item(tabBar, 0);
		var icon = Bounds(Find<ContentPresenter>(item, IconPresenterName), item);
		var label = Bounds(Find<ContentPresenter>(item, ContentPresenterName), item);
		Assert.IsTrue(icon.Right <= label.Left, $"Icon ({icon}) must be left of the label ({label}).");
		Assert.IsTrue(icon.Top < label.Bottom && label.Top < icon.Bottom, "Icon and label must share a row.");
		Assert.IsTrue(tabBar.ActualHeight < BottomBarHeight, $"A top bar must be more compact than {BottomBarHeight}, but is {tabBar.ActualHeight}.");
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(BottomStyle)]
	public async Task When_BottomStyle_IconSitsAboveLabel(string? styleKey)
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, styleKey);

		var item = Item(tabBar, 0);
		var icon = Bounds(Find<ContentPresenter>(item, IconPresenterName), item);
		var label = Bounds(Find<ContentPresenter>(item, ContentPresenterName), item);
		Assert.IsTrue(icon.Bottom <= label.Top, $"Icon ({icon}) must be above the label ({label}).");
		Assert.AreEqual(Metric("TabBarItemIconWidth"), icon.Width, 0.5, "Icon width");
		Assert.AreEqual(Metric("TabBarItemFontSize"), Find<ContentPresenter>(item, ContentPresenterName).FontSize, "Label size");
		var content = icon;
		content.Union(label);
		Assert.AreEqual(item.ActualHeight / 2, content.Top + content.Height / 2, 1.5, "Icon and label are centered together.");
	}

	[TestMethod]
	public async Task When_BottomStyle_BarHasADividerAndASurface_ButTheImplicitStyleHasNone()
	{
		var styled = CreateTabBar();
		var bare = CreateTabBar();
		await Load(new StackPanel { Children = { styled, bare } }, styled, BottomStyle, ElementTheme.Light);

		Assert.AreEqual(new Thickness(0, 1, 0, 0), styled.BorderThickness, "The bottom style has a divider on top.");
		Assert.IsInstanceOfType<SolidColorBrush>(styled.Background, "The bottom style has a solid surface.");
		Assert.AreEqual(0d, bare.BorderThickness.Top, "A TabBar without a Style has no divider: the implicit style must stay neutral.");
		Assert.IsNull(bare.Background, "A TabBar without a Style has no surface: the implicit style must stay neutral.");
	}

	[TestMethod]
	public void When_ToolkitResourcesLoaded_ImplicitTabBarStyleDoesNotSetTheBarSurface()
	{
		// On Uno the implicit style shows through underneath an explicit one (WinUI replaces it). The Material and Simple TabBar styles do not set
		// BorderBrush or BorderThickness (and some not Background), so a surface here would leak into all of them.
		var resources = new ToolkitResources();
		Assert.IsTrue(resources.TryGetValue(typeof(TabBar), out var value) && value is Style, "ToolkitResources must define an implicit TabBar style.");

		var surface = new[] { Control.BackgroundProperty, Control.BorderBrushProperty, Control.BorderThicknessProperty };
		for (var style = (Style?)value; style is not null; style = style.BasedOn)
		{
			var leaking = style.Setters.OfType<Setter>().Where(x => surface.Contains(x.Property)).Select(x => x.Property?.ToString() ?? "?").ToArray();
			Assert.AreEqual(0, leaking.Length, $"The implicit TabBar style (or one it is based on) sets {string.Join(", ", leaking)}.");
		}
	}

	[TestMethod]
	public async Task When_VerticalStyle_ItemsStackAtTheTopAsNavigationViewItems()
	{
		var tabBar = CreateTabBar();

		var root = await Load(tabBar, VerticalStyle);

		var items = Enumerable.Range(0, 3).Select(i => Bounds(Item(tabBar, i), tabBar)).ToArray();
		Assert.AreEqual(0d, items[0].Top, 0.5, "The first item is at the top.");
		Assert.AreEqual(Metric("DefaultVerticalTabBarItemHeight"), items[0].Height, 0.5, "Item height");
		Assert.AreEqual(items[0].Bottom, items[1].Top, 0.5, "Items follow each other without gaps.");
		Assert.IsTrue(tabBar.ActualHeight < root.Height - 100, $"The bar ({tabBar.ActualHeight}) must be as tall as its items, not stretched over the {root.Height} available.");
		Assert.IsTrue(items.All(x => Math.Abs(x.Width - tabBar.ActualWidth) < 0.5), "Every item is as wide as the bar.");
	}

	[TestMethod]
	public async Task When_VerticalStyleHasIconsOnly_BarIsTheCompactRail()
	{
		// Like a navigation pane in an Auto column, the bar is as wide as its items.
		var tabBar = new TabBar { HorizontalAlignment = HorizontalAlignment.Left };
		for (var i = 0; i < 3; i++)
		{
			tabBar.Items.Add(new TabBarItem { Icon = new SymbolIcon(Symbol.Home) });
		}
		tabBar.SelectedIndex = 0;

		await Load(tabBar, VerticalStyle);

		Assert.AreEqual(Metric("DefaultVerticalTabBarMinWidth"), tabBar.ActualWidth, 0.5, "The compact rail has the minimum width.");
	}

	[TestMethod]
	public async Task When_VerticalStyle_IconSitsBesideLabelAtTheLeadingEdge()
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, VerticalStyle);

		var item = Item(tabBar, 0);
		var icon = Bounds(Find<ContentPresenter>(item, IconPresenterName), item);
		var label = Bounds(Find<ContentPresenter>(item, ContentPresenterName), item);
		Assert.IsTrue(icon.Right <= label.Left, $"Icon ({icon}) must be left of the label ({label}).");
		Assert.AreEqual(((Thickness)new ToolkitResources()["DefaultVerticalTabBarItemPadding"]).Left, icon.Left, 0.5, "Items are left-aligned with the item padding.");
		Assert.AreEqual(item.ActualHeight / 2, icon.Top + icon.Height / 2, 1, "Icon vertical centre");
	}

	[TestMethod]
	public async Task When_TopStyle_ItemsAreAsWideAsTheirContent()
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, TopStyle);

		var items = Enumerable.Range(0, 3).Select(i => Bounds(Item(tabBar, i), tabBar)).ToArray();
		Assert.AreEqual(0d, items[0].Left, 0.5, "The first tab is at the leading edge.");
		Assert.AreEqual(items[0].Right, items[1].Left, 0.5, "Tabs follow each other without gaps.");
		Assert.IsTrue(items[2].Right < tabBar.ActualWidth - 20, $"Tabs are as wide as their content ({items[2].Right} of {tabBar.ActualWidth}), not stretched over the bar.");
		Assert.IsTrue(items[0].Width < items[1].Width + 60 && items[0].Width != items[1].Width, "Tab widths follow their labels.");
	}

	[TestMethod]
	[DataRow(null, Orientation.Horizontal)]
	[DataRow(TopStyle, Orientation.Horizontal)]
	[DataRow(SegmentedStyle, Orientation.Horizontal)]
	[DataRow(BottomStyle, Orientation.Horizontal)]
	[DataRow(VerticalStyle, Orientation.Vertical)]
	public async Task When_Styled_ItemsFollowOrientation(string? styleKey, Orientation orientation)
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, styleKey);

		var first = Bounds(Item(tabBar, 0), tabBar);
		var second = Bounds(Item(tabBar, 1), tabBar);
		Assert.AreEqual(orientation, tabBar.Orientation);
		if (orientation == Orientation.Horizontal)
		{
			Assert.IsTrue(second.Left >= first.Right - 0.5, "Items must follow each other horizontally.");
		}
		else
		{
			Assert.IsTrue(second.Top >= first.Bottom - 0.5, "Items must follow each other vertically.");
		}
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	public async Task When_ItemIsReEnabled_DisabledLookIsCleared(string? styleKey)
	{
		var tabBar = CreateTabBar(selectedIndex: 0);
		await Load(tabBar, styleKey);
		var item = Item(tabBar, 1);
		var enabled = ForegroundOf(item);

		item.IsEnabled = false;
		await UnitTestsUIContentHelper.WaitForIdle();
		var disabled = ForegroundOf(item);
		item.IsEnabled = true;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreNotEqual(enabled, disabled, "A disabled item must look different.");
		Assert.AreEqual(enabled, ForegroundOf(item), "Re-enabling must restore the enabled look.");
	}

	[TestMethod]
	public async Task When_SelectedItemIsReEnabled_SelectedLookReturns()
	{
		var selectedBrush = new SolidColorBrush(Microsoft.UI.Colors.Red);
		var tabBar = CreateTabBar(selectedIndex: 1);
		var scope = new Grid { Children = { tabBar } };
		scope.Resources["TabBarItemForegroundSelected"] = selectedBrush;
		await Load(scope, tabBar, styleKey: null, ElementTheme.Light);
		var item = Item(tabBar, 1);
		Assert.AreEqual(selectedBrush.Color, ForegroundOf(item), "Selected");

		item.IsEnabled = false;
		await UnitTestsUIContentHelper.WaitForIdle();
		Assert.AreNotEqual(selectedBrush.Color, ForegroundOf(item), "Disabled");
		item.IsEnabled = true;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreEqual(selectedBrush.Color, ForegroundOf(item), "Re-enabled");
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	public async Task When_ThemeChanges_ColorsFollow(string? styleKey)
	{
		var tabBar = CreateTabBar();
		await Load(tabBar, styleKey, ElementTheme.Light);
		var light = ForegroundOf(Item(tabBar, 0));

		((FrameworkElement)tabBar.Parent).RequestedTheme = ElementTheme.Dark;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreNotEqual(light, ForegroundOf(Item(tabBar, 0)));
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	[DataRow(BottomStyle)]
	public async Task When_RightToLeft_ItemsAreMirrored(string? styleKey)
	{
		var tabBar = CreateTabBar(selectedIndex: 0);

		var root = await Load(tabBar, styleKey, flowDirection: FlowDirection.RightToLeft);

		var first = ScreenBounds(Item(tabBar, 0), root);
		var second = ScreenBounds(Item(tabBar, 1), root);
		Assert.IsTrue(first.Left >= second.Right - 0.5, $"The first item ({first}) must be at the leading, right side of the second ({second}).");
	}

	[TestMethod]
	public async Task When_RightToLeft_TopIndicatorStaysCenteredOnTheSelectedItem()
	{
		var tabBar = CreateTabBar(selectedIndex: 0);

		var root = await Load(tabBar, TopStyle, flowDirection: FlowDirection.RightToLeft);

		var first = ScreenBounds(Item(tabBar, 0), root);
		var pill = ScreenBounds(Find<Border>(Item(tabBar, 0), SelectionIndicatorName), root);
		Assert.AreEqual(first.Left + first.Width / 2, pill.Left + pill.Width / 2, 0.5);
	}

	[TestMethod]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	[DataRow(VerticalStyle)]
	public async Task When_RightToLeft_IconLeadsTheLabel(string styleKey)
	{
		var tabBar = CreateTabBar();

		var root = await Load(tabBar, styleKey, flowDirection: FlowDirection.RightToLeft);

		var item = Item(tabBar, 0);
		var icon = ScreenBounds(Find<ContentPresenter>(item, IconPresenterName), root);
		var label = ScreenBounds(Find<ContentPresenter>(item, ContentPresenterName), root);
		Assert.IsTrue(icon.Left >= label.Right - 0.5, $"The icon ({icon}) must be at the leading, right side of the label ({label}).");
	}

	[TestMethod]
	public async Task When_RightToLeft_VerticalIndicatorIsOnTheLeadingEdge()
	{
		var ltrBar = CreateTabBar(selectedIndex: 0);
		var ltrRoot = await Load(ltrBar, VerticalStyle);
		var ltrItem = ScreenBounds(Item(ltrBar, 0), ltrRoot);
		var ltrPill = ScreenBounds(Find<Border>(Item(ltrBar, 0), SelectionIndicatorName), ltrRoot);

		var rtlBar = CreateTabBar(selectedIndex: 0);
		var rtlRoot = await Load(rtlBar, VerticalStyle, flowDirection: FlowDirection.RightToLeft);
		var rtlItem = ScreenBounds(Item(rtlBar, 0), rtlRoot);
		var rtlPill = ScreenBounds(Find<Border>(Item(rtlBar, 0), SelectionIndicatorName), rtlRoot);

		Assert.IsTrue(ltrPill.Left < ltrItem.Left + ltrItem.Width / 2, "In LTR the indicator is at the left edge of the item.");
		Assert.IsTrue(rtlPill.Left > rtlItem.Left + rtlItem.Width / 2, "In RTL the indicator is at the right edge of the item.");
	}

	[TestMethod]
	[DataRow("Default")]
	[DataRow("Light")]
	[DataRow("HighContrast")]
	public void When_ToolkitResourcesLoaded_EveryBrushOfEveryTabBarStyleResolves(string theme)
	{
		var unresolved = ThemeDictionaryHelper.FindUnresolvedBrushes(
			new ToolkitResources(), theme, minimumCount: 40,
			"TabBar", "DefaultBottomTabBar", "DefaultVerticalTabBar", "DefaultTopTabBar", "DefaultSegmentedTabBar");

		Assert.AreEqual(0, unresolved.Count, $"These TabBar keys do not resolve to a brush in the {theme} theme: {string.Join(", ", unresolved)}");
	}

	[TestMethod]
	public async Task When_SegmentedStyle_BarIsBoxed()
	{
		var tabBar = CreateTabBar();

		await Load(tabBar, SegmentedStyle);

		Assert.IsTrue(tabBar.CornerRadius.TopLeft > 0, "Corner radius");
		Assert.IsTrue(tabBar.BorderThickness.Left > 0, "Border thickness");
		Assert.IsInstanceOfType<SolidColorBrush>(tabBar.BorderBrush, "Border brush");
		Assert.AreEqual(1d, Find<Border>(Item(tabBar, 0), "SelectedPlate").Opacity, "The selected item is raised.");
		Assert.AreEqual(0d, Find<Border>(Item(tabBar, 1), "SelectedPlate").Opacity, "Other items are flat.");
	}

	[TestMethod]
	public async Task When_ResourcesOverriddenInScope_IndicatorUsesThem()
	{
		var fill = new SolidColorBrush(Microsoft.UI.Colors.Red);
		var tabBar = CreateTabBar(selectedIndex: 0);
		var scope = new Grid { Children = { tabBar } };
		scope.Resources["TabBarSelectionIndicatorFill"] = fill;

		await Load(scope, tabBar, TopStyle, ElementTheme.Light);

		var pill = Find<Border>(Item(tabBar, 0), SelectionIndicatorName);
		Assert.AreEqual(fill.Color, (pill.Background as SolidColorBrush)?.Color);
	}

	[TestMethod]
	[DataRow("Default")]
	[DataRow("Light")]
	[DataRow("HighContrast")]
	public void When_ToolkitResourcesLoaded_TabBarBrushesExistPerTheme(string theme)
	{
		var keys = ThemeKeys(new ToolkitResources(), theme).ToHashSet();

		foreach (var key in new[]
		{
			// The 14 brush keys that existed before the Fluent styles: apps override them, so they must stay.
			"TabBarItemBackground", "TabBarItemBackgroundPointerOver", "TabBarItemBackgroundPressed", "TabBarItemBackgroundSelected", "TabBarItemBackgroundSelectedPointerOver", "TabBarItemBackgroundSelectedPressed",
			"TabBarItemForeground", "TabBarItemForegroundPointerOver", "TabBarItemForegroundPressed", "TabBarItemForegroundDisabled", "TabBarItemForegroundSelected", "TabBarItemForegroundSelectedPointerOver", "TabBarItemForegroundSelectedPressed",
			"TabBarItemBorderBrush",
			"TabBarSelectionIndicatorFill", "DefaultTopTabBarItemForeground", "DefaultSegmentedTabBarBackground",
			"DefaultBottomTabBarBackground", "DefaultBottomTabBarBorderBrush", "DefaultVerticalTabBarItemBackgroundSelected", "DefaultVerticalTabBarItemForeground", "DefaultVerticalTabBarSelectionIndicatorFill",
		})
		{
			Assert.IsTrue(keys.Contains(key), $"'{key}' is missing from the '{theme}' theme dictionary.");
		}
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	[DataRow(BottomStyle)]
	[DataRow(VerticalStyle)]
	public async Task When_EveryStateIsEntered_TheTemplateHasIt(string? styleKey)
	{
		// A state setter that names a missing element throws, and a state that is missing returns false.
		var tabBar = CreateTabBar(selectedIndex: 0);
		await Load(tabBar, styleKey);
		var item = Item(tabBar, 1);

		foreach (var state in new[] { "PointerOver", "Pressed", "Selected", "PointerOverSelected", "PressedSelected", "Normal", "Disabled", "Enabled", "IconOnly", "ContentOnly", "IconOnTop" })
		{
			Assert.IsTrue(VisualStateManager.GoToState(item, state, useTransitions: false), $"'{styleKey ?? "(no style)"}' has no '{state}' state.");
		}
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	[DataRow(BottomStyle)]
	[DataRow(VerticalStyle)]
	public async Task When_SelectionIsPreset_SelectionStaysInSync(string? styleKey)
	{
		// The vertical and top styles do not use TabBarListPanel, which is what reports back to the TabBar once the panel is loaded.
		var tabBar = CreateTabBar(selectedIndex: 1);
		var changes = new List<int>();
		tabBar.SelectionChanged += (_, _) => changes.Add(tabBar.SelectedIndex);

		await Load(tabBar, styleKey);

		Assert.AreEqual(1, tabBar.SelectedIndex, "SelectedIndex");
		Assert.AreSame(Item(tabBar, 1), tabBar.SelectedItem, "SelectedItem");
		Assert.IsTrue(Item(tabBar, 1).IsSelected, "IsSelected of the preset item");
		Assert.IsFalse(Item(tabBar, 0).IsSelected, "IsSelected of another item");

		tabBar.SelectedIndex = 2;
		await UnitTestsUIContentHelper.WaitForIdle();

		Assert.AreSame(Item(tabBar, 2), tabBar.SelectedItem, "SelectedItem after a change");
		Assert.IsTrue(Item(tabBar, 2).IsSelected && !Item(tabBar, 1).IsSelected, "IsSelected follows the selection");
		CollectionAssert.Contains(changes, 2, "SelectionChanged must be raised when the selection changes.");
	}

	[TestMethod]
	public async Task When_VerticalStyleHasIconsOnly_IconIsCenteredInTheCompactRail()
	{
		var tabBar = new TabBar { HorizontalAlignment = HorizontalAlignment.Left };
		for (var i = 0; i < 3; i++)
		{
			tabBar.Items.Add(new TabBarItem { Icon = new SymbolIcon(Symbol.Home) });
		}
		tabBar.SelectedIndex = 0;

		await Load(tabBar, VerticalStyle);

		var item = Item(tabBar, 0);
		var icon = Bounds(Find<ContentPresenter>(item, IconPresenterName), item);
		Assert.AreEqual(item.ActualWidth / 2, icon.Left + icon.Width / 2, 0.5, "The icon is centered in the item, as in NavigationView's compact pane.");
	}

	private static double Metric(string key)
	{
		var resources = new ToolkitResources();
		Assert.IsTrue(resources.TryGetValue(key, out var value) && value is double, $"'{key}' must be a Double resource.");
		return (double)value;
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(TopStyle)]
	[DataRow(SegmentedStyle)]
	[DataRow(VerticalStyle)]
	public async Task When_Styled_ItemTemplatesExposeTheSameParts(string? styleKey)
	{
		// TabBarItem looks up "ContentPresenter" by name, and the state groups of every template target the same parts.
		var tabBar = CreateTabBar();

		await Load(tabBar, styleKey);

		var item = Item(tabBar, 0);
		foreach (var part in new[] { "LayoutRoot", "Plate", "ForegroundScope", "ContentGrid", "IconBox", IconPresenterName, ContentPresenterName })
		{
			Assert.IsNotNull(item.GetDescendants().OfType<FrameworkElement>().FirstOrDefault(x => x.Name == part), $"The item template of '{styleKey ?? "(no style)"}' has no '{part}'.");
		}
	}

	[TestMethod]
	public void When_ToolkitResourcesLoaded_ImplicitTabBarItemStyleSetsOnlyWhatItSetBefore()
	{
		// The implicit TabBarItem style sits under every design-system item style on Uno. These are the properties it set
		// before the Fluent styles; a new one would reach every Material, Simple and Cupertino item that does not set it.
		var before = new[]
		{
			Control.ForegroundProperty, Control.BackgroundProperty, Control.BorderBrushProperty, Control.FontFamilyProperty, Control.FontWeightProperty,
			Control.FontSizeProperty, Control.UseSystemFocusVisualsProperty, Control.HorizontalContentAlignmentProperty, Control.TemplateProperty,
		};
		var resources = new ToolkitResources();
		Assert.IsTrue(resources.TryGetValue(typeof(TabBarItem), out var value) && value is Style, "ToolkitResources must define an implicit TabBarItem style.");

		for (var style = (Style?)value; style is not null; style = style.BasedOn)
		{
			var added = style.Setters.OfType<Setter>().Where(x => !before.Contains(x.Property)).Select(x => x.Property?.ToString() ?? "?").ToArray();
			Assert.AreEqual(0, added.Length, $"The implicit TabBarItem style (or one it is based on) now also sets {string.Join(", ", added)}.");
		}
	}

	[TestMethod]
	public async Task When_BottomStyle_RestColorKeyStillControlsTheUnselectedItem()
	{
		// The rest foreground is applied in the Normal state, not by the item Foreground, so the lightweight key must be tested.
		var rest = new SolidColorBrush(Microsoft.UI.Colors.Green);
		var tabBar = CreateTabBar(selectedIndex: 1);
		var scope = new Grid { Children = { tabBar } };
		scope.Resources["TabBarItemForeground"] = rest;

		await Load(scope, tabBar, styleKey: null, ElementTheme.Light);

		Assert.AreEqual(rest.Color, ForegroundOf(Item(tabBar, 0)), "Unselected item");
		Assert.AreNotEqual(rest.Color, ForegroundOf(Item(tabBar, 1)), "The selected item does not use the rest key.");
	}

	private static TabBar CreateTabBar(int selectedIndex = 0)
	{
		var tabBar = new TabBar();
		tabBar.Items.Add(new TabBarItem { Content = "Home", Icon = new SymbolIcon(Symbol.Home) });
		tabBar.Items.Add(new TabBarItem { Content = "Search", Icon = new SymbolIcon(Symbol.Find) });
		tabBar.Items.Add(new TabBarItem { Content = "Settings", Icon = new SymbolIcon(Symbol.Setting) });
		tabBar.SelectedIndex = selectedIndex;
		return tabBar;
	}

	private static Task<Grid> Load(TabBar tabBar, string? styleKey, ElementTheme theme = ElementTheme.Light, FlowDirection flowDirection = FlowDirection.LeftToRight)
		=> Load(tabBar, tabBar, styleKey, theme, flowDirection);

	private static async Task<Grid> Load(FrameworkElement content, TabBar tabBar, string? styleKey, ElementTheme theme, FlowDirection flowDirection = FlowDirection.LeftToRight)
	{
		var resources = new ToolkitResources();
		var root = new Grid { RequestedTheme = theme, FlowDirection = flowDirection, Width = 400, Height = 320, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
		root.Resources.MergedDictionaries.Add(resources);
		if (styleKey is not null)
		{
			Assert.IsTrue(resources.TryGetValue(styleKey, out var style), $"'{styleKey}' is not defined by ToolkitResources.");
			tabBar.Style = (Style)style;
		}
		tabBar.VerticalAlignment = VerticalAlignment.Top;
		root.Children.Add(content);

		await UnitTestUIContentHelperEx.SetContentAndWait(root);
		return root;
	}

	/// <summary>Bounds on screen. Measured against the LTR parent of the test root, so that a right-to-left layout is not reported in leading-edge coordinates.</summary>
	private static Rect ScreenBounds(FrameworkElement element, FrameworkElement root)
		=> Bounds(element, (UIElement)root.Parent);

	private static TabBarItem Item(TabBar tabBar, int index)
		=> tabBar.GetDescendants().OfType<TabBarItem>().ElementAt(index);

	private static T Find<T>(FrameworkElement owner, string name) where T : FrameworkElement
	{
		var element = owner.GetDescendants().OfType<T>().FirstOrDefault(x => x.Name == name);
		Assert.IsNotNull(element, $"'{name}' was not found in {owner.GetType().Name}.");
		return element;
	}

	private static Rect Bounds(FrameworkElement element, UIElement relativeTo)
		=> element.TransformToVisual(relativeTo).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));

	private static Windows.UI.Color ForegroundOf(TabBarItem item)
	{
		var brush = Find<ContentPresenter>(item, ContentPresenterName).Foreground;
		Assert.IsInstanceOfType<SolidColorBrush>(brush, "The item foreground must be a solid brush.");
		return ((SolidColorBrush)brush).Color;
	}

	private static string Shape(TabBarItem item)
		=> string.Join("/", item.GetDescendants().OfType<FrameworkElement>().Take(6).Select(x => $"{x.GetType().Name}#{x.Name}"));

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
