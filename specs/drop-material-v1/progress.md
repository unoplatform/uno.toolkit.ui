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

- [ ] Samples: drop the M2 variants
  - [ ] `SamplePageLayout`: remove the M2/M3 combo box and the M2 presenter
  - [ ] Remove the M2 `MaterialTemplate` from Card, CardContentControl, Chip, Divider,
        NavigationBar and TabBar sample pages
  - [ ] Delete the legacy `MaterialTopBar`, `MaterialBottomBar` and `MaterialNavigationBarSample_*`
        nested pages and their launchers
  - [ ] `OverviewPage`: move its chips to the v2 `MaterialInputChip*` styles
- [ ] Samples: rename `M3MaterialTemplate` to `MaterialTemplate`
- [ ] Library: remove the v1 styles
  - [ ] Delete `Styles/Controls/v1/**` and `MaterialToolkitResourcesV1`
  - [ ] Drop the `mergedpages.v1.xaml` merge entries
  - [ ] Replace the v1 loading test with a guard that v1 keys are gone
  - [ ] Re-base the implicit `Chip` style guard on the v2 and Simple chip styles
- [ ] Docs: 11.2 upgrade notes and `material-migration.md`
- [ ] Verification
  - [ ] Release build, zero warnings
  - [ ] Material and Simple desktop sample builds
  - [ ] Runtime tests on the Material desktop head
  - [ ] Sample pages checked in the running app

There's no package-diff or API-compat tooling in this repo, so the removed public type needs no
ignore entry.

## Review
