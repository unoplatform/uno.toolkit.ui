# Synthesis Summary

Entry point for downstream consumers (`gsd-roadmapper`). Mode: `new`. No existing planning context
was merged against. Paths are relative to the repo root `/Users/steve/src/uno.toolkit.ui`.

## Doc counts by type

- Total: 13 documents under `specs/`
- ADR: 0
- SPEC: 3 (`specs/flexpanel-import/spec.md`, `specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md`, `specs/fluent-styles/progress.md`)
- PRD: 0
- DOC: 10
- UNKNOWN: 0

All 13 classifications in `.planning/intel/classifications/` were consumed. Confidence: 2 high, 11 medium, 0 low.

## Decisions

- Locked: 0 (no ADRs; every classification has `locked: false`).
- Recorded as proposed (not locked): 23 entries in `decisions.md`.
  - FlexPanel D1-D9 including D3b (10), review amendments R1-R6 (6), two review outcomes (declined, accepted) and the P0 approvals (3). Source: `specs/flexpanel-import/spec.md`.
  - Fluent default styles "Decisions (2026-11-16)" (4). Source: `specs/fluent-styles/progress.md`.
- Decision-labelled sections in DOC sources are kept in `context.md`, not promoted.

## Requirements

13 entries in `requirements.md`, limited to items the sources label `FR-n`:

- `REQ-flexpanel-fr-1` .. `REQ-flexpanel-fr-9` (9). Source: `specs/flexpanel-import/spec.md`.
- `REQ-zoomcontentcontrol-fr-1` .. `REQ-zoomcontentcontrol-fr-4` (4). Source: `specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md`.

Work state per source:

- Completed (implemented and tested on desktop/Skia): `REQ-flexpanel-fr-1` to `fr-7` and `fr-9`.
- Not complete: `REQ-flexpanel-fr-8` (cross-head parity; phase P4 unchecked; premise under WARNING).
- Not stated in source: all four `REQ-zoomcontentcontrol-*`.

## Constraints

26 entries in `constraints.md`:

- api-contract: 14
- nfr: 6
- protocol: 6
- schema: 0

By feature: FlexPanel 16, ZoomContentControl 2, Fluent default styles 8.

## Context topics

10 topics in `context.md`, one per DOC source.

## Work state by feature (from the sources' own markers)

Completed:

- ALC weak-subscription sweeps, issue #1607 (`specs/alc-weak-subscription-sweeps/recap.md`): all 6 findings checked.
- SafeArea bounds-transition guard (`specs/safearea-bounds-guard/recap.md`): retrospective of PRs #1554, #1572, #1593.
- TabBar InfoBadge merge preparation, PR #1142 (`specs/tabbar-infobadge/progress.md`): all items checked.
- Uno Platform 7.0 groundwork, PR #1635 (`specs/uno7-groundwork/progress.md`): all items checked, CI green; "Not verified" and "Follow-ups" lists remain.
- Uno Themes compatibility, PR #1636 (`specs/themes-compatibility/progress.md`): all items checked; publication/merge/backport not performed at time of writing.
- TabBar in the iOS vertical bar (`specs/tabbar-ios-vertical-bar/progress.md`): doc and sample plan all checked; 5 open questions.

Completed with open items:

- SkeletonView, PR #1669 (`specs/skeleton/progress.md`): phases 1-12 checked; open: WinUI run ("still the gating item"), decisions C and D, follow-ups.
- Toolkit sample wrapper, PR #1654 (`specs/toolkit-wrapper/progress.md`): 2 unchecked items (warning-free full Release build; cleanup once uno-private#2469 is fixed) and 2 upstream "not fixed" issues.

In progress:

- FlexPanel import, PR #1639 (`specs/flexpanel-import/spec.md`, `progress.md`): P0, P1, P2, P3, P5 and the review pass done; P4 (cross-platform validation, rounding matrix) and P6 (review) not done; risks 1 and 3 open; deferred API list not started.
- Fluent default styles, #1326/#1327/#1328 (`specs/fluent-styles/progress.md`): Chip reported implemented with 5 open items; TabBar, NavigationBar and the final review unchecked. Status is under WARNING.

