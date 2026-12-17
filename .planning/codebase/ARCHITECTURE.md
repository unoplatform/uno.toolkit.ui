---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
<!-- refreshed: 2026-12-17 -->
# Architecture

**Analysis Date:** 2026-12-17

## System Overview

```text
Applications and sample heads (`samples/`)
    ├── Shared gallery (`samples/Uno.Toolkit.Samples/`)
    ├── Hosted tests (`src/Uno.Toolkit.RuntimeTests/`)
    └── Optional presentation packages
        ├── Themes and C# Markup (`src/library/`)
        └── Skia shadows (`src/Uno.Toolkit.Skia.WinUI/`)
                       ↓ depend on
Base controls and behaviors (`src/Uno.Toolkit.UI/`)
                       ↓ consume
Core contracts (`src/Uno.Toolkit/`) and WinUI/Uno XAML
```

Applications own windows, navigation and work. Toolkit libraries translate bindings and events into visual behavior. `src/Uno.Toolkit-packages.slnf` identifies library projects separately from the hosts in `src/Uno.Toolkit.sln`.

## Component Responsibilities

| Component | Responsibility | File |
|-----------|----------------|------|
| Core | Describe busy state without XAML | `src/Uno.Toolkit/ILoadable.cs` |
| Base UI | Compile the Uno.Toolkit.UI namespace into Uno.Toolkit.WinUI | `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` |
| Resources | Resolve the default style dictionary | `src/Uno.Toolkit.UI/ToolkitResources.cs` |
| Theme adapter | Supply combined styles to MaterialTheme | `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs` |
| C# Markup | Merge base resources through a builder | `src/library/Uno.Toolkit.WinUI.Markup/MarkupInit.cs` |
| Skia | Render shadows outside the base library | `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.Paint.cs` |
| Gallery | Discover sample metadata and navigate to pages | `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs` |
| Wrapper | Start and tear down one guest at a time | `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs` |

## Pattern Overview

**Overall:** Layered libraries with event-driven controls and replaceable XAML templates.

**Key Characteristics:**
- Separate state selection in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` from presenter behavior in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.xaml`.
- Extend framework elements through attached properties as in `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs`.
- Keep framework adaptation in `src/Uno.Toolkit.UI/Controls/FlexPanel/FlexPanel.cs`, outside the vendored engine described in `src/Uno.Toolkit.UI/Layout/Yoga/README.md`.

## Layers

**Contracts:** `src/Uno.Toolkit/Uno.Toolkit.csproj` targets .NET Standard 2.0. Its ILoadable contract lets non-UI code notify the UI without depending on controls.

**UI implementation:** `src/Uno.Toolkit.UI/Controls/` and `src/Uno.Toolkit.UI/Behaviors/` use core contracts and WinUI primitives. Consumers include apps and optional libraries like `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj`.

**Presentation and authoring:** `src/library/` specializes appearance and C# construction. `src/library/Uno.Toolkit.WinUI.Material.Markup/Uno.Toolkit.WinUI.Material.Markup.csproj` references both Material and base Markup, not the reverse.

**Hosts and tests:** The themed apps compile shared pages through `samples/Uno.Toolkit.Samples/Uno.Toolkit.Samples.projitems`. The non-packable `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` references the runtime engine and libraries for in-app verification.

## Data Flow

### Primary Request Path

A bound LoadingView source changes its busy state:

1. OnSourceChanged updates element data contexts and replaces the subscription (`src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs:164`).
2. BindIsExecuting invokes the callback for a supplied source, subscribes to IsExecutingChanged and returns an unsubscribe handle (`src/Uno.Toolkit.UI/Extensions/LoadableExtension.cs:14`).
3. OnApplyTemplate marks the control ready and evaluates state (`src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs:136`). UpdateVisualState skips pre-template and duplicate updates, selects Loading for busy or absent sources, and calls VisualStateManager (`src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs:171`).
4. Template setters change hit testing, opacity and progress activity (`src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.xaml:51`). Verify rendered output in `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs`.

### Resource Composition

