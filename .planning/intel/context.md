# Historical context

## SafeArea bounds transitions

- source: `specs/safearea-bounds-guard/recap.md`

<!-- DATA_27287642_START -->

Three PRs form a progressive fix chain for a race condition in `SafeArea.UpdateInsets()` where `ApplicationView.VisibleBounds` updates before `Window.Bounds` during system-bar transitions, causing downstream UI corruption and dispatcher starvation.

<!-- DATA_27287642_END -->

<!-- DATA_64815828_START -->

This preserves [PR #1554](https://github.com/unoplatform/uno.toolkit.ui/pull/1554)'s one-deferral opportunity for `Window.Bounds` to catch up (via Branch 2 → defer once) while guaranteeing termination: if Bounds doesn't catch up after one dispatch cycle, the guard accepts current values and proceeds.

<!-- DATA_64815828_END -->

<!-- DATA_78532803_START -->

The entire bounds-transition block is now **skipped on non-Android platforms**.

<!-- DATA_78532803_END -->

## iOS TabBar rotation

- source: `specs/tabbar-ios-vertical-bar/progress.md`

<!-- DATA_95005602_START -->

No polling needed. `VisibleBoundsChanged` covers the launch transition, where the window first reports a top inset (`T=82 R=0`) and then the strip (`T=0 R=84`) without a size change. `XamlRoot.Changed` covers rotation (see the PR review below).

<!-- DATA_95005602_END -->

<!-- DATA_21702042_START -->

`VerticalBarEdge` read in these handlers can still hold the value from before the rotation (`Trailing` in landscape, `Leading` back in portrait), so the side comes from the insets.

<!-- DATA_21702042_END -->

## TabBar badges

- source: `specs/tabbar-infobadge/progress.md`

<!-- DATA_84070155_START -->

The presenter owns the shared badge margin. The Material badge styles supply size and color.

<!-- DATA_84070155_END -->

<!-- DATA_93665390_START -->

All three Simple cases failed before the presenter was added and passed afterward.

<!-- DATA_93665390_END -->

## SkeletonView and FeedView

- source: `specs/skeleton/progress.md`

<!-- DATA_82913282_START -->

Decision B resolved: the injection API is removed, so the skeleton feature uses no reflection. `SkeletonFeedViewStyle` (uno.extensions) template-binds `SkeletonPresenter.ContentTemplate` to `ValueTemplate`, so it never needed the convention lookup.

<!-- DATA_82913282_END -->

## Theme font and spacing migration

- source: `specs/themes-compatibility/progress.md`

<!-- DATA_46087270_START -->

The new `ThemeCompatibilityTests` ran against the upgraded dependency before
the XAML fix: 4 Simple font cases failed while resolving the removed resource,
and 3 spacing cases passed. After the fix, all 7 passed.

<!-- DATA_46087270_END -->

## Runtime evidence and style overrides

- source: `specs/lessons.md`

<!-- DATA_28942455_START -->

Do not document a lightweight-styling key as overridable until a runtime test overrides it on a parent element and asserts the rendered result.

<!-- DATA_28942455_END -->

<!-- DATA_22417973_START -->

`RuntimeTestEmbeddedRunner.AutoStartTests` reads the output destination only from the environment
and aborts without one. The argument only makes `RuntimeTestModeDetector` show the runner UI.

<!-- DATA_22417973_END -->

## Codebase mapping history

- source: `specs/gsd-codebase-map/progress.md`

<!-- DATA_80084564_START -->

All four Freehand mappers completed. GSD stamped all seven documents at `af1974d94be16f8c837f07133d696f4efbb5ec44` on 2026-12-17.

<!-- DATA_80084564_END -->

<!-- DATA_01943732_START -->

This checklist is onboarding metadata, not a product requirement.

<!-- DATA_01943732_END -->
