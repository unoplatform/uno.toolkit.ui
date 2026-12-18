---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Coding Conventions

**Analysis Date:** 2026-12-17

Scope: `src/Uno.Toolkit.UI/` (assembly `Uno.Toolkit.WinUI`), `src/library/*`, `src/Uno.Toolkit/`, `src/Uno.Toolkit.RuntimeTests/`, `samples/`, `build/`. `ref/Uno.Themes` is vendored source and is not mapped. `src/Uno.Toolkit.UI/Layout/Yoga/` and `src/Uno.Toolkit.RuntimeTests/Tests/Yoga/` are vendored imports with their own `.editorconfig`; never hand-edit them (re-import with `build/scripts/import-yoga.py`). Never edit anything under `Generated/`.

`AGENTS.md` at the repo root is the authoritative rule set. This document records what the code does today and which form to copy where the code is mixed. Code samples below are indented with spaces; the real `.cs` / `.xaml` files use tabs.

## Naming Patterns

**Files:**

- One public type per file, file named after the type: `src/Uno.Toolkit.UI/Controls/Divider/Divider.cs`.
- One folder per control under `src/Uno.Toolkit.UI/Controls/<Name>/`, with the control's `.xaml` beside its `.cs` (`Controls/Divider/Divider.cs` + `Controls/Divider/Divider.xaml`).
- Split large controls into partial files with a role suffix:
  - `<Type>.Properties.cs` for dependency properties (15 files, e.g. `Controls/TabBar/TabBar.Properties.cs`, `Controls/SkeletonView/SkeletonView.Properties.cs`, `Controls/FlexPanel/FlexPanel.Properties.cs`). This is the default suffix for DPs.
  - `<Type>.Events.cs` (`Controls/TabBar/TabBar.Events.cs`, `Controls/ZoomContentControl/ZoomContentControl.Events.cs`).
  - `<Type>.HotReload.cs` for hot-reload support (`Controls/TabBar/TabBar.HotReload.cs`, `Controls/SkeletonView/SkeletonView.HotReload.cs`).
  - Feature suffixes for one concern: `Behaviors/ItemsRepeaterExtensions.IncrementalLoading.cs`, `Controls/SkeletonView/SkeletonView.ListStandIns.cs`.
  - Platform suffixes: `Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs`, `ExtendedSplashScreen.cross.cs`.
  - `Chip.Members.cs` / `ChipGroup.Members.cs` exist but `.Properties.cs` is the form to copy.
- Automation peers: `<Control>AutomationPeer.cs` beside the control (`Controls/TabBar/TabBarAutomationPeer.cs`, `Controls/Chips/ChipAutomationPeer.cs`).
- Attached-property behaviors: `<Target>Extensions.cs` under `src/Uno.Toolkit.UI/Behaviors/` (`CommandExtensions.cs`, `InputExtensions.cs`, `SelectorExtensions.cs`).
- C# extension-method classes: `<Type>Extensions.cs` under `src/Uno.Toolkit.UI/Extensions/` (`DependencyObjectExtensions.cs`).
- Static helpers: `<Topic>Helper.cs` under `src/Uno.Toolkit.UI/Helpers/` (`WeakEventHelper.cs`, `ResponsiveHelper.cs`).
- Markup extensions: `<Name>Extension.cs` under `src/Uno.Toolkit.UI/Markup/` (`ResponsiveExtension.cs`, `AncestorBindingExtension.cs`).
- Sample pages: `<Control>SamplePage.xaml` + `.xaml.cs` under `samples/Uno.Toolkit.Samples/Content/Controls/`.
- Tests: see `.planning/codebase/TESTING.md`.

**Functions:**

