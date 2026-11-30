# Material v3 (Toolkit) — progress

The plan lives in Uno.Themes: `specs/15-material-v3/plan.md` (branch `dev/doti/temp-material-v3` of
unoplatform/Uno.Themes until it merges). This file tracks the Toolkit half of each phase.

Branch: `dev/doti/temp-material-v3` (temporary; it carries working notes like this file).

## Dependency on Uno.Themes

`MaterialExpressiveToolkitTheme` derives from Uno.Material's `MaterialExpressiveTheme`, which no
published Uno.Themes package contains yet. Until a Uno.Themes dev build with it exists and
`UnoThemesVersion` is bumped (`src/Directory.Packages.props`, `samples/Directory.Packages.props`),
**this branch does not compile against the pinned 9.1.0-dev.8**, so CI on it fails at build.

Local recipe used for validation:

```pwsh
# In an Uno.Themes checkout of dev/doti/temp-material-v3
dotnet pack Uno.Themes-packages.slnf -c Release -p:TargetFrameworkOverride=desktop -p:PackageVersion=9.1.0-local.mv3.1 -o <feed>
# (pack the two *.Markup projects and Uno.Cupertino one at a time if the solution pack races)

# In this repo
dotnet build samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj -c Debug -f net10.0-desktop `
  -p:TargetFrameworkOverride=desktop -p:UnoThemesVersion=9.1.0-local.mv3.1 -p:RestoreAdditionalProjectSources=<feed>
