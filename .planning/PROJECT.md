# Uno Toolkit.UI

## What This Is

Uno Toolkit.UI provides controls, attached behaviors and theme styles for developers building cross-platform Uno Platform and WinUI apps. The first GSD milestone, **SafeArea & Edge-to-Edge Modernization**, focuses on making SafeArea predictable and easy to use as a control or through attached properties.

## Core Value

Developers can keep essential content readable and controls reachable as the usable window changes, without hard-coding device dimensions.

## Requirements

### Validated

These existing capabilities come from the [architecture](codebase/ARCHITECTURE.md), [stack](codebase/STACK.md), [SafeArea guide](../doc/controls/SafeArea.md) and [implementation](../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs). Device validation for this milestone is pending.

- ✓ Apps can use SafeArea as a control or attach it to a framework element to adjust padding or margin on selected physical edges.
- ✓ `VisibleBounds` selects all four edges. `All` also selects `SoftInput` for keyboard avoidance.
- ✓ Each selected edge uses the greater of original spacing and required inset. The calculation accounts for the element's position within its ancestors.
- ✓ Toolkit ships themed navigation controls and shared samples that host runtime tests.

### Active

Keep the public SafeArea API and its defaults unchanged for this milestone. The maintainer approved the [14 requirements](REQUIREMENTS.md). The [approved roadmap](ROADMAP.md) groups them into five vertical phases.

- [ ] Keep insets correct through rotation, resizing, split and freeform windows, folding and unfolding. Cover asymmetric left and right insets, side changes without resizing, right-to-left layouts and nested controls.
- [ ] Preserve minimum spacing in padding and margin modes. Account for protection supplied by ancestors and respect explicit keyboard avoidance through keyboard opening and dismissal.
- [ ] Let callers change `Insets` and `Mode` at runtime. Restore original spacing on edges or properties SafeArea stops managing, including when protection is cleared.
- [ ] Verify equivalent edge protection for control and attached use where their contracts overlap. Preserve the control’s existing keyboard-specific template behavior.
- [ ] Recalculate insets when a control reloads or moves to a new parent. Avoid stale spacing and duplicate subscriptions.
- [ ] Demonstrate the behavior in shared sample pages and update consumer guidance. Include regression coverage and platform validation with each change.

### Out of Scope

Defer NavigationBar and TabBar style changes, scrolling features and collection virtualization. Existing consumers can serve as regression cases for SafeArea. Retain the broader [research](research/SUMMARY.md) for later discussion.

- **Additive spacing.** With 16 units of design spacing and a 40-unit inset, the current minimum is 40. An opt-in sum of 56 would need a separate compatibility decision.
- **Gesture protection.** Separate edge selection from the hazard being avoided. Target controls that support dragging or swiping if native gesture information becomes available. Global gesture padding would move unrelated content.
- **Contrast treatments.** Pane-specific gradients or scrims need separate visual review to avoid stacked overlays.
- **Interior reserved regions.** A single rectangle or edge thickness cannot represent multiple camera or fold obstructions. Explore DisplayRegionHelper, TwoPaneView and spanning rectangles for book, tabletop and cover-screen layouts before choosing an API. Let the platform report geometry and the layout decide what moves.
- **Adaptive bar placement and vertical rails.** Choosing the navigation pattern is a separate control and styling decision.

## Context

The [ingestion summary](intel/SYNTHESIS.md) records earlier work. The December 17 research handoff combined source inspection with Apple and Android guidance. The following are investigation leads. No device reproduction or upstream fix has been established.

### Bounds and regression risks

A synthetic 800 × 780 window with a 70-unit side inset has a 730 × 780 visible area. The two rectangles have different orientations even when settled. Check whether `AreBoundsAspectRatiosConsistent` prevents `UpdateInsets` from applying a valid inset indefinitely. Exercise the actual ApplicationView and window bounds because a SafeArea override alone may bypass the intended test inputs.

Preserve protection against transient rotation mismatches. The [Android transition guard](../specs/safearea-bounds-guard/recap.md) separately defers at most once when visible bounds change ahead of window bounds without soft input. Reproduce failures in the [hosted tests](../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs) before considering containment or settling checks. The [coverage map](codebase/CONCERNS.md) flags an ignored nested SafeArea case.

