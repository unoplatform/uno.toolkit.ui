# Requirements (synthesized intel)

Ingest set contains 0 PRD-classified documents. Entries below are limited to requirements the
SPEC-classified sources themselves label `FR-n`. Because two specs both use `FR-1`..`FR-4`, IDs are
namespaced per feature. Non-functional requirements (`NFR-n`) are in `constraints.md` (type `nfr`).

Each entry carries a `work-state` line taken from the source's own markers. A requirement whose work
the sources report as completed is recorded as completed, not as open work. "Not stated" means the
source carries no status marker.

Paths are relative to the repo root `/Users/steve/src/uno.toolkit.ui`.

Summary of work-state:

- FlexPanel FR-1..FR-7, FR-9: implemented and tested on desktop/Skia per source (phases P1, P2, P3, P5 checked; PR #1639 review pass checked).
- FlexPanel FR-8: NOT verified beyond desktop/Skia (phase P4 unchecked); its premise is party to a WARNING.
- ZoomContentControl FR-1..FR-4: status not stated in source.

---

## REQ-flexpanel-fr-1
- source: specs/flexpanel-import/spec.md (Requirements, FR-1)
- description: `FlexPanel` is a `Panel` usable from pure XAML with no C# DSL, no framework opt-in, and no initialization call.
- acceptance: not stated as a dedicated test in source.
- scope: FlexPanel
- work-state: implemented per source (P3 Adapter checked in spec.md and progress.md); verified on desktop/Skia only.

## REQ-flexpanel-fr-2
- source: specs/flexpanel-import/spec.md (Requirements, FR-2)
- description: Every property in the spec's container and attached-property API tables is a `DependencyProperty` with a CLR wrapper; attached properties follow the `Get/Set<Name>(DependencyObject)` convention and each has XML docs naming its CSS equivalent.
- acceptance: not stated as a dedicated test in source. progress.md (review pass) records "XML docs on every `*Property` field (19)" as done, and the accessor fix `GetFlexMinWidth`/`SetFlexMinWidth` (upstream named them `Get/SetMinWidth`).
- scope: FlexPanel public API
- work-state: implemented per source (P3 checked; review pass checked).

## REQ-flexpanel-fr-3
- source: specs/flexpanel-import/spec.md (Requirements, FR-3)
- description: Changing any container or attached property invalidates measure and produces a new layout pass.
- acceptance: `When_AttachedPropertyChanges_ThenLayoutUpdates` (FR-3 for one attached and one container property).
- scope: FlexPanel
- work-state: implemented per source (P3 checked); desktop/Skia only.

## REQ-flexpanel-fr-4
- source: specs/flexpanel-import/spec.md (Requirements, FR-4; review amendment R5)
- description: Child `Margin`, `Width`, `Height`, `MinWidth`/`MaxWidth`, `MinHeight`/`MaxHeight` and `Visibility="Collapsed"` participate in layout without attached properties (margin edges, definite dimensions, min/max clamps, `Display: None` respectively).
- acceptance: `When_ChildMaxWidthSet_ThenGrowStopsAtMax`, `When_ChildMinWidthSet_ThenShrinkStopsAtMin`, `When_ChildMaxHeightSet_ThenStretchStopsAtMax` (FR-4 / R5); `When_ChildCollapsed_ThenExcludedFromLayoutAndGap`; `When_ChildMarginSet_ThenNotDoubleCounted`.
- scope: FlexPanel child participation
- work-state: implemented per source (P3 checked; R5 checked in progress.md review pass: three tests red before, green after); desktop/Skia only.

## REQ-flexpanel-fr-5
- source: specs/flexpanel-import/spec.md (Requirements, FR-5, "Revised in review, R1")
- description: There is no CSS §4.5 automatic minimum: the default minimum is `0`, as in Yoga and React Native. `FlexMinWidth` / `FlexMinHeight` set an explicit floor on their own physical axis, whatever `Direction` is.
- acceptance: `When_FlexMinWidthNotSet_ThenChildShrinksBelowItsContent`, `When_FlexMinWidthSet_ThenChildDoesNotShrinkBelowIt`, `When_FlexMinHeightSet_InRow_ThenAppliesToHeight`, `When_FlexMinWidthZero_ThenChildShrinksBelowContent`. The source states the original `When_AutoMin_*` test was vacuous.
- scope: FlexPanel min sizing
- work-state: implemented as revised per source (R1 checked in progress.md review pass). The pre-R1 auto-min behaviour is superseded and is not a current requirement.

## REQ-flexpanel-fr-6
- source: specs/flexpanel-import/spec.md (Requirements, FR-6)
- description: `UseLayoutRounding=false` disables Yoga's pixel-grid rounding (`PointScaleFactor=0`); `true` tracks `XamlRoot.RasterizationScale`.
- acceptance: `When_UseLayoutRoundingFalse_ThenFractionalArrangePreserved`; progress.md adds `When_UseLayoutRoundingTrue_ThenArrangeSnapsToPixelGrid`.
- scope: FlexPanel layout rounding
- work-state: implemented per source (P3 checked); desktop/Skia only. Note: specs/tabbar-infobadge/progress.md reports "The FlexPanel layout-rounding test failed with the same assertion on both branches" during a macOS desktop Release run (see INGEST-CONFLICTS.md, INFO).

## REQ-flexpanel-fr-7
- source: specs/flexpanel-import/spec.md (Requirements, FR-7, "Revised in review, R2")
- description: RTL comes from `FlowDirection`, as for any panel: the engine always lays out left-to-right and the platform mirrors, `Left`/`Right` insets included.
- acceptance: `When_FlowDirectionRightToLeft_ThenMirroredVisually` (checked through a transform to a left-to-right ancestor, since layout slots are not mirrored).
- scope: FlexPanel RTL
- work-state: implemented as revised per source (R2 checked in progress.md review pass). The original FR-7 text (a `LayoutDirection` property as the only RTL input; `FlexPanel` ignores `FlowDirection`) is kept in the spec "for the record" and is superseded; it is not a current requirement.

## REQ-flexpanel-fr-8
- source: specs/flexpanel-import/spec.md (Requirements, FR-8, "Narrowed in P1")
- description: Layout is identical across the Skia heads (desktop/Skia, WASM, and Skia mobile) for the conformance corpus, modulo documented rounding. Verbatim parenthetical from the source, kept because it is party to a WARNING:

  DATA_k7Qm2xLp_START
  (Narrowed in P1: Uno 7.0 removes the native `-ios` / `-android` / `-windows` / `-maccatalyst` targets, work already underway in this repo on `dev/mazi/uno7-groundwork`. Library projects have a single non-native TFM, and `-p:TargetFrameworkOverride=desktop` resolves to it alone. Costs nothing here — the engine is pure managed `float` math with no platform API, no `#if`, and no TFM-conditional code.)
  DATA_k7Qm2xLp_END

- acceptance: Tier 1 + tier 2 on the Skia heads; `YogaRoundingTest` at scale factors 1.0/1.25/1.5/2.0 on desktop/Skia, WASM and Skia mobile is the gate (spec risk 1, phase P4).
- scope: FlexPanel cross-head parity, target frameworks
- work-state: NOT complete per source. P4 is unchecked in spec.md ("desktop ✅, WASM and Skia mobile outstanding. Rounding matrix (risk 1) not run.") and marked "deliberately deferred" / "untouched" in progress.md. Every recorded result is desktop/Skia only.
- conflict: the target-framework premise in the parenthetical contradicts specs/uno7-groundwork/progress.md ("Decisions"). Both variants are preserved; see INGEST-CONFLICTS.md (WARNING). Not resolved here.

## REQ-flexpanel-fr-9
- source: specs/flexpanel-import/spec.md (Requirements, FR-9)
- description: `AutoLayout`'s public API and behavior are byte-for-byte unchanged; its existing runtime tests pass untouched.
- acceptance: existing `AutoLayoutTest` runtime tests pass; `git diff` against the fork point is empty for `src/Uno.Toolkit.UI/Controls/AutoLayout/` and `src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs`.
- scope: AutoLayout
- work-state: verified per source (progress.md P2: `AutoLayoutTest` 119 passed / 0 failed / 1 skipped, empty diff; re-verified in P3).

---

## REQ-zoomcontentcontrol-fr-1
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Requirements, FR-1)
- description: A change to `AdditionalMargin` re-runs the auto fit/center pass (via `UpdateScrollDetails`).
- acceptance: `When_AdditionalMarginIncreases_AndAutoFit_ThenRefitsToSmallerZoom` (repro/regression guard for FR-1/FR-2; fails before the fix, passes after).
- scope: ZoomContentControl, AdditionalMargin
- work-state: not stated in source (the spec has no status marker, checklist or result record).

