# Uno Toolkit.UI requirements — SafeArea & Edge-to-Edge Modernization

Approved by the maintainer · 2026-12-17

Developers can keep essential content readable and controls reachable as the usable window changes, without hard-coding device dimensions. The [approved scope](PROJECT.md) covers the existing SafeArea API on supported targets. The milestone labels below describe planning scope, independent of NuGet versions.

## v1 Requirements

### Public contract

- [ ] **API-01** Existing XAML and C# callers retain the public API, flag values and defaults of `Insets=None` and `Mode=Padding`. `VisibleBounds` selects four physical edges. `All` also selects `SoftInput`.
- [ ] **API-02** A SafeArea control and an attached SafeArea with equivalent geometry and settings give the same edge clearance where both forms support the operation. The control retains its keyboard-specific template behavior.

### Bounds and updates

- [ ] **EDGE-01** Each selected physical edge clears its own obstruction in either reading direction. Unselected edges keep their original spacing.
- [ ] **EDGE-02** When an obstruction changes sides without a resize, the previous side returns to its original spacing and the newly affected side gains protection.
- [ ] **EDGE-03** Settled square or near-square bounds produce the correct clearance even when the window and visible area have different orientations.
- [ ] **EDGE-04** After rotation, split or freeform resizing, folding or unfolding, content follows the new window and visible bounds without requiring another interaction.
- [ ] **EDGE-05** During system bar and window transitions, users retain responsive input and avoid inflated spacing from mismatched intermediate bounds.

### Spacing and runtime configuration

- [ ] **SPACE-01** Each protected edge retains the greater of its original spacing and its remaining overlap, in padding and margin modes. An ancestor that clears the edge leaves no extra inset for its child.
- [ ] **SPACE-02** Changing `Insets` on a loaded element updates newly selected edges and restores released edges. Clearing protection restores the original spacing.
- [ ] **SPACE-03** Switching between padding and margin on a loaded element restores the previous property and applies protection through the selected property only.

### Keyboard

- [ ] **KEY-01** With `SoftInput` selected, a focused field can be brought into view above a docked keyboard. Dismissal restores the spacing required by the remaining selected edges.
- [ ] **KEY-02** Without `SoftInput`, SafeArea adds no keyboard-specific spacing or focus movement. It still responds to platform changes in visible bounds.

### Lifecycle

- [ ] **LIFE-01** After unload and reload or a move to another parent, the same element uses its current position and ancestor protection on the next settled layout.
- [ ] **LIFE-02** Repeated attachment and removal leave no duplicate active handlers. After teardown, SafeArea subscriptions do not retain the detached element.

## Acceptance Criteria

Use the [bounds investigation](research/PITFALLS.md) and [package evidence](research/STACK.md) to distinguish source hypotheses from observed failures. Verify the resolved Uno version after a fresh restore. Compare actual window bounds, visible bounds, `WindowInsets` and rendered element positions. A window-wide inset and an element's remaining overlap can legitimately differ.

- Exercise the orientation check with real bounds inputs. For an 800 × 780 window, a 70-unit side obstruction leaves 730 × 780 visible. A 20-unit obstruction leaves 780 × 780. Include transient rotation as a separate case.
- Preserve the [Android single deferral](../specs/safearea-bounds-guard/recap.md) when the mask excludes `SoftInput`. Check two owners, with and without a subsequent resize, and verify that queued work completes.
- For 40 units of overlap and 16 units of original spacing, expect 40. If the parent already clears 24 units, expect the child to retain 16. Check asymmetric values, both reading directions and repeated set, switch and clear cycles.
- Use the [Apple and Android research](research/SUMMARY.md#sources) for platform checks. Record Xcode and SDK versions for iPhone Duo side changes. On Android compare gesture and three-button navigation, cutouts, caption bars, immersive transitions and status bar backgrounds on API 35 or later. Report device gaps explicitly.

## Definition of Done

Follow [AGENTS.md](../AGENTS.md). Verify behavior in sample-hosted MSTest, including desktop, WebAssembly and affected mobile targets. For every fix, reproduce the failure before changing code and rerun the test afterward. Preserve regression coverage, verify a warning-free Release build and update the [SafeArea guide](../doc/controls/SafeArea.md) and shared samples. Document any upstream discrepancy separately.

## v2 Requirements

Deferred candidates from [feature research](research/FEATURES.md) require separate scope approval.

- **BAR-01** NavigationBar and TabBar actions and labels clear obstructions while surfaces span the window, respecting themes, nested protection and explicit overrides.
- **SCROLL-01** Lists and carousels keep both endpoints reachable while content scrolls under transparent bars, including after inset changes and recycling.

## Out of Scope

| Feature | Reason |
| --- | --- |
| New flags, additive spacing and breaking changes | The existing API expresses the selected outcomes. Preserve compatibility. |
| Gesture-specific protection and interior reserved regions | These require distinct platform data and layout decisions beyond four edge insets. |
| Contrast treatments, adaptive bar placement and vertical rails | These belong to visual design and navigation work. |
| Collection or template redesign | Existing consumers can demonstrate SafeArea regressions without changes to their own features. |

## Traceability

The [approved roadmap](ROADMAP.md) assigns all 14 approved requirements once. Checkboxes track verified delivery.

| Requirement | Phase | Status |
| --- | --- | --- |
| API-01 | Phase 1 | Pending |
| API-02 | Phase 1 | Pending |
| EDGE-01 | Phase 1 | Pending |
| EDGE-02 | Phase 2 | Pending |
| EDGE-03 | Phase 2 | Pending |
| EDGE-04 | Phase 2 | Pending |
| EDGE-05 | Phase 2 | Pending |
| SPACE-01 | Phase 1 | Pending |
| SPACE-02 | Phase 3 | Pending |
| SPACE-03 | Phase 3 | Pending |
| KEY-01 | Phase 4 | Pending |
| KEY-02 | Phase 4 | Pending |
| LIFE-01 | Phase 5 | Pending |
| LIFE-02 | Phase 5 | Pending |
