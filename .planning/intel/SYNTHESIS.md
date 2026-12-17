# Toolkit document synthesis

The [approved manifest](../../specs/gsd-document-ingestion/manifest.yml) contains 13 sources, comprising 6 SPEC and 7 DOC files, with 0 ADR, PRD or UNKNOWN files. These records describe prior work. The mapping checklist records onboarding only. This ingestion adds no milestone scope.

## SafeArea history

The [bounds recap](../../specs/safearea-bounds-guard/recap.md) traces three changes.

- [#1554](https://github.com/unoplatform/uno.toolkit.ui/pull/1554) added inset clamping and deferred updates when visible bounds changed ahead of window bounds.
- [#1572](https://github.com/unoplatform/uno.toolkit.ui/pull/1572) limited the guard to Android without soft input after repeated deferrals blocked input on iPad.
- [#1593](https://github.com/unoplatform/uno.toolkit.ui/pull/1593) capped deferral at one dispatcher turn. If window bounds still lag, the guard accepts current values and proceeds to prevent starvation after Android lock and unlock.

The [Uno 7 migration](../../specs/uno7-groundwork/progress.md) retained the guard. The [iOS TabBar sample](../../specs/tabbar-ios-vertical-bar/progress.md) handles rotation separately through `XamlRoot.Changed`.

## Inventory

- [Decisions](decisions.md) — 0 locked, 0 proposed.
- [Requirements](requirements.md) — 0 extracted, no requirement IDs.
- [Constraints](constraints.md) — 13 total, including 4 API contracts, 2 schemas, 4 nonfunctional constraints and 3 protocols.
- [Context](context.md) — 7 topics.
- [Conflict report](../INGEST-CONFLICTS.md) — 0 blockers, 0 competing variants and 0 automatic resolutions. The approved graph has no cycles.

The [FlexPanel specification](../../specs/flexpanel-import/spec.md) scopes layout parity to Skia. Its single-target assumption in FR-8 differs from the library targets documented in the [Uno 7 migration](../../specs/uno7-groundwork/progress.md) and [stack map](../codebase/STACK.md).
