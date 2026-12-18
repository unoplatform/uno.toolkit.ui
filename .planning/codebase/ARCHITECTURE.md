---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
<!-- refreshed: 2026-12-17 -->
# Architecture

**Analysis Date:** 2026-12-17

## System Overview

```text
┌──────────────────────────────────────────────────────────────────────────────────────┐
│                       Hosts (runnable apps, not shipped)                             │
├───────────────────────┬──────────────────────────────┬───────────────────────────────┤
│ Theme sample heads    │ Shared sample UI (.shproj)   │ Wrapper host (ALC guest host) │
│ `samples/Uno.Toolkit. │ `samples/Uno.Toolkit.Samples`│ `samples/Uno.Toolkit.Samples. │
│  Samples.{Material,   │  Shell, sample pages,        │  ThemeWrapper`                │
│  Cupertino,Simple}`   │  RuntimeTestRunner page      │  loads the 3 heads in-process │
└──────────┬────────────┴──────────────┬───────────────┴───────────────┬───────────────┘
           │ ProjectReference          │ imported .projitems           │ loads head bins
           ▼                           ▼                               ▼ (no assembly ref)
┌──────────────────────────────────────────────────────────────────────────────────────┐
│  Runtime tests (MSTest, hosted inside the heads)                                     │
│  `src/Uno.Toolkit.RuntimeTests`                                                      │
└──────────┬───────────────────────────────────────────────────────────────────────────┘
           ▼
┌──────────────────────────────────────────────────────────────────────────────────────┐
│                 Design-system and add-on libraries (NuGet packages)                  │
├──────────────────┬──────────────────┬─────────────────┬──────────────┬───────────────┤
│ Material styles  │ Cupertino styles │ Simple styles   │ C# Markup    │ Skia shadows  │
│ `src/library/    │ `src/library/    │ `src/library/   │ `src/library/│ `src/Uno.     │
│  Uno.Toolkit.    │  Uno.Toolkit.    │  Uno.Toolkit.   │  Uno.Toolkit.│  Toolkit.Skia.│
│  Material`       │  Cupertino`      │  Simple`        │  WinUI.      │  WinUI`       │
│                  │                  │                 │  [Material.] │               │
│                  │                  │                 │  Markup`     │               │
└────────┬─────────┴────────┬─────────┴────────┬────────┴──────┬───────┴───────┬───────┘
         │                  │                  │               │               │
         ▼                  ▼                  ▼               ▼               ▼
┌──────────────────────────────────────────────────────────────────────────────────────┐
│  Base controls library — assembly `Uno.Toolkit.WinUI`, namespace `Uno.Toolkit.UI`    │
│  `src/Uno.Toolkit.UI`                                                                │
│  Controls/ · Behaviors/ · Markup/ · Helpers/ · Extensions/ · Layout/Yoga (vendored)  │
└──────────┬───────────────────────────────────────────────────────────────────────────┘
           ▼
┌──────────────────────────────────────────────────────────────────────────────────────┐
│  Core primitives — assembly `Uno.Toolkit` (netstandard2.0, no UI dependency)         │
│  `src/Uno.Toolkit` (`ILoadable`)                                                     │
└──────────────────────────────────────────────────────────────────────────────────────┘
           ▼
   External: Uno Platform / WinUI (`Uno.Sdk.Private`, pinned in `global.json`),
   Uno.Themes packages (`Uno.Material.WinUI`, `Uno.Cupertino.WinUI`, `Uno.Simple.WinUI`)
```

## Component Responsibilities

