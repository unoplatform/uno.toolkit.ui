---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Codebase Concerns

**Analysis Date:** 2026-12-17

## Tech Debt

**TabBarItem badge migration:**

- Issue: `BadgeVisibility` and `BadgeValue` coexist with `InfoBadge`. The deprecation attributes are commented out with a reference to Uno C# Markup issue #741.
- Files: `src/Uno.Toolkit.UI/Controls/TabBar/TabBarItem.Properties.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/TabBarTests.cs`.
- Impact: Callers receive no compiler guidance to migrate, and templates must account for legacy usage.
- Fix approach: Verify generator support before enabling diagnostics. Test both badge APIs and preserve existing consumers during migration.

## Known Bugs

**AutoLayout walkthrough contradicts child placement:**

- Symptoms: The walkthrough says `IsReverseZIndex` leaves layout order intact. Measure stores children by index, but reverse arrange starts at the last index and advances the primary offset by each child length plus spacing.
- Files: `doc/controls/walkthroughs/AutoLayout.howto.md`, `src/Uno.Toolkit.UI/Controls/AutoLayout/AutoLayout.Layouting.Measure.cs`, `src/Uno.Toolkit.UI/Controls/AutoLayout/AutoLayout.Layouting.Arrange.cs`.
- Trigger: With reverse order enabled and distinct, visible stacked children, the last child receives the first slot. This is a source-level documentation discrepancy, not a runtime reproduction.
- Workaround: Leave the flag off when declaration order must determine placement. Assert offsets with unequal child sizes before correcting the walkthrough or considering a behavior change.

## Security Considerations

**Theme wrapper guest selection:**

- Risk: Browser query parameters and desktop arguments are external inputs to guest selection. Treating a selector as an assembly path would bypass the guest catalog.
- Files: `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppDeepLink.cs`, `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppCatalog.cs`.
- Current mitigation: `Resolve` matches a display name or project folder against catalog entries and returns null on unknown input.
- Recommendations: Keep assembly names catalog-owned. Test unknown and path-like selectors when extending launch options.

**Deployment workflow dependencies:**

- Risk: Major-version action tags can resolve to different code without a workflow change. Pull-request write permission is declared at workflow scope.
- Files: `.github/workflows/azure-static-webapp.yml`.
- Current mitigation: Build and deploy restrict pull requests to the same repository; repository contents permission is read-only.
- Recommendations: Pin deployment actions to reviewed commits and scope write access to jobs that need it.

## Performance Bottlenecks

**ItemsRepeater multi-selection synchronization:**

- Problem: A full visual synchronization can repeat a linear selection scan for each materialized element. No timing measurements are implied.
- Files: `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/ItemsRepeaterExtensionTests.ISelectionInfo.cs`.
- Cause: `SynchronizeMaterializedElementsSelection` calls `IList<int>.Contains` per valid element. For a list with linear lookup, worst-case work grows as materialized elements times selected indexes. The toggle path already uses changed indexes.
- Improvement path: Profile bulk selection separately from toggles on WASM. Compare a reusable membership index against the list for large selections before adding allocation or cache costs.

## Fragile Areas

**NavigationBar header alignment:**

- Files: `src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/NavigationBarDefaultStyleTests.cs`.
- Why fragile: `SubscribeToCommandBarIfNeeded` picks the first matching descendant named `ContentControl`. Its comment identifies header-before-command presenter ordering as an assumption.
- Safe modification: Prefer a unique header part or scope the search to the header presenter. Verify rendered alignment after template replacement.
- Test coverage: Extend default-style alignment cases with a competing command presenter before the header.

**Theme wrapper guest teardown:**

- Files: `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs`, `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.Sweeps.cs`, `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.Wasm.cs`, `specs/lessons.md`.
- Why fragile: Collection depends on clearing framework references on the UI thread and allowing finalization before loading another guest. WASM yields between collections rather than blocking for finalizers.
- Safe modification: Preserve teardown order. Inspect thread-static roots and pooled event arguments if a guest remains alive after switching.
- Test coverage: Exercise repeated switches with `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestHostingSmoke.cs` on desktop and WASM; check collection, not just successful rendering.

## Scaling Limits

**Yoga layout recursion:**

- Current capacity: `MaxLayoutDepth` is 256 in `src/Uno.Toolkit.UI/Layout/Yoga/YogaAlgorithm.cs`.
- Limit: `CalculateLayoutInternal` throws `InvalidOperationException` on entry at depth 256 or greater. This bounds internal Yoga recursion, not the number of siblings or the entire XAML tree.
- Scaling path: Check for cycles and flatten excessive nesting before changing the stack-overflow guard.

## Dependencies at Risk

**C# Markup and Uno Themes version alignment:**

- Risk: `src/Directory.Packages.props` explicitly notes that the canary updater does not update `UnoCSharpMarkupVersion`. Updating `global.json` alone does not establish compatibility with Themes markup.
- Impact: Generated builders can fail package compilation even when the sample and runtime-test projects compile, as documented in `specs/lessons.md`.
- Migration plan: Match the markup build consumed by Themes. Validate `src/library/Uno.Toolkit.WinUI.Markup/Uno.Toolkit.WinUI.Markup.csproj` and `src/library/Uno.Toolkit.WinUI.Material.Markup/Uno.Toolkit.WinUI.Material.Markup.csproj` in Release after dependency or attached-property changes.

## Missing Critical Features

**Selection visuals for arbitrary repeater item roots:**

- Problem: `SetItemSelection` in `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.cs` sets only `SelectorItem.IsSelected` or `ToggleButton.IsChecked`. The generic branch does nothing.
- Blocks: Other root types cannot rely on this helper to display selection automatically. Use a supported root or provide explicit selection visuals; test recycling if adding another supported type.

## Test Coverage Gaps

**General add/remove lifetime checks:**

- What's not tested: The general `LeakTest` class is ignored under #429 and excluded on Windows WinUI. Its basic control cases do not serve as an active baseline.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/LeakTest.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/FlexPanelLeakTests.cs`.
- Risk: A green suite does not establish general teardown safety. Retain focused weak-reference tests like the FlexPanel child removal and unload cases.
- Priority: High. Establish a reliable baseline before extending the general fixture.

**Responsive markup loaded dynamically on Uno:**

- What's not tested: `ResponsiveExtensionsTests` is ignored under `HAS_UNO` for upstream #14620. Its dynamic XAML string and size-change assertions do not run there.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/ResponsiveExtensionsTests.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/ResponsiveExtensionsReconnectTests.cs`.
- Risk: Reconnection coverage alone cannot establish dynamic markup initialization behavior.
- Priority: Medium. Recheck the upstream limitation independently of compiled-XAML behavior.

**Full-window layout cases:**

- What's not tested: `NestedSafeArea_ApplyCount` (#1467) and `When_Hug_With_CounterAlignment` (#1203) carry explicit ignores.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs`.
- Risk: Test success excludes these checks for nested inset application and mixed counter-axis alignment.
- Priority: Medium. Reproduce each case in a full-window sample host and validate the expected geometry before restoring the checks.

---

*Concerns audit: 2026-12-17*
