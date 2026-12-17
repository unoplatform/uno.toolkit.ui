# Architecture Research

**SafeArea & Edge-to-Edge Modernization** · 2026-12-17 · **MEDIUM confidence**

Source inspection at `613ae295` establishes how Toolkit computes and routes insets. Actual bounds events, effective styles and scrolling on devices still need verification. The order below is a recommendation for investigation. API and phase decisions remain open.

## Standard architecture

```text
Uno window and ApplicationView     InputPane when SoftInput is selected
              └──────────────────────┬──────────────────┘
                        SafeAreaDetails per owner
                      bounds → overlap → edge mask
                       padding or margin on owner
                        ├── navigation templates
                        └── viewport or scrolling content
```

### Component responsibilities and project structure

| Owner | Responsibility | Source |
| --- | --- | --- |
| Uno and app host | Supply window, visible rectangle, input occlusion and events. Compare these inputs with native values on the package actually loaded before attributing an upstream defect. | `global.json`, `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` |
| Toolkit base | Share one calculation between a control and attached properties. Keep per-element state and event handling here. | [SafeArea.cs](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs), [properties](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.Properties.cs), [template](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.xaml) |
| Templates and page layout | Choose which edges matter, where the background paints and which element gets spacing. | `src/Uno.Toolkit.UI/Controls/`, `src/library/Uno.Toolkit.*/Styles/Controls/`, `samples/Uno.Toolkit.Samples/Content/` |
| Hosted MSTest | Check measured positions, input and teardown using real templates in sample heads. | `src/Uno.Toolkit.RuntimeTests/Tests/`, `Tests/TestPages/` |

## Data flow and state management

Line references below refer to [SafeArea.cs](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs).

1. **Activate.** Attached defaults are `None` and `Padding`. A weak table associates an owner with its original padding and margin. Load calls `UpdateInsets` before registering weak visible-bounds and input-pane handlers and tracking scroll size. Layout updates recalculate. Unload disposes the composite, including the owner's load and layout handlers. Test reuse of the same owner after unload and attachment to another parent (254–345, 398–447).
2. **Validate inputs.** On `HAS_UNO && !WINUI`, the orientation check compares the actual view and window before reading any override. `IS_WINUI` is a different symbol. Native `IS_WINUI && !HAS_UNO` disables visible-bounds support. The check precedes owner readiness, ancestor loading and the separate Android guard. Even a forced update still checks orientation (1–4, 176–185, 550–577).
3. **Distinguish transitions.** On Android without `SoftInput`, a changed visible rectangle against unchanged, previously recorded window bounds can defer once. The cached rectangles and pending flag are static across owners. A later call accepts or refreshes them (614–659). Exercise multiple owners and both event orders. Preserve the [transition regression coverage](../../specs/safearea-bounds-guard/recap.md).
4. **Measure overlap.** Window insets are nonnegative differences between corresponding edges. Subtract the window origin from the visible rectangle. Transform the owner or scroll viewport into root coordinates, correcting an animated drawer translation. Account for applied margin and cap each overlap at the corresponding window inset (188–248, 523–545, 661–728). Ancestor spacing changes the child's position. For a left inset of 40 and a child starting at 24, the remaining overlap is 16 before applying the child's own minimum.
5. **Apply.** After scroll adjustment, selected edges use `max(original, overlap)`. Unselected edges retain their original value. `VisibleBounds` selects four physical edges. `All` adds `SoftInput`, which can select the bottom when the pane has height. Snap to physical pixels and write only changes. A mode switch restores the prior property's baseline (52–69, 764–866, 923–943). [PaddingHelper](../../src/Uno.Toolkit.UI/Helpers/PaddingHelper.cs) requires a writable padding property for padding mode.

**Regression to reproduce.** An 800 × 780 window containing a 730 × 780 visible rectangle after a 70-unit side inset has opposing orientations even at rest. Observe both real rectangles, the guard result and final owner spacing across settling and a side swap without resize. `SafeAreaOverride` alone cannot exercise that comparison (661, 903–920). Pair with a transient rotation mismatch. [SafeAreaTests.cs](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs) has Android guard, rounding, focus and weak-handler cases. Its nested application-count case is ignored, so add active assertions on nested geometry.

## Architectural patterns

### Trace spacing through the rendered bar

The base paths are relative to `src/Uno.Toolkit.UI/Controls/`. Theme paths are relative to `src/library/Uno.Toolkit.<Theme>/Styles/Controls/`. The table records declared setters. Inspect the effective mask in each host, including local overrides, implicit styles and explicit `BasedOn` chains.

