# Decisions (synthesized intel)

Ingest set contains 0 ADR-classified documents. No decision in this file is locked: every
classification has `locked: false`. Entries below are limited to items the SPEC-classified sources
themselves label as decisions (`D1`-`D9`, `R1`-`R6`, or a "Decisions" heading), plus the
review outcomes and the P0 approval that the FlexPanel spec records as confirmed choices. `status` uses the
contract's `locked|proposed` slot and is `proposed` (meaning: not locked) for every entry; the
implementation state reported by the sources is carried on the separate `work-state` line.

Decision-labelled content inside DOC-classified sources is NOT promoted here. It is kept in
`context.md` (see the pointer list at the end of this file).

Paths are relative to the repo root `/Users/steve/src/uno.toolkit.ui`.

---

## FlexPanel D1: Additive new control; AutoLayout untouched
- source: specs/flexpanel-import/spec.md (Design decisions, D1)
- status: proposed
- decision: `FlexPanel` is a new, additive control. `AutoLayout` is not modified, renamed or deprecated. No shared base class, no shared enums, no "unified" property set. Convergence, if it ever happens, is a separate decision with its own breaking-change budget.
- scope: FlexPanel, AutoLayout
- work-state: implemented per source. FR-9 (AutoLayout unchanged) reported re-verified in P2 and P3 (specs/flexpanel-import/progress.md). The spec's audit notes D1's justification is narrower than its Summary suggests: G1 (absolute-position semantics), G2 (negative spacing), G4 (frame chrome).

## FlexPanel D2: Vendored code is physically isolated and marked
- source: specs/flexpanel-import/spec.md (Design decisions, D2, with the P1 namespace correction and R3)
- status: proposed
- decision: Adapter lives in `src/Uno.Toolkit.UI/Controls/FlexPanel/` (`FlexPanel.cs`, `FlexPanel.Properties.cs`); the vendored Yoga engine lives in `src/Uno.Toolkit.UI/Layout/Yoga/` with a scoped `.editorconfig` and a `README.md` pinning the upstream URL and commit SHA ("do not hand-edit"). Engine namespace is `Uno.Toolkit.UI.Yoga` (the originally planned `Uno.Toolkit.UI.Layout` is unavailable because `Uno.Toolkit.UI` already declares `public enum Layout`).
- scope: FlexPanel, vendored Yoga engine, namespaces, file layout
- work-state: implemented per source (P1 done). The D2 table stating that 6 vendored enums are public in `Uno.Toolkit.UI` is marked superseded by R3 in the same document: vendored enums are now `internal` and the import adds no public surface.

## FlexPanel D3: `Padding`, not `FlexPadding`; keep `FlexMinWidth` / `FlexMinHeight` naming
- source: specs/flexpanel-import/spec.md (Design decisions, D3)
- status: proposed
- decision: The container property is named `Padding` (there is no `Panel.Padding` to conflict with). Upstream naming is kept for `FlexMinWidth` / `FlexMinHeight`; the alternative `FlexPanel.MinWidth` was rejected because it would sit beside `FrameworkElement.MinWidth` with a different meaning.
- scope: FlexPanel public API naming
- work-state: implemented per source (P3 done; pinned by three padding tests named in specs/flexpanel-import/progress.md).

## FlexPanel D3b: `FlexLayoutDirection` members renamed `LTR`/`RTL` to `LeftToRight`/`RightToLeft` (rationale superseded)
- source: specs/flexpanel-import/spec.md (Design decisions, D3b, and the superseding note above it)
- status: proposed
- decision: Scripted rename of the vendored enum members; numeric values are not renumbered. The spec marks D3b's rationale as superseded by R2/R3: `FlexLayoutDirection` is no longer public. The scripted rename is kept "as it is harmless and avoids corpus churn".
- scope: vendored Yoga enums
- work-state: rename applied per source; public-API rationale superseded (see R2, R3).

## FlexPanel D4: Layout rounding is bound to `UseLayoutRounding`
- source: specs/flexpanel-import/spec.md (Design decisions, D4)
- status: proposed
- decision: `UseLayoutRounding = true` (default) sets `PointScaleFactor = XamlRoot.RasterizationScale`; `UseLayoutRounding = false` sets `PointScaleFactor = 0` so Yoga emits unrounded values. Upstream's lazy `SyncPointScaleLazy()` from `MeasureOverride` is kept; no `XamlRoot.Changed` subscription.
- scope: FlexPanel layout rounding
- work-state: implemented per source (P3 done), verified on desktop/Skia only. Cross-head rounding validation (spec risk 1, phase P4) is not done.