- PascalCase for all methods, including private and local functions.
- Dependency-property changed callbacks: `On<Property>Changed` (`OnSubHeaderChanged` in `Controls/Divider/Divider.cs`, `OnCommandChanged` in `Behaviors/CommandExtensions.cs`).
- Event handlers: `On<Source><Event>` (`OnListViewItemClick`, `OnSelectorSelectionChanged`, `OnUIElementTapped` in `Behaviors/CommandExtensions.cs`).
- Visual-state refreshers: `Update<Thing>State(bool useTransitions)` (`UpdateSubHeaderState` in `Controls/Divider/Divider.cs`).
- Attached properties: `Get<Name>(DependencyObject)` / `Set<Name>(DependencyObject, T)`.
- Non-throwing lookups: `Try<Verb>` returning `bool` or a nullable (`TryInvokeCommand`, `TryGetItemCommandParameter` in `Behaviors/CommandExtensions.cs`).
- Internal members that exist only for tests: prefix `TestHook_` (`SafeArea.SafeAreaDetails.TestHook_InvokeUpdateInsets` in `Controls/SafeArea/SafeArea.cs`, `ResponsiveExtension.TestHook_TrackedInstanceCount` in `Markup/ResponsiveExtension.cs`, `ExtendedSplashScreen.TestHook_HasInstance`).

**Variables:**

- Private instance fields: `_camelCase` (`_mainContentPresenter`, `_isReady` in `Controls/DrawerControl/DrawerControl.cs`).
- Private static mutable state in `Controls/SafeArea/SafeArea.cs` uses `s_camelCase` (`s_lastKnownBounds`). Use `_camelCase` elsewhere.
- Private constants and `static readonly` values: PascalCase (`DragToggleThresholdRatio`, `AnimationDuration` in `Controls/DrawerControl/DrawerControl.cs`).
- Logger fields: `_logger` is the common name (`Behaviors/InputExtensions.cs`, `Markup/ResponsiveExtension.cs`); `Logger` and `_log` also exist. Use `private static readonly ILogger _logger`.
- Locals and parameters: camelCase. Use `var` when the type is evident.
- Pattern-matching locals are short: `if (sender is ListViewBase lvb)`, `is { } command`.

**Types:**

- PascalCase. Interfaces start with `I` (`ILoadable` in `src/Uno.Toolkit/`).
- Public controls are `public partial class <Name> : <WinUI base>`.
- Attached-property hosts are `public static class <Target>Extensions`.
- Nested constant holders name template parts and visual states:
  - `TemplateParts` with `<Part>Name` constants (`Controls/DrawerControl/DrawerControl.cs`).
  - `VisualStateNames` with `nameof(...)` constants (`Controls/Divider/Divider.cs`).
- Enums live in their own file (`Controls/DrawerControl/DrawerOpenDirection.cs`, `Controls/TabBar/IndicatorPlacement.cs`).
- Namespace is `Uno.Toolkit.UI` for the whole base library regardless of folder. Material styles use `Uno.Toolkit.UI.Material`. Do not add sub-namespaces per folder.

**Resource keys (XAML):**

- Lightweight-styling keys: `<Control><Part><Property>` (`DividerForeground`, `DividerSubHeaderFontSize`, `DividerHeight` in `Controls/Divider/Divider.xaml`).
- Base-library styles: `Default<Control>Style` (`DefaultDividerStyle`).
- Material styles: `Material<Variant><Control>Style`, with shared bases as `BaseMaterial<...>Style` (`MaterialBottomTabBarStyle` in `src/library/Uno.Toolkit.Material/Styles/Controls/v2/TabBar.xaml`, `BaseMaterialFilledChipStyle` in `Styles/Controls/v1/Chip.xaml`). Material styles exist in two generations, `Styles/Controls/v1/` and `Styles/Controls/v2/`.
- Template part names: use the `PART_` prefix for a new control (`PART_SkeletonOverlay`, `PART_ContentPresenter` in `Controls/SkeletonView/SkeletonView.xaml`). Plain names also exist (`MainContentPresenter` in `Controls/DrawerControl/DrawerControl.xaml`); never rename an existing part, consumer templates depend on it.
- Resource keys are public API. Renaming or removing one is a breaking change and requires updates to `doc/controls-styles.md` and `doc/lightweight-styling.md`.

## Code Style

**Formatting:**

