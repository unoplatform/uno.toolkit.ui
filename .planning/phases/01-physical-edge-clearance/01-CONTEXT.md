# Phase 1: Physical edge clearance - Context

**Gathered:** 2026-12-17
**Status:** Ready for planning

<domain>
## Phase Boundary

Developers can keep content clear of selected physical edges with either the SafeArea control or the attached properties, in the same settled layout. Phase 1 delivers four requirements:

- **API-01** keeps the public API, flag values and defaults.
- **EDGE-01** makes each selected physical edge clear its own obstruction in both reading directions.
- **SPACE-01** keeps minimum spacing in padding and margin modes and accounts for ancestor clearance.
- **API-02** gives the control and attached forms equivalent clearance.

Phase 1 covers **static, settled geometry only**. Later phases cover the rest:

- Phase 2: changing window bounds, the orientation check and the Android bounds-transition guard.
- Phase 3: runtime changes to `Insets` and `Mode`.
- Phase 4: keyboard behavior.
- Phase 5: reload, reparenting and teardown.

</domain>

<decisions>
## Implementation Decisions

### Carried forward (locked at project level, not re-discussed)
- **D-01:** The public API, flag values and defaults stay unchanged: `Insets=None` and `Mode=Padding`. `VisibleBounds` selects the four physical edges, and `All` adds `SoftInput`. Do not add flags, aliases or opt-in spacing.
- **D-02:** Each selected edge uses the greater of its original spacing and its remaining overlap. The two are never added. With 40 units of overlap and 16 units of original spacing, the result is 40. If a parent clears 24, the child keeps 16. Full parent protection adds nothing.
- **D-03:** `Left`, `Right`, `Top` and `Bottom` name **physical** screen edges in both left-to-right and right-to-left layouts.
- **D-04 [informational]:** Every fix follows red/fix/green: a failing sample-hosted MSTest comes first, then the fix, then a passing rerun. The test stays as regression coverage.

### Evidence bar
- **D-05:** Hosted runtime tests on **Desktop and WebAssembly** carry the Phase 1 geometry, with obstructions simulated through the internal `SafeArea.SafeAreaOverride`. One spot check per mobile platform then confirms that real insets reach the same code path. The full device matrix (rotation, cutouts, navigation modes, iPhone Duo side changes) waits for Phase 2.
- **D-06:** Run the spot check on an **iOS Simulator** using a notched iPhone in landscape, which gives real asymmetric left and right insets. Also run it on an **Android emulator** with a display cutout or gesture navigation. Physical devices are not required for Phase 1.
- **D-07:** Each Phase 1 test checks **both** of these:
  - the content's **rendered on-screen rectangle** is inside the visible bounds by the expected clearance;
  - the applied `Padding` or `Margin` `Thickness` has the expected value.

  The rendered check catches RTL mirroring and template-path errors that a Thickness-only check misses. The Thickness check gives diagnostic detail when a test fails.
- **D-08 [informational]:** Record any check that cannot run in a gap table in the phase `VERIFICATION.md`, for example a simulator limitation or a WASM runner restriction. Give each row the check, the target, the result or the reason it was not run, and a follow-up. Do not put this table in the consumer guide or only in the PR body.

### Sample shape
- **D-09:** Add **one new nested sample page** that shows the SafeArea control and an attached SafeArea, for example on a `Border`, **side by side**. Both get the same settings and the same simulated obstruction, so any parity difference is visible. Keep the two existing nested pages unchanged, including their navigation and AutomationIds. Add a launch button on `SafeAreaSamplePage` next to the existing ones.
- **D-10:** The new page has edge checkboxes, a Padding/Margin switch and a per-side simulated obstruction, as the existing pages do. It also has:
  - an **RTL toggle** that switches `FlowDirection`, to show EDGE-01;
  - an **original spacing input** for the original Padding or Margin per side, to show the minimum-spacing rule;
  - **parent protection**: an adjustable spacing on a parent that wraps both forms, to show ancestor clearance;
  - a **live readout** under each form of the applied Thickness and the measured clearance of the content.