## FlexPanel D5: Follow the house `#if IS_WINUI` using-block convention
- source: specs/flexpanel-import/spec.md (Design decisions, D5)
- status: proposed
- decision: The adapter follows the `#if IS_WINUI` using-block pattern used by 107 files in `Uno.Toolkit.UI`. Adapter only; engine files need no guards.
- scope: FlexPanel adapter source conventions
- work-state: implemented per source (P3 done).

## FlexPanel D6: No Material/Cupertino styles
- source: specs/flexpanel-import/spec.md (Design decisions, D6); amendment in specs/flexpanel-import/progress.md (P5b, "Amendment to D6")
- status: proposed
- decision: `FlexPanel` is a templateless layout panel: no `Style`, no theme resources, no `controls-styles.md` Control Styles row, no `lightweight-styling.md` entries. Amendment recorded in progress.md: `controls-styles.md` does list `FlexPanel` in the control index at the top of the page; D6 is otherwise unchanged.
- scope: FlexPanel styling, docs
- work-state: implemented per source (P5 done).

## FlexPanel D7: Analyzer containment via a scoped `.editorconfig`, never global `NoWarn`
- source: specs/flexpanel-import/spec.md (Design decisions, D7)
- status: proposed
- decision: Any analyzer suppression for the vendored engine goes in the `.editorconfig` scoped to `src/Uno.Toolkit.UI/Layout/Yoga/`, never in the global `<NoWarn>`.
- scope: vendored Yoga engine, build analyzers
- work-state: implemented per source. Measured in P1: no suppressions were needed; the scoped `.editorconfig` carries only `indent_style = space` / `indent_size = 4` and a note directing future suppressions there.

## FlexPanel D8: The engine's static generation counter is accepted as-is
- source: specs/flexpanel-import/spec.md (Design decisions, D8); specs/flexpanel-import/progress.md (Open)
- status: proposed
- decision: `YogaAlgorithm`'s `private static uint s_currentGenerationCount` is recorded rather than refactored ("divergence from upstream must be paid for"). Layout runs on the UI thread on every Uno target.
- scope: vendored Yoga engine
- work-state: accepted per source. progress.md notes it is "worth revisiting" if the runtime-test runner ever runs tests in parallel.

## FlexPanel D9: Node cache lifetime is handled and still guarded by a leak test
- source: specs/flexpanel-import/spec.md (Design decisions, D9)
- status: proposed
- decision: `SyncYogaTree()` prunes `_nodeCache` against live `Children` on every layout pass; the residual window is guarded by tier-3 leak tests.
- scope: FlexPanel adapter, leak guard
- work-state: implemented per source. progress.md records that tier-3 tests caught a real leak (scratch collections left populated); the clears now sit in `finally` blocks and are repeated in `OnUnloaded`.

## FlexPanel review amendment R1: No automatic minimum; min-content probe removed
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R1)
- status: proposed
- decision: The minimum defaults to `0` (the Yoga / React Native default). `FlexMinWidth` / `FlexMinHeight` remain as explicit floors. The `ComputeMinContent` probe is removed. Supersedes FR-5 as originally written and closes spec risk 2.
- scope: FlexPanel min sizing
- work-state: done per source (specs/flexpanel-import/progress.md, "Review pass — PR #1639", checked).

## FlexPanel review amendment R2: `LayoutDirection` removed
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R2)
- status: proposed
- decision: `LayoutDirection` is removed; right-to-left comes from the inherited `FlowDirection`. Supersedes FR-7 as originally written.
- scope: FlexPanel RTL
- work-state: done per source (progress.md review pass, checked; `When_FlowDirectionRightToLeft_ThenMirroredVisually`).

## FlexPanel review amendment R3: FlexPanel owns its public enums
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R3)
- status: proposed
- decision: `Controls/FlexPanel/FlexEnums.cs` holds FlexPanel's own public enums (meaningful members only, default first). The vendored `FlexEnums.cs` is made `internal` by `import-yoga.py`; `FlexEnumMapping.cs` maps between the two by name. `FlexJustify.Auto/Stretch/Start/End`, `FlexAlign.Start/End`, `FlexPositionType.Static` and `FlexLayoutDirection` are gone from the public surface.
- scope: FlexPanel public enums, vendored enums
- work-state: done per source (progress.md review pass, checked).

## FlexPanel review amendment R4: Parent height mode scoped to a direct FlexPanel child
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R4)
- status: proposed
- decision: The parent's height mode applies only to a direct `FlexPanel` child rather than reaching every descendant through a `[ThreadStatic]`.
- scope: nested FlexPanel measurement
- work-state: done per source (progress.md review pass, checked; `When_InnerFlexPanelUnderGridRow_ThenFillsDefiniteSlot`).

