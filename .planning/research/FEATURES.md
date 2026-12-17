# Feature Research

**Domain** — Uno Toolkit SafeArea and edge-to-edge layouts

**Researched** — 2026-12-17

**Confidence** — MEDIUM. Platform guidance and source agree on design intent. No device reproduction, upstream attribution or new public API is established.

## Feature Landscape

The [approved scope](../PROJECT.md) is about reachability. A page can fill the window while a person can still read the title, tap a back button and reach the last list action. The checks below are proposed acceptance criteria for discussion.

### Table Stakes

| Feature | Why expected | Complexity | Observable result |
| --- | --- | --- | --- |
| Independent physical edges | The obstruction can move while the window stays the same size. | HIGH | Switch an inset from left to right in both reading directions. The old side returns to its original spacing and the new side clears the obstruction. |
| Stable updates | Rotation, resizing, split windows, freeform windows and folding can change available space. | HIGH | Apply settled bounds even when window and visible area have opposite orientations. Avoid inflated spacing during transitions and repeated dispatch after settling. |
| Compatible spacing | Existing XAML can combine design spacing, nested controls and a keyboard. | MEDIUM | Preserve the greater of original spacing and remaining overlap per selected edge, in padding and margin modes. An ancestor that clears an edge leaves no extra inset for its child. |
| Reachable navigation | A side cutout can cover the first or last action even when a top or bottom inset is correct. | MEDIUM | Keep NavigationBar titles and actions and TabBar labels and buttons clear on every affected edge. Let backgrounds and dividers reach the edge. Respect explicit overrides. |
| Scroll endpoints | Users need to operate items at both ends of a list or carousel. | HIGH | At the start, the first action is visible and tappable. At the end, the last action is visible and tappable. Between them, content can pass beneath transparent bars. |