- Tool: EditorConfig. The file is `.editorconfig` at the repo root (there is no `src/.editorconfig`, despite the link in `AGENTS.md`).
- `samples/.editorconfig` is `root = true` and carries its own, stricter rule set (naming rules, `csharp_style_namespace_declarations = file_scoped:warning`). It applies only under `samples/`.
- Key settings from `.editorconfig`:
  - `end_of_line = crlf`, `trim_trailing_whitespace = true`, `insert_final_newline = true`.
  - Tabs for `*.cs`, `*.xaml`, `*.xml`, `*.targets`, `*.props`; tab width 4.
  - `*.csproj`: tabs, width 2 (existing `.csproj` files mix tabs and 2 spaces; match the surrounding lines).
  - Spaces for `*.yml` and `*.md`.
  - Allman braces: `csharp_new_line_before_open_brace = all`; `else`, `catch`, `finally` on new lines.
  - Wrapped binary operators start the continuation line: `dotnet_style_operator_placement_when_wrapping = beginning_of_line`.
  - Single-line blocks and statements are preserved; guard clauses such as `if (GetIsLoading(ir)) return;` appear in `Behaviors/ItemsRepeaterExtensions.IncrementalLoading.cs`.
- XAML: XamlStyler, config in `Settings.XamlStyler` at the repo root (there is no `src/Settings.XamlStyler`). Key settings: first attribute stays on the element line, one attribute per line after it (`MaxAttributesPerLine: 1`, `AttributesTolerance: 1`), no attribute reordering (`EnableAttributeReordering: false`), space before `/>`, empty elements self-close. Run:

```bash
dotnet dnx XamlStyler.Console -r -l Debug -c Settings.XamlStyler -d "."
```

- Many source files start with a UTF-8 BOM. Preserve the existing encoding of a file you edit.

**Linting:**

- Tool: `Microsoft.CodeAnalysis.NetAnalyzers`, added to every non-test project by `src/Directory.Build.props`, with `AnalysisLevel=latest` and `AnalysisModePerformance=AllEnabledByDefault`.
- `src/Directory.Build.props` sets `TreatWarningsAsErrors=true`, `Nullable=enable`, `LangVersion=latest` for all projects under `src/`. New code must build warning-free in Release.
- Projects whose name contains `Test` get `IsTestProject=true` and skip the analyzers; names containing `Sample` or `Markup` set `IsSampleProject` / `IsMarkupProject`.
- Global suppressions in `src/Directory.Build.props`: `NU5048`, `Uno0001`, `CS8305`, `CA1859`, `CA1416`, `NU1903`, `NU1902`. Do not add to this list without approval.
- `.editorconfig` turns off `CA1848` (LoggerMessage delegates), which is why direct `LogWarning(...)` calls compile.
- Local suppressions use `#pragma warning disable <ID> // <reason>` with a matching `restore`, scoped to the member (`Controls/DrawerControl/DrawerControl.cs` for `CS0252`, `Behaviors/TabBarSelectorBehavior.Properties.cs` for `CA1859`).
- `Directory.Build.props` (repo root) sets `AllowUnsafeBlocks=true` and `UnoEnableXamlFuzzyMatching=false`: XAML type and property names must match exactly.
- Docs: `build/workflow/stage-docs-validations.yml` runs `cspell` (`build/workflow/cspell.json`) and `markdownlint` (`build/workflow/.markdownlint.json`, line length off) over `**/*.md`.
- Commits: Conventional Commits, checked by `.github/workflows/conventional-commits.yml` (commitsar) on pull requests.

## Import Organization

**Order:**

1. `System.*` usings.
2. Third-party and Uno usings (`Microsoft.Extensions.Logging`, `Uno.Extensions`, `Uno.Logging`, `Windows.*`).
3. A conditional block for the XAML namespaces:

```csharp
#if IS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#else
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
#endif
```