## FlexPanel review amendment R5: Child `Min*` / `Max*` sizes are honored
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R5)
- status: proposed
- decision: Child `MinWidth`/`MaxWidth`/`MinHeight`/`MaxHeight` participate in layout (FR-4).
- scope: FlexPanel child sizing
- work-state: done per source (progress.md review pass, checked; three tests).

## FlexPanel review amendment R6: Attached-property snapshot cache removed
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), R6)
- status: proposed
- decision: The attached-property snapshot cache is removed (no profile behind it; it needed a static weak table).
- scope: FlexPanel adapter
- work-state: done per source (progress.md review pass, checked).

## FlexPanel review outcome: equality-guarding the `YogaNode` setters declined
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), "Declined")
- status: proposed
- decision: `YogaNode` setters are not equality-guarded; a guarded clean node would make Yoga serve a cached measurement and lose a child's new size.
- scope: vendored Yoga engine, FlexPanel adapter
- work-state: declined per source (no change made).

## FlexPanel review outcome: conformance corpus runs in every sample head
- source: specs/flexpanel-import/spec.md (Review amendments (PR #1639), "Accepted")
- status: proposed
- decision: The 544 active conformance tests compile into the runtime-test assembly and so into every sample head, WASM included; they never reach the NuGet package.
- scope: runtime tests, Yoga conformance corpus
- work-state: accepted per source.

## FlexPanel P0 approvals: vendoring confirmed, name `FlexPanel` kept
- source: specs/flexpanel-import/spec.md (Phases, P0 checked); specs/flexpanel-import/progress.md (phase table)
- status: proposed
- decision: P0 confirmed vendoring (spec risk 5) and the name `FlexPanel` (spec risk 6), and the v1/deferred API split.
- scope: FlexPanel
- work-state: done per source (P0 checked).

## Fluent default styles: Chip and ChipGroup default styles become implicit
- source: specs/fluent-styles/progress.md (Decisions (2026-11-16))
- status: proposed
- decision: Chip and ChipGroup default styles become implicit.
- scope: Chip, ChipGroup, default (Fluent) styles
- work-state: reported implemented under "Chip status / Done" in the same source ("Implicit `Chip` and `ChipGroup` styles"). An open item in the same source: Material has no implicit `ChipGroup` style, so a bare `ChipGroup` there now gets the toolkit's horizontal panel; "Needs a decision: keep, or add a Material implicit ChipGroup style." See INGEST-CONFLICTS.md (INFO).

## Fluent default styles: one PR per control, in the order Chip, TabBar, NavigationBar
- source: specs/fluent-styles/progress.md (Decisions (2026-11-16))
- status: proposed
- decision: One PR per control, in the order Chip, TabBar, NavigationBar.
- scope: Fluent default styles delivery
- work-state: in progress per source; the Chip, TabBar, NavigationBar and "Final cross-control review and PR(s)" plan items are all unchecked. See INGEST-CONFLICTS.md (WARNING on status).

## Fluent default styles: bugs found outside styling get their own issues and PRs
- source: specs/fluent-styles/progress.md (Decisions (2026-11-16))
- status: proposed
- decision: Bugs found outside styling get their own issues and PRs.
- scope: Fluent default styles delivery
- work-state: the source lists four items "Out of scope, to file separately"; it does not state whether they were filed.

## Fluent default styles: Top TabBar visual comparison (SelectorBar look vs boxed segmented look)
- source: specs/fluent-styles/progress.md (Decisions (2026-11-16))
- status: proposed
- decision: Build a visual comparison of the SelectorBar look and the boxed segmented look; possibly ship one as default and the other as an alternate style.
- scope: TabBar top style
- work-state: not stated in source (the TabBar plan item is unchecked).

---

Decision-labelled content in DOC-classified sources (kept in context.md, not promoted):

- specs/uno7-groundwork/progress.md, "Decisions": target frameworks kept (`net10.0-android`, `net10.0-ios`, `net10.0`, `net10.0-windows10.0.19041`; `net10.0-maccatalyst` gone); mobile builds behave like the plain Skia build; `ExtendedSplashScreen` uses the Skia implementation on Skia Android/iOS. See context.md topic "Uno Platform 7.0 groundwork". The first of these is party to a WARNING in INGEST-CONFLICTS.md.
- specs/safearea-bounds-guard/recap.md, "Key Design Decisions" (4 items). See context.md topic "SafeArea bounds-transition guard".
- specs/skeleton/progress.md, "Decisions for the author" A-D (A and B resolved, C and D not recorded as resolved). See context.md topic "SkeletonView".
