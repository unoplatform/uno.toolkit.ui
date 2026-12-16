---
uid: Toolkit.ControlsHelpersStyles
---
# Uno Toolkit Controls

**UnoFeatures:** `Toolkit` (add to `<UnoFeatures>` in your `.csproj`)

The `Uno.Toolkit.UI` library adds the following controls:

- `AutoLayout`: A custom panel used by the [Figma plugin](https://platform.uno/unofigma/) to bridge the gap between Figma and UWP/WinUI layout implementation.
- [`Card` and `CardContentControl`](controls/CardAndCardContentControl.md): \[Material control\] Cards contain content and actions that relate information about a subject.
- [`Chip` and `ChipGroup`](controls/ChipAndChipGroup.md): Chips are compact elements that represent an input, attribute, or action.
- [`Divider`](controls/Divider.md): \[Material control\] A divider is a thin line that groups content in lists and layouts.
- [`DrawerControl`](controls/DrawerControl.md): A container to display additional content, in a hidden pane that can be revealed using a swipe gesture, like a drawer.
- [`DrawerFlyoutPresenter`](controls/DrawerFlyoutPresenter.md): A specialized `ContentPresenter` to be used in the template of a `FlyoutPresenter` to enable gesture support.
- [`FlexPanel`](controls/FlexPanel.md): A panel that arranges its children using CSS Flexbox semantics, backed by the Yoga layout engine.
- [`LoadingView`](controls/LoadingView.md): A control that indicates that the UI is waiting on a task to complete.
- [`NavigationBar`](controls/NavigationBar.md): A custom control that helps implement navigation logic for your application.
- [`ShadowContainer`](controls/ShadowContainer.md): A content control allowing you to add multiple shadows to your content.
- [`SkeletonView`](controls/SkeletonView.md): Auto-generated skeleton placeholders while loading: `SkeletonView` derives them from live content, `SkeletonPresenter` from a `DataTemplate`.
- [`TabBar` and `TabBarItem`](controls/TabBarAndTabBarItem.md): A list of selectable items that can be used to facilitate lateral navigation within an application.

## Helpers

The `Uno.Toolkit.UI` library adds the following helper classes:

- [`AncestorBinding` and `ItemsControlBinding`](helpers/ancestor-itemscontrol-binding.md): These markup extensions provides relative binding based on ancestor type. If you are familiar with WPF, they are very similar to `{RelativeSource Mode=FindAncestor}`.
- [`CommandExtensions`](helpers/command-extensions.md): Provides Command/CommandParameter attached properties for common scenarios.
- [`InputExtensions`](helpers/input-extensions.md): Provides various attached properties for _input controls_, such as `TextBox` and `PasswordBox`.
- [`ItemsRepeaterExtensions`](helpers/itemsrepeater-extensions.md): Provides selection support for ItemsRepeater.
- [`StatusBar`](helpers/StatusBar-extensions.md): Provides two attached properties on `Page` to controls the visual of the status bar on mobile platforms.
- [`SystemThemeHelper`](helpers/SystemThemeHelper.md): Provides a set of helper methods to check the current operating system theme, and manipulate the application dark/light theme.
- [`TabBarItemExtensions`](helpers/TabBarItem-extensions.md): Provides additional features for `TabBarItem`.
- [`VisualStateManagerExtensions`](helpers/VisualStateManager-extensions.md): Provides a way of manipulating the visual states of Control with attached property.

Exposes visual states as attachable properties that lets you bind a string on a `Control` to set its `VisualState`s.

## Control Styles

### Default (Fluent) styles

These styles ship in `Uno.Toolkit.UI` itself and are always available by key. The ones marked True are also applied implicitly, unless a design-system package provides its own implicit style.

| Control             | Style Key                     | IsDefaultStyle\* |
|---------------------|-------------------------------|------------------|
| `utu:Chip`          | `DefaultChipStyle`            | True             |
| `utu:ChipGroup`     | `DefaultChipGroupStyle`       | True             |
| `utu:Divider`       | `DefaultDividerStyle`         | True             |
| `utu:TabBar`        | `DefaultTabBarStyle`          | True             |
| `utu:TabBar`        | `DefaultBottomTabBarStyle`    |                  |
| `utu:TabBar`        | `DefaultTopTabBarStyle`       |                  |
| `utu:TabBar`        | `DefaultSegmentedTabBarStyle` |                  |
| `utu:TabBar`        | `DefaultVerticalTabBarStyle`  |                  |
| `utu:NavigationBar` | `DefaultNavigationBar`        | True             |
| `AppBarButton`      | `DefaultMainCommandStyle`     |                  |

`DefaultMainCommandStyle` is the style `DefaultNavigationBar` sets as the `MainCommandStyle` of the bar.

### Design system styles

These keys are provided by the design-system Toolkit libraries, such as Material.

| Control                  | Style Key                          | IsDefaultStyle\* |
|--------------------------|------------------------------------|-----------------|
| `AppBarButton`           | `MainCommandStyle`                 | True            |
| `AppBarButton`           | `ModalMainCommandStyle`            |                 |
| `AppBarButton`           | `PrimaryMainCommandStyle`          |                 |
| `AppBarButton`           | `PrimaryModalMainCommandStyle`     |                 |
| `AppBarButton`           | `PrimaryAppBarButtonStyle`         |                 |
| `utu:Card`               | `FilledCardStyle`                  |                 |
| `utu:Card`               | `OutlinedCardStyle`                |                 |
| `utu:Card`               | `ElevatedCardStyle`                |                 |
| `utu:Card`               | `AvatarFilledCardStyle`            |                 |
| `utu:Card`               | `AvatarOutlinedCardStyle`          |                 |
| `utu:Card`               | `AvatarElevatedCardStyle`          |                 |
| `utu:Card`               | `SmallMediaFilledCardStyle`        |                 |
| `utu:Card`               | `SmallMediaOutlinedCardStyle`      |                 |
| `utu:Card`               | `SmallMediaElevatedCardStyle`      |                 |
| `utu:CardContentControl` | `FilledCardContentControlStyle`    | True            |
| `utu:CardContentControl` | `OutlinedCardContentControlStyle`  |                 |
| `utu:CardContentControl` | `ElevatedCardContentControlStyle`  |                 |
| `utu:Chip`               | `AssistChipStyle`                  |                 |
| `utu:Chip`               | `ElevatedAssistChipStyle`          |                 |
| `utu:Chip`               | `InputChipStyle`                   |                 |
| `utu:Chip`               | `FilterChipStyle`                  |                 |
| `utu:Chip`               | `ElevatedFilterChipStyle`          |                 |
| `utu:Chip`               | `SuggestionChipStyle`              |                 |
| `utu:Chip`               | `ElevatedSuggestionChipStyle`      |                 |
| `utu:ChipGroup`          | `InputChipGroupStyle`              |                 |
| `utu:ChipGroup`          | `ElevatedSuggestionChipGroupStyle` |                 |
| `utu:ChipGroup`          | `SuggestionChipGroupStyle`         |                 |
| `utu:ChipGroup`          | `ElevatedFilterChipGroupStyle`     |                 |
| `utu:ChipGroup`          | `FilterChipGroupStyle`             |                 |
| `utu:ChipGroup`          | `ElevatedAssistChipGroupStyle`     |                 |
| `utu:ChipGroup`          | `AssistChipGroupStyle`             |                 |
| `utu:Divider`            | `DividerStyle`                     | True            |
| `FlyoutPresenter`        | `LeftDrawerFlyoutPresenterStyle`   |                 |
| `FlyoutPresenter`        | `TopDrawerFlyoutPresenterStyle`    |                 |
| `FlyoutPresenter`        | `RightDrawerFlyoutPresenterStyle`  |                 |
| `FlyoutPresenter`        | `BottomDrawerFlyoutPresenterStyle` |                 |
| `utu:NavigationBar`      | `NavigationBarStyle`               | True            |
| `utu:NavigationBar`      | `ModalNavigationBarStyle`          |                 |
| `utu:NavigationBar`      | `PrimaryNavigationBarStyle`        |                 |
| `utu:NavigationBar`      | `PrimaryModalNavigationBarStyle`   |                 |
| `utu:TabBar`             | `BottomTabBarStyle`                |                 |
| `utu:TabBar`             | `TopTabBarStyle`                   |                 |
| `utu:TabBar`             | `ColoredTopTabBarStyle`            |                 |
| `utu:TabBar`             | `VerticalTabBarStyle`              |                 |
| `utu:TabBarItem`         | `FabTabBarItemStyle`               |                 |
| `utu:TabBarItem`         | `NavigationTabBarItemStyle`        |                 |
| `utu:TabBarItem`         | `BottomFabTabBarItemStyle`         |                 |
| `utu:TabBarItem`         | `BottomTabBarItemStyle`            |                 |
| `utu:TabBarItem`         | `VerticalTabBarItemStyle`          |                 |
| `utu:TabBarItem`         | `VerticalFabTabBarItemStyle`       |                 |
| `InfoBadge`              | `MaterialSmallInfoBadgeBottomTabBarItemStyle` |       |
| `InfoBadge`              | `MaterialLargeInfoBadgeBottomTabBarItemStyle` |       |

IsDefaultStyle\*: Styles in this column will be set as the default implicit style for the matching control