`src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` always defines `IS_WINUI` and `src/Directory.Build.props` sets `FrameworkLineage=WinUI` (no UWP build), so only the first branch compiles. Library files under `src/Uno.Toolkit.UI/` carry the block (`Controls/FlexPanel/FlexPanel.Properties.cs`, `Controls/SkeletonView/SkeletonView.Properties.cs`); use it in library files so they stay uniform. Test files may import `Microsoft.UI.Xaml.*` directly (`src/Uno.Toolkit.RuntimeTests/Tests/DividerTests.cs`).

Usings sit outside the namespace. Library files list their usings explicitly: `src/Uno.Toolkit.UI/` has no global usings file and `Uno.Toolkit.WinUI.csproj` does not set `ImplicitUsings`. The test project sets `ImplicitUsings=enable` and adds `src/Uno.Toolkit.RuntimeTests/GlobalUsings.cs`.

**Path Aliases:**

- Type aliases resolve WinUI / toolkit name clashes: `using Divider = Uno.Toolkit.UI.Divider;` (`Controls/Divider/Divider.cs`), `using ItemsRepeater = Microsoft.UI.Xaml.Controls.ItemsRepeater;`.
- XAML prefixes: `utu` = `using:Uno.Toolkit.UI` (always this prefix for the toolkit), `muxc` = `using:Microsoft.UI.Xaml.Controls`, `uuxc` = `using:Uno.UI.Xaml.Controls`. The same map is hard-coded in `src/Uno.Toolkit.RuntimeTests/Helpers/XamlHelper.cs`.

**Namespace declaration:**

- Both forms are in use in `src/Uno.Toolkit.UI/`: block-scoped `namespace Uno.Toolkit.UI { ... }` (the majority, e.g. `Controls/Divider/Divider.cs`, `Controls/SkeletonView/SkeletonView.cs`) and file-scoped `namespace Uno.Toolkit.UI;` (`Helpers/WeakEventHelper.cs`, `Controls/FlexPanel/FlexPanel.cs`, `Markup/ResponsiveExtension.cs`). One type can mix them across partials (`SkeletonView.HotReload.cs` is file-scoped, `SkeletonView.Properties.cs` is block-scoped).
- Use file-scoped for a new standalone type. For a new partial of an existing type, match that type's main file. Do not convert a file as part of an unrelated change.
- Test files use file-scoped namespaces. `samples/.editorconfig` requires file-scoped under `samples/`.

**Conditional compilation:**

- Symbols in use: `IS_WINUI`, `HAS_UNO`, `HAS_UNO_WINUI`, `WINDOWS_WINUI` (WinAppSDK), `__ANDROID__`, `__IOS__`, `DEBUG`.
- `__WASM__` is not defined in the `net10.0` libraries. Use runtime checks (`OperatingSystem.IsAndroid()`, `OperatingSystem.IsIOS()`) for OS behavior.
- Workarounds for upstream bugs are a named `#define` at the top of the file with the issue link, not an anonymous `#if`:

```csharp
#if HAS_UNO
//#define STORYBOARD_RETARGET_ISSUE // https://github.com/unoplatform/uno/issues/6960
#define MANIPULATION_ABSOLUTE_COORD_ISSUE // https://github.com/unoplatform/uno/issues/6964
#endif
```

(`Controls/DrawerControl/DrawerControl.cs`; also `UNO14502_WORKAROUND`, `TOOLKIT1082_WORKAROUND`, `VISIBLEBOUNDS_API_NOT_SUPPORTED`.)

- Prefer a platform partial file (`ExtendedSplashScreen.Android.cs`) over `#if` blocks inside method bodies.

## Error Handling

**Patterns:**

- Degrade, log, and continue in control, layout, template and changed-callback paths. An unsupported target logs a warning and does nothing:

```csharp
else
{
    if (_logger.IsEnabled(LogLevel.Warning))
    {
        _logger.Warn($"CommandExtensions.Command is not supported on '{sender.GetType().FullName}'.");
    }
}
```

(`src/Uno.Toolkit.UI/Behaviors/CommandExtensions.cs`)

- Order `catch` blocks from specific to general, and say why the specific case is benign:

