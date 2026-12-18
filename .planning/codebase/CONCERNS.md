---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Codebase Concerns

**Analysis Date:** 2026-12-17

**Scope and method:** Full repo, static reading only (no build, no test run). `ref/Uno.Themes` is vendored source and is not audited. `bin/`, `obj/` and `Generated/` output are excluded. Every item cites the file it was read from. Items marked **Inference** are conclusions drawn from the code that were not confirmed by running anything; treat them as leads, not as confirmed bugs.

## Tech Debt

**Dead `#else` branches behind `IS_WINUI` (UWP lineage removed):**
- Issue: `src/Directory.Build.props` states "UWP has been dropped; all projects are WinUI" and every library/test project defines `IS_WINUI` (`src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj`, `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj`, `src/library/*/*.csproj`, `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj`). 160 `.cs` files still open with `#if IS_WINUI … #else using Windows.UI.Xaml… #endif` (109 in `src/Uno.Toolkit.UI`, 45 in `src/Uno.Toolkit.RuntimeTests`, 5 in `src/library`, 1 in `src/Uno.Toolkit.Skia.WinUI`). `IS_UWP` is referenced but defined nowhere: `src/Uno.Toolkit.RuntimeTests/Tests/ResponsiveExtensionsTests.cs:1,26`, `ResponsiveExtensionsReconnectTests.cs:1`, `ResponsiveExtensionsLeakTests.cs:1`.
- Files: example sites `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs:18-31`, `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs:19-29`, `src/Uno.Toolkit.RuntimeTests/Tests/DrawerTests.cs:11-27`
- Impact: The `#else` half never compiles, so it rots silently and doubles the using-block of most files.
- Fix approach: Do not add `#if IS_WINUI` to new files; write `Microsoft.UI.Xaml` usings directly. Remove the `#else` halves in a dedicated mechanical PR.

**Other always-true / always-false conditional blocks:**
- Issue: Compile-time switches whose value is fixed.
- Files:
  - `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs:180` — `#if HAS_UNO && !WINUI`; `WINUI` is not defined in any repo `.props`/`.csproj` (Inference: unless the Uno SDK defines it, this is equivalent to `#if HAS_UNO`).
  - `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.cs:303` — `#if HAS_UNO || true`, which makes the `#else` branch (`ItemsSourceView.IndexOf`) unreachable.
  - `src/Uno.Toolkit.UI/Behaviors/InputExtensions.cs:138` — `#if false` around a removed `EnterCommand` attached property.
  - `src/Uno.Toolkit.UI/Helpers/PrettyPrint.cs:7` — `#if true // shared between UWP vs WinUI`.
  - `src/Uno.Toolkit.UI/Controls/DrawerControl/DrawerControl.cs:2` — commented-out `//#define STORYBOARD_RETARGET_ISSUE` with three `#if !STORYBOARD_RETARGET_ISSUE` blocks still in the file.
  - `src/Uno.Toolkit.UI/Helpers/NullableAttributes.cs:5`, `src/Uno.Toolkit.UI/Helpers/LinkerAttributes.cs:7`, `src/Uno.Toolkit.UI/Extensions/TwoDExtensions.cs:42`, `src/Uno.Toolkit.UI/Controls/ZoomContentControl/ZoomContentControl.cs:611,637,826,851` — `NETSTANDARD2_0` / `!NETCOREAPP` / `NETCOREAPP` checks in projects that only target `net10.0*` (`src/tfm-common-winui.props`).
  - `samples/Uno.Toolkit.Samples/Shell.xaml.cs:45`, `src/Uno.Toolkit.RuntimeTests/Tests/SanityTest.cs:41` — `#if DEBUG && false`.
- Impact: Readers cannot tell live code from dead code; `SafeArea.cs` carries 14 `#if`/`#elif` directives.
- Fix approach: Delete the dead halves when touching each file. Never add `#if true`/`#if false`.

