# Uno Toolkit

## What This Is

Uno Toolkit is a library of higher-level UI controls, attached behaviors, markup extensions and helpers for cross-platform Uno Platform / WinUI apps. It ships as a set of NuGet packages (`Uno.Toolkit.WinUI` and its design-system, C# Markup and Skia companions) consumed by external app developers, with ready-made Fluent-aligned default styles plus Material, Cupertino and Simple style libraries. This GSD project covers the Toolkit repository as a whole; individual features and releases are tracked as milestones and phases, not as separate projects.

## Core Value

Toolkit gives Uno app developers the higher-level controls and helpers that WinUI lacks (TabBar, NavigationBar, SafeArea and the rest), ready to use with Material, Cupertino, Simple or Fluent styling.

## Requirements

### Validated

<!-- Inferred from the existing codebase (.planning/codebase/, mapped 2026-12-17 at af1974d9). -->

**Controls** (`src/Uno.Toolkit.UI/Controls/`)

- ✓ AutoLayout — Figma-style stack layout with spacing, alignment and padding — existing
- ✓ Card and CardContentControl — card surfaces with templated content — existing
- ✓ Chip and ChipGroup — selectable/removable chips with single and multiple selection — existing
- ✓ Divider — separator with a basic default style — existing
- ✓ DrawerControl and DrawerFlyoutPresenter — side drawer and bottom-sheet style flyouts — existing
- ✓ ExtendedSplashScreen — keeps the splash visible while the app loads — existing
- ✓ FlexPanel — flexbox layout backed by the vendored Yoga engine — existing (desktop/Skia verified; see Context)
- ✓ LoadingView — content/loading swap driven by `ILoadable` — existing
- ✓ NavigationBar — app bar with main command, primary and secondary commands — existing
- ✓ ResponsiveView — template selection by window width — existing
- ✓ SafeArea — inset handling for notches, system bars and the soft keyboard — existing
- ✓ SkeletonView — skeleton placeholders while content loads — existing
- ✓ TabBar and TabBarItem — top, bottom and vertical tab navigation, with InfoBadge support — existing
- ✓ ZoomContentControl — zoom and pan container, re-fits on `AdditionalMargin` change — existing
- ✓ ShadowContainer — SkiaSharp-drawn shadows, shipped in `Uno.Toolkit.Skia.WinUI` — existing
- ✓ Segmented controls — Cupertino-styled segmented TabBar variants — existing

**Behaviors and helpers** (`src/Uno.Toolkit.UI/Behaviors/`, `Markup/`, `Helpers/`)

- ✓ Attached-property extensions: `CommandExtensions`, `InputExtensions`, `ItemsRepeaterExtensions` (selection, incremental loading), `SelectorExtensions`, `FlipViewExtensions`, `GridExtensions`, `ProgressExtensions`, `ResourceExtensions`, `StatusBar`, `TabBarItemExtensions`, `VisualStateManagerExtensions`, `TabBarSelectorBehavior`, `DrawerControlBehavior` — existing
- ✓ Markup extensions: `ResponsiveExtension`, `AncestorBindingExtension`, `ItemsControlBindingExtension` — existing
- ✓ `ILoadable` core primitive in the UI-free `Uno.Toolkit` assembly — existing

**Styling**

- ✓ Fluent-aligned default styles for toolkit controls via `ToolkitResources` (Chip/ChipGroup #1701, TabBar #1702, NavigationBar #1703 merged) — existing
- ✓ Material (v1/v2), Cupertino and Simple style libraries with one resource entry point each — existing
- ✓ Lightweight styling: per-control, per-state resource keys consumers override without re-templating — existing
- ✓ C# Markup support: `UseToolkit()` / `UseMaterialToolkit()` and typed `ToolkitTheme.*.Resources` keys — existing

**Platform and quality**

- ✓ Libraries build for `net10.0`, `net10.0-ios`, `net10.0-android` and `net10.0-windows10.0.19041`; sample heads run on Skia desktop, WebAssembly, Android and iOS (no sample head targets `-windows`) — existing
- ✓ Built-in accessibility: a custom `AutomationPeer` per interactive control (#1619) — existing
- ✓ Hot-reload state capture/restore for LoadingView, SkeletonView and TabBar — existing
- ✓ Trimmable assemblies with annotated attached-DP accessors — existing
- ✓ Runtime test suite hosted inside the sample apps, run headless in CI on desktop Skia (the WASM runtime-test job is disabled) — existing
- ✓ Sample gallery apps per design system (Material, Cupertino, Simple) plus the ThemeWrapper host — existing
- ✓ Public documentation per control and helper under `doc/` — existing

### Active

<!-- Current scope. Building toward these. -->

(None yet. Active requirements are defined when the first milestone is created, by re-running `/gsd:new-project`, which resumes at requirements (the path `/gsd:progress` routes to in this state); see Context for known open items carried over from `specs/`.)

### Out of Scope

- UWP (`Windows.UI.Xaml`) lineage — dropped; every project is WinUI (`FrameworkLineage=WinUI`)
- Hand-editing `Generated/mergedpages*.xaml` — rewritten by `Uno.XamlMerge.Task` on every build
- Hand-editing vendored source (`src/Uno.Toolkit.UI/Layout/Yoga/`, `ref/Uno.Themes/`) — Yoga is re-imported with `build/scripts/import-yoga.py`; `ref/Uno.Themes` is reference-only
- Duplicating Uno Themes / `BaseTheme` documentation — link to the authoritative Uno Themes docs instead

## Context

**Product shape.** Eight packable projects (`src/Uno.Toolkit-packages.slnf`): `Uno.Toolkit`, `Uno.Toolkit.WinUI`, `Uno.Toolkit.Skia.WinUI`, `Uno.Toolkit.WinUI.Material`, `.Cupertino`, `.Simple`, `.Markup`, `.Material.Markup`. The folder `src/Uno.Toolkit.UI` builds assembly `Uno.Toolkit.WinUI` with root namespace `Uno.Toolkit.UI`. Version line is `11.1-dev` (Nerdbank.GitVersioning, `version.json`).

**Architecture.** Layered, multi-targeted lookless-control library. The base layer ships default templates; design-system libraries override them by resource key; sample heads and runtime tests are the only executables. Styles are delivered through a build-time merged dictionary (`Generated/mergedpages*.xaml`) that apps opt into by merging a resource entry-point class; `Themes/Generic.xaml` in the base library is deliberately empty. Behaviors are static attached-property classes. Full detail: `.planning/codebase/ARCHITECTURE.md`, `STRUCTURE.md`, `CONVENTIONS.md`.

**Stack.** .NET 10, Uno Platform 7 via `Uno.Sdk.Private` (pinned in `global.json`), Skia renderer on every non-Windows target, Uno Themes 9.x, MSTest + `Uno.UI.RuntimeTests.Engine` for in-app tests, Azure Pipelines CI. Full detail: `.planning/codebase/STACK.md`, `INTEGRATIONS.md`, `TESTING.md`.

**Prior work.** Thirteen documents under `specs/` were ingested on 2026-12-18 into `.planning/intel/` (decisions, requirements, constraints, context), with conflicts recorded in `.planning/INGEST-CONFLICTS.md`. `specs/lessons.md` holds standing lessons from past corrections.

**Known open items carried over from `specs/`** (as reported by the source documents; not re-verified against the repo, and not yet committed scope):

- FlexPanel import (PR #1639): P4 cross-platform validation / rounding matrix and P6 review not done; deferred API list not started. The FR-8 "single non-native TFM" premise is stale.
- SkeletonView (PR #1669): WinUI run outstanding, decisions C and D open, follow-ups listed.
- Toolkit sample wrapper (PR #1654): warning-free full Release build and cleanup pending uno-private#2469.
- Uno Platform 7.0 groundwork (PR #1635): "Not verified" and "Follow-ups" lists remain.
- TabBar in the iOS vertical bar: five open questions.
- Fluent styles: the spec's question of whether Material should get an implicit `ChipGroup` style has no recorded decision; `src/library/Uno.Toolkit.Material/Styles/Controls/v2/ChipGroup.xaml` defines keyed styles only.

**Known concerns.** Tech debt, known bugs, fragile areas and test-coverage gaps are catalogued in `.planning/codebase/CONCERNS.md` (static reading only; items marked Inference are leads, not confirmed bugs).

## Constraints

- **Public API**: Everything `public` in the eight packable projects is NuGet surface; prefer additive change and keep deprecated aliases — external apps depend on it
- **Build**: Release must be warning-free (`TreatWarningsAsErrors`, `Nullable=enable`, `AnalysisModePerformance=AllEnabledByDefault`) — enforced in `src/Directory.Build.props`
- **Compatibility**: Code compiles for all four library TFMs and behaves the same on `-android` / `-ios` as on `net10.0` — Uno 7 renders with Skia everywhere, there is no native view tree
- **Performance**: Allocation-aware layout, hit-testing and template paths; no strong subscriptions to static or process-lifetime events — WASM memory growth is irreversible, and leaks block guest ALC unload
- **Async**: No blocking calls (`.Result`, `.GetAwaiter().GetResult()`); `async void` only for framework event handlers, with full try/catch — WASM is single-threaded
- **Testing**: Every new public behavior needs runtime tests; bug fixes follow red/fix/green; no `Assert.Inconclusive`, no skipping or deleting tests — there is no `dotnet test` entry point, tests run inside the sample heads
- **Trimming**: Assemblies are `IsTrimmable`; attached-DP accessors need `[DynamicDependency]` — required for AOT and WASM size
- **XAML**: Styles live beside their control and are picked up by the `XamlMergeInput` glob; never add explicit `<Page>` items or edit `Generated/` — the merge task owns that output
- **Docs**: Control and helper changes update `doc/controls/`, `doc/helpers/`, and the style-key pages when keys change — required by the PR template
- **Process**: Conventional Commits; repo-wide agent rules live in `AGENTS.md`, lessons in `specs/lessons.md` — `AGENTS.md` is the single source of truth for contribution rules

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| One GSD project for the whole Toolkit repo; features and releases become milestones/phases | Toolkit is one product with one public API and release line | — Pending |
| Initialize without a first milestone; requirements, roadmap and STATE.md deferred until one is chosen | No milestone chosen yet (2026-12-18) | — Pending |
| Core Value is "fills WinUI's gaps" | Chosen over cross-target consistency and API stability as the tie-breaker; those remain constraints | — Pending |
| Shared GSD defaults: interactive mode, no automatic branching | `config.json` is shared by everyone; contributors keep their own `dev/...` branches (2026-12-18) | — Pending |
| GSD is recommended, not required; no generated `.claude/CLAUDE.md` | Public repo with outside contributors; `AGENTS.md` stays the single rules file (2026-12-18) | — Pending |
| Library TFMs are `net10.0` + `-ios`, `-android`, `-windows10.0.19041` | Confirmed at the ingest conflict gate against `src/tfm-common-winui.props`; supersedes FlexPanel spec FR-8 | ✓ Good |
| Fluent default styles for Chip/ChipGroup, TabBar, NavigationBar are done | Merged on `main` (#1701, #1702, #1703); the spec's unchecked items are out of date | ✓ Good |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd:complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-12-18 after initialization*