Preserve the [SafeArea contract](../../doc/controls/SafeArea.md) for both control and attached use. `Insets` defaults to `None` and `Mode` to `Padding`. `VisibleBounds` selects four edges. `All` adds `SoftInput`. Check keyboard opening and dismissal separately because the control can introduce a ScrollViewer. [Uno documents](https://platform.uno/docs/articles/external/uno.toolkit.ui/doc/controls/SafeArea.html#notes) a no-op on WinAppSDK.

### Differentiators

| Feature | User value | Complexity | Validation |
| --- | --- | --- | --- |
| Consistent nested layouts | Developers can combine a protected page, themed bars and scrolling content without subtracting insets by hand. | MEDIUM | Compare a standalone bar against the same bar with part or all of one edge already protected by its parent. |
| Reusable scrolling examples | One pattern can explain how to preserve the viewport while protecting content at rest. | HIGH | Compare ScrollViewer and a horizontal carousel with long, virtualized ListView, GridView and ItemsRepeater collections. Scroll away and back, recycle containers, then change sides. Check for stale spacing, clipped actions and loss of virtualization. |

### Anti-Features

| Tempting shortcut | Failure mode | Preferred approach |
| --- | --- | --- |
| Hard-code a device width or mirror the larger inset | Wastes usable space and fails when a bar changes sides. | Read each physical edge as the window changes. |
| Inset the entire viewport or every item | Prevents drawing beneath transparent bars or repeats gaps between rows. | Compare viewport and content spacing in the same sample. Verify both endpoints and mid-scroll drawing. |
| Add all spacing or enable keyboard avoidance globally | Changes existing layouts and can duplicate adjustments. | Preserve minimum spacing and explicit keyboard selection. |
| Add a hinge flag or global gesture padding | One edge cannot describe interior regions. Most text needs no extra swipe clearance. | Keep region layout and control-specific gesture handling separate. |

## Feature Dependencies

1. **Establish the bounds cases first.** Exercise the actual window and ApplicationView inputs to the [orientation check](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs). A synthetic 800 × 780 window with a 70-unit left inset leaves 730 × 780 visible. An override alone can miss the guard. Test a settled mismatch alongside transient rotation and the separate [Android single deferral](../../specs/safearea-bounds-guard/recap.md).
2. **Use the same cases for bars and scrolling.** [DefaultNavigationBar](../../src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.xaml) selects top. [Material v2 TabBar](../../src/library/Uno.Toolkit.Material/Styles/Controls/v2/TabBar.xaml) selects top or bottom for horizontal styles and all visible edges for the vertical style. Verify effective templates and inherited styles before changing defaults. Scrolling tests can proceed independently once bounds are reliable.
3. **Combine the behaviors.** Test a nested page with a transparent bar, a short list and a long list. Verify which element owns each inset. Use the result to decide whether existing XAML is sufficient.

## MVP Definition

### Launch With This Milestone

- [ ] Demonstrate independent edge updates, stable transitions and compatible nesting and keyboard behavior.
- [ ] Demonstrate protected bar content and full-width surfaces, plus reachable scroll endpoints and drawing under bars across the controls above.
- [ ] Pair each change with shared samples, consumer guidance and [sample-hosted runtime tests](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs). Reproduce each bug before fixing it and rerun afterward. Record clean Release builds, Desktop and WebAssembly results, mobile evidence and any gaps.

### Revisit After Validation

- [ ] Consider optional additive spacing only if a design requires 56 units where the current minimum yields 40 from 16 original and 40 required.
- [ ] Investigate gesture protection for drags and swipes after verifying access to native gesture insets. Review contrast separately with pane-specific backgrounds and existing overlays.

### Future Consideration

- [ ] Explore multiple interior regions, book and tabletop layouts and cover screens with DisplayRegionHelper, TwoPaneView and spanning rectangles. Verify platform and binding availability first.
- [ ] Evaluate adaptive navigation placement and vertical rails as a separate control and styling decision.

## Feature Prioritization Matrix

| Feature | User value | Cost | Priority |
| --- | --- | --- | --- |
| Bounds and compatibility | HIGH | HIGH | P1 |
| Protected navigation content | HIGH | MEDIUM | P1 |
| Scrolling and virtualization | HIGH | HIGH | P1 |
| Shared examples and validation throughout | HIGH | MEDIUM | P1 |
| Additive spacing, targeted gestures and contrast | MEDIUM | Varies by feature | P2 |
| Interior region layouts and adaptive navigation | Context dependent | HIGH | P3 |

P1 covers approved outcomes. P2 and P3 are discussion topics outside this milestone. Cost estimates are provisional.

## Platform Comparison and Sources

| Topic | Guidance | Validation implication |
| --- | --- | --- |
| Apple edges | [Designing for iPhone Duo](https://developer.apple.com/design/human-interface-guidelines/designing-for-iphone-duo) describes side controls and asymmetric safe areas. [Preparing your app](https://developer.apple.com/documentation/technologyoverviews/preparing-your-app-for-iphone-duo) explains that builds with Xcode 26 or earlier leave the status bar and camera area outside the app. | Record Xcode, SDK and Uno versions. Compare native and reported bounds on both displays, in Split View and during side changes. Verify whether a change can occur without resize. |
| Android edges | [System bars](https://developer.android.com/design/ui/mobile/guides/foundations/system-bars) include the caption bar. [Android Views](https://developer.android.com/develop/ui/views/layout/edge-to-edge) describes edge-to-edge enforcement on Android 15 and later for apps targeting SDK 35 or later, plus scrollable list padding. | Compare gesture and three-button navigation, desktop captions, immersive transitions, landscape cutouts and keyboard overlap. Check for duplicate top spacing with a status bar background. |
| Drawing and interaction | [Edge-to-edge design](https://developer.android.com/design/ui/mobile/guides/layout-and-content/edge-to-edge) distinguishes backgrounds, dividers and moving carousels from text and buttons. [Compose insets](https://developer.android.com/develop/ui/compose/system/insets) distinguishes drawing from gesture protection. | Test drawing and hit targets independently. Android APIs illustrate behavior without prescribing a Toolkit equivalent. |
| Interior space | [UIKit reserved regions](https://developer.apple.com/documentation/uikit/uiview/reservedregion) distinguishes occlusion from division. [Android postures](https://developer.android.com/design/ui/mobile/guides/layout-and-content/postures-and-orientation) covers hinges and tabletop use. | Test changes to outer edges now. An interior fold can divide usable space into separate panes and needs a separate design. |
| Adaptive layout | Android [content structure](https://developer.android.com/design/ui/mobile/guides/layout-and-content/content-structure) groups related content in panes. [Navigation patterns](https://developer.android.com/design/ui/mobile/guides/layout-and-content/layout-and-nav-patterns) adapts placement to window size. | Keep each pane’s controls usable. A choice between a bar and a rail belongs to layout design. |

All ten handoff references were checked. Apple’s documentation JSON supplied the article text where the browser required JavaScript. These references describe platform behavior. The installed Uno package and each sample head still need direct validation.
