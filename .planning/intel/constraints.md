# Constraints (synthesized intel)

Extracted from the 3 SPEC-classified documents:

- specs/flexpanel-import/spec.md (confidence high)
- specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (confidence high)
- specs/fluent-styles/progress.md (confidence medium; classified SPEC by the classifier's ambiguity rule, it is also a progress log)

`type` uses the contract values `api-contract | schema | nfr | protocol`. No source defines a data
schema, so `schema` is unused. `protocol` is used for required procedures (test tiers, mapping
rules, QA steps, phase gates). The work state the source reports is stated inside each `content`
block; completed work is recorded as completed, not as open.

Labelled `FR-n` items are in `requirements.md`; labelled decisions are in `decisions.md`.

Paths are relative to the repo root `/Users/steve/src/uno.toolkit.ui`.

---

# FlexPanel import (specs/flexpanel-import/spec.md)

## FlexPanel: feature boundary and upstream
- source: specs/flexpanel-import/spec.md (header, Summary, Scope of the import)
- type: api-contract
- content: New control plus vendored third-party engine in `Uno.Toolkit.UI`. Upstream is `microsoft/microsoft-ui-reactor` at `v0.1.0-preview.13`, MIT, `src/Reactor/Yoga/*` (11 files, 5,449 LOC: 4,471 LOC engine with only `System.Threading` / `System.Diagnostics` dependencies, plus the 978-LOC `FlexPanel.cs` WinUI adapter). The engine is imported with namespace-only changes; the adapter is "a close adaptation, not an independent rewrite - it is a derivative work and carries MIT attribution". Not imported: `src/Reactor/Elements/FlexExtensions.cs`. Tracks `uno.toolkit.ui-private#17`. Pinned commit per specs/flexpanel-import/progress.md: `c9191b97c40a2e4d6bcbc72df7714184862b4d36`, imported 2026-09-04, via a scripted, idempotent, self-verifying transform (`import-yoga.py`). Work state: engine import (P1) and adapter (P3) are checked done in both files.

## FlexPanel: public API v1, container properties
- source: specs/flexpanel-import/spec.md (Public API (v1), Container properties)
- type: api-contract
- content: Namespace `Uno.Toolkit.UI`; `public partial class FlexPanel : Panel`. Container properties (type, default, CSS equivalent): `Direction` (`FlexDirection`: `Row`, `RowReverse`, `Column`, `ColumnReverse`; default `Row`; `flex-direction`). `Wrap` (`FlexWrap`: `NoWrap`, `Wrap`, `WrapReverse`; default `NoWrap`; `flex-wrap`). `JustifyContent` (`FlexJustify`: `FlexStart`, `Center`, `FlexEnd`, `SpaceBetween`, `SpaceAround`, `SpaceEvenly`; default `FlexStart`; `justify-content`). `AlignItems` (`FlexAlign`: `Stretch`, `FlexStart`, `Center`, `FlexEnd`, `Baseline`; default `Stretch`; `align-items`). `AlignContent` (`FlexAlign` plus `SpaceBetween`/`SpaceAround`/`SpaceEvenly`; default `FlexStart`; `align-content`). `ColumnGap` (`double`, `0`, `column-gap`). `RowGap` (`double`, `0`, `row-gap`). `Padding` (`Thickness`, `0`, `padding`). Right-to-left comes from the inherited `FlowDirection`, not a FlexPanel property (R2). The public enums are FlexPanel's own, default member first, so `Row` is `FlexDirection`'s zero value (R3). Work state: implemented per source (P3 checked; R2 and R3 checked in the progress.md review pass).

## FlexPanel: public API v1, attached properties
- source: specs/flexpanel-import/spec.md (Public API (v1), Attached properties)
- type: api-contract
- content: `FlexPanel.Grow` (`double`, default `0`, `flex-grow`). `FlexPanel.Shrink` (`double`, `1`, `flex-shrink`). `FlexPanel.Basis` (`double`, `NaN` = `auto`, `flex-basis`, px only in v1). `FlexPanel.FlexMinWidth` and `FlexPanel.FlexMinHeight` (`double`, `NaN` = no floor (R1), `min-width` / `min-height`). `FlexPanel.AlignSelf` (`FlexAlign`, `Auto`, `align-self`). `FlexPanel.Position` (`FlexPositionType`: `Relative`, `Absolute`; default `Relative`). `FlexPanel.Left` / `.Top` / `.Right` / `.Bottom` (`double`, `NaN`, inset properties). Child `Margin`, `Width`, `Height`, `MinWidth`/`MaxWidth`, `MinHeight`/`MaxHeight` and `Visibility` participate without any attached property; `Min*` combines with `FlexMin*` (the larger floor wins, R5); `Visibility="Collapsed"` maps to Yoga `Display: None`. Work state: implemented per source (P3 checked).

## FlexPanel: deferred API (not in v1) and `order`
- source: specs/flexpanel-import/spec.md (Deferred)
- type: api-contract
- content: Deferred, engine supports it but v1 does not surface it: percentage `Basis`, `AspectRatio`, `Overflow`, `BoxSizing`, the `flex` shorthand, Yoga-measured `BorderThickness`, CSS Grid (`JustifyItems`/`JustifySelf`). Each is described as an additive attached property later, none requiring engine changes. `order` is not deferred: Yoga does not implement it, so `FlexPanel` will not have it. Work state: not started (deferred by the source). The source's phase P6 names "the deferred list as follow-up issues"; P6 is unchecked.

## FlexPanel: out of scope
- source: specs/flexpanel-import/spec.md (Out of scope)
- type: api-contract
- content: Any change to `AutoLayout` beyond the doc cross-link (no rename, no `[Obsolete]`, no shared base type, no migration shim). The deferred API list. CSS Grid. A `Uno.Toolkit.WinUI.Markup` builder for `FlexPanel` ("follow-up once the API settles"). Contributing adapter changes back upstream to Reactor. Contributing the engine to `Uno.UI` proper.

## FlexPanel: AutoLayout to FlexPanel mapping rules M1-M4
- source: specs/flexpanel-import/spec.md (AutoLayout coverage audit, Mapping rules)
- type: protocol
- content: "Anything generating `FlexPanel` XAML from `AutoLayout` XAML must apply all four." M1: every `AutoLayout` child is `Shrink="0"`. M2: `PrimaryAlignment="Stretch"` is `Grow="1" Basis="0"`, never `Grow="1"` alone. M3: `Justify="SpaceBetween"` drops `Spacing` (translate `Spacing` to `0` whenever `Justify="SpaceBetween"`; CSS treats `gap` as a floor under `space-between`). M4: the adapter must re-run Yoga against the arrange `finalSize`. Each rule has a named tier-2 guard test (see the tests entry). Work state: guards implemented per source (P3 checked).

## FlexPanel: genuine gaps versus AutoLayout G1-G5 and the Margin divergence
- source: specs/flexpanel-import/spec.md (AutoLayout coverage audit, Genuine gaps; Divergence in the other direction)
- type: api-contract
- content: Audit result: 2 of the 19 active `AutoLayoutTest` tests are non-portable, both because of `IsIndependentLayout`. G1: `IsIndependentLayout` is a different positioning model (Yoga `Position: Absolute` is inset-driven off the padding box and never consults WinUI alignment; AutoLayout also folds independent children into desired size). G2: negative `Spacing` has no container-level equivalent; answered in P1, Yoga clamps gap to `0`; the capability survives only via negative child `Margin`. G3: AutoLayout truncates overflow; under M1 offsets match CSS but arranged size does not. G4: no frame chrome; `FlexPanel : Panel` declares its own `Padding` but cannot draw a border or corner radius at all (a wrapping `Border` is required). G5: `IsReverseZIndex` needs a justify flip; "the doc is wrong and should be fixed independently of this work". Other direction: `AutoLayout` ignores child `Margin`; `FlexPanel` honors it. The audit also states "`AutoLayout`'s `Padding` is CSS padding" (the doc's padding warning is not a gap). Work state: analysis recorded; the AutoLayout doc correction named under G5 is not reported as done in the ingest set.

## FlexPanel NFR-1: zero warnings in Release
- source: specs/flexpanel-import/spec.md (Non-functional requirements, NFR-1)
- type: nfr
- content: Zero warnings in Release across all TFMs (D7 is the only sanctioned suppression, scoped to the vendored folder). Work state per specs/flexpanel-import/progress.md: Release build 0 warnings, 0 errors "on the Skia TFM" for the library and runtime tests (P1, P3); review pass reports Release desktop 0 warnings from the library, runtime tests or FlexPanel, with WASM "left to CI". Phase P6 ("Release build zero-warning on every Skia TFM") is unchecked.

## FlexPanel NFR-2: no per-layout-pass allocation in the adapter's steady state
- source: specs/flexpanel-import/spec.md (Non-functional requirements, NFR-2)
- type: nfr
- content: The node cache, the child `HashSet` and the removal list are instance fields reused across passes; a change that regresses this is a defect. No LINQ in `MeasureOverride`/`ArrangeOverride`. Work state: implemented per source (P3 checked; progress.md states the leak fix is allocation-free so NFR-2 is unaffected). No allocation measurement is recorded in the ingest set.

## FlexPanel NFR-3: measure count
- source: specs/flexpanel-import/spec.md (Non-functional requirements, NFR-3)
- type: nfr
- content: A `FlexPanel` whose children never change performs at most one `Measure` per child per pass. With the min-content probe gone (R1), a nested `FlexPanel` is measured once per level at any depth (`When_NestedFiveDeep_ThenEachLevelMeasuredOnce`). Work state: verified on desktop/Skia per progress.md review pass (per-level `MeasureOverride` counts `[1,2,2,2,2]` before, `[1,1,1,1,1]` after).

## FlexPanel NFR-4: no static subscriptions, no retained children
- source: specs/flexpanel-import/spec.md (Non-functional requirements, NFR-4)
- type: nfr
- content: No static event subscriptions, no `XamlRoot.Changed` subscription, no strong reference held to a child after it is removed and the panel re-lays out. Work state: implemented per source; tier-3 leak tests (3) green on desktop/Skia; a real leak was found and fixed (progress.md, P3).

## FlexPanel NFR-5: provenance and license
- source: specs/flexpanel-import/spec.md (Non-functional requirements, NFR-5)
- type: nfr
- content: Every imported file carries a provenance + license header, and `THIRD-PARTY-NOTICES.md` at the repo root names Reactor/Yoga, both MIT texts, and the pinned SHA. As restated in P1: upstream files had no MIT header, so each imported file is prepended with a generated 4-line header (upstream repo, tag, commit, the file's upstream path, import date, `SPDX-License-Identifier: MIT` with both copyright holders, Microsoft for the C# port and Facebook/Meta for Yoga). Work state: done per source (P1 checked). progress.md adds that the two adapter files also carry a provenance header and are listed in `THIRD-PARTY-NOTICES.md`, because the adapter is a derivative work.

## FlexPanel: required tests (tiers 1-3)
- source: specs/flexpanel-import/spec.md (Tests)
- type: protocol
- content: All under `src/Uno.Toolkit.RuntimeTests/Tests/`, MSTest, hosted in the sample apps. Tier 1, engine conformance: all 26 files from upstream `tests/Reactor.Tests/YogaGenerated/` ported into `Tests/Yoga/` (mechanical xUnit to MSTest conversion), run inside the runtime-test host deliberately. Tier 2, adapter behavior, `Tests/FlexPanelTests.cs`: the named `When_*` tests listed in the spec, plus four mapping-rule guards: `When_ChildHasNoShrink_ThenOverflowsInsteadOfFitting` (M1), `When_GrowWithBasisZero_ThenChildrenAreEqualNotProportional` (M2), `When_SpaceBetweenWithGap_ThenGapIsAFloor` (M3), `When_Grow_InScrollViewer_ThenFillsViewport` (M4). Tier 3, leak guard, `Tests/FlexPanelLeakTests.cs`: children removed from a `FlexPanel` (including via `ItemsRepeater` recycling) are collectable after a subsequent layout pass. From progress.md: "A tier-1 failure after any future engine change is an engine regression. Do not adjust expectations." Work state: done on desktop/Skia per source. Tier 1: 544 passed / 0 failed / 46 skipped upstream (590 methods, 17,784 assertions). The 46 are imported as `[Ignore("Skipped in upstream Yoga (GTEST_SKIP)")]`. Tier 2 + 3 counts are reported inconsistently across the two files (see INGEST-CONFLICTS.md, INFO); the latest figure in progress.md is "FlexPanel 34/34 passed". WASM and Skia mobile runs are outstanding (P4).

## FlexPanel: docs and samples deliverables
- source: specs/flexpanel-import/spec.md (Docs and samples; Phases, P5)
- type: protocol
- content: `doc/controls/FlexPanel.md` (property reference with CSS-equivalent column, `Basis`-vs-`Width` caveat, "`FlexPanel` vs `AutoLayout`: which do I want?" section); `doc/controls/AutoLayoutControl.md` one cross-link paragraph, no behavioral claims changed; `samples/Uno.Toolkit.Samples/Content/Controls/FlexPanelSamplePage.xaml{,.cs}`; no `controls-styles.md` / `lightweight-styling.md` style changes (D6). Work state: done per source (P5 checked): 11-section gallery page, `FlexPanelPlaygroundNestedPage`, `doc/controls/FlexPanel.md`, the cross-link, a `doc/toc.yml` entry; progress.md adds P5b, `doc/controls/walkthroughs/FlexPanel.howto.md` (13 recipes). Not done per source: the WASM stress profile ("risk 3 stays open").

## FlexPanel: phases and gates
- source: specs/flexpanel-import/spec.md (Phases); specs/flexpanel-import/progress.md (phase table, Still open)
- type: protocol
- content: P0 Approval: done. P1 Engine import: done. P2 Tier-1 conformance (gate: 100% green on desktop before any adapter work): done. P3 Adapter: done. P4 Cross-platform validation: NOT done (unchecked in spec.md, "desktop ✅, WASM and Skia mobile outstanding", rounding matrix not run; progress.md marks it "deliberately deferred" and "untouched"). P5 Sample + docs: done, except the WASM stress profile. P6 Review ("Release build zero-warning on every Skia TFM; `/review-panel`; PR against #17 with the deferred list as follow-up issues"): NOT done (unchecked in both files). The "Review pass — PR #1639 (2026-09-28) ✅" in progress.md is a separate, completed review pass and is not recorded by the source as closing P6.

## FlexPanel: open risks
- source: specs/flexpanel-import/spec.md (Risks and open questions); specs/flexpanel-import/progress.md (Still open, Open)
- type: nfr
- content: Risk 1, rounding parity across the Skia heads (rated highest): open, `YogaRoundingTest` at scale factors 1.0/1.25/1.5/2.0 on desktop/Skia, WASM and Skia mobile is the gate; all corpus assertions route through a single `YogaAssert.Equal` shim so a tolerance can be introduced in one place. Risk 2, min-content pre-measure: closed by R1. Risk 3, WASM cost (a 200-child stress case profiled on WASM before docs recommend `FlexPanel` for list rows): open, not run. Risk 4, fork drift: pin the SHA in `Layout/Yoga/README.md`; "re-sync deliberately, never opportunistically". Risk 5, vendor or reference: vendoring confirmed in P0; "If Microsoft later factors the panel into a layout-only multi-target package, revisit." Risk 6, name: `FlexPanel` kept in P0.

---

# ZoomContentControl re-fit on AdditionalMargin (specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md)

## ZoomContentControl: design constraint for the AdditionalMargin change
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Design; Expected behavior; Out of scope)
- type: api-contract
- content: Type: bug fix / behavioral consistency, area `Controls/ZoomContentControl`. `OnAdditionalMarginChanged` should mirror `OnViewportSizeChanged`: call `UpdateScrollDetails()` (which applies `AutoFitToCanvas` / `AutoCenterContent`, then scrollbars) and then raise `ViewportSizeChanged`. Reuse the single existing "re-apply layout" path; no new state. When both auto flags are `false`, `ZoomLevel` and position are left unchanged. Out of scope: no public API additions or changes (`AdditionalMargin`, `AutoFitToCanvas`, `AutoCenterContent` unchanged); no change to how the fit/center math works, only to when it re-runs. Work state: not stated in source. The spec describes "Current behavior" as not re-fitting and carries no status marker, checklist or test result.

## ZoomContentControl: required tests
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Tests)
- type: protocol
- content: Runtime tests under `src/Uno.Toolkit.RuntimeTests/Tests/`, red/fix/green: `When_AdditionalMarginIncreases_AndAutoFit_ThenRefitsToSmallerZoom` (FR-1/FR-2; fails before the fix, passes after) and `When_AdditionalMarginChanges_AndAutoFitDisabled_ThenZoomUnchanged` (FR-3). Work state: not stated in source.

---

# Fluent default styles (specs/fluent-styles/progress.md)

## Fluent default styles: scope and goal
- source: specs/fluent-styles/progress.md (header)
- type: api-contract
- content: Umbrella #1325, scoped for 7.1 to #1326 (NavigationBar), #1327 (TabBar), #1328 (Chip). CardContentControl (#1329) is out of scope. Goal: the default styles (no design-system package, plain WinUI Fluent theme) look and behave like WinUI 3 Fluent controls. Style-only: no new control features, no public C# API changes. Work state: in progress per source. Plan items checked: issue read/audit/source verification, plan check-in, Fluent-only QA host and baseline screenshots. Plan items unchecked: Chip ("implemented; see Chip status"), TabBar, NavigationBar, final cross-control review and PR(s). The status of TabBar and NavigationBar is party to a WARNING in INGEST-CONFLICTS.md.

## Fluent default styles: shared design rules
- source: specs/fluent-styles/progress.md (Design, intro and Shared)
- type: api-contract
- content: Every color goes through a per-control lightweight key with `Default`, `Light` and `HighContrast` dictionaries, as WinUI does. Existing key names stay; new keys are additive. Samples: a `FluentTemplate` section on the Chip, TabBar and NavigationBar pages showing the default styles; list `Design.Fluent` in `SupportedDesigns`. Docs: split each control page's styling and lightweight-styling sections into Default (Fluent) and Material/Simple; add default keys to `controls-styles.md`. Do not reference `AppBarButtonLabelFontSize` (missing in Uno). Work state: Chip part reported done; TabBar and NavigationBar parts unchecked in this source.

## Fluent default styles: Chip design (#1328)
- source: specs/fluent-styles/progress.md (Design, Chip; Chip status)
- type: api-contract
- content: Model `DefaultToggleButtonStyle`, pill-shaped. Brushes per state from the `ToggleButton*` mapping (accent fill when checked), including CheckedDisabled, Indeterminate and focus visuals. Metrics: height 32, full corner radius, 1px border, 14px text, 16px icon, remove button with hover/pressed states. No `ElevatedView`, no state overlay, no character spacing. Visibility without external converters. Keep `PART_RemoveButton`, `ContentPresenter` and the `Icon`/`IconTemplate`/`CanRemove` bindings. ChipGroup default: horizontal panel, spacing 8. Work state: reported implemented ("Chip status / Done": `DefaultChipStyle` rewritten; `IconStates` visual-state group; implicit `Chip` and `ChipGroup` styles; `ChipDefaultStyleTests` 21 pass; `ChipGroupTests` 21, `ItemsRepeaterChipTests` 15, `ThemeCompatibilityTests` 7 pass on the Material desktop head; Release desktop build of base, Material and Simple libraries zero warnings; Fluent sample section; docs split; contract and skeptic reviews run). The plan checkbox for Chip remains unchecked. Open per source: (1) Material apps, a bare `ChipGroup` now gets the toolkit's horizontal panel, "Needs a decision: keep, or add a Material implicit ChipGroup style"; (2) focus appearance unverified; (3) not run: hot-reload tests, WebAssembly, Android, iOS, WinAppSDK builds; (4) PR must list the removed default keys (`Chip*Focused`, `ChipStateOverlay*`, `ChipElevation*`, `ChipContentMinHeight`, `ChipSize`), the re-valued metrics, and that `Elevation` has no effect in the default style; (5) the remove button has no automation name here ("the accessibility branch sets it in code").

## Fluent default styles: TabBar design (#1327)
- source: specs/fluent-styles/progress.md (Design, TabBar)
- type: api-contract
- content: Top: model `SelectorBar` (transparent items, text states, 3px accent pill indicator under the selected item), using the existing selection-indicator feature. Bottom and Vertical: model NavigationView items (subtle fill on hover/pressed, accent indicator, icon above label for bottom). New keyed styles; `Base*` styles stay neutral so Material/Simple/Cupertino are unaffected. Replace legacy `SystemControl*` values with Fluent tokens under the same 14 keys. Keep `TabBarListPanel`, both indicator presenters, all state names, `TabBarHeightOrWidth`. Related fact from the same source: `DefaultTabBarStyle` is the base of the Material, Simple and Cupertino sliding-segmented styles, so setter changes cascade; 14 `TabBarItem*` keys are exposed through the Markup API. Work state: plan item unchecked in this source; no TabBar status section. specs/lessons.md records Fluent TabBar (#1327) work dated 2026-11-17. See INGEST-CONFLICTS.md (WARNING).

## Fluent default styles: NavigationBar design (#1326)
- source: specs/fluent-styles/progress.md (Design, NavigationBar)
- type: api-contract
- content: Model `DefaultCommandBarStyle` + `NavigationBackButtonNormalStyle`. Height 48, transparent background, title in `SubtitleTextBlockStyle` metrics (20 SemiBold). Back button 40x36 with glyph E72B and Subtle fill states; a real icon on WinAppSDK too. Primary commands use the stock `DefaultAppBarButtonStyle` metrics; overflow uses the stock flyout look. HighContrast dictionary; remove dead setters and stale comments. Keep `NavigationBarPresenter`, `XamlNavigationBarCommandBar`, `ContentControl`, the CommandBar parts, and the column order `UpdateHeaderContentAlignment` relies on. Related fact from the same source: local two-way bindings on the inner CommandBar beat its style setters, so setters belong on the `NavigationBar` style. Work state: plan item unchecked in this source; no NavigationBar status section. specs/lessons.md records Fluent NavigationBar style (#1326) work dated 2026-11-16. See INGEST-CONFLICTS.md (WARNING).

## Fluent default styles: QA procedure per control
- source: specs/fluent-styles/progress.md (QA at each step)
- type: protocol
- content: For each control, in order: (1) Baseline screenshots of the current default style, Light and Dark, in a Fluent-only host (scratch app with only `XamlControlsResources` + `ToolkitResources`, not committed). (2) Red: runtime tests that fail on `main` (template applies without a design package, parts present, key brushes resolve per theme, key metrics). (3) Implement, then green; run the control's existing test classes and hot-reload tests. (4) Visual check against the WinUI model in Light, Dark, HighContrast; rest, hover, pressed, selected, disabled, focus; compare with the baseline. (5) Regression: Material, Simple and Cupertino sample pages for that control look unchanged. (6) Release build of the changed libraries with zero warnings; restore `Generated/`. (7) Reviewer pass (quality, contract, skeptic) on the diff before moving to the next control.

## Fluent default styles: verified facts shaping the work
- source: specs/fluent-styles/progress.md (Verified facts (2026-11-16))
- type: api-contract
- content: Checked against `main` (`b587c557`), `microsoft/microsoft-ui-xaml` `main`, `CommunityToolkit/Windows` `main` and `unoplatform/uno` `release/stable/7.0`. NavigationBar native renderers on Android/iOS: stale claim, removed in `1f421f67`; one managed CommandBar template on every target. Chip default is a copy of the Material v2 template without ripple; TabBar uses legacy UWP `SystemControl*` brushes; NavigationBar already uses Fluent brushes but has gaps; none reference Material keys. No `Segmented` type in WinUI; the Segmented spec shipped as `SelectorBar` (WinAppSDK 1.5); the boxed look exists only in Community Toolkit `Segmented`. No chip/pill control or style in WinUI source; the reference is the Pill in the Windows UI Kit Figma file (image in #1328). Docs: all three lightweight-styling tables show Material values; NavigationBar's table also disagrees with the Material code. `DefaultChipStyle` was not implicit and was referenced nowhere, and used converters the base toolkit does not define. No sample head runs without a design-system package.

## Fluent default styles: out of scope, to file separately
- source: specs/fluent-styles/progress.md (Out of scope, to file separately)
- type: api-contract
- content: NavigationBar `ClosedDisplayMode`, `OverflowButtonVisibility`, `DefaultLabelPosition` never reach the inner CommandBar (`NavigationBarPresenter.SetBindings`). TabBarItem `Disabled` state sits in its own group and the code never returns to `Enabled` (not yet reproduced). TabBarItem badge has no default-template support. Dead code: `NavigationBarTemplateSettings`, `TabBarTemplateSettings.SelectionIndicatorMaxSize`. Work state: the source does not state whether these were filed. Note: specs/tabbar-infobadge/progress.md records TabBar InfoBadge merge preparation (PR #1142) with Material and Simple badge support as completed checklist items; neither document references the other.
