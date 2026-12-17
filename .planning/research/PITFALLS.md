# Pitfalls Research

**SafeArea & Edge-to-Edge Modernization** · 2026-12-17 · **MEDIUM confidence**. Source and existing compiler symbols support the risks below. The [SDK pin differs from the local restore](STACK.md#installation-and-version-compatibility). No current build, device reproduction or upstream fault is established.

## Critical Pitfalls

### 1. A passing override test can miss a rejected inset

[SafeArea.cs](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L176-L186) compares orientations only under `HAS_UNO && !WINUI`. The [project](../../src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj#L10) defines `IS_WINUI`. [Uno's targets](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/build/nuget/uno.winui.common.targets#L67-L99) add `HAS_UNO` after `PrepareForBuild`. Both existing Debug and Release `net10.0/Uno.Toolkit.WinUI.pdb` files list these symbols and omit bare `WINUI`. Expect the check on Uno. Confirm compiler defines for each freshly restored asset, since evaluation alone misses late additions. Native Windows WinUI follows the unsupported path under `IS_WINUI && !HAS_UNO`.

**Warning sign.** [UpdateInsets](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L550-L576) returns before the Android guard and override calculation, even on a forced update. An 800 × 780 window with 70 units obscured on one side leaves a valid 730 × 780 visible rectangle. Their [orientations](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.WinRT/Extensions/RectExtensions.cs#L29-L48) differ indefinitely. Exactly 20 units leaves a square, also a distinct orientation. Public `WindowInsets` can change while applied padding stays stale.

**Bounds phase.** Drive the actual window and ApplicationView rectangles read by the guard. Verify both inputs, loaded nonzero owner size and final element bounds. Compare a settled mismatch, a square, an equal-size left-to-right switch and a transient rotation with stale bounds. Require a failing hosted test before changing the guard. Retain protection against transient inflation.

### 2. Waiting for a resize can stall input

[Uno raises the visible change first](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI/UI/Xaml/Window/Native/NativeWindowWrapperBase.cs#L95-L109). A premature update can stretch an Auto row. A resize may never follow. The [regression history](../../specs/safearea-bounds-guard/recap.md) covers bottom inset inflation, unresponsive iPad taps and Android dispatcher starvation.

**Bounds phase.** Preserve the [single Android deferral](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L618-L661). `HasSoftInput()` tests the mask even with the keyboard closed. Exercise `VisibleBounds` and `All` separately. Check initial load, bounds catching up and unchanged bounds. Record every effective inset, assert Auto row shrinkage and verify low-priority work actually runs after unlock. Test two owners receiving the same event because pending state is static. Restore test state and drain scheduled callbacks between cases.

### 3. Correct padding can still leave an action covered

[Default NavigationBar](../../src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.xaml#L1546) selects top. [Material v2 TabBar](../../src/library/Uno.Toolkit.Material/Styles/Controls/v2/TabBar.xaml#L561-L591) selects bottom or top for horizontal styles and all visible edges for vertical. The [Android Auto row fixture](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs#L783-L812) uses a Grid. It cannot detect clipped labels, unreachable overflow buttons or shortened dividers in the themed controls.

**Bars phase.** Measure and activate the first and last actions in real templates. Check titles, overflow, dividers and surfaces separately. Compare asymmetric insets in both reading directions, standalone and nested, including explicit mask overrides. Check implicit and inherited setters for style leakage.

### 4. A short list hides scrolling and recycling failures

[SafeArea](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L665-L686) uses a scroll ancestor as the viewport and [subtracts existing content spacing](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L733-L756). Insetting the viewport can block drawing beneath transparent bars. Padding each item can repeat gaps or carry stale spacing into a recycled container.

**Scrolling phase.** Compare viewport and content spacing with short and long content. Check first and last actions at their respective resting positions and visible overlap during motion. Scroll away and back, switch sides and repeat after recycling. Cover ScrollViewer, horizontal carousels, ListView, GridView and ItemsRepeater. Verify realized item counts stay bounded as the data set grows.

## Technical Debt Patterns

| Shortcut | Cost | Acceptable use |
| --- | --- | --- |
| Rely on `SafeAreaOverride` for all geometry | Misses real event ordering and orientation checks | Deterministic spacing and template cases |
| Replace a mask with `All` | Opts into keyboard handling and bypasses Android deferral | Explicit keyboard avoidance only |
| Add original spacing to each inset | Breaks [minimum spacing and ancestor consumption](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L711-L795) | Outside this milestone |

## Integration Gotchas

| Platform | Warning and validation |
| --- | --- |
| Android | Compare gesture and three-button navigation, immersive changes, landscape cutouts and freeform captions. Toggle status bar background before and from API 35. [Uno's API 35+ path](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI.Runtime.Android/UI/Xaml/Window/NativeWindowWrapper.Android.cs#L188-L231) already reduces window height for a non-null background. Check for duplicate top spacing. |
| UIKit | On iPhone Duo, compare side changes without resizing against native insets and [Uno's legacy top calculation](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI.Runtime.AppleUIKit/UI/Xaml/Window/AppleUIKitWindowWrapper.cs#L445-L466). On iPad dismiss a sheet and test taps and back navigation. |
| All affected heads | Trace event order, scale, origins, native insets, logical rectangles and final layout through rotation, split windows and folding where available. Separate wrong upstream geometry from wrong Toolkit application. |

## Performance Traps

- Repeated effective writes at rest indicate layout churn. Preserve [physical pixel rounding](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L840-L857) and test fractional scale.
- [Unload disposes subscriptions](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L297-L327), including the load handler. Reattach the same element and change sides. Verify it updates once and detached owners can be collected. The [generic leak suite](../../src/Uno.Toolkit.RuntimeTests/Tests/LeakTest.cs#L33-L49) is ignored. A delegate shape assertion alone cannot prove collection.

## Security Mistakes

Keep diagnostics to geometry and timing. Use synthetic sample data and exclude input text, personal images and device identifiers from evidence.

## UX Pitfalls

Test partial ancestor coverage, margin and padding, clear and reapply, and physical left and right in RTL. A 40-unit remaining inset with 16 units of original spacing yields 40. When the keyboard appears, verify only the opted-in owner with a focused descendant [claims occlusion](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs#L449-L485). Verify focus stays visible without repeated root scrolling.

## "Looks Done But Isn't" Checklist

- [ ] Run sample-hosted MSTest red, fix and green. Check executed names and counts on Desktop and WebAssembly. [NestedSafeArea_ApplyCount](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs#L43-L85) is ignored. Add active geometry assertions.
- [ ] Run [Debug guard tests](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs#L195-L309) on Android and supported non-Android heads. Run Android system bar tests on device. Record missing scenarios explicitly.
- [ ] Verify warning-free Release, affected [Debug hot reload](../../src/Uno.Toolkit.RuntimeTests/Tests/HotReload/SafeAreaHrTest.cs), shared samples and consumer guidance with each behavior change.

## Recovery Strategies

| Failure | Recovery cost | Response |
| --- | --- | --- |
| Stale inset or dispatch loop | High | Isolate the first mismatched rectangle or event and retain the failing sequence. Restore bounded dispatch before adjusting styles. |
| Clipped bar or repeated gap | Medium | Compare standalone and nested geometry. Isolate the owning template or scroll extent and repeat the endpoint tests. |

## Pitfall-to-Phase Mapping

| Phase | Prevention | Verification |
| --- | --- | --- |
| Bounds | Distinguish settled geometry from a race | Guard reached, no transient overshoot, correct settled edges and responsive input |
| Bars | Protect actions once | Real controls work in both reading directions with full-width surfaces |
| Scrolling | Keep spacing in the appropriate content layer | Both endpoints reachable, mid-scroll overlap and recycling preserved |

## Sources

[Project constraints](../PROJECT.md), [repository lessons](../../specs/lessons.md), [Android edge-to-edge guidance](https://developer.android.com/develop/ui/views/layout/edge-to-edge) and [UIKit inset change notifications](https://developer.apple.com/documentation/uikit/uiviewcontroller/viewsafeareainsetsdidchange%28%29) complement the implementation and test references above.
