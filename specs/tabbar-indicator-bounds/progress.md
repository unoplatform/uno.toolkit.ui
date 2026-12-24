# TabBar selection indicator bounds

[Issue 1721](https://github.com/unoplatform/uno.toolkit.ui/issues/1721) reports that a custom indicator occupies an equal share of the bar even when a StackPanel arranges tabs to fit their content.

## Plan

- [x] Check the presenter and the Fluent top, vertical and bottom templates.
- [x] Reproduce the mismatch with runtime tests comparing the rendered indicator and the selected tab before and after selection and layout changes.
- [x] Use the selected container's arranged bounds. Keep the equal-cell panel, selector offsets and slide and snap transitions. Leave overflow policy unchanged.
- [x] Update the control guide and verify Release builds and TabBar runtime tests on Desktop and WebAssembly.

## Review

- Before the fix, the top indicator was 133 pixels wide for a 100-pixel item. The vertical and bottom cases also failed with uneven padding.
- The presenter now reads the selected item size and tracks layout changes, including a preceding item collapsing or the panel moving. Unchanged layouts skip the coordinate transform and leave active slide transitions alone.
- The Release library built with zero warnings and errors. The Material sample built with 98 warnings on Desktop, identical to the baseline. All 121 TabBar runtime cases passed, including four rows of `When_CustomIndicator_FollowsSelectedItemBounds`.
- The WebAssembly Release publish succeeded. The embedded runner in the shared test library tried to register `Console.CancelKeyPress` and failed before running tests. A temporary MSBuild override guarded that registration with `OperatingSystem.IsBrowser()` for validation only. All 121 TabBar cases passed in Chromium. The override is outside the repository.

## [PR review](https://github.com/unoplatform/uno.toolkit.ui/pull/1735)

- [x] Check open threads and CI at the published commit.
- [x] Reproduce repeated container lookups during unrelated layouts on Desktop.
- [x] Reuse the selected container and inner item until selection, items, owner, template or lifetime changes. Retry incomplete lookups and preserve movement detection.
- [x] Check opacity and size guards against their valid ranges.
- [x] Verify Release builds, Desktop and WebAssembly TabBar tests, Markdown and CI status.

### Review results

- On Release Desktop, adding five siblings caused five additional container checks for both direct and templated tabs. After the fix, both cases recorded zero additional checks. Replacing the item template at the same index also updated the indicator width.
- The presenter clears any positive opacity when hiding the indicator. It requires positive dimensions before positioning, so even a fractional size is valid.
- All 28 checks passed on the published commit `e3a25ae7`. No failed jobs needed a retry.
- All 124 WebAssembly TabBar cases passed in Chromium. The trimmed publish discovered zero cases. Validation used an untrimmed Release publish with fresh WebAssembly intermediates and the temporary browser guard described above. No runner or build configuration changes are included.
- The Release library built with zero warnings and errors. The Desktop sample produced the same 98 warnings as the published commit. All 124 Desktop TabBar cases passed.