| Dictionary | NavigationBar | TabBar |
| --- | --- | --- |
| Base | `NavigationBar/NavigationBar.xaml:144–156,1530–1562` sets `Top` on `DefaultNavigationBar`. Presenter padding becomes the inner CommandBar margin inside a background grid. | `TabBar/TabBar.xaml:214–321,885–943` declares no inset. The items presenter takes the padding as margin beside the background and indicators. |
| Material v2 | `v2/_Common.xaml:7` selects its own implicit style. `v2/NavigationBar.xaml:248,726,1242–1263` forwards padding to the standard and primary presenters. No local inset setter. | `v2/TabBar.xaml:410–434,480–509,554–609` sets top to `Top`, bottom to `Bottom` and vertical to `VisibleBounds`. Colored top inherits top. Both templates inset the items presenter separately from the surface. |
| Simple | `_Common.xaml:7` and `NavigationBar.xaml:351,773,1229–1251` supply separate implicit and presenter styles without an inset setter. | `TabBar.xaml:96–122,327–365` uses an items presenter margin without an inset setter. Bottom derives from top, so a top-style change also reaches bottom. |
| Material v1 | `v1/NavigationBar.xaml:25–43,360,538–562` has its own fixed-height style and uses padding inside the CommandBar template. No local inset setter. | `v1/TopTabBar.xaml:81,102,391,412` applies `Top` via items presenter padding. `v1/BottomTabBar.xaml:59,86–104` sets `Bottom` but binds padding to a separate lower border. Adding side flags alone would leave the items presenter without direct horizontal spacing. |
| Cupertino | No NavigationBar template in the [Cupertino merge inputs](../../src/library/Uno.Toolkit.Cupertino/xamlmerge-cupertino.props). Verify the resolved style in the host. | `BottomTabBar.xaml:69–95` uses grid padding around a fixed-height presenter without an inset setter. `SegmentedControl.xaml:73–81` hardcodes presenter padding to zero. |

[NavigationBarPresenter.SetBindings](../../src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBarPresenter.cs) also binds CommandBar padding directly. Measure the title, main command, trailing commands, tab hit targets and selection indicator relative to the window. Confirm the background and divider still span the bar. Repeat under a partially inset parent and in RTL. Use `NavigationBarDefaultStyleTests.cs` and `TabBarDefaultStyleTests.cs` for style-chain and rendered checks.

### Keep the scrolling boundary explicit

[FindFirstParent](../../src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs) includes the owner by default. Once registered, SafeArea measures that ScrollViewer's fixed viewport, then subtracts spacing between the owner and the viewer's content root. Equal rectangles bypass this subtraction. The write still targets the owner (`SafeArea.cs:435–441,665–686,733–756,886–896`). Attaching to the viewer itself therefore differs from attaching to a descendant.

| Host | Investigation | Existing evidence |
| --- | --- | --- |
| ScrollViewer and horizontal carousel | Compare spacing on the viewport with spacing on a stable content root. Measure first and last hit targets at rest and confirm an intermediate item passes under the transparent surface. Repeat after swapping side insets. | `SafeArea.cs:733–756` accounts for both axes and applied margin. |
| ListView and GridView | Keep a bounded viewport and virtualizing panel. Inspect where the active template consumes padding. The internal scroll viewer is a descendant, outside SafeArea's upward search when attached to the list. | [ScrollableHelperTests](../../src/Uno.Toolkit.RuntimeTests/Tests/ScrollableHelperTests.cs) locates the ListView scroll viewer and checks offsets. Add item geometry and GridView coverage. |
| ItemsRepeater | Use a constrained external scroll viewer and virtualizing layout. Follow the current endpoint after inserts and recycling. Compare realized counts with and without insets and verify item identity after scrolling back. | [Incremental loading tests](../../src/Uno.Toolkit.RuntimeTests/Tests/ItemsRepeaterExtensionTests.ISupportIncrementalLoading.cs) exercise both axes. [Incremental loading](../../src/Uno.Toolkit.UI/Behaviors/ItemsRepeaterExtensions.IncrementalLoading.cs) uses the effective viewport to decide when to fetch. |

**Keyboard interaction.** The SafeArea control maps padding to presenter margin. Its `SoftInput` state introduces a ScrollViewer. The attached property alone does not inject that template. A focused descendant can cause the handler to claim occlusion and schedule bring-into-view after layout (`SafeArea.cs:329–338,449–517`). Check for competing scroll viewers and repeated focus movement.

## Scaling considerations and anti-patterns

- Keep spacing on a stable container where possible. A recycled first or last visual can change identity. Track realization and clearing through a long scroll, then return and verify no stale spacing or lost subscriptions.
- Avoid wrapping an unconstrained list in another scroll viewer. Compare extent, viewport, item bounds and effective inset writes. A correct offset alone cannot prove reachability or preserved virtualization.
- Keep global implicit setters narrow. Check unrelated bar roles and custom styles for inherited changes. Edit dictionary sources selected by merge props and leave generated files untouched.

## Integration points and suggested investigation order

1. Establish real input traces and reproduce stable versus transient geometry first. Include rotation, resizing, split and freeform windows, fold transitions, asymmetric physical edges, RTL, nesting and keyboard overlap.
2. With known geometry, isolate bar templates and scrolling separately. Bar measurements provide the overlay boundary for a combined page. A sibling app bar can obscure an item even when the OS reports a fully visible window.
3. Combine bars with long and short collections in shared samples starting at `samples/Uno.Toolkit.Samples/Content/Controls/SafeAreaSamplePage.xaml`. For each change, pair red/fix/green hosted tests with consumer guidance in `doc/controls/SafeArea.md`, clean Release verification, Desktop and WebAssembly runs and affected mobile evidence.

## Sources

- [Uno SafeArea guidance](https://platform.uno/docs/articles/external/uno.toolkit.ui/doc/controls/SafeArea.html#remarks) covers keyboard and presenter differences.
- Microsoft Learn covers [scroll hosts](https://learn.microsoft.com/windows/apps/develop/ui/controls/scroll-controls), [ListView and GridView virtualization](https://learn.microsoft.com/windows/apps/develop/performance/optimize-gridview-and-listview#ui-virtualization) and [ItemsRepeater scrolling and recycling](https://learn.microsoft.com/windows/apps/develop/ui/controls/items-repeater). These establish WinUI expectations for comparison with Uno.