1. `src/Uno.Toolkit.UI/xamlmerge-toolkit.props` collects control and behavior dictionaries. `src/xamlmerge.props` imports the merge task. `src/library/Uno.Toolkit.Material/xamlmerge-material.props` separates v1 and v2 inputs.
2. `src/Uno.Toolkit.UI/ToolkitResources.cs` resolves `src/Uno.Toolkit.UI/Generated/mergedpages.xaml` by assembly URI. The base `src/Uno.Toolkit.UI/Themes/Generic.xaml` is not the style registry.
3. `samples/Uno.Toolkit.Samples.Material/App.xaml` merges MaterialToolkitTheme after XamlControlsResources. `src/library/Uno.Toolkit.Material/Themes/MaterialToolkitStyles.xaml` layers Material base, Toolkit base, then Toolkit Material overrides.

**State Management:** LoadingView owns readiness, current state and a SerialDisposable per instance in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`. `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs` stores layout state per grid.

## Key Abstractions

- **Observable work:** `src/Uno.Toolkit/ILoadable.cs` pairs IsExecuting and IsExecutingChanged. `src/Uno.Toolkit.UI/Controls/LoadingView/CompositeLoadableSource.cs` combines sources.
- **Attached behavior:** `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs` pairs RegisterAttached with GetAuto and SetAuto. Loaded and Unloaded govern the LayoutUpdated subscription.
- **Theme adapter:** `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs` overrides DefaultStylesSource and forwards color and font overrides to the upstream base.

## Entry Points

- **Application setup:** merge ToolkitResources or call UseToolkit from `src/library/Uno.Toolkit.WinUI.Markup/MarkupInit.cs`. See `doc/getting-started.md`.
- **Sample launch:** OnLaunched in `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` creates a window and checks test mode before building a splash and shell. `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs` filters attributed pages by design and sets NavigationView.Content.
- **Runtime tests:** `samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs` selects runner mode. `build/workflow/scripts/linux-skia-runtime-tests.sh` sets test selection and the output path for unattended execution.
- **Guest hosting:** `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj` stages guest apps. `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAssemblyLoadContext.cs` defines their assembly loading boundary.

## Architectural Constraints

- **Threading:** BindIsExecuting calls back directly in `src/Uno.Toolkit.UI/Extensions/LoadableExtension.cs`. Keep UI changes on the UI thread. `src/Uno.Toolkit.UI/Helpers/DispatcherCompat.cs` checks thread access before scheduling.
- **Global state:** `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` exposes App.Instance because Application.Current can belong to the wrapper. `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs` uses a static weak attached dictionary for grid state.
- **Circular imports:** No circular project references detected among libraries in `src/Uno.Toolkit-packages.slnf`. Keep design dependencies above the base UI project.
- **Platforms:** `src/tfm-common-winui.props` selects plain .NET and optional mobile and Windows targets. Isolate OS integration as in `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs`.

## Anti-Patterns

### Editing the merged dictionary

**What happens:** A direct edit to `src/Uno.Toolkit.UI/Generated/mergedpages.xaml` bypasses the merge inputs.

**Why it is wrong:** Configurations regenerate the output differently, as documented in `specs/lessons.md`.

**Do this instead:** Edit a dictionary selected by `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`.

### Treating an attached behavior as a permanent subscription

**What happens:** Registering on every enable without teardown leaves handlers active beyond the intended lifetime.

**Why it is wrong:** Grids can disable Auto, unload or reload independently in `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs`.

**Do this instead:** Follow its subscription guard, disposal and reload recomputation. Exercise the lifecycle in `src/Uno.Toolkit.RuntimeTests/Tests/GridExtensionsTests.cs`.

## Error Handling

**Strategy:** Distinguish absent UI inputs from host failures.

- `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` warns if the source is still absent five seconds after template application instead of throwing during layout.
- `src/Uno.Toolkit.UI/Helpers/ResourceHelper.cs` returns null on lookup misses. Element lookup walks ancestors; application lookup is separate.
- `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs` defines GuestAppLoadException for user-facing failures with optional inner exceptions.

## Cross-Cutting Concerns

**Logging:** `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` configures debug providers and filters. `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` uses a type logger.

**Validation:** Guard attached-property targets before touching the tree, as in `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs`.

**Authentication:** Not applicable to the UI libraries in `src/Uno.Toolkit-packages.slnf`.

---

*Architecture analysis: 2026-12-17*
