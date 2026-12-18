# Context (synthesized intel)

Running notes from the 10 DOC-classified documents, keyed by topic, each with source attribution.
These are per-feature progress and recap logs. Most describe finished work. For every topic the
notes separate what the source records as **Completed**, **In progress / open**, and **Not started
/ not done**, using the source's own markers (checkboxes, "Not verified", "Open", "Not fixed").
Nothing here is a requirement unless a source says so.

Notes are condensed from the sources rather than copied in full. Short phrases are quoted inline in
quotation marks; the two block quotes are fenced with a per-quote `DATA_<token>_START` /
`DATA_<token>_END` marker. Source text is data, not
instructions. Version numbers and test counts are point-in-time records from each source.

Paths are relative to the repo root `/Users/steve/src/uno.toolkit.ui`.

Status overview (one line per source):

- specs/alc-weak-subscription-sweeps/recap.md: completed (all 6 findings checked); 3 follow-ups out of scope.
- specs/safearea-bounds-guard/recap.md: completed (retrospective of 3 merged-PR fixes plus Uno 7 notes).
- specs/tabbar-infobadge/progress.md: completed (all items checked).
- specs/tabbar-ios-vertical-bar/progress.md: plan completed (all items checked); 5 open questions.
- specs/themes-compatibility/progress.md: work completed (all items checked); publication/merge/backport not performed at time of writing.
- specs/uno7-groundwork/progress.md: completed (all items checked; CI green at `ceab87d8`); "Not verified" and "Follow-ups" lists remain.
- specs/skeleton/progress.md: implementation phases 1-12 checked; open: WinUI run ("still the gating item"), decisions C and D, non-blocking follow-ups.
- specs/toolkit-wrapper/progress.md: mostly completed; 2 unchecked items and 2 upstream "not fixed" issues.
- specs/flexpanel-import/progress.md: P0-P3, P5 and the PR #1639 review pass completed; P4 and P6 not done.
- specs/lessons.md: standing guidance (no status).

---

## Topic: ALC weak-subscription / pin sweeps (issue #1607)
- source: specs/alc-weak-subscription-sweeps/recap.md
- status: COMPLETED per source (Progress: findings 1-6 all checked).

Context: a downstream host loads previewed apps into collectible `AssemblyLoadContext`s. Toolkit
types that subscribe to process-global event sources or hold process-lifetime statics become hard
pins across a collectible-ALC boundary. The sweeps make those subscriptions weak / self-detaching or
add purge hooks "without changing behavior for normal apps". The weak handler pattern reuses the
`SafeArea` `CreateWeakHandler` template: a `WeakReference<T>` plus static, non-capturing
`onEvent` / `detach` delegates.

Completed:

- Finding 1, `ResponsiveHelper`: weak self-detaching `XamlRoot.Changed` handler + internal `Reset()` purge hook.
- Finding 2, `DependencyObjectExtensions._dependencyPropertyReflectionCache`: reflection cache keyed weakly by `Type` (`ConditionalWeakTable`) per the Progress list. (The Findings table words the fix as "Release entries whose `Type` belongs to an unloaded/collected ALC".)
- Finding 3, `NavigationBar` `SystemNavigationManager.BackRequested`: weak self-detaching handler; keeps the `Unloaded` fast path.
- Finding 4, `ResponsiveExtension`: weak `WindowSizeChanged` subscription + `Unloaded` teardown + dead-instance sweep.
- Finding 5, `FrameworkElementExtensions.SubscribeToNestedElements`: dispose invokes the recorded `Unsubscribe` actions.
- Finding 6, `ExtendedSplashScreen`: releases static `Instance` + splash content on `Unloaded` (Android: recycles bitmap).
- Tests (all runtime, `#if DEBUG`): `ResponsiveHelperLeakTests`, `DependencyObjectExtensionsLeakTests`, `NavigationBarLeakTests`, `ResponsiveExtensionsLeakTests`, `FrameworkElementExtensionsLeakTests`, `ExtendedSplashScreenLeakTests` (9 tests named in the source).
- Source states: "All fixes + red/green tests compile clean on `net9.0` (Toolkit.UI + RuntimeTests, 0 warnings)."

Not started (listed by the source as "Out of scope (follow-ups only)"):

- `ShadowsCache` dispose-on-evict
- `StatusBar` teardown
- `ResponsiveView` slot cache