```

## Phase 0 — v3 scaffolding

- [x] `Styles/Controls/v3/`: copies of v2
- [x] `xamlmerge-material.props`: `mergedpages.v3.xaml`
- [x] `Themes/MaterialExpressiveToolkitStyles.xaml`: Material v3 → Toolkit base → Toolkit Material v3, like `MaterialToolkitStyles.xaml` for v2
- [x] `MaterialExpressiveToolkitTheme : MaterialExpressiveTheme`, so it inherits the v3 semantic aliases and stays a `MaterialTheme`
- [x] `MaterialThemeVersion` (`src/Uno.Toolkit.RuntimeTests/Helpers/`): reads `UNO_THEMES_MATERIAL_VERSION` (`3` = v3), the variable Uno.Themes uses; creates the toolkit / Material theme of the selected version and swaps the app's toolkit theme
- [x] Material sample head: applies the selected version at startup; a "Material v3" toggle in the shell pane (`Shell.VariantSwitch`, hidden in the other heads) swaps the theme and rebuilds the shell inside the splash screen, keeping the open sample and the light/dark choice
- [x] Runtime tests: the three tests that scoped their own Material theme use `MaterialThemeVersion`; new `MaterialExpressiveToolkitThemeTests` (version wiring, and a guard that the app theme matches the selected version)
- [x] CI: `RuntimeTests_Desktop` is a `Material` / `MaterialV3` matrix (`UNO_THEMES_MATERIAL_VERSION`)
- [x] Docs: preview section in `doc/material-getting-started.md`; `AGENTS.md` testing note
- [ ] C# Markup (`Uno.Toolkit.WinUI.Material.Markup`): no v3 entry point yet (follow-up)

## Validation

Windows 11, desktop head, Uno.Themes packed locally from `dev/doti/temp-material-v3` (`9.1.0-local.mv3.1`).

- **Compile:**
  - `src/Uno.Toolkit.sln`, Release, `TargetFrameworkOverride=desktop`: succeeded.
  - No warning comes from a new or changed line. The sample-head warnings are pre-existing nullable warnings, re-numbered by the inserted lines.
- **Runtime** (`MaterialSampleApp`, Debug, filter `!_HotReload`):

  | Run | Cases | Passed | Failed |
  |---|---|---|---|
  | Baseline: `main` + local Themes package | 1241 | 1181 | 3 |
  | Branch, v2 | 1244 | 1184 | 3 |
  | Branch, v3 | 1244 | 1184 | 3 |

  - The rest of each run is ignored tests.
  - The same 3 fail everywhere: `SplashScreen_IsCollectible_AfterUnloaded`, `Reset_TearsDown_DefaultProvider` and `DefaultProvider_IsCollectible_WhileXamlRootAlive`. They are collectibility checks and `Border loaded` timeouts, unrelated to themes.
  - The new tests and the three changed ones pass on both legs; the app-theme guard passing on v3 shows the leg really runs v3.
- **Runtime (toggle):** with a temporary hook, the head started on v2 and on v3, then flipped the toggle twice. Each step logged the expected theme type, a rebuilt shell, the open sample kept and the toggle state; the pane shows "Material v3" next to the switch.
- **Not run:** WASM, WinAppSDK, Android, iOS; CI (blocked on the Uno.Themes package, above).
- XAML formatting: this repo's XAML is not XamlStyler-clean (an untouched `Shell.xaml` and `MaterialToolkitStyles.xaml` fail `--passive` too) and no CI gate checks it; the edits follow the surrounding style.

## Phase S — spike (Toolkit)

Built against Uno.Themes `dev/doti/temp-material-v3` packed locally as `9.1.0-local.mv3.2` (foundations, palette layers, buttons, text fields).

- [x] **Card** (`md.comp.{elevated,filled,outlined}-card`): filled on `SurfaceContainerHighest`, elevated on `SurfaceContainerLow` with `CardElevation` 1 (level 1; v2 used 6), outlined border `OutlineVariant`; the Avatar and SmallMedia variants follow. Radius 12 and padding 16 already matched.
- [x] **NavigationBar** (top app bar): `MaterialNavigationBarElevation` 4 → 0; M3's top app bar is flat (scroll elevation uses `SurfaceContainer`, deferred). Height 64 and Title Large already matched.
- [x] **TabBar, bottom** (`md.comp.nav-bar`, the Expressive flexible navigation bar): height 80 → 64 through a new `BottomTabBarMinHeight` key (the vertical TabBar keeps `NavigationTabBarWidthOrHeight`, 80); container `SurfaceContainer`; active indicator 64 → 56 wide; icon 18 → 24; item padding `0,6,0,6`; selected label `OnSurface` → `Secondary`. The item changes also apply to the vertical TabBar, whose Expressive rail uses the same item metrics.
- [x] Docs: v3 notes in `doc/material-getting-started.md`.
- Deferred: the top TabBar (`md.comp.primary-navigation-tab`), the horizontal nav-bar item layout for wide windows, the scroll-elevation color of the NavigationBar, chips.

Validation:

- **Compile:** `samples/Uno.Toolkit.Samples.Material` (Debug, `net10.0-desktop`) builds against `9.1.0-local.mv3.2`, 0 errors.
- **Runtime: pending.** New `MaterialExpressiveToolkitControlsTests` (card colors and the bottom TabBar height and container, version-aware against the app theme) are written but not yet run; the full-suite run was stopped at the user's request, to be done later. Runner note: the runtime-test engine relaunches the head in child processes, so a launcher can exit with 0 before results are written; wait for the result file, not the first process.

## Phase 2 — container roles (started)

- [x] `CardContentControl`: filled → `SurfaceContainerHighest`, elevated → `SurfaceContainerLow`, matching `Card`.
- [x] Elevated `Chip` → `SurfaceContainerLow` (`md.comp.{assist,suggestion}-chip.elevated.container.color`).
- Uno.Themes v3 now puts `Surface` and the page at one tone (98 / 6). Toolkit surfaces that stay on `Surface` (NavigationBar, outlined cards) are where Material 3 puts them.
- Runtime validation pending, with the spike controls.

## Handoff — how to verify (for the next agent)

All toolkit v3 changes on `dev/doti/temp-material-v3` (Card, CardContentControl, Chip, NavigationBar, TabBar, `MaterialExpressiveToolkitControlsTests`) are **compile-checked only** against Uno.Themes `9.1.0-local.mv3.2`. Uno.Themes has moved on since (see its `specs/15-material-v3/progress.md`, "Handoff"): repack it (e.g. `9.1.0-local.mv3.3`, add `-p:PackageIcon=uno.png` if the logo download fails), build `samples/Uno.Toolkit.Samples.Material` with `-p:UnoThemesVersion=<that version> -p:RestoreAdditionalProjectSources=<feed>`, then run the head's runtime tests headless on v2 and with `UNO_THEMES_MATERIAL_VERSION=3`. Baseline: 1241 cases, 3 known unrelated failures. The engine spawns child processes; wait for the result XML rather than the first process exit, and `git checkout -- src/Uno.Toolkit.RuntimeTests/Tests/TestPages` if a run is interrupted.