```csharp
catch (Exception e) when (e is IOException or BadImageFormatException or FileLoadException or NotSupportedException)
{
    // The definition is embedded by Uno.Resizetizer; an unreadable assembly or stream just means no splash screen.
    typeof(ExtendedSplashScreen).Log().LogWarning(e, "Could not read the splash screen definition.");
}
catch (Exception e)
{
    typeof(ExtendedSplashScreen).Log().LogError(0, e, "Unexpected error while reading the splash screen definition.");
}
```

(`src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs`)

- Throw for programmer errors only:
  - `ArgumentOutOfRangeException` for an unhandled enum value in a `switch`.
  - `InvalidOperationException` for an invalid state, including the default arm of a switch expression: `_ => throw new InvalidOperationException($"Invalid orientation value: {orientation}")`.
  - `NotSupportedException` for an unsupported platform or type.
  - Do not use `throw new Exception(...)`. `src/Uno.Toolkit.UI/` has eight such sites; do not copy them.
- Null handling: nullable reference types are on. Use `is { } x`, `is not null`, `?.` and `?? throw new InvalidOperationException("...")`. Keep the null-forgiving operator `!` to cases the compiler cannot see (`EventHandler<TArgs> h = null!;` in `Helpers/WeakEventHelper.cs`).
- Event subscriptions in attached behaviors: unsubscribe, then subscribe only when the value is set, so a repeated change never double-subscribes:

```csharp
lvb.ItemClick -= OnListViewItemClick;
if (GetCommand(sender) is { } command)
{
    lvb.ItemClick += OnListViewItemClick;
}
```

- Subscriptions to process-lifetime or global event sources go through `WeakEventHelper.CreateWeakHandler` (`src/Uno.Toolkit.UI/Helpers/WeakEventHelper.cs`) with static, non-capturing delegates, or are released in an `Unloaded` handler. Each one needs a leak test (see `TESTING.md`).
- `async void` is allowed only for framework event handlers, with `try/catch` around the whole body. The one occurrence in `src/Uno.Toolkit.UI/`, `OnEffectiveViewportChanged` in `Behaviors/ItemsRepeaterExtensions.IncrementalLoading.cs:144`, wraps only the awaited call in `try/catch/finally` and resets `IsLoading` in `finally`; a new handler must wrap the entire body. `samples/Uno.Toolkit.Samples.ThemeWrapper/MainPage.xaml.cs` shows the full-body form with the comment `// async void handler: nothing may escape.`

**Existing deviations — do not copy:**

- Bare `catch` blocks in `Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs` (lines 296 and 402).
- `public async void CleanupIfNeeded()` in `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs:123`, an `async void` that is not an event handler.
- Generic-only `catch (Exception e)` handlers in `Extensions/ResourceDictionaryExtensions.cs`, `Extensions/DependencyObjectExtensions.cs`, `Controls/ZoomContentControl/ZoomContentControl.cs`, `Markup/ResponsiveExtension.cs`, `Helpers/DispatcherCompat.cs`.

## Logging

**Framework:** `Microsoft.Extensions.Logging` (`ILogger`), obtained with the Uno `.Log()` extension (`using Uno.Extensions; using Uno.Logging;`). There is no dependency injection in the library.

**Patterns:**

- Acquire the logger once per type as a static field:

```csharp
private static readonly ILogger _logger = typeof(InputExtensions).Log();
```

(`src/Uno.Toolkit.UI/Behaviors/InputExtensions.cs`). One-off sites call `typeof(X).Log()` or `this.Log()` inline (`Controls/LoadingView/LoadingView.cs`, `Controls/ExtendedSplashScreen/ExtendedSplashScreen.cs`).

- Guard any message that formats values with `IsEnabled`:

```csharp
if (_log.IsEnabled(LogLevel.Debug))
{
    _log.LogDebug($"WindowInsets={result} bounds={bounds} visibleBounds={visibleBounds}");
}
```

(`src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs`)

