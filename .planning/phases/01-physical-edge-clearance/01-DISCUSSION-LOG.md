# Phase 1: Physical edge clearance - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-12-17
**Phase:** 01-physical-edge-clearance
**Areas discussed:** Evidence bar, Sample shape
**Areas offered but not selected:** Parity yardstick, Nested test & defects (left to Claude's discretion)

---

## Evidence bar

### What evidence closes Phase 1?

| Option | Description | Selected |
|--------|-------------|----------|
| Hosted tests + spot device check | Desktop and WASM hosted tests with SafeAreaOverride carry the geometry. One real mobile run per platform confirms that real insets reach the same path. The device matrix waits for Phase 2. | ✓ |
| Hosted tests only | Simulated obstructions only. All device evidence waits for Phase 2. | |
| Full device matrix | Hosted tests plus iOS and Android real-device runs, including landscape cutouts. | |

### Which mobile targets for the spot check?

| Option | Description | Selected |
|--------|-------------|----------|
| iOS Simulator + Android emulator | A notched iPhone simulator in landscape and an Android emulator with a cutout or gesture navigation. Reproducible, with no hardware needed. | ✓ |
| Physical devices | A real iPhone and Android phone. | |
| One platform only | Spot-check one platform and record the other as a gap. | |

### How should tests assert clearance?

| Option | Description | Selected |
|--------|-------------|----------|
| Rendered position + Thickness | Check the content's on-screen rectangle against the visible bounds, and also the applied Padding or Margin. | ✓ |
| Rendered position only | Check observable behavior only. | |
| Applied Thickness only | The existing style. It misses RTL mirroring and template errors. | |

### Where are unrun checks recorded?

| Option | Description | Selected |
|--------|-------------|----------|
| Phase VERIFICATION.md | A gap table that the verifier and the Phase 2 planner read. | ✓ |
| Verification + SafeArea guide | Also list limitations in the consumer doc. | |
| PR description only | Lightweight, but not kept in the planning record. | |

---

## Sample shape

### How should the shared sample demonstrate Phase 1?

| Option | Description | Selected |
|--------|-------------|----------|
| New side-by-side page | One nested page with the control and an attached Border under the same settings. The existing pages stay unchanged. | ✓ |
| Extend both existing pages | Add the new options to each existing page. | |
| Merge into one page | Replace the existing pages. This changes navigation and AutomationIds. | |

### Which controls on the new page? (multi-select)

| Option | Description | Selected |
|--------|-------------|----------|
| RTL toggle | Switch FlowDirection to show physical-edge semantics. | ✓ |
| Original spacing input | Set the original Padding or Margin to show the minimum-spacing rule. | ✓ |
| Parent protection | Adjustable parent spacing to show ancestor clearance. | ✓ |
| Live inset readout | The applied Thickness and measured clearance under each form. | ✓ |

### How are changes applied?

| Option | Description | Selected |
|--------|-------------|----------|
| Rebuild elements on change | Recreate both demo elements on every change, so the page shows settled geometry only and doesn't depend on Phase 3. | ✓ |
| Change live in place | Change settings on loaded elements. Phase 3 bugs would show up in this demo. | |

### Do tests reuse the sample layout?

| Option | Description | Selected |
|--------|-------------|----------|
| Shared TestPages fixture | The layout lives under Tests/TestPages/. Tests host it and the sample wraps it. | ✓ |
| Independent fixtures | Tests build their own layouts, so the sample and tests may drift. | |

---

## Claude's Discretion

- Details of control/attached parity (API-02): the yardstick follows D-07 (rendered rectangle), and supported operations are bounded by `PaddingHelper`.
- Whether to restore the skipped `NestedSafeArea_ApplyCount` (#1467). Defects found in Phase 1 requirements are fixed in this phase; others are logged.

## Deferred Ideas

- A "live" mode on the new sample page belongs to Phase 3.
- The full mobile device matrix belongs to Phase 2.