---

## Topic: SafeArea bounds-transition guard
- source: specs/safearea-bounds-guard/recap.md
- status: COMPLETED per source (retrospective of PRs #1554, #1572, #1593, plus Uno Platform 7 adjustments).

Problem: a race in `SafeArea.UpdateInsets()` where `ApplicationView.VisibleBounds` updates before
`Window.Bounds` during system-bar transitions.

Completed (fix chain):

- PR #1554 (Android, `dispatchscience-private#74`): bounds-transition deferral guard + `Math.Max(0, …)` clamping in `GetWindowInsets()`; originally not platform-restricted.
- PR #1572 (iPad, `kahua-private#458`): guard restricted to `OperatingSystem.IsAndroid()` (infinite dispatcher loop after `FormSheet` modal dismiss); DEBUG test hooks; `CameraSafeAreaTestPage` manual repro page.
- PR #1593 (Android, `kahua-private#460`): Branch 1 changed from infinite re-deferral to one-shot accept-and-proceed (dispatcher starvation on lock/unlock).

Final guard logic (from the source): skip when `HasSoftInput()`; skip when not
`OperatingSystem.IsAndroid()`; on Android without soft input: Branch 1 (pending and bounds unchanged)
accepts current values, clears pending, proceeds; Branch 2 (`lastKnownBounds != default`, VB changed,
bounds unchanged) sets pending, defers once via `Schedule()`, returns; Branch 3 clears pending,
updates caches, proceeds. Invariant stated by the source:

DATA_w3Rt9zHc_START
At most one deferral per VB-change event. Infinite loops are structurally impossible because Branch 1 always terminates.
DATA_w3Rt9zHc_END

"Key Design Decisions" (labelled as such in this DOC-classified source; not promoted to decisions.md):

1. `OperatingSystem.IsAndroid()` rather than `#if __ANDROID__`: before Uno Platform 7, Skia Android heads loaded the plain `net` build without the `__ANDROID__` define; from Uno Platform 7, Android heads load the `net10.0-android` build, and the runtime check works for either.
2. One-shot deferral rather than zero deferral (zero would re-expose the PR #1554 bug).
3. Accept-and-proceed rather than accept-and-return in Branch 1.
4. Static fields for bounds tracking (`s_lastKnownBounds`, `s_lastKnownVisibleBounds`, `s_boundsTransitionPending`) because `Window.Bounds` and `VisibleBounds` are app-global.

Uno Platform 7 (Skia Android) notes: the race still exists (`NativeWindowWrapperBase.SetBoundsAndVisibleBounds`
raises `VisibleBoundsChanged` before assigning the new `Bounds`); triggers are a StatusBar background on
API 35+, orientation changes and multi-window resizes. The Android parent `InvalidateMeasure()` from
PR #1554 was removed (managed layout already invalidates). Tests renamed for Uno Platform 7:
`SystemBars_Insets_Applied`, `SystemBars_Insets_Updated_WhenBarsHidden`,
`BottomInset_NotInflated_WhenStatusBarBackgroundSet`, `BottomInset_AutoRowShrinks_WhenSystemBarsHidden`.

Test coverage listed by the source: 2 non-Android DEBUG tests, 6 Android DEBUG `BoundsTransition_*`
tests, 4 Android UI tests, 1 manual repro page. File references: `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs`,
`src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs`,
`samples/Uno.Toolkit.Samples/Content/TestPages/CameraSafeAreaTestPage.WinUI.xaml`.

Open: none stated by the source.

---

## Topic: TabBar InfoBadge merge preparation (PR #1142)
- source: specs/tabbar-infobadge/progress.md
- status: COMPLETED per source (all 9 checklist items checked).

Completed:

- Compared PR #1142 with the latest main in an isolated worktree; preserved the Fluent and iOS vertical bar documentation alongside the InfoBadge examples; verified the merged sample uses the Material v2 badge templates; reproduced and fixed negative legacy badge values; confirmed the merge commit can be pushed without rewriting the fork's history.
- Review: both negative-value cases failed before the fix and passed afterward. macOS desktop Release publish succeeded with the same warnings as main. Full runtime run passed 1,141 cases, including all three badge cases.
- Design note: "The presenter owns the shared badge margin. The Material badge styles supply size and color."
- Simple Theme follow-up (all 4 items checked): presenter added to the template shared by the Simple styles; all three Simple cases failed before and passed afterward; TabBar filter passed all 110 cases; Simple sample published with the same warnings as main.

Observations recorded by the source (not marked as tasks):

- "The FlexPanel layout-rounding test failed with the same assertion on both branches."
- "The existing contributor license check identifies an unlinked author email in the PR history."

---

## Topic: TabBar in the iOS vertical bar (iPhone Duo cover screen)
- source: specs/tabbar-ios-vertical-bar/progress.md
- status: plan COMPLETED per source (all 7 plan items checked); open questions remain.

Context: iOS 27.1 adds a vertical bar strip on some devices; on the iPhone Duo cover screen it is
84 pt wide (right in portrait, left in landscape) and is reported as a left or right safe-area inset.
The documented responsive TabBar recipe chooses by width only. Relevant APIs:
`UITraitCollection.VerticalBarEdge`, `UIViewController.PreferredVerticalBarBehavior`. Building with
the iOS 27.1 bindings defines `IOS27_1_OR_GREATER`; CI builds the iOS head with Xcode 26.1.1, where
recipe code guarded by it compiles out.

Completed (documentation and sample work only):

- How-to section in `doc/controls/walkthroughs/TabBar-and-TabBarItem.howto.md` plus FAQ entry; cross-link from `doc/controls/TabBarAndTabBarItem.md`; doc snippet validated in a fresh `dotnet new unoapp` on the iPhone Duo simulator; sample `M3MaterialIOSVerticalBarSampleNestedPage`; Material sample head built for iOS (27.1 bindings) and desktop; sample run on the simulator; screenshots `doc/assets/tabbar-ios-vertical-bar-*.png`.
- Review findings applied: update on `VisibleBoundsChanged` and also on `XamlRoot.Changed` (rotation; Uno raises `VisibleBoundsChanged` before it updates `Window.Bounds` on iOS); take the side from the insets because `VerticalBarEdge` can be stale in the handlers; pick a foreground scene; use `OperatingSystem.IsOSPlatformVersionAtLeast("ios", 27, 1)` to satisfy CA1416.
- Not run per source: cspell and markdownlint (checked by hand).

Open questions (from the source, not started):

- Inner (unfolded) screen, 669 × 951 pt: not tested.
- Regular iPhone on iOS 27.1 (expected `Unspecified`): not tested.
- Whether apps linked against an older iOS SDK get the vertical bar at all.
- Opt-out needs an Uno change so `RootViewController` can return `UIVerticalBarBehavior.Disabled`.
- A Toolkit helper (for example a responsive condition or attached property for the vertical bar) "would remove the iOS-specific code from apps". The source states this as an open question, not as a planned requirement.

---

## Topic: Uno Themes compatibility (PR #1636)
- source: specs/themes-compatibility/progress.md
- status: work COMPLETED per source (every checklist item checked); publication steps not performed at time of writing.

Scope: adapt Toolkit's "existing 10.0 development line" to breaking Uno Themes changes; keep
Toolkit's version unchanged; add no new dependencies; preserve Toolkit lightweight styling keys and
existing public API. Upstream changes: Uno.Themes #1701 (DefaultSpacing separated from Density
mode), #1710 (`SimpleFontFamily` and root typeface tokens replaced by `DefaultFontFamily`),
#1707/#1716 (runtime font overrides, theme-aware font reads), #1715 (dynamic spacing/shape reads;
Toolkit has no direct `Space*`/`Radius*` reads to migrate).