- Levels in use: `Trace` for step-by-step resolution (manifest lookup in `ExtendedSplashScreen.cross.cs`), `Debug` for diagnostics, `Warning` for misuse or an unsupported platform/target, `Error` with the exception for a caught failure.
- Both `LogWarning(...)` / `LogError(0, e, "...")` and the Uno shorthands `.Warn(...)`, `.Error("...", e)`, `.WarnIfEnabled(() => ...)` are in use. Prefer the `Microsoft.Extensions.Logging` methods in new code.
- `AGENTS.md` §7 requires structured templates (`LogWarning("... {Name}", name)`). Most existing call sites pass interpolated strings instead. Write new log calls with message templates; do not treat the interpolated sites as the pattern.
- Never log user content, secrets or device identifiers.

## Comments

**When to Comment:**

- Explain why, not what: a hidden constraint, an invariant, an upstream bug, or a surprising platform behavior. Example: `// Lets templates collapse the subheader without a converter (the base library doesn't depend on Uno.Themes' converters).` (`Controls/Divider/Divider.cs`).
- Give the rationale for thresholds and durations on the same line: `private const double DragToggleThresholdRatio = 1.0 / 3; // only accept gesture open/close if 1/3 of distance is completed`.
- Link the issue for a workaround (`// https://github.com/unoplatform/uno/issues/6964`, `// uno#14372: ...`).
- Group fields with short lowercase headers (`// template parts`, `// references`, `// states` in `Controls/DrawerControl/DrawerControl.cs`).
- XAML: a one-line `<!-- ... -->` above a dictionary or style states its purpose (`Controls/Divider/Divider.xaml`).
- Files adapted from third-party code start with a provenance and SPDX header (`Controls/FlexPanel/FlexPanel.Properties.cs`); the licence text goes in `THIRD-PARTY-NOTICES.md`.

**XML documentation comments:**

- Required on every new public type and member (`AGENTS.md` §6). Use `<summary>`, `<remarks>`, `<see cref="..."/>`, `<list>`.
- Document both halves of a dependency property, as `Controls/FlexPanel/FlexPanel.Properties.cs` and `Controls/SkeletonView/SkeletonView.Properties.cs` do:

```csharp
/// <summary>Identifies the <see cref="IsLoading"/> dependency property.</summary>
public static DependencyProperty IsLoadingProperty { get; } = DependencyProperty.Register(
    nameof(IsLoading),
    typeof(bool),
    typeof(SkeletonView),
    new PropertyMetadata(true, (s, e) => ((SkeletonView)s).OnIsLoadingChanged()));

/// <summary>
/// Gets or sets whether the skeleton placeholders are shown instead of the content. Default is true.
/// </summary>
/// <remarks>Driven automatically when <see cref="Source"/> is set.</remarks>
public bool IsLoading
{
    get => (bool)GetValue(IsLoadingProperty);
    set => SetValue(IsLoadingProperty, value);
}
```

- Some public properties have no XML docs (`Divider.SubHeader`, most of `Controls/TabBar/TabBar.Properties.cs`). Do not copy that; add docs to a member you modify. A new public member without docs blocks merge.
- Internal helpers with non-obvious contracts get full docs too (`Helpers/WeakEventHelper.cs`).

## Function Design

**Size:** No enforced limit. Changed callbacks stay short and delegate to an instance method (`OnSubHeaderChanged` -> `UpdateSubHeaderState`). Large controls split by concern into partial files rather than growing one file.

**Parameters:**

- Use named arguments for boolean literals: `UpdateSubHeaderState(useTransitions: false)`.
- Attached-property accessors take `DependencyObject obj` (or the narrowest type the property supports).
- Async public APIs accept and honor a `CancellationToken`.
- Lambdas passed to `WeakEventHelper.CreateWeakHandler` must be static and non-capturing; the helper checks it with `Debug.Assert`.

**Return Values:**

- Expression-bodied members for one-line accessors and helpers (`public static ICommand GetCommand(DependencyObject obj) => (ICommand)obj.GetValue(CommandProperty);`).
- `Try*` methods return `bool` or a nullable instead of throwing.
- Return `Task` / `ValueTask` from async methods. Do not block with `.Result` or `.GetAwaiter().GetResult()`.