- **D-11:** Any change to edges, mode or original spacing **rebuilds both demo elements** with the new settings, rather than changing loaded elements in place. The Phase 1 demo then shows settled geometry only and does not depend on Phase 3 runtime-change behavior (SPACE-02/03). Phase 3 can add a "live" mode to the same page later.
- **D-12:** The side-by-side layout is a **reusable fixture under `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/`**. The Phase 1 runtime tests host it directly, and the sample page wraps it with its controls, so the tests and the sample use the same geometry. All three sample heads (Material, Cupertino, Simple) already reference `Uno.Toolkit.RuntimeTests.csproj` with no condition.

### Claude's Discretion
- **Control/attached parity details (API-02).** The user did not discuss this, so research and planning decide it. Constraints:
  - compare by the **rendered content rectangle**, per D-07;
  - "both forms support the operation" means attached targets that `PaddingHelper.TryUpdatePadding` accepts in Padding mode, plus Margin mode on any `FrameworkElement`. `TryUpdatePadding` has a fast path for `Grid`, `StackPanel`, `Control`, `ContentPresenter` and `Border`, and a fallback that looks up a `Padding` dependency property on any other `FrameworkElement`. Targets with neither (for example `Image` or `Canvas`) are silently not updated;
  - the control's `SoftInput` template path, which wraps content in a `ScrollViewer`, is excluded from parity, as API-02 allows.

  Whether an unsupported padding target should get an additive warning log is up to the planner. It must stay within D-01: no behavior or API change.