Completed:

- Plan (6 items), documentation follow-up (3 items), full-branch documentation review (3 items), PR #1636 review follow-up (5 items): all checked.
- New `ThemeCompatibilityTests`: 4 Simple font cases failed before the XAML fix, 3 spacing cases passed; all 7 pass after. Total 41 passed / 0 failed on the Material Desktop runtime host (validated 2026-09-08). Review follow-up (2026-09-09): 7 passed on macOS Desktop.
- Release Material Desktop and WebAssembly builds passed; Simple and Cupertino Desktop builds passed; standalone Release library builds zero warnings/errors.
- Documentation rules applied: no exact prerelease package versions in public migration guidance; shared `BaseTheme` usage linked to Uno Themes.

Open / not performed per source:

- "Publication, review-thread updates, merge/backport, and post-merge notification have not been performed." Merge, servicing/10.0 backport publication and a post-merge notification are described as release coordination steps "requiring explicit authorization".
- Not performed: Mobile/WinUI and Debug hot-reload runs; WebAssembly runtime execution (build-validated only).
- Recorded limitation: sample builds emit warnings (Material Desktop 100, Material WebAssembly 113, Simple/Cupertino Desktop 99 each) that match clean `origin/main`; "The repository-wide zero-warning sample requirement remains unmet on main".
- Preview deployment was blocked by Azure's staging-environment quota; Copilot setup failed on a missing `Uno.Toolkit.UITest.csproj` solution entry also present on `origin/main`.