**Dependency properties:**

- Put them in `<Type>.Properties.cs`, one `#region DependencyProperty: <Name>` per property, backing member first, CLR wrapper second.
- Declare the backing member as a get-only static property, named `<Name>Property`, registered with `nameof(...)`:

```csharp
#region DependencyProperty: SelectedIndex

public static DependencyProperty SelectedIndexProperty { get; } = DependencyProperty.Register(
    nameof(SelectedIndex),
    typeof(int),
    typeof(TabBar),
    new PropertyMetadata(-1, OnPropertyChanged));

public int SelectedIndex
{
    get => (int)GetValue(SelectedIndexProperty);
    set => SetValue(SelectedIndexProperty, value);
}

#endregion
```

(`src/Uno.Toolkit.UI/Controls/TabBar/TabBar.Properties.cs`). This is the prevailing form (also `Controls/SkeletonView/SkeletonView.Properties.cs`). `public static readonly DependencyProperty` fields also exist (`Controls/FlexPanel/FlexPanel.Properties.cs`, `Controls/Divider/Divider.cs`); inside such a type, stay consistent with the type. Changing an existing declaration between field and property is a binary break.

- Pass `nameof(<Name>)` as the property name for a regular DP. String literals exist (`DependencyProperty.Register("SubHeader", ...)` in `Divider.cs`); do not copy them. Attached properties have no CLR member to name, so they pass a literal.
- State the default once, in `PropertyMetadata`.
- Attached properties add `[DynamicDependency]` so trimming keeps the accessor pair (`AssemblyInfo.cs` marks the assembly `IsTrimmable`):

```csharp
public static DependencyProperty CommandParameterProperty { [DynamicDependency(nameof(GetCommandParameter))] get; } = DependencyProperty.RegisterAttached(
    "CommandParameter",
    typeof(object),
    typeof(CommandExtensions),
    new PropertyMetadata(default(object?)));

[DynamicDependency(nameof(SetCommandParameter))]
public static object? GetCommandParameter(DependencyObject obj) => obj.GetValue(CommandParameterProperty);

[DynamicDependency(nameof(GetCommandParameter))]
public static void SetCommandParameter(DependencyObject obj, object? value) => obj.SetValue(CommandParameterProperty, value);
```

(`src/Uno.Toolkit.UI/Behaviors/CommandExtensions.cs`)

**Templated controls:**

- Declare parts and states with `[TemplatePart]` / `[TemplateVisualState]` attributes that reference the nested constants.
- Resolve parts in `OnApplyTemplate()` after `base.OnApplyTemplate()` with `GetTemplateChild(TemplateParts.<Part>Name) as <Type>`, store them in nullable `_camelCase` fields and null-check before use (`Controls/DrawerControl/DrawerControl.cs`). Apply the initial visual state with `useTransitions: false` (`Controls/Divider/Divider.cs`).
- Drive visuals with `VisualStateManager.GoToState`. Base-library templates cannot use Uno.Themes converters (the base library does not depend on them), so express such logic as a visual state, as `Divider` does for its subheader.

## Module Design

**Exports:**

- Public surface is a shipped NuGet API. Default to `internal`; make a member `public` only for a real external consumer. Prefer additive change; a breaking change needs justification in the PR.
- Tests and sibling assemblies reach internals through `InternalsVisibleTo` in `src/Uno.Toolkit.UI/AssemblyInfo.cs` (attribute values: `Uno.Toolkit.RuntimeTests`, `CupertinoSampleApp`, `MaterialSampleApp`, `SimpleSampleApp`, `Uno.Toolkit.UI.Material`, `Uno.Toolkit.UI.Cupertino`, `Uno.Toolkit.UI.Simple`, `Uno.Toolkit.UI`, `Uno.Toolkit.Skia.WinUI`). Add `TestHook_*` internals rather than widening visibility.
- Polyfill attributes live in `Helpers/NullableAttributes.cs`, `Helpers/LinkerAttributes.cs`, `MetaAttributes.cs`.

