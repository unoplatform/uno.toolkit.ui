## Conflict Detection Report

Mode: new. Sources: 13 documents under specs/ (3 SPEC, 10 DOC, 0 ADR, 0 PRD, 0 UNKNOWN).
Precedence: ADR > SPEC > PRD > DOC. No classification is locked and none carries a per-doc precedence override.
Paths are relative to the repo root /Users/steve/src/uno.toolkit.ui.

### BLOCKERS (0)

None. No LOCKED-vs-LOCKED contradiction (no ADRs, no locked decisions), no UNKNOWN low-confidence classification, no cross-reference cycle, and no existing locked context (mode new).

### WARNINGS (2)

[WARNING] Competing statements on library target frameworks under Uno 7
  Found: specs/flexpanel-import/spec.md (SPEC, FR-8 "Narrowed in P1") states "Uno 7.0 removes the native `-ios` / `-android` / `-windows` / `-maccatalyst` targets" and "Library projects have a single non-native TFM". specs/flexpanel-import/progress.md (DOC, finding 6 "Target scope narrowed to Skia") repeats it: "Native targets (`-ios`, `-android`, `-windows`, `-maccatalyst`) are being removed in Uno 7.0".
  Found: specs/uno7-groundwork/progress.md (DOC, "Decisions") states "Target frameworks: keep `net10.0-android` and `net10.0-ios` on every library, alongside `net10.0` and `net10.0-windows10.0.19041`" with only `net10.0-maccatalyst` gone, and (review pass on PR #1635) "WinAppSDK is not discontinued here: the libraries still cross-target `net10.0-windows10.0.19041`". specs/safearea-bounds-guard/recap.md (DOC, Key Design Decisions 1) agrees: "From Uno Platform 7, Android heads load the `net10.0-android` build".
  Impact: The default rule SPEC > DOC would record the FlexPanel spec's "single non-native TFM" premise as the winner, although the document that owns the target-framework decision is the lower-precedence one. That premise sets the scope of FlexPanel FR-8, NFR-1 ("across all TFMs") and the unfinished phases P4 and P6. Synthesis did not pick: both variants are preserved verbatim (requirements.md REQ-flexpanel-fr-8, context.md topic "Uno Platform 7.0 groundwork"). Document dates were not used as a tiebreaker.
  → Confirm which statement is current. If the uno7-groundwork decision stands, amend FR-8 and the P4 validation matrix in specs/flexpanel-import/spec.md (or set a per-doc precedence for specs/uno7-groundwork/progress.md via --manifest) before routing.

[WARNING] Fluent default styles: TabBar and NavigationBar status differs between sources
  Found: specs/fluent-styles/progress.md (SPEC, "Plan") leaves "TabBar: tests, style, sample, docs, QA", "NavigationBar: tests, style, sample, docs, QA" and "Final cross-control review and PR(s)" unchecked, has a status section for Chip only, and leaves the Chip item unchecked while describing it as "implemented".
  Found: specs/lessons.md (DOC) records lessons dated 2026-11-17 from "Fluent TabBar (#1327)" (new bottom, top and vertical styles, a leak test) and dated 2026-11-16 from "Fluent NavigationBar style (#1326)" (a `NavigationBarHeight` key, a runtime test, a `Height` setter fix). specs/tabbar-infobadge/progress.md (DOC) records "Preserve the Fluent and iOS vertical bar documentation alongside the InfoBadge examples" as done.
  Impact: The SPEC reads as TabBar and NavigationBar not started; the DOCs describe that work as at least under way. No source states the current state, so a roadmap built from the intel could schedule finished work or treat unfinished work as done. Synthesis did not upgrade or downgrade the status: constraints.md records the unchecked plan items and points here.
  → State the actual status of #1326, #1327 and #1328 (not started, in progress, merged), or update specs/fluent-styles/progress.md and re-run ingest, before routing.

### INFO (12)

[INFO] Auto-resolved: SPEC > DOC on FlexPanel public enum surface
  Found: specs/flexpanel-import/progress.md (DOC, findings 1 and 3, and "Handoff to P3") says the 6 vendored enums are public in `Uno.Toolkit.UI` and "the public surface stays exactly 6 enum types".
  Note: specs/flexpanel-import/spec.md (SPEC, R3 and the superseding note under D2) says FlexPanel owns its own public enums in `Controls/FlexPanel/FlexEnums.cs`, the vendored enums are `internal`, and the import adds no public surface. SPEC wins; intel records the R3 end state. The "Review pass" section of progress.md itself marks R3 done.

[INFO] Auto-resolved: SPEC > DOC on `FlexLayoutDirection` / `LayoutDirection`
  Found: specs/flexpanel-import/progress.md (DOC, "Handoff to P3", marked historical) says "D3b is done: `FlexLayoutDirection.LeftToRight` / `.RightToLeft`".
  Note: specs/flexpanel-import/spec.md (SPEC, R2, R3 and the note above D3b) removes `LayoutDirection` and makes `FlexLayoutDirection` non-public; RTL comes from `FlowDirection`. SPEC wins; intel records the original FR-7 and the D3b rationale as superseded.

[INFO] Auto-resolved: SPEC > DOC on the "FR-7 double-mirror" and auto-min sample/doc descriptions
  Found: specs/flexpanel-import/progress.md (DOC, P5 and P5b) describes a playground `FlowDirection` toggle "that demonstrates the FR-7 double-mirror", a gallery section on "padding/auto-min" and a how-to recipe on "the auto-min escape hatch". specs/flexpanel-import/spec.md (SPEC, Phases P5) carries the same "FR-7 double-mirror" wording.
  Note: R1 and R2 in specs/flexpanel-import/spec.md remove the automatic minimum and the second RTL input, so a double-mirror and an auto-min floor no longer exist as described. SPEC amendments win; intel does not record these as current behaviour. The sources do not say whether the sample and how-to text were updated after R1/R2.

[INFO] Cycle detection: no cycle under exact-path resolution
  Found: classification cross_refs resolve to two in-set edges: specs/flexpanel-import/progress.md → specs/flexpanel-import/spec.md, and specs/flexpanel-import/progress.md → specs/lessons.md. specs/lessons.md references the directory `specs/flexpanel-import/`, which is not a document path.
  Note: Edges were built only from cross_refs that resolve to an exact source_path in the set. Under that rule the graph is acyclic (depth 1, cap 50 not approached). If the directory reference were expanded to the documents inside it, specs/lessons.md and specs/flexpanel-import/progress.md would form a two-node cycle. The orchestrator may overrule this resolution rule.

[INFO] FlexPanel tier-2 and tier-3 test counts are reported inconsistently
  Found: specs/flexpanel-import/spec.md (Phases, P3) says "24 tests added (21 tier-2 + 3 tier-3)". specs/flexpanel-import/progress.md says "24/24 tier-2 + tier-3 green" in its phase table, "27/27 green" with "`Tests/FlexPanelTests.cs` (24) and `Tests/FlexPanelLeakTests.cs` (3)" under P3, "874 → 898 is exactly the 24 added", and "FlexPanel 34/34 passed" after the PR #1639 review pass.
  Note: Not resolved. Intel quotes the counts with their source and treats "34/34" as the latest figure reported; no count was derived by synthesis.

[INFO] FlexPanel layout-rounding test reported failing in another source
  Found: specs/tabbar-infobadge/progress.md (DOC) says "The FlexPanel layout-rounding test failed with the same assertion on both branches" during a macOS desktop Release runtime run.
  Note: specs/flexpanel-import/progress.md reports all FlexPanel tests green on desktop/Skia and leaves cross-head rounding (spec risk 1, phase P4) open. These are different runs at different times and are not treated as a contradiction; recorded against REQ-flexpanel-fr-6 as an observation.

[INFO] uno7-groundwork lists hot-reload tests as both verified and not verified
  Found: specs/uno7-groundwork/progress.md lists "Hot-reload runtime tests" under "Not verified", and in its "Verified" table reports "Hot-reload runtime tests, Debug desktop (Windows): 48 of 48 passed with the fixes above" and CI on PR #1635 at `ceab87d8` green including hot-reload runtime tests.
  Note: Internal to one DOC; not resolved. context.md records both statements.

[INFO] ZoomContentControl spec carries no status
  Found: specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md has no checklist, status field or test result, and describes "Current behavior" as not re-fitting.
  Note: REQ-zoomcontentcontrol-fr-1 to fr-4 are recorded with work-state "not stated in source", neither open nor done. No other document in the set mentions this feature.

[INFO] ALC sweep finding 2 is described two ways in one source
  Found: specs/alc-weak-subscription-sweeps/recap.md describes the fix for `DependencyObjectExtensions._dependencyPropertyReflectionCache` as "Release entries whose `Type` belongs to an unloaded/collected ALC" in its Findings table and as "reflection-cache keyed weakly by Type (ConditionalWeakTable)" in its Progress list.
  Note: Internal to one DOC; both describe the finding as fixed. context.md records the Progress wording and notes the table wording.

[INFO] Implicit Chip and ChipGroup default styles and the implicit-style lesson
  Found: specs/fluent-styles/progress.md (SPEC, "Decisions (2026-11-16)") states "Chip and ChipGroup default styles become implicit" and lists as open: "Material has no implicit `ChipGroup` style, so a bare `ChipGroup` there now gets the toolkit's horizontal panel instead of the vertical `ItemsControl` default. Needs a decision: keep, or add a Material implicit ChipGroup style." specs/lessons.md (DOC, 2026-11-17, from Fluent TabBar #1327) states "Do not set visual properties in the implicit style of a control that design-system styles derive from or sit beside."
  Note: Neither source connects the lesson to Chip or ChipGroup, so this is recorded for transparency and nothing was resolved or altered. The SPEC decision stands as written in decisions.md; the lesson stays in context.md. The ChipGroup question is a single-source open item recorded in constraints.md and decisions.md.

[INFO] Routing rule used with zero ADRs and zero PRDs
  Found: No document is classified ADR or PRD. specs/fluent-styles/progress.md is classified SPEC (medium confidence) by the classifier's ambiguity rule although it is also a progress log; 10 documents under specs/ are classified DOC by content.
  Note: decisions.md holds only items the SPEC sources label as decisions (flexpanel D1-D9 and R1-R6, fluent-styles "Decisions"); all are status proposed, none locked. requirements.md holds only items labelled FR-n (IDs namespaced per feature). NFRs and the rest of the SPEC content are in constraints.md. Decision-labelled sections in DOC sources (uno7-groundwork "Decisions", safearea "Key Design Decisions", skeleton "Decisions for the author") stay in context.md.

[INFO] Point-in-time version and count differences are not conflicts
  Found: Sources cite different pins and totals, for example Uno.Sdk `7.0.0-dev.701` (specs/uno7-groundwork/progress.md) and `7.0.0-dev.2285` (specs/toolkit-wrapper/progress.md), Uno.Themes `8.0.0-dev.15`, `9.0.0-dev.15` and `9.0.0-dev.56`, `net9.0` builds in specs/alc-weak-subscription-sweeps/recap.md, Toolkit `10.0-dev` and `11.0-dev` versioning, and runtime-test totals from 341 to 1,141.
  Note: These are dated records of separate work items and were not reconciled or auto-resolved. No embedded instructions or role-override text were found in any source document.