| Component | Responsibility | File |
|-----------|----------------|------|
| `Uno.Toolkit` | UI-free primitives shared by every other project (`ILoadable`) | `src/Uno.Toolkit/Uno.Toolkit.csproj` |
| `Uno.Toolkit.WinUI` | All controls, attached behaviors, markup extensions, helpers and their default (Fluent-aligned) styles | `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` |
| `ToolkitResources` | `ResourceDictionary` entry point that loads the merged default styles | `src/Uno.Toolkit.UI/ToolkitResources.cs` |
| `Uno.Toolkit.WinUI.Material` | Material v1/v2 styles for toolkit controls; `MaterialToolkitTheme` entry point | `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs` |
| `Uno.Toolkit.WinUI.Simple` | Simple design-system styles; `SimpleToolkitTheme` entry point | `src/library/Uno.Toolkit.Simple/SimpleToolkitTheme.cs` |
| `Uno.Toolkit.WinUI.Cupertino` | Cupertino styles (TabBar + segmented controls); `CupertinoToolkitResources` entry point | `src/library/Uno.Toolkit.Cupertino/CupertinoToolkitResources.cs` |
| `Uno.Toolkit.WinUI.Markup` | C# Markup helpers: `UseToolkit()` and strongly-typed `ToolkitTheme.*.Resources` keys | `src/library/Uno.Toolkit.WinUI.Markup/MarkupInit.cs`, `src/library/Uno.Toolkit.WinUI.Markup/Theme/*.cs` |
| `Uno.Toolkit.WinUI.Material.Markup` | C# Markup `UseMaterialToolkit()` | `src/library/Uno.Toolkit.WinUI.Material.Markup/MarkupInit.cs` |
| `Uno.Toolkit.Skia.WinUI` | SkiaSharp-drawn `ShadowContainer` (separate package because of the SkiaSharp dependency) | `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs` |
| `Uno.Toolkit.RuntimeTests` | MSTest runtime tests + XAML test pages, executed inside a sample head | `src/Uno.Toolkit.RuntimeTests/Tests/` |
| Shared sample UI | Shell, sample pages, sample discovery, runtime-test runner page | `samples/Uno.Toolkit.Samples/Uno.Toolkit.Samples.projitems` |
| Theme sample heads | One runnable app per design system; each defines one `THEME_*` constant | `samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj` (and `.Cupertino`, `.Simple`) |
| Wrapper host | Hosts the three heads in collectible `AssemblyLoadContext`s (desktop + wasm only) | `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs` |
| Build graph | Central TFMs, platform item groups, XAML merge, packaging | `src/Directory.Build.props`, `src/tfm-common-winui.props`, `src/PlatformItemGroups.props`, `src/xamlmerge.props` |
| CI | Azure Pipelines stages: packages, sample builds, runtime tests, publish | `build/workflow/pipeline.yml` |

## Pattern Overview

**Overall:** Layered, multi-targeted WinUI/Uno control library. A lookless-control base layer ships default templates; optional design-system layers override those templates by resource key; sample heads and runtime tests sit on top as the only executables.

