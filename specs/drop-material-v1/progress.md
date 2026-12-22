# Drop the Material v1 (Material Design 2) toolkit styles

Tracking issue: [#1643](https://github.com/unoplatform/uno.toolkit.ui/issues/1643).
Branch: `dev/xygu/20261222/drop-material-v1`. Target release: 11.2.

## Context

`Uno.Toolkit.WinUI.Material` still ships two style sets: v1 (Material Design 2) and v2 (Material
Design 3). Dropping v1 was agreed during the 7.0 retarget review (#1635), but 11.0 shipped with
it, and #1699 made `MaterialToolkitResourcesV1` load again in 11.1. The removal lands in 11.2 as
an announced breaking change, without a deprecation cycle.

v1 is reachable only through `MaterialToolkitResourcesV1`: `MaterialToolkitTheme`,
`MaterialToolkitResources` and `MaterialToolkitResourcesV2` load v2 only.

The samples carry an M2/M3 switch (`SamplePageLayout.MaterialTemplate` vs `M3MaterialTemplate`),
but the Material sample head loads `<MaterialToolkitTheme/>`, so every M2 template already
references style keys that don't resolve (for example `MaterialFilledInputChipStyle` and
`MaterialBottomTabBarItemFabStyle`). The M2 layer goes with the library styles.

## Plan

- [x] Samples: drop the M2 variants
  - [x] `SamplePageLayout`: remove the M2/M3 combo box and the M2 presenter
  - [x] Remove the M2 `MaterialTemplate` from Card, CardContentControl, Chip, Divider,
        NavigationBar and TabBar sample pages
  - [x] Delete the legacy `MaterialTopBar`, `MaterialBottomBar` and `MaterialNavigationBarSample_*`
        nested pages and their launchers
  - [x] `OverviewPage`: move its chips to the v2 `MaterialInputChip*` styles, and `MaterialBody2`
        (an Uno.Material v1 key) to `MaterialBodyMedium`
- [x] Samples: rename `M3MaterialTemplate` to `MaterialTemplate`
- [x] Library: remove the v1 styles
  - [x] Delete `Styles/Controls/v1/**` and `MaterialToolkitResourcesV1`
  - [x] Drop the `mergedpages.v1.xaml` merge entries
  - [x] Replace the v1 loading test with a guard that v1 keys are gone
  - [x] Re-base the implicit `Chip` style guard on the v2 and Simple chip styles
- [x] Docs: 11.2 upgrade notes and `material-migration.md`
- [x] Remove the remaining version names
  - [x] Move `Styles/Controls/v2/*` to `Styles/Controls/` and merge into `Generated/mergedpages.xaml`
        (was `mergedpages.v2.xaml`), as in the Simple library
  - [x] Remove `MaterialToolkitResourcesV2`; `MaterialToolkitResources` takes its constructor
  - [x] Samples: drop the `M3`/`M3_` prefixes from nested pages, resource keys and automation IDs,
        and delete the Material Design 2 resources left in the Card and Divider pages
  - [x] Docs: 11.2 note for the removed type and the renamed dictionary URI
- [x] Verification
  - [x] Release build, zero warnings
  - [x] Material and Simple desktop sample builds
  - [x] Runtime tests on the Material desktop head
  - [x] Sample pages checked in the running app

There's no package-diff or API-compat tooling in this repo, so the removed public type needs no
ignore entry.

## Review

- **Release build** (`src/Uno.Toolkit.sln`, desktop): 0 errors. All warnings are the sample
  projects' existing nullable warnings; libraries and runtime tests build clean.
- **Sample builds**: Material and Simple desktop heads, and the Material WebAssembly head, build.
- **Runtime tests** (Material desktop head, full suite, `Attempts: 1`): 1,261 passed, 0 failed,
  57 skipped (layout tests skipped on this platform, unrelated). Two fewer than before the version
  names went, which are the two removed `MaterialToolkitResourcesV2` cases. The new and changed
  tests pass:
  - `When_MaterialStylesLoaded_MaterialDesign2_Styles_AreGone` (`MaterialToolkitTheme`,
    `MaterialToolkitResources`). Each row first finds a current style with the same lookup, so the
    absence check can't pass by default.
  - `When_ToolkitResourcesLoaded_ImplicitChipStyleSetsOnlyWhatDesignSystemChipsSet` (Material,
    Simple). It now reads the allow-list from `MaterialChipStyle` and `SimpleChipStyle` instead of
    a hard-coded v1 list. `FontFamily` joined the ignored list: the v2 Material chip style doesn't
    set it, but its template sets `LabelLargeFontFamily` on the content presenter.
- **Sample pages** (Material WebAssembly head): Overview, Card, CardContentControl, Chip, Divider,
  NavigationBar (including the modal flyout) and TabBar (including the nested top and bottom bars)
  render their v2 content, with no M2/M3 selector. The console has no resource-lookup errors. It
  does log `Image.Source` binding errors from the Chip page's `ChipGroup` icon templates
  (`{Binding Image}`), which come from the unchanged M3 template.
- **Version names**: no `v1`/`v2`/`M2`/`M3` naming is left in `src/` or `samples/`, except
  `MaterialToolkitStyles.xaml`'s reference to Uno.Material's own `mergedpages.v2.xaml`, which
  belongs to Uno.Themes.
- **Docs**: markdownlint and cspell, with the CI configuration, pass on the changed files.
- **XamlStyler not applied**: `Settings.XamlStyler` doesn't set `IndentWithTabs`, so the styler
  re-indents whole files with spaces, against the tab indentation of the repo's XAML.
