# TabBar InfoBadge merge preparation

- [x] Compare PR #1142 with the latest main in an isolated worktree.
- [x] Preserve the Fluent and iOS vertical bar documentation alongside the InfoBadge examples.
- [x] Verify the merged sample uses the Material v2 badge templates.
- [x] Reproduce and fix negative legacy badge values, then run the Release desktop runtime suite.
- [x] Confirm the merge commit can be pushed without rewriting the fork's history.

## Review

Both negative-value cases failed before the fix and passed afterward. The macOS desktop Release
publish succeeded. It emitted the same warnings as main and no new warnings. The full runtime run
passed 1,141 cases, including all three badge cases. The FlexPanel layout-rounding test failed with
the same assertion on both branches.

The presenter owns the shared badge margin. The Material badge styles supply size and color.
The existing contributor license check identifies an unlinked author email in the PR history.

## Simple Theme follow-up

- [x] Confirm the requested scope and identify the template shared by the Simple styles.
- [x] Verify that the current template fails to render a badge.
- [x] Add the presenter, verify the shared sample, and document Simple support.
- [x] Run the Simple Release publish and the desktop TabBar runtime tests.

All three Simple cases failed before the presenter was added and passed afterward. The TabBar
filter passed all 110 cases. The macOS Simple sample published with the same warnings as main and
started on its TabBar sample page.