---

## Topic: Uno Platform 7.0 groundwork (PR #1635)
- source: specs/uno7-groundwork/progress.md
- status: COMPLETED per source (every item under "Done" and "Done — mobile port" checked; CI on PR #1635 at `ceab87d8`: every job green). "Not verified", "Follow-ups" and "Blockers and risks" lists remain.

Background: Uno 7.0 removes the native iOS/UIKit and Android view-rendering layers, renames
`Uno.UI.Toolkit` to `Uno.UI.Extras`, turns `DependencyObject` into a class, and drops the native
style pipeline.

"Decisions" (labelled as such in this DOC-classified source; not promoted to decisions.md). The
first is party to a WARNING in INGEST-CONFLICTS.md and is quoted verbatim:

DATA_p5Vn8dYe_START
**Target frameworks: keep `net10.0-android` and `net10.0-ios`** on every library, alongside
`net10.0` and `net10.0-windows10.0.19041`, matching Uno.Themes 9.0. Skia Android and Skia iOS
are first-class. `net10.0-maccatalyst` is gone.
DATA_p5Vn8dYe_END

- The mobile builds behave like the plain Skia build. Native-renderer-era code is deleted and the plain path becomes what the mobile targets compile. "A native-only behavior survives only as a justified OS-level exception, and each one is listed".
- `ExtendedSplashScreen` on Skia Android and Skia iOS uses the Skia (`.cross.cs`) implementation; `ExtendedSplashScreen.Init(Activity)` keeps its signature.
- Kept native-only exception: `ExtendedSplashScreen.Init(Activity)` still calls AndroidX `InstallSplashScreen` and keeps the pre-API-31 `ExtendedSplashScreenTheme`.
- From the review pass: "WinAppSDK is **not** discontinued here: the libraries still cross-target `net10.0-windows10.0.19041` via `tfm-common-winui.props` (gated by `Build_Windows`). Only the sample heads dropped their Windows TFM."

Completed:

- Dependencies: `Uno.Sdk.Private` and `Uno.WinUI.DevServer` to `7.0.0-dev.701`; `Uno.Themes` to `9.0.0-dev.15`.
- CI: .NET SDK pinned down to `10.0.101` to match `uno.check` 1.34.1; the `.NET` install cache keyed on `DotNetVersion`.
- `ShadowContainer` renders through `SKCanvasElement` on every Uno target, keeps `SKXamlCanvas` for WinAppSDK only; `SkiaSharp.Views.Uno.WinUI` reference removed.
- xmlns split; `IDependencyObjectStoreProvider` replaced by `Uno.UI.Helpers.MarkupHelper.SetParent`; commit messages carry `BREAKING CHANGE:` bodies.
- Mobile port slices: NavigationBar (XAML template is the only path; native renderers, `NativeFramePresenter`, `NativeNavigationBarPresenter`, native keys gone); TabBar and helpers; platform services (`ExtendedSplashScreen` Skia splash; `SafeArea` uses `Bounds`/`VisibleBounds` everywhere, the Android bounds-race guard stays); samples, build and CI (Hot Design and App MCP disabled in Debug heads; macOS/Catalyst plumbing gone).
- `DrawerControl.IsOpen` set off the UI thread is applied on the UI thread; iOS trim analyzer fixes; Markup projects build against C# Markup `7.0.0-dev.33`; incremental-loading tests fixed; hot-reload runtime tests fixed (three causes).
- Review pass on PR #1635: `toolkit` xmlns prefix renamed to `uuxc`; `contract7Present`/`contract8Present` inlined; `ExtendedSplashScreen` catches foreseeable IO/assembly-load failures explicitly; scroll-to-top waits use a tolerance.

Public API removals to announce (from the source): `NativeFramePresenter`, `NativeNavigationBarPresenter`;
resource keys `NativeDefaultToolkitFrame`, `NativeNavigationBarTemplate`,
`MaterialNativeNavigationBarTemplate`, `SimpleNativeNavigationBarTemplate` and the implicit native
`Frame` styles; `net10.0-maccatalyst`. Behavioral: `NavigationBar` on Android/iOS no longer renders a
native `Toolbar`/`UINavigationBar`.

Not verified per source:

- Skia iOS runtime tests; on Android the visual splash handoff and the DEBUG-only leak and bounds-transition tests.
- Exact-size runtime assertions fail at fractional scales (Windows display scale, Android density); "they would need a tolerance before a mobile runtime-test lane is added". Local Skia Android emulator run: 244 of 365 passed, all 121 failures attributed to layout rounding at 2.625 density.
- iOS app heads (need a Mac) and the WinAppSDK sample heads.
- "Hot-reload runtime tests" is listed under Not verified, while the Verified table in the same source reports 48 of 48 passed on Debug desktop (Windows) and a green CI hot-reload job (see INGEST-CONFLICTS.md, INFO).

Open risks per source ("Blockers and risks"): no SkiaSharp views built for Uno 7 (avoided);
no Hot Design / App MCP Uno 7 builds (disabled in Debug sample heads); mobile runtime tests are not
in CI (CI runs desktop and WASM only); `Uno.UI.RuntimeTests.Engine` 2.0.0-dev.79 retries failures
three times without reporting (run with `Attempts: 1` when validating); `Uno.Themes.WinUI.Markup`
9.0 still references `Uno.WinUI.Markup` 5.2 ("check at runtime"). Raising the .NET SDK requires
raising `uno.check` with it; "Tracked as its own item".

Follow-ups per source (not started):

- `uno#7393` is closed; the Material v1 bottom TabBar FAB workaround could return to its `RenderTransform` design after a visual check.
- The `NativeFrame` sample now only exercises `Frame` back-stack handling; rename it.
- `NavigationBar.Subtitle` is displayed nowhere since the Android renderer went.
- Dropping the Material v1 styles is agreed for this major but lands separately, tracked in unoplatform/uno.toolkit.ui#1643.

---

## Topic: SkeletonView (PR #1669)
- source: specs/skeleton/progress.md
- status: implementation COMPLETED through Phase 12 per source (all phase checklists checked; latest result 53/53 skeleton runtime tests on Material desktop). Open: a WinUI run, decisions C and D, non-blocking follow-ups.

End state described by the source (history that was later reversed is listed separately below):

- `SkeletonView` wraps real content and derives placeholders from the layout of its leaf elements while loading; no skeleton shapes are declared. `IsLoading` + `Source` (`ILoadable`). Shimmer via one code-built Storyboard.
- `Skeleton` static class attached properties in the end state: `Ignore`, `Shape` (`Auto`/`Rectangle`/`Circle`), `PlaceholderCount`.
- `Skeleton.PlaceholderCount` default is `0`; the nearest ancestor with a local value or a non-zero effective value applies (Style setters work, an explicit `0` vetoes); `SkeletonPresenter.DefaultPlaceholderCount` is `4` (public const). (Phase 10, decision A.)
- `SkeletonPresenter : SkeletonView` derives only from its own `ContentTemplate` (Phase 11).
- Empty lists inside a `SkeletonView` get stand-in rows when opted in with a `Skeleton.PlaceholderCount` (Phase 7); placeholder rows get `DataContext = null` (Phase 8).
- Only placeholder-covered elements are hidden while loading; ignored elements stay visible (Phase 6).
- Nested `SkeletonView` is a walk boundary; content/template swaps while loading regenerate; `Unloaded` restores; input/value controls are leaves; placeholders are clipped to clipping ancestors (Phases 9-10).
- Default shimmer brushes: palette B (translucent) chosen from five compared (Phase 12).
- No reflection: "Decision B resolved: the injection API is removed" (Phase 11). specs/lessons.md records the matching lesson.
- Docs: `doc/controls/SkeletonView.md`, `doc/controls-styles.md`, `progress-extensions.md` lists `SkeletonView`; `Theme/SkeletonView.cs` added to `Uno.Toolkit.WinUI.Markup`.

Superseded history (do not treat as current):

- `Skeleton.IsEnabled` and `Skeleton.PlaceholderTemplate` (and `SkeletonDefaultProgressTemplate`, `SkeletonInjectionTests`, the `logMissing` flag, the Markup csproj `NoWarn CS8602` workaround) were added in Phase 2 / Phase 9 and removed in Phase 11.
- `PlaceholderCount` metadata default `4` (Phases 2-9) was replaced by `0` in Phase 10.
- Phase 3 injection sample: removed at the user's request.
- Test totals moved 7, 13, 17, 19, 26, 28, 40, 58, then 53 after Phase 11.

Open per source:

- WinUI run: "not possible from this machine; still the gating item" (Phase 10). Phase 9 notes "Nothing has run off Skia desktop".
- "Decisions for the author" C (`Skeleton.Ignore`d elements are visible but not hit-testable while loading: "Intended?") is not recorded as resolved. Decision D (`TextBox` on Skia): Phase 10 makes input/value controls including `TextBox` leaves; the source does not explicitly mark D as resolved.
- Keyboard focus guard: not done, with reason; documented in troubleshooting instead (same gap as `LoadingView`).
- "PR still has no associated issue" (Phase 9).
- Not covered by tests: shimmer animation visuals; "No test asserts the default colors".
- Follow-ups (not blocking, not started per source): hot-path allocations while `LayoutUpdated` is hooked; a single shared shimmer transform; shared helpers for duplicated predicates; `ItemTemplateSelector`/`IElementFactory` receiving `null` items; logging/docs items; `TextLineHeightFactor` ignores explicit `TextBlock.LineHeight`; commit squash.

Notes for future work (from the source): headless runtime tests need both
`UNO_RUNTIME_TESTS_RUN_TESTS` and `UNO_RUNTIME_TESTS_OUTPUT_PATH`; placeholder regeneration is
triggered by `SizeChanged` of both the ContentPresenter and the overlay Canvas; "`LeakTest` is fully
`[Ignore]`d (#429), so no SkeletonView row was added there."

Related work outside this repo (per source): uno.extensions `SkeletonFeedViewStyle`
(`dev/sb/skeleton-feedview`), `doc/Learn/Mvux/FeedView.md`, fix `ccaa9aa4a` (uno.extensions#3269).

---

## Topic: Toolkit sample wrapper (PR #1654) and Uno 7.0.0-dev.2285 retarget
- source: specs/toolkit-wrapper/progress.md
- status: mostly COMPLETED per source (7 of 8 plan items checked; PR CI follow-up 4 of 4 checked; Azure build 236394 passed on `c3e2179c`). 2 unchecked items and 2 upstream issues remain.

Design: port the Uno Themes `ThemesSampleApp` secondary-AssemblyLoadContext host to
`samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`; host Material, Cupertino and
Simple guests with isolated Toolkit/theme assemblies and a shared Uno runtime; preserve standalone
heads; deploy the wrapper for PR previews and main pushes. "No package version changes or new
third-party dependencies are intended."

Completed:

- Host ported; wrapper included in solutions and CI build/deployment; Release desktop build and Release WASM publish with all guests; hosting smoke and relevant runtime tests run; desktop ALC reclamation failures resolved and verified with the unchanged strict smoke.
- ALC reclamation resolution: the wrapper clears the `Control._isEnabledChangedEventArgs` thread-static cache on its UI thread after teardown; Release desktop yields out of the teardown continuation and allows up to five collection/finalization passes before booting another guest. "No shipping Toolkit library was changed." The `DependencyObject._dpChangedEventArgsPool` workaround lives only in the wrapper's reflection cleanup layer ("Remove it when Uno clears the retained property on pool return").
- Final CI verification: strict Linux hosting smoke, all sample platform builds, packages, documentation checks and runtime tests passed (372 desktop runtime test cases, 48 hot-reload cases).
- Uno `7.0.0-dev.2285` retarget (2026-10-21): Uno.Sdk `7.0.0-dev.2285`, Uno.Themes `9.0.0-dev.56`; `Uno.WinUI.Lottie` package removed upstream (`LottieVisualSource` ships in `Uno.UI`); `!Uno.UI.Lottie` rule removed from `GuestSharedAssemblies.txt`. Verification: desktop Release solution build 0 errors with libraries warning-free; Material runtime suite 957 passed / 0 failed; Win32 Release hosting smoke passes with the known issue reported.

In progress / open (unchecked in source):

- "Obtain a warning-free full Release build (sample warnings remain)." Guest WASM builds emitted 103/102/102 warnings.
- "Once uno-private#2469 is fixed: empty `_knownRetainedGuests` and remove the `TODO(uno-private#2469)` code in `GuestAppLoader.cs` and `GuestHostingSmoke.cs` (revert `f5a04959` and `6e38489e`), and drop the exception from `README.md`."

Not fixed, upstream (per source):

- Hosted ProgressRing animations never load (`Uno.UI` resolves `embedded://uno.material.winui/...` with `Assembly.Load` from the default ALC). "Standalone heads are unaffected."
- A reloaded Cupertino guest's ALC is not reclaimed (uno-private#2469). The loader tolerates exactly one retained Cupertino ALC with a logged warning; the smoke adds `KNOWN-ISSUE uno-private#2469` to the RESULT line.

Standing limitation per source: "WASM collection remains diagnostic"; Release desktop collection is required.

---

## Topic: FlexPanel import progress log
- source: specs/flexpanel-import/progress.md
- status: P0, P1, P2, P3, P5 and the PR #1639 review pass COMPLETED per source; P4 and P6 NOT done.

This DOC tracks specs/flexpanel-import/spec.md. The spec's requirements, constraints and decisions
are in `requirements.md`, `constraints.md` and `decisions.md`. Where this log and the spec disagree,
the spec (higher precedence, and amended by R1-R6) is used; the three stale statements are recorded
as INFO in INGEST-CONFLICTS.md.

Completed (results as recorded):

- P1: 10 engine files into `src/Uno.Toolkit.UI/Layout/Yoga/` plus `README.md`, scoped `.editorconfig`, `THIRD-PARTY-NOTICES.md`. Release build 0 warnings, 0 errors on the Skia TFM.
- P2: 26 files into `src/Uno.Toolkit.RuntimeTests/Tests/Yoga/`, plus `YogaAssert.cs` and a `README.md`. 544 passed / 0 failed / 46 skipped on desktop/Skia in 6 seconds. Unfiltered Release run: 874 passed / 0 failed / 57 skipped.
- P3: adapter in `src/Uno.Toolkit.UI/Controls/FlexPanel/`; deviations from upstream recorded (`FlexPadding` to `Padding`; `Get/SetFlexMinWidth` accessor fix for an upstream bug; `PointScaleFactor` bound to `UseLayoutRounding`; scratch collections cleared at end of pass). Unfiltered Release run: 898 passed / 0 failed / 57 skipped. A real leak caught by tier-3 tests was fixed.
- P5 and P5b: gallery page, playground nested page, `doc/controls/FlexPanel.md`, `AutoLayoutControl.md` cross-link, `doc/toc.yml` entries, `doc/controls/walkthroughs/FlexPanel.howto.md`; `FlexPanel` added to the control index of `controls-styles.md`. The sample attribute uses `SourceSdk.UnoToolkit`; the gallery renders in the Material, Cupertino and Simple heads.
- Review pass, PR #1639 (2026-09-28): `Generated/mergedpages.xaml` restored to the Debug version; R1-R6 applied; XML docs on every `*Property` field (19); FlexPanel 34/34 runtime tests passed; Release desktop 0 warnings from the library, runtime tests or FlexPanel.

Not started / not done per source:

- P4, cross-platform validation: "untouched and deliberately out of scope here"; everything was verified on desktop/Skia only. Rounding matrix (spec risk 1) not run.
- P6, review: unchecked.
- Spec risk 3: the WASM profile of the 200-child stress toggle has not been run.
- WASM "is left to CI" (the checkout was pinned to desktop).
- Distribution: `platform.uno/llms.txt` carries no `uno.toolkit.ui` URL; "a change to a different repo and is not in this branch's scope".

Other recorded facts: the 46 skipped corpus tests are imported as
`[Ignore("Skipped in upstream Yoga (GTEST_SKIP)")]` and the source argues this does not violate the
AGENTS.md rule against `[Ignore]`. `Divider` and `DrawerControl` are named as controls in
`doc/toc.yml` still without a `*.howto.md`. `src/Uno.Toolkit.sln` did not load at that branch's base
(it listed the deleted `Uno.Toolkit.UITest` project, "fixed on `main`").

---

## Topic: Lessons (standing agent guidance)
- source: specs/lessons.md
- status: not applicable (standing guidance, newest first; not a work item). Kept as context; not promoted to requirements or decisions.

Each lesson, with the work item it came from and its "how to apply" rule in brief:

- Implicit styles (Fluent TabBar #1327, 2026-11-17): Uno applies the implicit style underneath an explicit one. "Do not set visual properties in the implicit style of a control that design-system styles derive from or sit beside." Test by walking the implicit style's `BasedOn` chain; run a detector on a known-bad case first.
- Judge a default style in the app it is for (Fluent TabBar #1327, 2026-11-17): render each role inside a realistic page and read the platform guidance for the role first.
- A design reference linked from an issue is a source (Fluent Chip #1328, 2026-11-16): read every link and attachment before auditing code.
- A `StaticResource` alias in a template is fixed at parse time (Fluent NavigationBar #1326, 2026-11-16): do not document a lightweight-styling key as overridable until a runtime test overrides it on a parent element and asserts the rendered result; use `ThemeResource` where an override must follow the element tree.
- No convention-by-reflection API without a consumer that needs it (SkeletonView #1669, 2026-10-27).
- A Release build rewrites `Generated/mergedpages.xaml` (FlexPanel review #1639, 2026-09-29): restore `Generated/` after any Release build; stage by explicit path.
- Fold a fix into an old commit against that commit's parent, never against `main` (FlexPanel review #1639, 2026-09-29).
- Enumerate thread-static roots before blaming native ALC lifetime (Toolkit sample wrapper #1654, 2026-09-29).
- Never name an `AppBarButton` template part `Content` unless it must show `Icon ?? Content` (Simple NavigationBar primary commands #1652, 2026-09-29); the toolkit ships its own `SimpleAppBarButtonStyle`.
- A headless runtime-test run needs `UNO_RUNTIME_TESTS_OUTPUT_PATH` in the environment as well as `UNO_RUNTIME_TESTS_RUN_TESTS` (MSTest 4 bump #1649, 2026-09-25).
- A killed hot-reload run leaves fixture edits on disk; check CI cache keys when a version pin "does not take effect" (Uno 7.0 retarget, 2026-09-17).
- A Skia mobile head did not run the mobile asset before Uno 7; now it does (Uno 7.0 retarget, 2026-09-17): start from what the plain build did; keep a native-only path only as a justified, listed OS-level exception.
- Verify with the command CI runs (Uno 7.0 retarget, 2026-09-08): `dotnet publish samples/<head>/<head>.csproj -c Release -f net10.0-desktop -p:TargetFrameworkOverride=desktop` for the sample jobs and the `Uno.Toolkit-packages.slnf` build for the Packages job; check for nested `global.json` files.
- Read the shipped package, not the source checkout (Uno 7.0 retarget, 2026-09-08).
- Compiling is not the same as working (Uno 7.0 retarget, 2026-09-08): launch the app before claiming a port works.
- Documentation ownership: no exact prerelease NuGet build in public migration guidance; link inherited `BaseTheme` behavior to Uno Themes.
- Compatibility test ownership: test Toolkit's inheritance of upstream token generation against the upstream theme with identical inputs; reuse existing visual-tree helpers.
- Never state a ratio, percentage or proportion you did not compute (AutoLayout vs FlexPanel comparison).
- Behavior lives in arithmetic, not in doc warnings or variable names (AutoLayout padding); "when the code contradicts the doc, the doc is the bug".
- Grep an unfamiliar base class before claiming what a type inherits (`FlexPanel : Panel` vs `AutoLayout : RelativePanel`).
- A platform-specific hide needs a platform-specific fix (`FlexPanel.LayoutDirection`, CS0114 vs CS0109). Note: specs/flexpanel-import/spec.md R2 later removed `LayoutDirection`.
- A new public attached property also goes through the C# Markup generator (`Skeleton.PlaceholderTemplate`; that property was later removed): build `src/library/Uno.Toolkit.WinUI.Markup` in Release before pushing; run markdownlint and cspell on `.md` changes; CI lints `specs/` too.
