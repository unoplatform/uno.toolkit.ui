# Roadmap: Uno Toolkit.UI

## Overview

The maintainer approved the [requirements](REQUIREMENTS.md) and all five phases. Phase planning and implementation remain paused.

## v1.0 — SafeArea & Edge-to-Edge Modernization

Developers can use the [existing SafeArea API](PROJECT.md) to keep content readable and controls reachable as the usable window changes. Each vertical MVP phase demonstrates one capability in a shared sample.

## Phases

- [ ] **Phase 1: Physical edge clearance** - Use either SafeArea form with the existing flags, defaults and minimum spacing.
- [ ] **Phase 2: Changing window bounds** - Keep content clear and input responsive as obstructions move or the window changes shape.
- [ ] **Phase 3: Live spacing changes** - Change or clear protection without rebuilding the page.
- [ ] **Phase 4: Optional keyboard avoidance** - Keep focused fields reachable when callers select keyboard protection.
- [ ] **Phase 5: Element reuse and teardown** - Recalculate protection after reload or a move to another parent and release detached elements.

## Verification for every phase

- Follow the [acceptance criteria](REQUIREMENTS.md#acceptance-criteria) and the [red/fix/green rule](../AGENTS.md). For each fix, reproduce the failure in sample-hosted MSTest, apply the fix, then confirm the test passes and retain it as regression coverage.
- Demonstrate each phase in shared samples and update the [SafeArea guide](../doc/controls/SafeArea.md). Verify a warning-free Release build, run hosted tests on Desktop and WebAssembly, and record affected mobile results and any gaps. Check Debug hot reload and generated C# Markup where affected.
- Before diagnosis, restore each target and verify the resolved Uno packages and source commits. The [SDK pin](research/STACK.md#installation-and-version-compatibility) implies `7.1.0-dev.478`, while October assets show `7.0.0-dev.1574`. Keep dependencies and targets unchanged. Track confirmed upstream discrepancies separately.

## Bounds evidence for Phases 1 and 2

Compare native insets, scale, event order, actual window and visible rectangles, `WindowInsets` and rendered positions. Use real bounds inputs for the [orientation check](research/PITFALLS.md). An override alone can miss it. Distinguish settled geometry from transient rotation. The [platform research](research/SUMMARY.md#sources) identifies checks that still need device evidence.

- On iPhone Duo, record Xcode and SDK versions. Compare UIKit safe area insets with Uno’s legacy status bar height as the obstruction changes sides without a resize.
- On Android, compare gesture and three-button navigation, cutouts, caption bars and immersive transitions. On API 35 or later, toggle the status bar background and check for double top spacing and inflated bottom spacing. Preserve the [single deferral](../specs/safearea-bounds-guard/recap.md) when the mask excludes `SoftInput`. Verify both owners and low-priority work with and without a subsequent resize.

## Phase Details

### Phase 1: Physical edge clearance

**Goal**: Developers can keep content clear of selected edges with the SafeArea control or attached properties in the same layout.
**Mode:** mvp
**Depends on**: Nothing
**Requirements**: API-01, API-02, EDGE-01, SPACE-01

**Success Criteria** (what must be TRUE):

1. Existing XAML and C# callers keep the same API and flag values. Defaults remain `Insets=None` and `Mode=Padding`. `VisibleBounds` selects the four physical edges and `All` also selects `SoftInput`.
2. With asymmetric obstructions, each selected edge clears its own obstruction in left-to-right and right-to-left layouts. Unselected edges keep their original spacing.
3. In padding and margin modes, each selected edge uses the greater of original spacing and remaining overlap. With 40 units of overlap and 16 of original spacing, the result is 40. If a parent clears 24, the child keeps 16. Full parent protection adds nothing.
4. With equivalent geometry and settings, the control and attached form give the same clearance wherever both support the operation. The control retains its keyboard-specific template behavior.

**Plans**: TBD
**UI hint**: yes

### Phase 2: Changing window bounds

**Goal**: Users can continue interacting with the page while SafeArea follows changes in window and visible bounds.
**Mode:** mvp
**Depends on**: Phase 1
**Requirements**: EDGE-02, EDGE-03, EDGE-04, EDGE-05

**Success Criteria** (what must be TRUE):

1. When an obstruction moves from left to right or back without a resize, the old side recovers its original spacing and the new side clears the obstruction.
2. In a settled 800 × 780 window, an edge-aligned element with no original spacing clears 70 units for a 730 × 780 visible area and 20 for a 780 × 780 visible area on the affected side.
3. After rotation, split or freeform resizing, folding or unfolding, content settles at the new clearance without a tap or another resize.
4. During rotation and system bar transitions, taps and queued work continue and mismatched intermediate bounds do not inflate spacing. On Android, two SafeArea owners settle with or without a subsequent resize.

**Plans**: TBD
**UI hint**: yes

### Phase 3: Live spacing changes

**Goal**: Developers can change `Insets` and `Mode` on a loaded element and recover the spacing they set.
**Mode:** mvp
**Depends on**: Phase 1
**Requirements**: SPACE-02, SPACE-03

**Success Criteria** (what must be TRUE):

1. Changing `Insets` protects newly selected edges and restores each released edge to its original value on the same element.
2. Switching from padding to margin or back restores the old property and applies protection through the selected property alone.
3. After repeated edge and mode changes with asymmetric original values, clearing protection restores the original padding and margin without accumulated spacing.

**Plans**: TBD
**UI hint**: yes

### Phase 4: Optional keyboard avoidance

**Goal**: Users can bring a focused field above a docked keyboard when the page opts into `SoftInput`.
**Mode:** mvp
**Depends on**: Phase 1, Phase 2
**Requirements**: KEY-01, KEY-02

**Success Criteria** (what must be TRUE):

1. With `SoftInput` selected, including through `All`, a user can bring a focused field into view above a docked keyboard.
2. On dismissal, the keyboard gap disappears and the remaining selected edges keep their required spacing.
3. Without `SoftInput`, SafeArea adds no keyboard-specific spacing or focus movement. Selected edges still follow changes to platform visible bounds.

**Plans**: TBD
**UI hint**: yes

### Phase 5: Element reuse and teardown

**Goal**: Developers can reuse a protected element in a different layout without carrying over stale spacing or subscriptions.
**Mode:** mvp
**Depends on**: Phase 1, Phase 3
**Requirements**: LIFE-01, LIFE-02

**Success Criteria** (what must be TRUE):

1. On the first settled layout after unload and reload, the same element clears the overlap at its current position.
2. Moving the element between unprotected and partially protected parents accounts for the new ancestor clearance on the next settled layout.
3. After repeated attachment and removal, each owner has only one active handler per subscribed event. Detached elements stop receiving updates and can be garbage-collected once other references are released.

**Plans**: TBD
**UI hint**: yes

## Progress

| Phase | Plans Complete | Status | Completed |
| --- | --- | --- | --- |
| 1. Physical edge clearance | 0/TBD | Not started | - |
| 2. Changing window bounds | 0/TBD | Not started | - |
| 3. Live spacing changes | 0/TBD | Not started | - |
| 4. Optional keyboard avoidance | 0/TBD | Not started | - |
| 5. Element reuse and teardown | 0/TBD | Not started | - |
