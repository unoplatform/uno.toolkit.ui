# GSD document ingestion

- [x] Confirm the existing map and the approved list of 14 Toolkit documents.
- [x] Classify the approved sources and check for conflicting decisions.
- [x] Verify the conflict report against the source links.
- [x] Obtain approval for a revised input set before repeating ingestion.
- [x] Synthesize the 13 sources in the [approved manifest](manifest.yml) and verify the conflict report.
- [x] Approve the merge as historical context and begin project questioning.
- [x] Confirm the intended first milestone scope with the maintainer.
- [x] Create [PROJECT.md](../../.planning/PROJECT.md) with the approved scope and all ten handoff references.
- [x] Verify the [workflow settings](../../.planning/config.json) and the three selected pull request sections.
- [x] Complete [milestone research](../../.planning/research/SUMMARY.md) and verify the ten handoff references.
- [x] Draft [SafeArea requirements](../../.planning/REQUIREMENTS.md) from the selected API scope and platform research.
- [x] Review requirements with the maintainer.
- [x] Map all 14 approved requirements to five vertical phases in the [approved roadmap](../../.planning/ROADMAP.md).
- [x] Obtain roadmap approval before committing the roadmap and [project state](../../.planning/STATE.md).

## Review

The approved input set excludes vendored themes and this checklist. Preserve the mapping checklist as process history. Keep the research in `~/.local/share/uno.toolkit.ui/handoffs/safearea-2026-12-17.md` separate from approved requirements. Further commits, publication and implementation require separate approval.

GSD classified six technical specifications and eight supporting documents. The initial scan recorded a cycle between the [FlexPanel specification](../flexpanel-import/spec.md) at line 315 and its [progress log](../flexpanel-import/progress.md) at line 3. The maintainer approved excluding only the log. The manifest retains the original classifications for the other 13 sources. The original documents remain unchanged. Ingestion created no project, requirements, roadmap or state files.

The [synthesis](../../.planning/intel/SYNTHESIS.md) covers six specifications and seven supporting documents. It records 13 technical constraints, zero locked decisions and zero product requirements. The [conflict report](../../.planning/INGEST-CONFLICTS.md) is clear. The maintainer approved retaining these findings without adding requirements, decisions or phases. The maintainer approved project creation for SafeArea & Edge-to-Edge Modernization. The Apple iPhone Duo and Android research remains provisional pending device validation.

## First milestone scope

The maintainer narrowed the first milestone to the SafeArea API. Include independent edges, stable bounds transitions, nested spacing, keyboard compatibility and lifecycle reliability. Keep samples, guidance and regression tests focused on these behaviors. Defer bar styles, scrolling features and collection virtualization.

Preserve existing spacing and nested inset behavior by default. The near-square bounds case remains a hypothesis to reproduce. Keep additive spacing, new gesture protection, contrast treatments and interior reserved regions for later discussion. The maintainer confirmed that the public API and defaults should stay unchanged. Cover runtime changes to Insets and Mode, restoration on clear and equivalent behavior where control and attached use overlap. The maintainer approved the five phases in order.

## Research review

The [package comparison](../../.planning/research/STACK.md) distinguishes the pinned SDK from stale local restore outputs. Both source revisions were verified in the upstream Uno repository. Fresh package resolution and device checks remain pending. The broader research remains available for later milestones. The maintainer approved all 14 SafeArea requirements. The approved roadmap maps each requirement once. Phase planning and implementation remain paused.
