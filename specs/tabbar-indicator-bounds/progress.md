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
