# Stack Research

**SafeArea & Edge-to-Edge Modernization** · 2026-12-17 · **MEDIUM confidence**. Package metadata and source were cross-checked. The current restore, runtime behavior and device results remain unverified.

## Recommended Stack

Keep the existing .NET 10, Uno WinUI and Skia stack. **Restore before diagnosing a regression.** The local assets predate the SDK pin. Use Uno's window geometry for SafeArea, bars and scrolling. Keep native inset collection upstream.

### Core Technologies

| Technology | Version | Purpose | Why recommended |
| --- | --- | --- | --- |
| .NET and WinUI XAML | [10.0 library targets](../../src/tfm-common-winui.props) | Shared layout and templates | Keep the plain and mobile builds consistent. Native Windows WinUI has a separate unsupported path in SafeArea. |
| Uno.Sdk.Private and Uno.WinUI | 7.1.0-dev.478 expected | Window bounds, visible bounds and input pane | Uno converts OS geometry into logical coordinates and reports changes. |
| [Toolkit SafeArea](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs) | In tree | Apply remaining physical edge insets | Preserve the greater of original and required spacing, ancestor offsets and optional keyboard avoidance. |

### Supporting Libraries

Use the [existing central versions](../../src/Directory.Packages.props).

| Library | Version | Purpose and use |
| --- | --- | --- |
| Uno Themes and C# Markup | 9.1.0-dev.8 and 7.1.0-dev.5 | Keep aligned. Check generated Markup in Release if attached properties change. |
| Uno.XamlMerge.Task | 1.34.0-dev.3 | Edit source dictionaries. The task generates merged pages. |
| MSTest.TestFramework and Uno.UI.RuntimeTests.Engine | 4.3.3 and 3.0.0-dev.16 | Extend [hosted regression tests](../../src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs). Reproduce each failure before fixing it. |

### Development Tools

Use the sample host on [Desktop](../../build/workflow/scripts/linux-skia-runtime-tests.sh) and [WebAssembly](../../build/workflow/scripts/wasm-runtime-tests.sh) for shared behavior. Verify native transitions on Android and iOS. Capture native insets, scale, window and visible rectangles, keyboard occlusion, event order and final element bounds together.

## Installation and Version Compatibility

No new dependencies or target changes. The checked-in [SDK pin](../../global.json) and the October restore disagree.

| Evidence | Uno.WinUI and mobile runtime version | Uno repository commit from package metadata |
| --- | --- | --- |
| SDK package, `targets/netstandard2.0/packages.json`, Core group | 7.1.0-dev.478 | [0c733a9ccb](https://github.com/unoplatform/uno/commit/0c733a9ccb919c53c293bc675e273c76b935fc49) |
| Existing `src/Uno.Toolkit.UI/obj/Uno.Toolkit.WinUI/project.assets.json` and Material, Cupertino and Simple `obj/project.assets.json` | 7.0.0-dev.1574 | [21ac4e7512](https://github.com/unoplatform/uno/commit/21ac4e7512cad06988ce8d013b743d57b92d3b97) |

The SDK's `targets/Uno.Build.targets` checks the resolved Uno.WinUI version (UNOB0005). Before testing, restore each target and recheck the asset entries against the `repository` commit in each NuGet cache manifest for `Uno.WinUI`, `Uno.WinUI.Runtime.Android` and `Uno.WinUI.Runtime.AppleUIKit`. Use that commit for any upstream report. The source links below follow the SDK pin.

## Stack Patterns by Variant

- **Shared.** [SetBoundsAndVisibleBounds](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI/UI/Xaml/Window/Native/NativeWindowWrapperBase.cs#L95-L109) raises the visible change before assigning changed window bounds. A side switch alone can skip the size event. [ApplicationView](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.WinRT/UI/ViewManagement/ApplicationView.cs#L246-L253) compares the entire rectangle. Preserve the [Android single deferral](../../specs/safearea-bounds-guard/recap.md) while testing settled and transient cases separately.
- **Android.** [GetVisualBounds](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI.Runtime.Android/UI/Xaml/Window/NativeWindowWrapper.Android.cs#L178-L232) combines system bars (including caption) and cutouts. On API 35+ with a non-null status bar background, it subtracts the combined top from window height and clears visible top. The [decor listener](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.WinRT/UI/ViewManagement/StatusBar/StatusBar.Android.cs#L278-L286) pads by status bar top alone. Compare unequal tops and background toggles on device before attributing a discrepancy. Gesture regions and the keyboard are separate inputs.
- **iOS.** [RootViewController](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI.Runtime.AppleUIKit/UI/Xaml/Window/RootViewController.cs#L428-L433) signals inset changes. [AppleUIKitWindowWrapper](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI.Runtime.AppleUIKit/UI/Xaml/Window/AppleUIKitWindowWrapper.cs#L408-L469) recomputes window safe area insets and takes the greater of top and visible legacy status bar frame height. Compare those values on iPhone Duo when the bar moves sideways without resizing. A spurious top inset remains a hypothesis.
- **Toolkit.** The orientation check reads the actual bounds before the override and Android deferral. [GetOrientation](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.WinRT/Extensions/RectExtensions.cs#L29-L48) distinguishes portrait, landscape and exact squares. Exercise the guard with an 800 × 780 window and a settled 730 × 780 visible area, plus the square boundary. A Toolkit override alone cannot drive this check. Uno's [visual tree override](https://github.com/unoplatform/uno/blob/0c733a9ccb919c53c293bc675e273c76b935fc49/src/Uno.UI/UI/Xaml/Internal/VisualTree.uno.cs#L71-L87) is internal.

## Alternatives Considered

| Recommended | Alternative and decision |
| --- | --- |
| Apply protection to bar content and keep backgrounds and dividers full width | Check [NavigationBar](../../src/Uno.Toolkit.UI/Controls/NavigationBar/NavigationBar.xaml) and [Material v2 TabBar](../../src/library/Uno.Toolkit.Material/Styles/Controls/v2/TabBar.xaml) before widening masks. Top and bottom styles select one edge. The vertical Material style already selects four. |
| Test spacing within the scrollable extent for transparent overlays | Inset the viewport when content must remain fully clipped. Compare first and last items at rest and after recycling in horizontal and vertical layouts before choosing a template change. |

## What to Avoid

Avoid a second native listener, hard-coded device dimensions or global gesture padding. If native geometry or events disagree with the rectangles exposed to Toolkit, isolate the Uno reproduction. If the inputs settle correctly, investigate Toolkit's guard, spacing, templates and scroll adjustments. Keep keyboard handling opt-in through `SoftInput`.

## Sources

The [Uno SafeArea guide](https://platform.uno/docs/articles/external/uno.toolkit.ui/doc/controls/SafeArea.html#notes) describes spacing and keyboard behavior. [Microsoft's event reference](https://learn.microsoft.com/uwp/api/windows.ui.viewmanagement.applicationview.visibleboundschanged), [AndroidX inset types](https://developer.android.com/reference/androidx/core/view/WindowInsetsCompat.Type) and [UIKit safe area insets](https://developer.apple.com/documentation/uikit/uiview/safeareainsets) define the platform concepts. Event ordering and implementation details come from the pinned source above.