**Partial files (in place of barrel files):** Not applicable to C#. A type's surface is assembled from its partial files; see the suffix list under Naming Patterns.

**XAML resources:**

- Any `.xaml` under `src/Uno.Toolkit.UI/Controls/**` or `Behaviors/**` is merged into `Generated/mergedpages.xaml` by `Uno.XamlMerge.Task` (`src/Uno.Toolkit.UI/xamlmerge-toolkit.props`). Do not add a `<Page>` item. The design-system libraries do the same through `xamlmerge-material.props`, `xamlmerge-cupertino.props`, `xamlmerge-simple.props`.
- A Release build rewrites `src/Uno.Toolkit.UI/Generated/mergedpages.xaml`. Restore `Generated/` before staging and stage by explicit path (`specs/lessons.md`).
- A control's base dictionary defines its lightweight-styling keys in `ThemeDictionaries` and a `Default<Control>Style`. Every theme dictionary repeats the full key set: `Default` and `Light` in `Controls/Divider/Divider.xaml`; `Default`, `Light` and `HighContrast` in `Controls/TabBar/TabBar.xaml`.

```xml
<ResourceDictionary.ThemeDictionaries>
    <ResourceDictionary x:Key="Default">
        <StaticResource x:Key="DividerForeground" ResourceKey="DividerStrokeColorDefaultBrush" />
        <x:Double x:Key="DividerHeight">1</x:Double>
    </ResourceDictionary>
    <ResourceDictionary x:Key="Light">
        <StaticResource x:Key="DividerForeground" ResourceKey="DividerStrokeColorDefaultBrush" />
        <x:Double x:Key="DividerHeight">1</x:Double>
    </ResourceDictionary>
</ResourceDictionary.ThemeDictionaries>

<Style x:Key="DefaultDividerStyle"
       TargetType="utu:Divider">
    <Setter Property="Foreground" Value="{ThemeResource DividerForeground}" />
    <Setter Property="IsTabStop" Value="False" />
```

(abridged from `src/Uno.Toolkit.UI/Controls/Divider/Divider.xaml`; each theme dictionary holds eight keys and the style continues with the `Template` setter)

- Rules from `specs/lessons.md` that bind style work:
  - Keep an implicit style free of visual setters (`Background`, `BorderBrush`, `BorderThickness`): Uno applies the implicit style underneath an explicit one, so those values leak into every design-system style.
  - Use `{ThemeResource Key}` where an override must follow the element tree; a `<StaticResource>` alias inside a template is fixed at parse time.
  - Do not document a lightweight-styling key as overridable until a runtime test overrides it on a parent element and asserts the rendered result.

**Process conventions (from `AGENTS.md`, `specs/`, `.claude/agents/`):**

- Plans and results for non-trivial work go in `specs/<topic>/progress.md`; corrections go in `specs/lessons.md`. Read `specs/lessons.md` before starting.
- A new control needs all of: code under `src/Uno.Toolkit.UI/Controls/<Name>/`, design-system styles under `src/library/Uno.Toolkit.{Material,Cupertino}/Styles/`, a sample page under `samples/Uno.Toolkit.Samples/Content/`, runtime tests, a doc under `doc/controls/`, and style keys in `doc/controls-styles.md` and `doc/lightweight-styling.md`.
- Sample pages register with `[SamplePage(SampleCategory.Controls, nameof(Divider), SourceSdk.UnoMaterial, SupportedDesigns = new[] { Design.Material })]` (`samples/Uno.Toolkit.Samples/Content/Controls/DividerSamplePage.xaml.cs`).
- Reviewer agents in `.claude/agents/` (`quality.md`, `operability.md`, `contract.md`, `performance.md`, `architect.md`, `security.md`, `skeptic.md`) check changes against these conventions; `/review-panel` runs them together.
- No project skills are defined (`.claude/skills/`, `.agents/skills/`, `.codex/skills/` do not exist).

---

*Convention analysis: 2026-12-17*