## REQ-zoomcontentcontrol-fr-2
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Requirements, FR-2)
- description: With `AutoFitToCanvas="True"`, increasing `AdditionalMargin` decreases the fitted `ZoomLevel` (content fits the reduced usable viewport); decreasing it increases the fitted `ZoomLevel`.
- acceptance: `When_AdditionalMarginIncreases_AndAutoFit_ThenRefitsToSmallerZoom`.
- scope: ZoomContentControl, AutoFitToCanvas
- work-state: not stated in source.

## REQ-zoomcontentcontrol-fr-3
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Requirements, FR-3)
- description: With `AutoFitToCanvas="False"`, an `AdditionalMargin` change does not alter `ZoomLevel` (no forced re-fit).
- acceptance: `When_AdditionalMarginChanges_AndAutoFitDisabled_ThenZoomUnchanged`.
- scope: ZoomContentControl, AutoFitToCanvas
- work-state: not stated in source.

## REQ-zoomcontentcontrol-fr-4
- source: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md (Requirements, FR-4)
- description: Scrollbars are still updated and `ViewportSizeChanged` is still raised on an `AdditionalMargin` change (no regression).
- acceptance: not stated as a dedicated test in source.
- scope: ZoomContentControl, scrollbars, ViewportSizeChanged
- work-state: not stated in source.
