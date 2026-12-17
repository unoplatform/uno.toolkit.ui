# Onboarding Summary

## Project State

Uno Toolkit.UI completed GSD onboarding on 2026-12-17. The first milestone is **SafeArea & Edge-to-Edge Modernization**. Its approved scope is the existing SafeArea API, with public signatures and defaults preserved.

- [PROJECT.md](../PROJECT.md) records the scope and compatibility decisions.
- [REQUIREMENTS.md](../REQUIREMENTS.md) lists 14 approved requirements, each assigned to one phase.
- [ROADMAP.md](../ROADMAP.md) covers physical edge clearance, changing bounds, live spacing changes, keyboard avoidance and element reuse in five vertical phases.
- [STATE.md](../STATE.md) records the pause before Phase 1. No plans have run.
- [Workflow configuration](../config.json) uses interactive decisions. Obtain explicit approval before further commits, implementation or publication.

## Codebase Context

This existing repository has a [complete seven-document map](../codebase/ARCHITECTURE.md), including the fast map subset. The [engineering rules](../../AGENTS.md) and [lessons](../../specs/lessons.md) govern future changes.

## Docs Context

GSD currently detects 15 candidate documents, including the new ingestion checklist. The [approved manifest](../../specs/gsd-document-ingestion/manifest.yml) selected 13 of the original 14. It excludes the FlexPanel progress log to avoid a circular reference. The [synthesis](../intel/SYNTHESIS.md) preserves historical context and the [conflict report](../INGEST-CONFLICTS.md) is clear.

The [Apple and Android research](../research/SUMMARY.md#sources) preserves the handoff references. Bar styles, collection features and new APIs remain outside this milestone. Verify the [resolved Uno packages](../research/STACK.md) before diagnosis. Device behavior and the near-square bounds hypothesis remain unverified.

## Recommended Next Step

Use `$gsd-manager` to inspect project status. When the maintainer is ready, `$gsd-discuss-phase 1` opens the physical edge clearance discussion. Implementation remains paused.