**File-local `#define` workarounds pinned to upstream issues:**
- Issue: Behavior is switched by `#define` at the top of individual files, each tied to an external issue with no tracking in this repo.
- Files:
  - `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs:2,5` — `UNO14502_WORKAROUND` (unoplatform/uno#14502), `TOOLKIT1082_WORKAROUND` (#1082)
  - `src/Uno.Toolkit.UI/Controls/DrawerControl/DrawerControl.cs:3`, `src/Uno.Toolkit.UI/Controls/DrawerFlyout/DrawerFlyoutPresenter.cs:3` — `MANIPULATION_ABSOLUTE_COORD_ISSUE` (unoplatform/uno#6964)
  - `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs:3` — `VISIBLEBOUNDS_API_NOT_SUPPORTED`
  - `src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.cs:2` — `SYS_NAV_MGR_SUPPORTED`
  - `src/Uno.Toolkit.UI/Extensions/TwoDExtensions.cs:2` — `MISSING_POINT_ARITHMETICS`
- Impact: `UNO14502_WORKAROUND` adds a process-lifetime static list of hard references (see Fragile Areas). Each workaround stays until someone re-checks the upstream issue.
- Fix approach: When bumping `Uno.Sdk.Private` in `global.json`, re-test each linked issue and delete the workaround with its `#define`.

**"UNO WORKAROUND" comments duplicated across four NavigationBar templates:**
- Issue: The same template workarounds (literal animation durations instead of `StaticResource`, `IsHitTestVisible="False"` on a Rectangle, `IsTabStop="False"` on the overflow popup, ViewBox alignment) are copy-pasted.
- Files: `src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.xaml` (1563 lines), `src/library/Uno.Toolkit.Material/Styles/Controls/v2/NavigationBar.xaml` (1264), `src/library/Uno.Toolkit.Simple/Styles/Controls/NavigationBar.xaml` (1254), `src/library/Uno.Toolkit.Material/Styles/Controls/v1/NavigationBar.xaml`
- Impact: A template fix has to be applied in four places. `specs/lessons.md` ("Never name an `AppBarButton` template part `Content`…") records one bug that existed only in the Simple copy.
- Fix approach: When changing a NavigationBar template, grep the other three files for the same block and change them together. Add a runtime test per theme that exercises the changed part.

**Material v1 styles kept beside v2:**
- Issue: Two complete Material style sets ship.
- Files: `src/library/Uno.Toolkit.Material/Styles/Controls/v1/` (9 files, e.g. `Card.xaml` 1349 lines, `Chip.xaml` 1002 lines), `src/library/Uno.Toolkit.Material/Styles/Controls/v2/` (9 files, e.g. `Card.xaml` 1420 lines, `TabBar.xaml` 1342 lines)
- Impact: Material is the largest XAML body in the repo (9,734 lines under `src/library/Uno.Toolkit.Material` vs 4,218 under `src/Uno.Toolkit.UI`). v1 carries its own workaround comments (`v1/BottomTabBar.xaml:70,86,143,265`).
- Fix approach: Treat v1 as frozen; put new keys in v2 only. Removing v1 is a breaking change and needs explicit approval per `AGENTS.md` §6.

**Deprecated `TabBarItem` badge API that cannot be marked obsolete:**
- Issue: `BadgeVisibility` / `BadgeValue` are superseded by `InfoBadge` but the `[Obsolete]` attributes are commented out because the C# Markup generator rejects them (unoplatform/uno.csharpmarkup#741).
- Files: `src/Uno.Toolkit.UI/Controls/TabBar/TabBarItem.Properties.cs:31-58`
- Impact: Consumers get no deprecation signal; both badge paths stay supported.
- Fix approach: Re-enable `[Obsolete]` (non-error) once the generator issue is fixed, then build `src/library/Uno.Toolkit.WinUI.Markup` in Release to confirm.

**Null-forgiving operator on template parts:**
- Issue: `AGENTS.md` §1 asks to minimize `!`. Highest densities are in layout and drawer code.
- Files (counts are approximate, from a regex match on `x!.`/`x!;`/`x!)`): `src/Uno.Toolkit.UI/Controls/AutoLayout/AutoLayout.Layouting.Measure.cs` (about 8), `src/Uno.Toolkit.UI/Controls/DrawerControl/DrawerControl.cs:643-663` (about 5, with two `// TODO: Revise null suppressions.`), `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs` (about 5)
- Impact: **Inference:** `DrawerControl.TranslateOffset` and `ResetOtherAxisTranslateOffset` dereference `_drawerContentPresenterTransform!`, which is assigned in the template path; a call before `OnApplyTemplate` throws `NullReferenceException`.
- Fix approach: Replace `!` with an early return guard on the template part.

**Suppressions:**
- Repo-wide `NoWarn` in `src/Directory.Build.props:27-38`: `NU5048`, `Uno0001` (Uno type or member not implemented), `CS8305`, `CA1859`, `CA1416` (platform compatibility, with a `TODO` pointing at xamarin-macios#16513), `NU1903;NU1902` (see Security Considerations).
- `Directory.Build.targets:3` — `NU1507`; `samples/Directory.Build.props:14` — `NU1507;NETSDK1201;PRI257`; `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj:38` — `NU1605` (package downgrade).
- `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj:16` — `WarningsNotAsErrors` for `UXAML0007` (unoplatform/uno.ui.runtimetests.engine#227).
- Unbalanced `#pragma warning disable` (the file contains no matching `restore`, so the suppression runs to end of file):
  - `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs:522,524` — `CA1822` disabled on two consecutive directives around one property; the file has no `#pragma warning restore`.
  - `src/Uno.Toolkit.UI/Behaviors/TabBarSelectorBehavior.Properties.cs:45,53,55` — `CA1859` disabled twice, restored once (line 55).
  - `src/Uno.Toolkit.RuntimeTests/Tests/MaterialToolkitResourcesTests.cs:12` — `CS0618` disabled file-wide with no `restore`; the comment at line 11 gives the reason (tests cover deprecated dictionaries on purpose).
- `CA1859` is disabled both globally (`src/Directory.Build.props:33`) and locally (`TabBarSelectorBehavior.Properties.cs:45,53`); the local pragmas are redundant.
- Fix approach: Pair every `disable` with a `restore` and a reason comment. Do not add to `<NoWarn>` in `src/Directory.Build.props` (`AGENTS.md` §4).

**Unreferenced central package versions:**
- Issue: `src/Directory.Packages.props` pins packages that no project, script or pipeline file references: `NUnit` 3.14.0, `NUnit3TestAdapter` 4.2.0, `NunitXml.TestLogger` 3.0.131, `Microsoft.NET.Test.Sdk` 17.4.1, `Newtonsoft.Json` 13.0.1, `Uno.UITest` / `.Helpers` / `.Selenium` / `.Xamarin` 1.1.0-dev.82, `Xamarin.UITest` 4.4.0, `Uno.SourceGenerationTasks` 4.2.0, `Uno.Themes.WinUI`. (The only `NUnit` hits outside that file are the `testResultsFormat: 'NUnit'` lines in `build/workflow/stage-runtime-tests*.yml`.)
- Files: `src/Directory.Packages.props`, plus UI-test leftovers `build/workflow/scripts/local-ios-uitest-run.sh`, `USE_UITESTS` in `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj:48`, `samples/Uno.Toolkit.Samples.Simple/App.xaml.cs:88`, `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs:83`
- Impact: Stale entries suggest a UI-test project that does not exist in `src/Uno.Toolkit.sln`'s project set (`find` shows no UITest `.csproj`).
- Fix approach: Delete the unused `PackageVersion` lines and the `USE_UITESTS` remnants together.

**Contributor docs point at files that do not exist:**
- Issue: `AGENTS.md` ("Code Style Guidelines") links `src/.editorconfig`, which does not exist. The actual files are `.editorconfig` at the repo root, `samples/.editorconfig`, and two Yoga-local `.editorconfig` files. `AGENTS.md` §5 also says the whole `Tests/HotReload` folder is wrapped in `#if DEBUG`; two files there are not (see Fragile Areas, Hot-reload tests).
- Files: `AGENTS.md`, `.editorconfig`
- Impact: Agents following the doc look in the wrong place for style rules.
- Fix approach: Use the root `.editorconfig`; correct the link in `AGENTS.md`.

**Build workarounds in MSBuild:**
- Files: `src/Directory.Build.targets:5-20` (`_WorkaroundBuildFlakiness`, unoplatform/uno#13167, a `.uprimarker` race), `src/winappsdk-workaround.targets` (PRI/XBF exclusion, imported by 8 projects), `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj` (`RunAOTCompilation=false` on Android "to work around Mono AOT cross-compiler crash on CI"), `samples/Directory.Build.props` (`UnoDisableHotDesign`, `UnoDisableMCPSupport` because those packages have no Uno 7 build), `src/Directory.Build.props` (`UnoDisableHotDesign`, to avoid an NU1108 package cycle)
- Impact: Each hooks a private SDK target (`_UnoGeneratePriMarker`, `GetMrtPackagingOutputs`); an SDK rename silently disables the workaround.
- Fix approach: Re-validate on each `Uno.Sdk.Private` bump.

**ThemeWrapper sample reaches into Uno internals by reflection:**
- Issue: The wrapper host clears Uno private statics to let guest `AssemblyLoadContext`s unload.
- Files: `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.Sweeps.cs:121-165` (`DependencyObject._dpChangedEventArgsPool`, `Control._isEnabledChangedEventArgs`, both marked `TODO: Remove…`), `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs:77-82` (`_knownRetainedGuests` tolerates one never-collected Cupertino guest ALC, `TODO(uno-private#2469)`), `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestHostingSmoke.cs:28`
- Impact: Sample-only, but the CI "Hosting Smoke" job (`build/workflow/stage-build-desktop.yml`) depends on it. `specs/toolkit-wrapper/progress.md:22,235` still lists "warning-free full Release build" and the `#2469` cleanup as unchecked.
- Fix approach: Remove each sweep when the matching Uno fix ships; keep the bounded-failure path.

**Open plan items:**
- `specs/fluent-styles/progress.md:98-101` — Chip, TabBar, NavigationBar and final cross-control review unchecked.
- `specs/toolkit-wrapper/progress.md:22,235` — see above.

## Known Bugs

Items here are bugs the repo itself records (via an `[Ignore]` reason or an in-code comment). None were reproduced during this analysis.

**AutoLayout hug with counter alignment (#1203):**
- Symptoms: Not stated in code; the test is disabled "to be restored".
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs:854` (`When_Hug_With_CounterAlignment`)
- Trigger: `AutoLayout` with `PrimaryAxisAlignment = Center` and a hugging child, per the test body.
- Workaround: Not documented.

**Nested SafeArea apply count (#1467):**
- Symptoms: `[Ignore("Failing as of bump to net9. issue#1467")]`.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs:45` (`NestedSafeArea_ApplyCount`)
- Trigger: Nested `utu:SafeArea.Insets="VisibleBounds"` grids.
- Workaround: Not documented.

**ResponsiveExtension loaded through `XamlReader` is not initialized on Uno (unoplatform/uno#14620):**
- Symptoms: Dynamically loaded markup extensions are not initialized; the whole test class is ignored under `HAS_UNO`.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/ResponsiveExtensionsTests.cs:24-26`, `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs`
- Trigger: `XamlReader.Load` of XAML containing `{utu:Responsive …}`.
- Workaround: **Inference:** declare the extension in compiled XAML (the hot-reload and reconnect tests use compiled test pages such as `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/ResponsiveExtensionPage.xaml`).

**ItemsPanelRoot resolution timing (#1287):**
- Symptoms: `ItemsPanelRoot` is not available when expected; both controls hook the `ItemsPresenter`/panel `Loaded` event instead.
- Files: `src/Uno.Toolkit.UI/Controls/Chips/ChipGroup.cs:46-53`, `src/Uno.Toolkit.UI/Controls/TabBar/TabBarListPanel.cs:45`
- Trigger: Template application before the items panel is realized.
- Workaround: In place (the `Loaded` hook).

**LoadingView hot-reload test makes the sample app exit (#1480):**
- Symptoms: "Sample app auto-exits and test fails."
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/LoadingViewHRTest.cs:16-19`
- Trigger: Running the test in the secondary app.
- Workaround: Test is `[Ignore]`d.

**WASM runtime tests hang:**
- Symptoms: "WASM runtime tests are hanging, needs investigation".
- Files: `build/workflow/stage-runtime-tests.yml` (`RuntimeTests_Wasm`, `condition: false`), `build/workflow/scripts/wasm-runtime-tests.sh`
- Trigger: The CI Wasm runtime-test job.
- Workaround: Job disabled.

## Security Considerations

**NuGet vulnerability warnings suppressed for all of `src/`:**
- Risk: `NU1903` (high severity) and `NU1902` (moderate) are in `<NoWarn>`, so a newly vulnerable transitive dependency does not fail or warn the build. The recorded reason is `System.Private.Uri` 4.3.0 in a template project path that is not part of this repo.
- Files: `src/Directory.Build.props:36-38`
- Current mitigation: None in the build.
- Recommendations: Remove the suppression and see whether the advisory still reproduces; if it does, scope it to the affected project.

**Two package sources without source mapping:**
- Risk: `nuget.config` lists `nuget.org` and the `uno-dev` Azure DevOps feed with no `<packageSourceMapping>`; `NU1507` (the warning for exactly this) is suppressed in `Directory.Build.targets:3` and `samples/Directory.Build.props:14`. **Inference:** a package ID present on both feeds can resolve from either (dependency-confusion surface).
- Files: `nuget.config`, `Directory.Build.targets`, `samples/Directory.Build.props`
- Current mitigation: `<clear />` restricts sources to those two.
- Recommendations: Add `packageSourceMapping` (`Uno.*` → `uno-dev` + `nuget.org`, everything else → `nuget.org`) and drop the `NU1507` suppression.

**Dependency update automation:**
- Risk: The only update config is `.dependabot/config.yml` (legacy v1 format); there is no `.github/dependabot.yml`. **Inference:** GitHub-native Dependabot does not read the legacy location, so automated NuGet update PRs are not being produced from it. Uno packages are moved by the canary updater instead (`build/workflow/templates/canary-updater.yml`), which only runs on `canaries/*` branches.
- Files: `.dependabot/config.yml`, `build/workflow/templates/canary-updater.yml`
- Current mitigation: Manual bumps.
- Recommendations: Decide on one mechanism; delete `.dependabot/` if it is inert.

**ExtendedSplashScreen reads app manifests and file paths:**
- Risk: Low. `XDocument.Load` parses the app's own packaged/embedded manifest (not user input); path is built from `Assembly.GetName().CodeBase` (obsolete, `SYSLIB0044` suppressed).
- Files: `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs:315-410`
- Current mitigation: Input is the app package; failures fall back and log.
- Recommendations: Replace `CodeBase` with `AppContext.BaseDirectory` when next touching the file.

**Reflection over dependency properties by name:**
- Risk: Low; trimming correctness rather than security. Lookups are covered by `UnconditionalSuppressMessage` for `IL2070`/`IL2075`.
- Files: `src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs:207-255`, `src/Uno.Toolkit.UI/Helpers/VisualTreeHelperEx.cs:232-236`, `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs:385-395`, `src/Uno.Toolkit.UI/Helpers/WeakEventHelper.cs:99`
- Current mitigation: Callers handle a null result (per the suppression justifications).
- Recommendations: Per `specs/lessons.md` ("No convention-by-reflection API without a consumer that needs it"), do not add new by-name lookups.

**Secrets:** A filename search of tracked files (outside `ref/`) for `.env`, `.pem`, `.key`, `.p12`, `.pfx`, `.jks`, keystore, secret and credential patterns returns nothing. File contents were not scanned. `build/sign-package.ps1` exists (not read).

## Performance Bottlenecks

All items are **Inference** from reading code; nothing was profiled.

**LINQ allocations in measure/arrange:**
- Problem: Per-pass array and enumerator allocations in layout overrides.
- Files: `src/Uno.Toolkit.UI/Controls/TabBar/TabBarListPanel.cs:63,115` (`Children.Where(IsVisible).ToArray()` in both `MeasureOverride` and `ArrangeOverride`), `src/Uno.Toolkit.UI/Controls/AutoLayout/AutoLayout.Layouting.Measure.cs:97-99` (`Where().Select().Sum()`), `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs:326-329` (four `Max()` passes over the shadow list)
- Cause: Convenience LINQ in hot paths; `AGENTS.md` §2 flags this specifically for WASM.
- Improvement path: Replace with a single `for` loop over `Children`; measure before and after.

**Shadow cache key built by string concatenation:**
- Problem: `string.Join("; ", state.Shadows.Select(x => x.ToKey()))` runs to build the cache key.
- Files: `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.Paint.cs:110`, `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs`
- Cause: String keys for a `ConcurrentDictionary<string, CacheBucket>`.
- Improvement path: Use a value-type key if profiling shows it on the paint path.

**Linear scans over process-lifetime lists:**
- Problem: `ResponsiveExtension.GetAllInstancesFor` / `GetInstanceFor` scan the static `TrackedInstances` list with LINQ; `SweepDeadInstances` walks `HardSelfReferences` on every connect.
- Files: `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs:247-265,410-424`
- Cause: Static lists as the registry.
- Improvement path: Acceptable while counts stay small; revisit if pages use many responsive bindings.

## Fragile Areas

**`StatusBar` attached behavior holds static strong references:**
- Files: `src/Uno.Toolkit.UI/Behaviors/StatusBar.cs:36-41,105-146,241-252`
- Why fragile: `_frames` (`static HashSet<Frame>`) is only ever added to (line 143) and `frame.Navigated += OnFrameNavigated` is never detached. `_lastActivePage` (`static Page?`) is assigned at lines 131, 140, 162 and never cleared. `_pages` is written (lines 110, 116) but never read. `_colorValueChangedSubscription` is created once and never disposed. A page is removed from `_pages` only when both attached properties are cleared, not on `Unloaded`. **Inference:** every `Frame` that ever hosted a page using `utu:StatusBar.*` and the last such page stay rooted for the process lifetime; `AGENTS.md` §2 names static subscriptions in attached behaviors as the leak pattern to avoid.
- Safe modification: Follow the weak-handler pattern already used in `src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.cs:182-197` (`WeakEventHelper.CreateWeakHandler`) and add a leak test next to `src/Uno.Toolkit.RuntimeTests/Tests/NavigationBarLeakTests.cs`.
- Test coverage: `StatusBar` is exercised only by `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/StatusBarHrTest.cs` (Debug only) and incidentally in `SafeAreaTests.cs`. No teardown/leak test.

**`ResponsiveExtension` lifetime management:**
- Files: `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs:52-57,82-86,176-265,378-405`, `src/Uno.Toolkit.UI/Helpers/ResponsiveHelper.cs:139-175`, `src/Uno.Toolkit.UI/Helpers/WeakEventHelper.cs`
- Why fragile: On Uno, every instance adds itself to the static `HardSelfReferences` list in its constructor (`UNO14502_WORKAROUND`) and is removed only by host `Unloaded` or by `SweepDeadInstances` on the next connect. `TrackedInstances` is a `public static List<…>` (line 411) mutated at lines 133, 253 and 273; the file contains no `lock` statement, and external callers can mutate the list too. The static `ResponsiveHelper.WindowSizeChanged` event is subscribed weakly here but strongly in `src/Uno.Toolkit.UI/Controls/ResponsiveView/ResponsiveView.cs:54,61` (detached on `Unloaded` only).
- Safe modification: Keep the weak subscription and the sweep; run `ResponsiveExtensionsLeakTests`, `ResponsiveHelperLeakTests` and `ResponsiveExtensionsReconnectTests` (all `#if DEBUG`) after any change. See `specs/alc-weak-subscription-sweeps/recap.md`.
- Test coverage: The leak tests compile only in Debug; the main behavior class `ResponsiveExtensionsTests` is `[Ignore]`d under `HAS_UNO`.

**`SafeArea`:**
- Files: `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs` (946 lines, 14 `#if`/`#elif`)
- Why fragile: Static race-tracking state (`s_lastKnownBounds`, `s_lastKnownVisibleBounds`, `s_boundsTransitionPending`, lines 279-281) shared by all instances; platform split between compile-time (`VISIBLEBOUNDS_API_NOT_SUPPORTED`) and runtime (`OperatingSystem.IsAndroid()`, line 614) checks; Debug-only test hooks at lines 267-275.
- Safe modification: Read `specs/safearea-bounds-guard/recap.md` first. Prefer runtime OS checks over `#if __ANDROID__` (the comment at line 614 explains why: Skia Android heads must behave like the plain build).
- Test coverage: `SafeAreaTests.cs` has Android-only blocks (`#if __ANDROID__` at lines 306, 618) that no CI job executes (see Test Coverage Gaps).

**Drawer controls throw from template and loaded paths:**
- Files: `src/Uno.Toolkit.UI/Controls/DrawerFlyout/DrawerFlyoutPresenter.cs:83,88-89,130`, `src/Uno.Toolkit.UI/Controls/DrawerControl/DrawerControl.cs:722`, `src/Uno.Toolkit.UI/Controls/ZoomContentControl/ZoomContentControl.cs:147-148`, `src/Uno.Toolkit.UI/Controls/ResponsiveView/ResponsiveView.cs:45-46`
- Why fragile: `OnApplyTemplate` throws a bare `Exception` when a template part is missing or mistyped, and `DrawerFlyoutPresenter` throws when the template is applied a second time ("unexpected: Template is being re-applied.") or when no host popup is found in `Loaded`. `AGENTS.md` §8 asks for graceful degradation in template-application paths. `DrawerFlyoutPresenter.OnApplyTemplate` also subscribes `Loaded`, `_popup.Opened`, `_storyboard.Completed` and several manipulation events with lambdas and never detaches them (lines 105-147).
- Safe modification: Any custom `DrawerFlyoutPresenter` / `ZoomContentControl` / `ResponsiveView` template must keep the named parts and types. Do not re-template at runtime.
- Test coverage: `DrawerFlyoutTests.cs` (3 tests, with `#if !HAS_UNO` blocks at lines 59, 85, 113, 157 for unoplatform/uno#14372); no test for a missing template part.

**`ShadowContainer` / SkiaSharp version bridging:**
- Files: `src/Uno.Toolkit.Skia.WinUI/SkiaCompat.cs`, `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs`, `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.Paint.cs`, `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj`
- Why fragile: `SkiaCompat` picks between SkiaSharp 2 and 3 at runtime via the assembly version and an `[UnsafeAccessor]` binding by method name (`CreateBlur`). Windows uses a different canvas type (`#if WINDOWS` at `ShadowContainer.cs:11,288,363`, `ShadowContainer.Paint.cs:10,45`) and needs `UnoEnableSkiaOnWinAppSdk`. `specs/lessons.md` ("Compiling is not the same as working") records a startup `FileNotFoundException` from a Skia package mismatch.
- Safe modification: After any SkiaSharp or Uno bump, launch a sample head and run `ShadowContainerTests` / `ShadowContainerReloadTests`; a clean build is not evidence.
- Test coverage: The `WINDOWS_WINUI` branches of `ShadowContainerTests.cs:105,203` are not run by any CI job.

**Hot-reload tests:**
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/*.cs`, `build/workflow/stage-runtime-tests-hotreload.yml`, `src/Uno.Toolkit.RuntimeTests/Helpers/HotReloadTestHelper.cs`
- Why fragile: (1) The CI job selects tests with the name filter `_HotReload`; a hot-reload test whose method or class name lacks that substring is never run (`LoadingViewHrTest.HR_keeps_Loaded_state_by_preserving_Source` is one, and is also `[Ignore]`d). (2) Tests rewrite source files on disk; an interrupted run leaves fixtures edited (`specs/lessons.md`, "A hot-reload run that is killed leaves its fixture edits on disk"). (3) Paths are repo-relative. (4) `AGENTS.md` says the whole folder is wrapped in `#if DEBUG`, but `LoadingViewHRTest.cs` and `HotReloadTarget.cs` have no such guard (the other 13 files do).
- Safe modification: Name every new HR test method `…_HotReload`. After a killed run, check `git status src/Uno.Toolkit.RuntimeTests/Tests` before building.
- Test coverage: Debug desktop only.

**`Generated/mergedpages.xaml` is tracked and build-rewritten:**
- Files: `src/Uno.Toolkit.UI/Generated/mergedpages.xaml` (tracked in git), `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`
- Why fragile: A Release build rewrites the tracked Debug version (`specs/lessons.md`, "A Release build rewrites `Generated/mergedpages.xaml`").
- Safe modification: After a Release build, restore `src/Uno.Toolkit.UI/Generated/` before staging; stage by explicit path.
- Test coverage: Not applicable.

**Vendored Yoga layout engine:**
- Files: `src/Uno.Toolkit.UI/Layout/Yoga/` (`YogaAlgorithm.cs` is 2208 lines, the largest non-test source file), `src/Uno.Toolkit.UI/Layout/Yoga/.editorconfig`, `THIRD-PARTY-NOTICES.md`, `src/Uno.Toolkit.UI/Controls/FlexPanel/FlexPanel.cs` (676 lines)
- Why fragile: A C# port of upstream C++ with its own style rules; `AlgorithmUtils.cs:73` notes an upstream TODO (justify-content: stretch).
- Safe modification: Keep changes minimal and mirrored against upstream; the ported suite in `src/Uno.Toolkit.RuntimeTests/Tests/Yoga/` (590 test methods) is the regression net.
- Test coverage: 46 Yoga tests carry `[Ignore("Skipped in upstream Yoga (GTEST_SKIP)")]`, mirroring upstream skips.

**Large single-file controls:**
- Files: `src/Uno.Toolkit.UI/Controls/ZoomContentControl/ZoomContentControl.cs` (952 lines), `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs` (946), `src/Uno.Toolkit.UI/Controls/DrawerControl/DrawerControl.cs` (888), `src/Uno.Toolkit.UI/Controls/SkeletonView/SkeletonView.cs` (772), `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.cs` (690), `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs` (745)
- Why fragile: Layout, input, state and platform branches live in one type.
- Safe modification: Follow the existing partial-file split (`*.Properties.cs`, `*.Events.cs`) when adding members rather than growing the main file.
- Test coverage: Varies; see Test Coverage Gaps for `ZoomContentControl`.

**Async rule breaches (`AGENTS.md` §10):**
- Files:
  - `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs:123` — `public async void CleanupIfNeeded()` is not an event handler. Its body is wrapped in `try/catch`. It dispatches cleanup with `Task.Run` (line 145).
  - `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.IncrementalLoading.cs:144-185` — `async void OnEffectiveViewportChanged` (a legitimate event handler) wraps only the `LoadMoreItemsAsync` call in `try/catch`; the code before it includes `_ => throw new InvalidOperationException(...)` at line 157, outside any handler.
  - `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs:148-163` — `_ = WarnIfSourceNeverSetAsync();` is fire-and-forget with no `try/catch` in the called method (body is a `Task.Delay` and a log call).
  - Bare `catch` blocks: `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs:296,402` (both fall back or log at Trace).
  - Samples: `samples/Uno.Toolkit.Samples/Content/Controls/LoadingViewSample.xaml.cs:78` — `async void Execute` with `try/finally` and no `catch`; `samples/Uno.Toolkit.Samples/ViewModels/ViewModelBase.cs:68-96` — same shape (`try/finally`, no `catch`). Other sample `async void` sites are `samples/Uno.Toolkit.Samples/Content/Controls/SkeletonViewSamplePage.xaml.cs:115` and the four handlers in `samples/Uno.Toolkit.Samples.ThemeWrapper/MainPage.xaml.cs:60,109,128,142` (these carry `catch (Exception ex)` blocks).
- Why fragile: An exception escaping `async void` crashes the runtime, most visibly on WASM.
- Safe modification: Wrap the whole body of any `async void`; return `Task` from non-handlers.
- Test coverage: `ShadowsCache` has no reference in runtime tests.

**Blocking calls:** Not detected (`.Result` hits in `src/` are the `ResolvedLayout.Result` property, not `Task.Result`; no `.Wait()`, `GetAwaiter().GetResult()` or `Thread.Sleep` in `src/` or `samples/`).

## Scaling Limits

Not applicable — this is a UI controls library with no server or data-store component. The closest analogue is the WASM heap constraint described in `AGENTS.md` §2 (see Performance Bottlenecks).

## Dependencies at Risk

**Prerelease Uno stack pinned across the board:**
- Risk: The build depends on dev-channel packages: `Uno.Sdk.Private` 7.1.0-dev.478 (`global.json`), `Uno.WinUI.DevServer` 7.1.0-dev.478, `UnoThemesVersion` 9.1.0-dev.8, `UnoCSharpMarkupVersion` 7.1.0-dev.5, `Uno.UI.RuntimeTests.Engine` 3.0.0-dev.16, `Uno.XamlMerge.Task` 1.34.0-dev.3 (`src/Directory.Packages.props`); the WASM test runner defaults to 2.0.0-dev.42 (`build/workflow/scripts/wasm-runtime-tests.sh`). `nuget.config` lists an `uno-dev` Azure DevOps feed beside `nuget.org`.
- Impact: **Inference:** the `-dev` versions resolve from the `uno-dev` feed, so restore depends on that feed being reachable (which source serves which package was not checked). `UnoCSharpMarkupVersion` is hand-maintained ("the canary updater doesn't update this property") and must stay in step with Uno Themes' Markup packages. `UnoThemesVersion` is declared twice (`src/Directory.Packages.props`, `samples/Directory.Packages.props`).
- Migration plan: Move to stable versions when Uno 7.1 ships; define `UnoThemesVersion` once.

**Tooling packages not ready for Uno 7:**
- Risk: `Uno.UI.HotDesign` and `Uno.UI.App.Mcp` bind Uno 6 assemblies and are disabled in the sample heads (`samples/Directory.Build.props`); Hot Design is also disabled for libraries because it depends on the `Uno.Toolkit.WinUI` package (`src/Directory.Build.props`); `Uno.UI.RuntimeTests.Engine` still uses removed `skia`/`not_skia` XAML prefixes (`src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj:14-16`) and "still references old DOM-based WebAssembly runtime" (`samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj:31`).
- Impact: Hot Design and the app MCP tools are unavailable in the sample heads; one XAML warning is downgraded.
- Migration plan: Re-enable when Uno 7 builds of those packages exist.

**Old stable pins:**
- Risk: `FluentAssertions` 5.10.3 (test-only, several majors behind), `Xamarin.AndroidX.Core.SplashScreen` 1.0.1.14 (shipped dependency on Android, `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj`), `Microsoft.CodeAnalysis.NetAnalyzers` 9.0.0 while `AnalysisLevel=latest` and the TFM is `net10.0`, `Microsoft.SourceLink.GitHub` 1.0.0, `Uno.Core.Extensions.*` 5.0.0.
- Impact: **Inference:** analyzer rule set lags the SDK; no observed breakage.
- Migration plan: Bump test-only packages opportunistically; treat the AndroidX pin as a shipped-dependency change.

**Platform minimums and legacy constants:**
- Risk: `src/PlatformItemGroups.props` sets `SupportedOSPlatformVersion` 12.2 (iOS) and 21.0 (Android) and defines `XAMARIN`, `XAMARIN_IOS`, `XAMARIN_ANDROID`; `_IsNetCore` enumerates `net5.0`/`net6.0`/`net9.0`/`net10.0` by literal string.
- Impact: **Inference:** a move of `NetCurrent` (`src/tfms.props`) to a new TFM needs a manual edit here or the `netstd` platform-extension items stop being included.
- Migration plan: Derive `_IsNetCore` from `$(NetCurrent)`.

## Missing Critical Features

**No runtime-test execution on WASM, Android, iOS or Windows in CI:**
- Problem: `build/workflow/stage-runtime-tests.yml` runs runtime tests on Linux Skia desktop only (Material head, Release); the Wasm job is `condition: false`; `stage-build-ios.yml` and `stage-build-android.yml` build and publish binaries with no test step; no pipeline stage runs a `net10.0-windows10.0.19041` head. `AGENTS.md` calls WASM "a first-class platform".
- Blocks: Automated detection of platform-specific regressions (SafeArea insets on Android, splash screen on mobile, WinAppSDK `ShadowContainer` path, WASM memory behavior).

**No coverage measurement:** Not detected — there is no coverage tool or threshold in `build/workflow/` or the test project.

## Test Coverage Gaps

Counts: `src/Uno.Toolkit.RuntimeTests/Tests` contains 1067 `[TestMethod]` attributes, of which 590 are the ported Yoga suite.

**Disabled or skipped tests (conflicts with `AGENTS.md` §5 "Do not … `[Ignore]`" and "Never use `Assert.Inconclusive`"):**
- What's not tested:
  - `src/Uno.Toolkit.RuntimeTests/Tests/ZoomContentControlTest.cs:30-224` — the entire class (7 test methods) is inside `#if false`.
  - `src/Uno.Toolkit.RuntimeTests/Tests/LeakTest.cs:34` — class `[Ignore("#429 …")]`; this is the `LeakTest` that `AGENTS.md` §2 cites as the leak guard.
  - `src/Uno.Toolkit.RuntimeTests/Tests/ResponsiveExtensionsTests.cs:24-26` — class (8 test methods) ignored under `HAS_UNO`, i.e. on every Uno head.
  - `src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs:854` — `[Ignore("#1203 -- to be restored")]`.
  - `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs:45` — `[Ignore("Failing as of bump to net9. issue#1467")]`.
  - `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/LoadingViewHRTest.cs:19` — bare `[Ignore]` (#1480).
  - `src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs:259-263` — `Assert.Inconclusive("This test is not valid on Wasm")` in `When_AbsolutePosition_WithPadding`.
  - 46 `[Ignore("Skipped in upstream Yoga (GTEST_SKIP)")]` in `src/Uno.Toolkit.RuntimeTests/Tests/Yoga/` (upstream parity, lower concern).
- Files: as listed
- Risk: `ZoomContentControl` pan/zoom behavior is guarded only by `ZoomContentControlAdditionalMarginTests.cs` (2 tests) and `ZoomContentControlAutomationPeerTests.cs`; a general leak regression has no active generic guard.
- Priority: High for `ZoomContentControlTest` and `LeakTest`; Medium for the rest.

**Tests that compile but no CI job runs:**
- What's not tested: Blocks gated on `__ANDROID__` (`SafeAreaTests.cs:306,618`), `__ANDROID__ || __IOS__` (`ExtendedSplashScreenTests.cs:44`), `WINDOWS_WINUI` (`ShadowContainerTests.cs:105,203`), `!HAS_UNO` (`DrawerFlyoutTests.cs:59,85,113,157`), plus `ResponsiveExtensionsTests` (comment at line 28: "currently only running on WINUI_DESKTOP").
- Files: as listed, with `build/workflow/stage-runtime-tests.yml`
- Risk: These assertions only run when a developer launches that head manually.
- Priority: Medium.

**Five leak-test files compile only in Debug; CI's main run is Release:**
- What's not tested: `NavigationBarLeakTests.cs`, `ResponsiveExtensionsLeakTests.cs`, `ResponsiveHelperLeakTests.cs`, `ExtendedSplashScreenLeakTests.cs`, `DependencyObjectExtensionsLeakTests.cs` are wrapped in `#if DEBUG` (they call `TestHook_*` members, e.g. `ExtendedSplashScreen.TestHook_HasInstance`, `ResponsiveExtension.TestHook_SweepDeadInstances`, which the library declares under `#if DEBUG`). The desktop runtime-test job consumes the `desktop-material` artifact, which `build/workflow/stage-build-desktop.yml:35` publishes with `-c Release`, so these five files are compiled out of that run. The only Debug job filters to `_HotReload`. `FlexPanelLeakTests.cs` and `FrameworkElementExtensionsLeakTests.cs` have no `#if DEBUG` gate and are not affected.
- Files: the five files above under `src/Uno.Toolkit.RuntimeTests/Tests/`, `build/workflow/stage-build-desktop.yml`, `build/workflow/stage-runtime-tests.yml`, `build/workflow/stage-runtime-tests-hotreload.yml`
- Risk: **Inference:** the Debug job's name filter also excludes them (none of their names were checked for the `_HotReload` substring beyond the class names), so these leak guards do not execute in CI at all. Verify by checking a CI results file for a `*LeakTests` entry.
- Priority: High.

**Types with no reference in runtime tests** (grep of `src/Uno.Toolkit.RuntimeTests`, excluding `Yoga/`):
- What's not tested:
  - `TabBarSelectorBehavior` — `src/Uno.Toolkit.UI/Behaviors/TabBarSelectorBehavior.cs`, `TabBarSelectorBehavior.Properties.cs`, `TabBarSelectorBehaviorState.cs`
  - `ProgressExtensions` — `src/Uno.Toolkit.UI/Behaviors/ProgressExtensions.cs`
  - `DrawerControlBehavior` — `src/Uno.Toolkit.UI/Behaviors/DrawerControlBehavior.cs`
  - `CompositeLoadableSource` — `src/Uno.Toolkit.UI/Controls/LoadingView/CompositeLoadableSource.cs`
  - `ShadowsCache` — `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs` (eviction rules at lines 20-24)
  - `ZoomLevelChanged` event / `ZoomLevelChangedEventArgs` — `src/Uno.Toolkit.UI/Controls/ZoomContentControl/`
- Files: as listed
- Risk: Selection sync between `TabBar` and a `Selector`, progress propagation, and cache eviction can regress unnoticed.
- Priority: Medium (`TabBarSelectorBehavior` High — it wires selection state between two controls).

**Thin coverage:**
- What's not tested: `DrawerControl` has one test file (`DrawerTests.cs`); `StatusBar` has only a Debug hot-reload test; `SelectorExtensionsTests.cs` and `ItemsRepeaterExtensionTests.cs` have 1 test method each in their main file.
- Files: `src/Uno.Toolkit.RuntimeTests/Tests/DrawerTests.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/StatusBarHrTest.cs`, `src/Uno.Toolkit.RuntimeTests/Tests/SelectorExtensionsTests.cs`
- Risk: Gesture, edge-swipe and open-direction logic in the 888-line `DrawerControl.cs` has little automated protection.
- Priority: Medium.

**Cupertino style library is not loaded by the runtime tests:**
- What's not tested: `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` references the base, Material, Simple, Markup and Skia projects but not `src/library/Uno.Toolkit.Cupertino/Uno.Toolkit.WinUI.Cupertino.csproj`; the only "Cupertino" hit in the tests is a comment (`TabBarDefaultStyleTests.cs:555`). CI runs tests in the Material head only.
- Files: `src/library/Uno.Toolkit.Cupertino/`, `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj`
- Risk: Cupertino template regressions surface only through manual sample runs. The same applies to anything that only shows in the Simple or Cupertino sample head, since CI never launches those heads for tests.
- Priority: Medium.

---

*Concerns audit: 2026-12-17*