**Key Characteristics:**
- **Lookless controls.** Control logic (C#) and visuals (XAML `Style`/`ControlTemplate`) are separate. Controls set `DefaultStyleKey` and locate parts with `GetTemplateChild`; state is exposed through `DependencyProperty` and `VisualStateManager`.
- **Explicit resource opt-in, not `Themes/Generic.xaml`.** `src/Uno.Toolkit.UI/Themes/Generic.xaml` is intentionally empty. Apps receive styles by merging a resource entry-point class (`ToolkitResources`, `MaterialToolkitTheme`, `SimpleToolkitTheme`, `CupertinoToolkitResources`). The exception is `src/Uno.Toolkit.Skia.WinUI/Themes/Generic.xaml`, which holds the `ShadowContainer` style directly.
- **Build-time XAML merge.** Every `*.xaml` under `Controls/` and `Behaviors/` (base library) or `Styles/` (design-system libraries) is merged into a single `Generated/mergedpages*.xaml` by `Uno.XamlMerge.Task`. The resource entry-point classes point `Source` at that merged file.
- **Layered style override.** Design-system libraries redefine styles and lightweight-styling keys for the same controls; the last merged dictionary wins (`src/library/Uno.Toolkit.Material/Themes/MaterialToolkitStyles.xaml`).
- **Behaviors as static attached-property classes.** Cross-cutting features (`CommandExtensions`, `InputExtensions`, `ItemsRepeaterExtensions`, `StatusBar`, `SafeArea.Insets`) are static classes of attached DPs, not subclasses.
- **Single WinUI lineage, single source tree.** `FrameworkLineage` is fixed to `WinUI` in `src/Directory.Build.props`; every UI project defines `IS_WINUI`. All TFMs compile the same files; platform divergence is a file-level guard or a runtime `OperatingSystem.Is*()` check.
- **Tests run in-app.** No `dotnet test` entry point; `Uno.UI.RuntimeTests.Engine` executes tests inside a sample head.

## Layers

**Core primitives:**
- Purpose: Types that view-models may reference without taking a UI dependency.
- Location: `src/Uno.Toolkit/`
- Contains: `ILoadable` (`src/Uno.Toolkit/ILoadable.cs`)
- Depends on: nothing (`netstandard2.0`, `Microsoft.NET.Sdk`)
- Used by: `src/Uno.Toolkit.UI`, sample heads

**Base controls (`Uno.Toolkit.WinUI`):**
- Purpose: Controls, behaviors, markup extensions, helpers, default styles.
- Location: `src/Uno.Toolkit.UI/`
- Contains: `Controls/<Name>/` (control code + default-style XAML), `Behaviors/` (attached-property classes), `Markup/` (`MarkupExtension`s), `Helpers/` and `Extensions/` (mostly `internal` utilities), `Layout/Yoga/` (vendored flexbox engine backing `FlexPanel`)
- Depends on: `src/Uno.Toolkit`, `Uno.Core.Extensions.*` (logging, collections), Uno/WinUI via `Uno.Sdk.Private`; `Xamarin.AndroidX.Core.SplashScreen` on Android only
- Used by: every other project. `InternalsVisibleTo` in `src/Uno.Toolkit.UI/AssemblyInfo.cs` effectively grants internals to `Uno.Toolkit.Skia.WinUI`, `Uno.Toolkit.RuntimeTests` and the three sample heads (`MaterialSampleApp`, `CupertinoSampleApp`, `SimpleSampleApp`). The entries naming `Uno.Toolkit.UI.Material` / `.Cupertino` / `.Simple` do not match the design-system assembly names (`Uno.Toolkit.WinUI.Material` / `.Cupertino` / `.Simple`), so the style libraries consume public API only.

**Design-system style libraries:**
- Purpose: Restyle base controls for a design system; expose one resource entry point each.
- Location: `src/library/Uno.Toolkit.Material/`, `src/library/Uno.Toolkit.Simple/`, `src/library/Uno.Toolkit.Cupertino/`
- Contains: `Styles/Controls/**/*.xaml` (Material splits `v1/` and `v2/`), an entry-point class, optionally `Themes/<Name>ToolkitStyles.xaml` (Material, Simple), converters (Cupertino)
- Depends on: `src/Uno.Toolkit.UI` + the matching Uno.Themes package (`UnoFeatures` `Material` / `Cupertino`, or `PackageReference` `Uno.Simple.WinUI`)
- Used by: the matching sample head; `Uno.Toolkit.RuntimeTests` references Material and Simple

**C# Markup libraries:**
- Purpose: Fluent `ResourceDictionaryBuilder` initializers and typed resource keys for C# Markup users.
- Location: `src/library/Uno.Toolkit.WinUI.Markup/`, `src/library/Uno.Toolkit.WinUI.Material.Markup/`
- Contains: `MarkupInit.cs`; `Theme/<Control>.cs` nested static classes of `ThemeResourceKey<T>` / `[ResourceKeyDefinition]`
- Depends on: `src/Uno.Toolkit.UI` (and Material + base Markup for the Material variant), `UnoFeatures` `CSharpMarkup`
- Used by: external apps; `Uno.Toolkit.RuntimeTests` reads the keys by reflection (`src/Uno.Toolkit.RuntimeTests/Tests/MarkupThemeKeyTests.cs`)

**Skia add-on:**
- Purpose: Controls that draw with SkiaSharp.
- Location: `src/Uno.Toolkit.Skia.WinUI/`
- Contains: `Controls/Shadows/` (`ShadowContainer`, `Shadow`, `ShadowCollection`, `ShadowsCache`), `SkiaCompat.cs` (SkiaSharp 2/3 shim), `Themes/Generic.xaml`
- Depends on: `src/Uno.Toolkit.UI`, `UnoFeatures` `Skia`
- Used by: all three theme heads and `Uno.Toolkit.RuntimeTests`. Types live in namespace `Uno.Toolkit.UI` even though the assembly root namespace is `Uno.Toolkit.Skia.WinUI`.

**Runtime tests:**
- Purpose: Behavioral verification inside a live visual tree.
- Location: `src/Uno.Toolkit.RuntimeTests/`
- Contains: `Tests/*.cs`, `Tests/TestPages/*.xaml(.cs)`, `Tests/HotReload/*` (Debug only), `Tests/Yoga/*` (ported layout fixtures), `Helpers/`, `Extensions/`
- Depends on: base library, Material, Simple, Markup, Skia, `Uno.UI.RuntimeTests.Engine`, `MSTest.TestFramework`, `FluentAssertions`
- Used by: the three theme heads (compiled into each as a library reference)

**Samples:**
- Purpose: Gallery app per design system, runtime-test host, CI build target.
- Location: `samples/`
- Contains: shared project `samples/Uno.Toolkit.Samples/` (imported via `.projitems`), heads `samples/Uno.Toolkit.Samples.{Material,Cupertino,Simple}/`, wrapper `samples/Uno.Toolkit.Samples.ThemeWrapper/`
- Depends on: one design-system library + `Uno.Toolkit.Skia.WinUI` + `Uno.Toolkit.RuntimeTests` per head. The wrapper takes no assembly reference on heads or toolkit libraries (build-ordering references only, `ReferenceOutputAssembly="false"`).
- Used by: developers, CI

## Data Flow

### Primary Request Path — a consuming app gets a styled control

1. The app merges a resource entry point in `Application.Resources`, e.g. `<MaterialToolkitTheme xmlns="using:Uno.Toolkit.UI.Material" />` (`samples/Uno.Toolkit.Samples.Material/App.xaml:13`).
2. `MaterialToolkitTheme` (derives from Uno.Themes `MaterialTheme`) returns its `DefaultStylesSource` (`src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs:32`).
3. That XAML merges three layers, lowest to highest: Uno.Material base styles → toolkit base `ms-appx:///Uno.Toolkit.WinUI/Generated/mergedpages.xaml` → toolkit Material `ms-appx:///Uno.Toolkit.WinUI.Material/Generated/mergedpages.v2.xaml` (`src/library/Uno.Toolkit.Material/Themes/MaterialToolkitStyles.xaml:11-15`).
4. A control instance sets `DefaultStyleKey` in its constructor (e.g. `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs:134`) and resolves the implicit `Style TargetType="utu:..."` declared at the end of the control's XAML (e.g. `src/Uno.Toolkit.UI/Controls/Chips/ChipGroup.xaml:14`).
5. `OnApplyTemplate` binds template parts; DP-changed callbacks drive `VisualStateManager.GoToState`.

Apps that use only the base library merge `ToolkitResources`, whose constructor sets `Source` to the merged dictionary (`src/Uno.Toolkit.UI/ToolkitResources.cs:24`).

### Build-time XAML merge

1. A library csproj imports its merge config last (`src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` → `xamlmerge-toolkit.props`).
2. The config declares `XamlMergeInput` globs and the output file (`src/Uno.Toolkit.UI/xamlmerge-toolkit.props:7-8` → `Generated\mergedpages.xaml`). Material routes `Styles\Controls\v1\**` and `v2\**` into two outputs via `MergeFile` metadata (`src/library/Uno.Toolkit.Material/xamlmerge-material.props`).
3. `src/xamlmerge.props` references `Uno.XamlMerge.Task` and conditionally imports its targets for the outer (cross-targeting) build; the import path is keyed on `_Uno_XamlMerge_Task_Version` in that file, which is separate from the central version in `src/Directory.Packages.props`.
4. Debug builds emit a dictionary that references each source XAML by `ms-appx` URI (keeps Hot Reload working); Release builds emit truly merged XAML. Both land in `Generated/`.

### Sample app launch

1. Platform entry point builds the host and creates `App` (`samples/Uno.Toolkit.Samples.Material/Platforms/Desktop/Program.cs:11`).
2. `App.OnLaunched` creates the `Window` (`samples/Uno.Toolkit.Samples.Material/App.xaml.cs:22`).
3. Runtime-test mode check: `RuntimeTestModeDetector.IsRuntimeTestMode` inspects launch args for `--mode=rt` / `--runtime-tests[=path]` (`samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs:18`). When true, window content becomes `RuntimeTestRunner` and launch ends (`samples/Uno.Toolkit.Samples.Material/App.xaml.cs:30`).
4. Otherwise an `ExtendedSplashScreen` wraps the shell built by `BuildShell()` (`samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs:58`).
5. `GetSamples()` reflects over the executing assembly for types carrying `[SamplePage]`, filtered by the head's `THEME_*` constant (`samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs:218`), and populates the `NavigationView`.
6. Selecting an item instantiates the page with `Activator.CreateInstance` and sets `DataContext` to the `Sample` (`samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs:35`).

### Runtime test execution (headless)

1. CI exports `UNO_RUNTIME_TESTS_RUN_TESTS` and `UNO_RUNTIME_TESTS_OUTPUT_PATH`, then launches the built head with `--runtime-tests=<path>` under `xvfb-run` (`build/workflow/scripts/linux-skia-runtime-tests.sh:23`).
2. The head shows `RuntimeTestRunner`, whose only content is the engine's `UnitTestsControl` (`samples/Uno.Toolkit.Samples/Content/RuntimeTestRunner.xaml:22`).
3. The engine discovers `[TestClass]` types from `Uno.Toolkit.RuntimeTests`, runs them (UI-thread tests marked `[RunsOnUIThread]`), and writes the results file the script validates.

### Wrapper host (guest ALC) flow

1. `samples/Uno.Toolkit.Samples.ThemeWrapper/App.xaml.cs` shows `MainPage` with an app picker fed by `GuestAppCatalog.Apps`.
2. `GuestAppLoader` locates a head's binaries, loads them into a collectible `GuestAssemblyLoadContext`, boots the guest `Application` through a second `UnoPlatformHostBuilder`, and projects it into an `AlcContentHost`.
3. Assembly share-vs-isolate rules come from one data file, `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestSharedAssemblies.txt`, read both at runtime and by the wasm payload target in `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`.
4. Teardown clears content, restores the host binding-metadata provider, stops the guest run loop, unloads the ALC and runs sweeps (`GuestAppLoader.Sweeps.cs`).

**State Management:**
- Control state: `DependencyProperty` values + visual states. No MVVM framework inside the libraries.
- Busy/loading state: `ILoadable` (`IsExecuting` + `IsExecutingChanged`), adapted by `LoadableSource` / `CompositeLoadableSource` and consumed by `LoadingView`, `SkeletonView`, `ExtendedSplashScreen`.
- Responsive state: process-wide `ResponsiveHelper` (window-size source + `ResponsiveLayout` breakpoints) feeding `ResponsiveView` and `ResponsiveExtension`.
- Per-element behavior state: `ConditionalWeakTable` / `WeakAttachedDictionary` keyed by the element, or private attached DPs.
- Samples: `Sample` records as `DataContext`; static caches in `App` (`_samples`, `_nestedSampleMap`).

## Key Abstractions

**Control (lookless, split into partials):**
- Purpose: A reusable templated UI element.
- Examples: `src/Uno.Toolkit.UI/Controls/TabBar/TabBar.cs`, `src/Uno.Toolkit.UI/Controls/Chips/Chip.cs`, `src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.cs`
- Pattern: `public partial class X : <WinUI base>`; logic in `X.cs`, DPs in `X.Properties.cs` (or `X.Members.cs`), events in `X.Events.cs`, hot-reload state handler in `X.HotReload.cs`, default style in `X.xaml`, accessibility in `XAutomationPeer.cs`. Template part / visual state names are `private const string` and declared with `[TemplatePart]` / `[TemplateVisualState]`.

**Attached behavior ("Extensions"):**
- Purpose: Add behavior to existing WinUI controls without subclassing.
- Examples: `src/Uno.Toolkit.UI/Behaviors/CommandExtensions.cs`, `src/Uno.Toolkit.UI/Behaviors/InputExtensions.cs`, `src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.cs`, `src/Uno.Toolkit.UI/Behaviors/StatusBar.cs`
- Pattern: `public static class XExtensions` with `DependencyProperty.RegisterAttached` + `GetX`/`SetX`; the property getter carries `[DynamicDependency(nameof(GetX))]` for trimming (`src/Uno.Toolkit.UI/Behaviors/InputExtensions.cs:56`). The changed-callback subscribes to events on the target.

**Markup extension:**
- Purpose: XAML-time value providers.
- Examples: `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs`, `src/Uno.Toolkit.UI/Markup/AncestorBindingExtension.cs`, `src/Uno.Toolkit.UI/Markup/ItemsControlBindingExtension.cs`
- Pattern: `MarkupExtension` subclass; long-lived ones subscribe to global sources through `WeakEventHelper`.

**Resource entry point:**
- Purpose: The single type an app merges to obtain a library's styles.
- Examples: `src/Uno.Toolkit.UI/ToolkitResources.cs`, `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs`, `src/library/Uno.Toolkit.Simple/SimpleToolkitTheme.cs`, `src/library/Uno.Toolkit.Cupertino/CupertinoToolkitResources.cs`
- Pattern: Either a `ResourceDictionary` subclass whose constructor sets `Source` to `ms-appx:///<AssemblyName>/Generated/mergedpages*.xaml`, or a subclass of the Uno.Themes theme class overriding `DefaultStylesSource` with a layered `Themes/*ToolkitStyles.xaml`. `MaterialToolkitResources*` are `[Deprecated]` aliases kept for compatibility.

**Lightweight-styling keys:**
- Purpose: Per-control, per-state resource keys consumers override instead of re-templating.
- Examples: `ThemeDictionaries` at the top of `src/Uno.Toolkit.UI/Controls/Chips/Chip.xaml`; typed mirrors in `src/library/Uno.Toolkit.WinUI.Markup/Theme/Chip.cs`
- Pattern: `<Control><Part><Property><State>` key names (`ChipBackgroundPointerOver`), defined per theme dictionary (`Default`, `Light`, ...), referenced with `{ThemeResource}` from the template. Named styles follow `Default<Control>Style`, with an implicit `BasedOn` style after them.

**`ILoadable`:**
- Purpose: Decouple "is busy" from any view-model framework.
- Examples: `src/Uno.Toolkit/ILoadable.cs`, `src/Uno.Toolkit.UI/Controls/LoadingView/LoadableSource.cs`, `src/Uno.Toolkit.UI/Extensions/LoadableExtension.cs`
- Pattern: Interface in the core assembly; `BindIsExecuting(...)` returns an `IDisposable` subscription held in a `SerialDisposable`.

**Weak global subscription:**
- Purpose: Let elements listen to process-lifetime events without being rooted.
- Examples: `src/Uno.Toolkit.UI/Helpers/WeakEventHelper.cs`, used by `src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs` and `src/Uno.Toolkit.UI/Helpers/ResponsiveHelper.cs`
- Pattern: `WeakEventHelper.CreateWeakHandler(target, static (t, s, e) => ..., detach)`; the helper `Debug.Assert`s that both delegates are non-capturing.

**Sample page:**
- Purpose: Self-registering gallery page.
- Examples: `samples/Uno.Toolkit.Samples/Content/Controls/DividerSamplePage.xaml.cs`, `samples/Uno.Toolkit.Samples/Entities/SamplePageAttribute.cs`
- Pattern: `[SamplePage(SampleCategory.X, "Title", SourceSdk.Y, SupportedDesigns = new[] { Design.Material })]` on a `Page`; `SupportedDesigns` is `required`. Discovery is reflection, no registry to edit.

## Entry Points

**Library resource entry points (public API surface for consumers):**
- Location: `src/Uno.Toolkit.UI/ToolkitResources.cs`, `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs`, `src/library/Uno.Toolkit.Simple/SimpleToolkitTheme.cs`, `src/library/Uno.Toolkit.Cupertino/CupertinoToolkitResources.cs`, `src/library/Uno.Toolkit.WinUI.Markup/MarkupInit.cs`, `src/library/Uno.Toolkit.WinUI.Material.Markup/MarkupInit.cs`
- Triggers: Merged into `Application.Resources` by the consuming app (XAML or C# Markup `UseToolkit()` / `UseMaterialToolkit()`).
- Responsibilities: Load merged styles for the chosen design system.

**NuGet build entry points:**
- Location: `<project>/build/Package.targets`, packed as `buildTransitive\$(PackageId).targets` by `src/Directory.Build.props`
- Triggers: Consumer restore/build.
- Responsibilities: Add implicit `using` items (`Uno.Toolkit`, `Uno.Toolkit.UI`, `Uno.Toolkit.UI.Material`, ...).

**Sample head `App`:**
- Location: `samples/Uno.Toolkit.Samples.{Material,Cupertino,Simple}/App.xaml(.cs)` + shared partial `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs`
- Triggers: Platform `Program`/`Main` under each head's `Platforms/{Desktop,WebAssembly,Android,iOS}/`.
- Responsibilities: Merge the theme, optionally enter runtime-test mode, build the shell.

**Runtime-test mode:**
- Location: `samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs`, wired in `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` only
- Triggers: `--mode=rt`, `--runtime-tests[=path]`, or `UNO_RUNTIME_TESTS_RUN_TESTS` in launch arguments. The Cupertino and Simple heads reach the runner only through the `RuntimeTestRunner` sample page.
- Responsibilities: Replace window content with `RuntimeTestRunner`.

**Wrapper host:**
- Location: `samples/Uno.Toolkit.Samples.ThemeWrapper/Platforms/{Desktop,WebAssembly}/Program.cs`, `samples/Uno.Toolkit.Samples.ThemeWrapper/App.xaml.cs`
- Triggers: Manual launch / published static web app.
- Responsibilities: Host any of the three heads in a secondary ALC.

**Solutions / CI:**
- Location: `src/Uno.Toolkit.sln` (everything), `samples/Uno.Toolkit.Samples.sln` (samples-centric), `src/Uno.Toolkit-packages.slnf` (the 8 packable projects), `build/workflow/pipeline.yml`
- Triggers: IDE, `dotnet build`, Azure Pipelines.
- Responsibilities: `build/workflow/stage-build-packages.yml` builds the `.slnf` in Release with `GeneratePackageOnBuild=true`; other stages build heads and run runtime tests.

## Architectural Constraints

- **Threading:** UI-thread affinity throughout; controls and behaviors assume the dispatcher thread. Dispatcher access goes through `src/Uno.Toolkit.UI/Helpers/DispatcherCompat.cs`. No blocking waits (WASM is single-threaded). The wrapper host is the only place that owns extra threads (guest run loop on desktop).
- **Global state:** Process-wide statics exist and must stay leak-safe: `ResponsiveHelper` window-size source and `DefaultLayout` (`src/Uno.Toolkit.UI/Helpers/ResponsiveHelper.cs`); `ResponsiveExtension.TrackedInstances` and `HardSelfReferences` (`src/Uno.Toolkit.UI/Markup/ResponsiveExtension.cs`); `StatusBar` `_frames` / `_pages` (`src/Uno.Toolkit.UI/Behaviors/StatusBar.cs`); `SafeArea` `_instances` weak table (`src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs`); DP reflection cache (`src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs`); `ShadowContainer.Cache` (`src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs`). Because heads run inside collectible ALCs, any static that strongly references an element blocks ALC unload.
- **Circular imports:** None between projects; the reference graph is a DAG rooted at `src/Uno.Toolkit`. A package-level cycle is avoided on purpose: `UnoDisableHotDesign=true` in `src/Directory.Build.props` because `Uno.UI.HotDesign` depends on the published `Uno.Toolkit.WinUI`.
- **Assembly identity vs folder names:** Folder `src/Uno.Toolkit.UI` builds assembly `Uno.Toolkit.WinUI` with root namespace `Uno.Toolkit.UI`. `ms-appx:///` URIs and `InternalsVisibleTo` use the assembly name; `xmlns:utu="using:Uno.Toolkit.UI"` uses the namespace.
- **Multi-targeting must be behavior-equivalent:** Libraries target `net10.0` plus `-ios`, `-android`, `-windows10.0.19041` (`src/tfm-common-winui.props`). Rendering is Skia on every Uno head, so the `-android` / `-ios` builds must behave like `net10.0`. `__WASM__` is not defined in libraries; use `RuntimeInfoHelper.IsBrowser` / `OperatingSystem.Is*()`.
- **Warnings are errors:** `TreatWarningsAsErrors`, `Nullable=enable`, `AnalysisModePerformance=AllEnabledByDefault` for non-test projects (`src/Directory.Build.props`). Project classification is by name: `IsTestProject` / `IsSampleProject` / `IsMarkupProject` are `MSBuildProjectName.Contains(...)`.
- **Trimming / AOT:** Assemblies are marked `IsTrimmable`; attached-DP accessors need `[DynamicDependency]`; `UnoXamlResourcesTrimming` is on. Reflection-based lookups must be annotated.
- **Public API stability:** Everything `public` in the eight packable projects is NuGet surface. Prefer additive change; keep deprecated aliases (`MaterialToolkitResources*`).
- **Hot-reload tests are Debug-only:** `Tests/HotReload/` is wrapped in `#if DEBUG` and `Uno.WinUI.DevServer` is a Debug-only reference; source paths passed to `UpdateSourceFile` are relative to the repo layout.
- **Vendored code is read-only:** `src/Uno.Toolkit.UI/Layout/Yoga/` (line-port of Yoga, see its `README.md`) and `ref/Uno.Themes/` (sibling Uno.Themes repo content) are not edited by hand.

## Anti-Patterns

### Hand-editing `Generated/mergedpages*.xaml`

**What happens:** `src/Uno.Toolkit.UI/Generated/mergedpages.xaml` is tracked in git and looks like an editable dictionary; the tracked copy lists a subset of the control XAML files.
**Why it's wrong:** The file is rewritten by `Uno.XamlMerge.Task` on every build; edits vanish and the tracked copy is not a reliable inventory of styles.
**Do this instead:** Add or edit XAML under `src/Uno.Toolkit.UI/Controls/<Name>/` or `Behaviors/`; the `XamlMergeInput` globs in `src/Uno.Toolkit.UI/xamlmerge-toolkit.props` pick it up. Never add an explicit `<Page>` item for it.

### Putting default styles in `Themes/Generic.xaml`

**What happens:** WinUI convention places default control styles in `Themes/Generic.xaml`.
**Why it's wrong:** `src/Uno.Toolkit.UI/Themes/Generic.xaml` is deliberately empty; styles are delivered through the merged dictionary so design-system libraries can layer over them and apps opt in explicitly.
**Do this instead:** Put the style in the control's own `Controls/<Name>/<Name>.xaml` with a named `Default<Name>Style` plus an implicit `BasedOn` style (`src/Uno.Toolkit.UI/Controls/Chips/ChipGroup.xaml`).

### Strong subscriptions to global or static event sources

**What happens:** An element or markup extension subscribes to a process-lifetime event (window size, theme, static helper event) with a normal or capturing handler.
**Why it's wrong:** The source roots the element and its visual tree; on WASM memory never shrinks, and inside the wrapper host it prevents guest ALC unload. `LeakTest` and the `*LeakTests.cs` files exist to catch this.
**Do this instead:** Use `WeakEventHelper.CreateWeakHandler` with a `static` lambda (`src/Uno.Toolkit.UI/Helpers/WeakEventHelper.cs`), or scope the subscription to `Loaded`/`Unloaded` with a `SerialDisposable` (`src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`).

### Relying on a platform file suffix alone

**What happens:** A file is named `X.Android.cs` and assumed to compile only for Android.
**Why it's wrong:** `src/PlatformItemGroups.props` only re-includes suffix-matched files; nothing excludes non-matching suffixes, so the file compiles on every TFM.
**Do this instead:** Pair the suffix with a file-level guard, as `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs` does with `#if __ANDROID__`. Prefer runtime `OperatingSystem.IsAndroid()` checks for behavior that does not need platform APIs (`ExtendedSplashScreen.cross.cs`).

### Divergent per-head `App.xaml` / `App.xaml.cs` copies

**What happens:** Each head owns a near-identical `App.xaml` and `App.xaml.cs`. The copies differ in substance: only the Material head calls `RuntimeTestModeDetector`; the Cupertino head's `App.xaml` references a `CupertinoToolkitTheme` type while the Cupertino library declares only `CupertinoToolkitResources`.
**Why it's wrong:** Launch behavior differs silently between heads, and a fix applied to one head does not reach the others.
**Do this instead:** Put shared launch logic in the shared project as an `App` partial (as `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs` does) and keep head files limited to the theme entry point and `SamplePageLayout.ActiveDesign`. When a change must touch head files, apply it to all three.

### New `#else Windows.UI.Xaml` branches

**What happens:** Existing files open with `#if IS_WINUI ... #else using Windows.UI.Xaml ... #endif`.
**Why it's wrong:** `FrameworkLineage` is fixed to `WinUI` and every UI project defines `IS_WINUI`; the `#else` branch never compiles and only adds noise.
**Do this instead:** In new files, import `Microsoft.UI.Xaml.*` directly (as `src/library/Uno.Toolkit.Simple/SimpleToolkitTheme.cs` and `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs` do).

## Error Handling

**Strategy:** Graceful degradation in UI paths. Layout, template application and behavior callbacks log and fall back instead of throwing; exceptions are reserved for programmer errors at explicit API entry points.

**Patterns:**
- Null-tolerant template handling: `if (GetTemplateChild(Name) is Button b) { ... }` and detach-before-reattach in `OnApplyTemplate` (`src/Uno.Toolkit.UI/Controls/Chips/Chip.cs`).
- Log-and-continue for misconfiguration: `typeof(X).Log().LogWarning(...)` (`src/Uno.Toolkit.UI/Controls/SkeletonView/SkeletonPresenter.cs`, `src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs`).
- Fail-fast only in hosts: the sample `OnNavigationFailed` throws (`samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs`); the wrapper raises `GuestAppLoadException` with a user-presentable message and latches a `_faulted` flag (`samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs`).
- Build-time guards: MSBuild `<Error>` when guest wasm binaries or the share-rules file are missing (`samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`).

## Cross-Cutting Concerns

**Logging:** `Uno.Core.Extensions.Logging` — `typeof(T).Log()` returns an `ILogger`; a few classes cache it in a `static readonly ILogger _logger`. Gate computed messages with `IsEnabled` (`src/Uno.Toolkit.UI/Controls/SkeletonView/SkeletonView.ListStandIns.cs`). Hosts configure the factory in `App.InitializeLogging()` (Debug-only in theme heads, always-on in the wrapper).
**Validation:** DP coercion/changed callbacks and guard clauses at public entry points; no validation framework.
**Authentication:** Not applicable (UI library).
**Accessibility:** Custom `AutomationPeer` per interactive control (`*AutomationPeer.cs` beside the control), created in `OnCreateAutomationPeer`.
**Theming:** `ThemeDictionaries` + `{ThemeResource}` keys per control; `src/Uno.Toolkit.UI/Helpers/SystemThemeHelper.cs` for OS/app theme queries.
**Hot Reload:** `[assembly: ElementMetadataUpdateHandler]` state capture/restore in `*.HotReload.cs` partials (`LoadingView`, `SkeletonView`, `TabBar`); Debug XAML merge output keeps per-file dictionaries.
**Versioning / packaging:** Nerdbank.GitVersioning (`version.json`); central package versions in `src/Directory.Packages.props` and `samples/Directory.Packages.props`; package metadata in `src/Directory.UnoMetadata.targets`.

---

*Architecture analysis: 2026-12-17*