- **Skipped `NestedSafeArea_ApplyCount` test (#1467) and defects found in phase.** Research and planning decide whether to restore the skipped test. Follow AGENTS.md: do not delete it, and do not add new `[Ignore]` attributes. Defects that new Phase 1 tests expose in Phase 1 requirements are fixed in this phase under D-04. Defects outside those requirements are logged for the right later phase.
- Test naming, the fixture API and the sample visuals follow repo conventions.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Scope and acceptance
- `.planning/ROADMAP.md` § "Phase 1: Physical edge clearance": goal, success criteria 1–4, and "Verification for every phase".
- `.planning/REQUIREMENTS.md`: API-01, API-02, EDGE-01, SPACE-01, § Acceptance Criteria (the 40/16/24 example and asymmetric values in both reading directions) and § Definition of Done.
- `.planning/PROJECT.md` § Constraints and § Key Decisions: API and defaults preserved, approval needed before commits and publication, low layout allocation, subscription teardown kept.
- `AGENTS.md`: red/fix/green, no `Assert.Inconclusive`, no new `[Ignore]`, warning-free Release build, TestPages fixtures, shared sample placement, doc updates.

### SafeArea implementation
- `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs`: `UpdateInsets`, `CalculateVisibilityInsets`, `CalculateAppliedInsets`, `ApplyInsets`, `GetRelativeBounds` and `UpdateSafeAreaOverride`.
- `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.Properties.cs`: the public `Insets` and `Mode` DPs and the internal `SafeAreaOverride` DP.
- `src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.xaml`: the control template. `Padding` maps to `SafeAreaPresenter.Margin`, and the `SoftInput` state switches to a `ScrollViewer` presenter.
- `src/Uno.Toolkit.UI/Helpers/PaddingHelper.cs`: which owner types can take padding. It has a typed fast path and a fallback that looks up a `Padding` dependency property.

### Tests and samples
- `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs`: the existing coverage. This includes the skipped `NestedSafeArea_ApplyCount`, which uses `SafeAreaOverride` on nested grids, and the `SystemBars_*` cases.
- `samples/Uno.Toolkit.Samples/Content/Controls/SafeAreaSamplePage.xaml(.cs)`: the sample entry page where the new launch button goes.
- `samples/Uno.Toolkit.Samples/Content/NestedSamples/SafeAreaSamplePage_NestedPage.xaml(.cs)` and `SafeArea_Control_NestedPage.xaml(.cs)`: the existing mask, mode and override UI patterns to follow. Leave both pages unchanged.
- `.planning/codebase/TESTING.md` and `.planning/codebase/CONCERNS.md` (ignored-test entries for #1467 and #1203).

### Research and platform evidence
- `.planning/research/PITFALLS.md`: pitfall 1 (an override test can miss a rejected inset; Phase 2 owns the orientation check) and the RTL, partial-ancestor and margin/padding test guidance.
- `.planning/research/SUMMARY.md` § Sources: Apple and Android platform guidance for the spot checks.
- `.planning/research/STACK.md` § Installation and version compatibility: the SDK pin is `7.1.0-dev.478`, but cached assets are `7.0.0-dev.1574`. Verify the resolved Uno package after a fresh restore before blaming upstream.
- `specs/safearea-bounds-guard/recap.md`: the Android single-deferral guard. Do not change it in Phase 1.

### Consumer guidance
- `doc/controls/SafeArea.md`: update it for physical-edge semantics in RTL, the minimum-spacing rule, ancestor clearance and control/attached equivalence.

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `SafeArea.SafeAreaOverride` (internal attached DP): simulates an obstruction per element by synthesizing visible bounds from `XamlWindow.Current.Bounds`. It is visible to `Uno.Toolkit.RuntimeTests` and the sample apps through `InternalsVisibleTo`, and the existing nested sample pages already use it.
- `SafeAreaDetails.EffectiveInsetsApplied` (internal event) and the DEBUG test hooks (`TestHook_InvokeUpdateInsets` and others): observe and drive inset application in tests.
- `PaddingHelper.TryUpdatePadding`: decides which owner types the attached Padding mode can affect. It has a typed fast path for five types and a fallback that looks up a `Padding` dependency property.

### Established Patterns
- **How ancestor clearance is measured:** `CalculateVisibilityInsets` uses `Math.Min(visibleEdge − controlEdge, windowInset)` with the control's on-screen rectangle (`TransformToVisual(null)`). So any ancestor spacing counts toward clearance, whether a parent SafeArea, a plain Margin or alignment. This matches SPACE-01's "remaining overlap".
- **When original spacing is read:** `_originalPadding` and `_originalMargin` are read **once** in the `SafeAreaDetails` constructor, which runs when `Insets`, `Mode` or `SafeAreaOverride` is first set. Under D-11 the sample and tests set the original spacing **before** SafeArea attaches. Whether XAML attribute order or style-applied Padding affects this read is a research question for SPACE-01.
- **The control's inset path:** the SafeArea control is its own owner. Insets go into its own `Padding`, which the template applies as `SafeAreaPresenter.Margin`. The attached form writes the target's `Padding` or `Margin` directly. Parity therefore means comparing rendered content positions, not raw property values.
- Insets are snapped to physical pixels (`SnapToPhysicalPixels`) before being applied. Tests should compare with a pixel tolerance or with snapped expectations.

### Research Flags (for the phase researcher)
- **RTL is not handled anywhere today.** Neither the SafeArea source, the tests nor `doc/controls/SafeArea.md` mention `FlowDirection` or RTL. Hypothesis, not yet verified on Uno's Skia renderer: under `FlowDirection=RightToLeft`, `Thickness.Left` and `Thickness.Right` are mirrored, and `TransformToVisual` bounds may also be affected. Check whether a physical-left obstruction currently pads the visual right, and how original spacing pairs with physical edges in RTL. EDGE-01 and D-03 require physical-edge behavior.
- **Orientation check:** `AreBoundsAspectRatiosConsistent` reads the real `ApplicationView.VisibleBounds` and `Window.Bounds`, not the override. Phase 1 override-driven tests are unaffected unless the host window itself is near-square. Phase 2 owns any fix (see PITFALLS §1).
- The skipped `NestedSafeArea_ApplyCount` covers nested ancestor protection. Find out why it fails since the net9 bump before deciding whether to restore it.

### Integration Points
- New fixture: `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/` (D-12).
- New nested sample page: `samples/Uno.Toolkit.Samples/Content/NestedSamples/`, launched from `SafeAreaSamplePage` (D-09).
- New tests: `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs`, or a sibling file following its conventions.
- Doc: `doc/controls/SafeArea.md`.

</code_context>

<specifics>
## Specific Ideas

- The sample readout should let a maintainer check the 40/16/24 example by eye, without a debugger: original 16, overlap 40, parent clearance 24.
- iOS spot check: a notched iPhone simulator in landscape gives real, asymmetric left and right insets, which is the most direct real-world check of EDGE-01.

</specifics>

<deferred>
## Deferred Ideas

- A "live" mode on the new sample page that changes `Insets` and `Mode` on loaded elements belongs to Phase 3 (SPACE-02/03).
- The full mobile device matrix belongs to Phase 2: rotation, cutouts in both landscape directions, gesture and three-button navigation, iPhone Duo side changes, and the API 35+ status bar background.

</deferred>

---

*Phase: 01-physical-edge-clearance*
*Context gathered: 2026-12-17*