### Platform evidence to collect

- **Apple.** Verify side status bar changes on iPhone Duo, including transitions without a resize. Compare UIKit safe area insets with the legacy status bar height used for the top edge in `AppleUIKitWindowWrapper.GetVisibleBounds`. Trace `ViewSafeAreaInsetsDidChange` and compare the [iOS TabBar sample](../specs/tabbar-ios-vertical-bar/progress.md) during rotation.
- **Android.** Check how `NativeWindowWrapper.GetVisualBounds` combines system bars, caption bars and display cutouts. Verify that a status bar background on API 35 or later does not count top padding twice. Exercise gesture and three-button navigation, immersive transitions, landscape cutouts, desktop captions and keyboard overlap. Distinguish drawing insets from gesture regions.
- **Toolkit.** Check how developers select edges and spacing with [Insets and Mode](../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.Properties.cs). Compare control and attached use, including what happens when settings change or clear.

### Research sources

Apple guidance from the handoff covers [designing for iPhone Duo](https://developer.apple.com/design/human-interface-guidelines/designing-for-iphone-duo), [preparing an app for iPhone Duo](https://developer.apple.com/documentation/technologyoverviews/preparing-your-app-for-iphone-duo) and [UIKit reserved regions](https://developer.apple.com/documentation/uikit/uiview/reservedregion).

Android design references cover [edge-to-edge layouts](https://developer.android.com/design/ui/mobile/guides/layout-and-content/edge-to-edge), [system bars](https://developer.android.com/design/ui/mobile/guides/foundations/system-bars), [postures and orientation](https://developer.android.com/design/ui/mobile/guides/layout-and-content/postures-and-orientation), [content structure](https://developer.android.com/design/ui/mobile/guides/layout-and-content/content-structure) and [navigation patterns](https://developer.android.com/design/ui/mobile/guides/layout-and-content/layout-and-nav-patterns). Compare [Compose insets](https://developer.android.com/develop/ui/compose/system/insets) and [Views edge-to-edge guidance](https://developer.android.com/develop/ui/views/layout/edge-to-edge) when evaluating behavior. These are design references and imply no one-to-one Toolkit API mapping.

## Constraints

- Preserve the public API, minimum spacing, ancestor consumption and optional keyboard behavior by default. Verify the Uno package actually consumed by Toolkit before attributing defects upstream. Track upstream work separately.
- Follow [repository engineering rules](../AGENTS.md). Keep changes independently reviewable. Obtain approval before implementation, dependency changes, target changes, commits or publication.
- Use sample-hosted MSTest with a failing reproduction before each fix and a passing rerun afterward. Preserve existing coverage. Verify warning-free Release builds, Desktop and WebAssembly runtime behavior and affected mobile scenarios. Record gaps explicitly.
- Keep layout allocation costs low, preserve subscription teardown and edit source dictionaries only. Validate generated C# Markup if attached properties change.

## Key Decisions

| Decision | Rationale | Outcome |
| --- | --- | --- |
| Focus on the SafeArea API | The maintainer narrowed the milestone to predictable behavior for SafeArea callers. | Supersedes the broader research scope |
| Keep the public API unchanged | Existing edge flags and spacing modes express the selected behavior. Revisit horizontal and vertical aliases separately if needed. | Approved for this milestone |
| Preserve existing defaults | Applications rely on minimum spacing and nested inset handling. | Compatibility baseline |
| Carry forward the research as hypotheses | Source inspection leaves device behavior and ownership open. | Evidence pending |

## Evolution

After each phase transition, use `$gsd-transition` to move confirmed requirements to Validated with a phase reference, move invalidated ones to Out of Scope with reasons, add new goals to Active, record decisions and update What This Is.

At each milestone boundary, use `$gsd-complete-milestone` to review every section, confirm the core value, revisit exclusions and refresh the context with current evidence.

---

*Last updated 2026-12-17 after SafeArea roadmap approval.*