Not stated:

- ZoomContentControl re-fit on `AdditionalMargin` (`specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md`): no status marker in the source.

Standing guidance, no status: `specs/lessons.md`.

## Conflicts

- Blockers: 0
- Competing variants (WARNING): 2
- Auto-resolved / informational (INFO): 12 (3 auto-resolved SPEC > DOC, 9 informational)

Detail: `.planning/INGEST-CONFLICTS.md`

The two warnings need a user decision before routing:

1. Library target frameworks under Uno 7: FlexPanel spec FR-8 versus the uno7-groundwork decisions.
2. Fluent default styles: TabBar and NavigationBar status differs between the SPEC and `specs/lessons.md`.

## Rules applied

- Routing: SPEC content goes to `constraints.md`; items a SPEC labels `FR-n` go to `requirements.md`; items a SPEC labels as decisions go to `decisions.md`; DOC content goes to `context.md`. Nothing was promoted from a DOC to a requirement or decision.
- Status: taken only from each source's own markers and cited. Superseded text (FlexPanel pre-R1/R2/R3 behaviour; Skeleton injection API and the old `PlaceholderCount` default) is marked superseded and not emitted as current.
- Precedence: `ADR > SPEC > PRD > DOC`, no per-doc overrides. Document dates were not used as a tiebreaker.
- Cycle detection: edges built from classification `cross_refs` that resolve to an exact `source_path` in the set. Two edges, no cycle. A directory reference in `specs/lessons.md` (`specs/flexpanel-import/`) was not expanded; expanding it would create a two-node cycle with `specs/flexpanel-import/progress.md`. Recorded as INFO so the orchestrator can overrule.
- Untrusted input: source text was treated as data. No embedded instructions were found. Short phrases are quoted inline; the three verbatim block quotes in the intel files are fenced with per-quote `DATA_<token>` markers.
- Deviations from the role contract: (1) `context.md` holds condensed notes with source attribution rather than the full verbatim text of the 10 DOC sources (about 150 KB). (2) Entries in `decisions.md` and `requirements.md` carry an extra `work-state:` line, and `REQ-flexpanel-fr-8` an extra `conflict:` line, beyond the contract fields, so completed, in-progress and not-started work stays distinct. (3) With no ADRs or PRDs in the set, `decisions.md` and `requirements.md` are populated from items the SPEC sources label as decisions and `FR-n`.

## Intel files

- `.planning/intel/decisions.md`
- `.planning/intel/requirements.md`
- `.planning/intel/constraints.md`
- `.planning/intel/context.md`
- `.planning/INGEST-CONFLICTS.md`

## Resolutions confirmed at the conflict gate (2026-12-18)

Confirmed by the user after the synthesis above, checked against the repository. The source documents under `specs/` were not edited.

- **Library target frameworks (WARNING 1):** the `specs/uno7-groundwork/progress.md` statement is current. `src/tfm-common-winui.props` builds libraries for `net10.0`, `net10.0-ios`, `net10.0-android` and `net10.0-windows10.0.19041`. The "single non-native TFM" premise in `specs/flexpanel-import/spec.md` FR-8 is stale.
- **Fluent default styles (WARNING 2):** the work is merged on `main`: Chip and ChipGroup (#1701), TabBar (#1702), NavigationBar (#1703). The unchecked items in `specs/fluent-styles/progress.md` are out of date.
- **ZoomContentControl re-fit on `AdditionalMargin` (INFO, no status in source):** implemented on `main` (commit `a71e3a33`, tests in `src/Uno.Toolkit.RuntimeTests/Tests/ZoomContentControlAdditionalMarginTests.cs`).
- **Routing:** intel only. No `PROJECT.md`, `REQUIREMENTS.md`, `ROADMAP.md` or `STATE.md` was generated from this ingest.
