---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Coding Conventions

**Analysis Date:** 2026-12-17

## Naming Patterns

**Files:**
- Group control code, template and partials by feature. See `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`, `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.xaml` and `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.HotReload.cs`.
- Put attached behaviors in `src/Uno.Toolkit.UI/Behaviors/CommandExtensions.cs` and similar feature files. Keep general extension methods separate, as in `src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs`.

**Functions:**
- Use PascalCase, `OnSourceChanged` for callbacks, `UpdateVisualState` for state reconciliation and an `Async` suffix for asynchronous helpers, as in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`.

**Variables:**
- Use camelCase parameters and locals, `_camelCase` private fields and `readonly` for stable references. In `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`, `_subscription` holds a `SerialDisposable`; `_currentState` tracks mutable state.

**Types:**
- Use PascalCase partial control classes in `Uno.Toolkit.UI`. Prefix interfaces with `I`; keep platform-independent contracts such as `src/Uno.Toolkit/ILoadable.cs` in the core project.
- Pair `SourceProperty` with a CLR `Source` wrapper, `nameof(Source)` registration and one metadata default. For attached properties use `RegisterAttached`, `GetCommand(DependencyObject obj)` and `SetCommand(DependencyObject obj, ICommand value)` as in `src/Uno.Toolkit.UI/Behaviors/CommandExtensions.cs`.

## Code Style

**Formatting:**
- Follow `.editorconfig`: CRLF, final newline, trim trailing whitespace, tabs for C#, XAML, XML, targets and props, tab width two for project files, spaces for Markdown and YAML. Put C# opening braces on new lines. Check local overrides such as `src/Uno.Toolkit.UI/Layout/Yoga/.editorconfig`.
- Use XAML Styler with `Settings.XamlStyler`: retain the first attribute on the opening line, one attribute per line when wrapping, no automatic attribute reordering. `AGENTS.md` gives the formatter invocation.

**Linting:**
- `src/Directory.Build.props` enables latest C#, nullable analysis, warnings as errors and all performance rules for non-test projects. Require a warning-free Release build. Prefer explicit null checks over `!`; justify local suppressions rather than expanding global `NoWarn` (`AGENTS.md`).
- Check Markdown with `build/workflow/.markdownlint.json` and `build/workflow/cspell.json`. Indent fenced examples with spaces per `specs/lessons.md`.

## Import Organization

**Order:**
1. Follow the surrounding file. `src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs` starts with `System` namespaces.
2. It imports MSTest, Toolkit helpers, controls and the Uno runner next. Check `src/Uno.Toolkit.RuntimeTests/GlobalUsings.cs` for shared test imports.
3. Keep conditional XAML imports together. Ordering varies: `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` puts logging and Uno imports before `System`.

**Path Aliases:**
- Use C# type aliases to resolve framework differences. `src/Uno.Toolkit.UI/Controls/Chips/ChipGroup.cs` maps `XamlFlowDirection` to the corresponding XAML namespace under each branch.

## Error Handling

**Patterns:**
- Validate public inputs. Degrade gracefully in layout and template paths. Catch expected exceptions before general failures, log context or propagate; see `AGENTS.md` and the splash definition reader in `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs`.
- Reserve `async void` for required framework events and wrap the entire handler in exception handling. Fire-and-forget tasks must handle failures internally (`AGENTS.md`).

## Logging

**Framework:** Microsoft.Extensions.Logging via Uno `.Log()` extensions, as in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`.

**Patterns:**
- Use `typeof(LoadingView).Log().LogWarning(...)` for a missing source. Pass exceptions to the logger for unexpected failures. Use structured placeholders, guard expensive arguments with `IsEnabled` and exclude sensitive data (`AGENTS.md`).

## Comments

**When to Comment:**
- Explain constraints, timing and ownership rather than restating code. `src/Uno.Toolkit.RuntimeTests/Tests/FlexPanelLeakTests.cs` explains why cache eviction requires a layout pass.

**JSDoc/TSDoc:** Not applicable. Use XML documentation on public C# types and members, including IntelliSense summaries and `see` references. Pair API guidance such as `doc/controls/LoadingView.md` with `samples/Uno.Toolkit.Samples/Content/Controls/LoadingViewSample.xaml`.

## Function Design

**Size:** Separate template application, subscription changes and visual updates as in `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs`. Avoid extra allocations in measure, arrange and hit testing (`AGENTS.md`).

**Parameters:** Use typed contracts, propagate `CancellationToken` across asynchronous public and I/O boundaries, and prefer typed source-generated JSON serialization (`AGENTS.md`).

**Return Values:** Return `Task` or `ValueTask` for observable work. Avoid blocking waits on WASM. Resume on the UI thread for visual updates; use `ConfigureAwait(false)` only in UI-independent library code (`AGENTS.md`).

## Module Design

**Exports:** `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` ships the base controls. Prefer additive APIs. Check new attached properties against `src/library/Uno.Toolkit.WinUI.Markup/Uno.Toolkit.WinUI.Markup.csproj` because sample builds alone do not exercise its generator (`specs/lessons.md`).

**Barrel Files:** No C# export barrel is required. `src/Uno.Toolkit.UI/xamlmerge-toolkit.props` gathers control and behavior dictionaries. Edit source XAML, never generated merge output. Keep design-specific styles separate, for example `src/library/Uno.Toolkit.Material/Styles/Controls/v2/Divider.xaml` and `src/library/Uno.Toolkit.Simple/Styles/Controls/Divider.xaml`.

---

*Convention analysis: 2026-12-17*
