# Project Research Summary

**Uno Toolkit.UI** · SafeArea & Edge-to-Edge Modernization · 2026-12-17 · **MEDIUM confidence**

> **Scope update.** The maintainer subsequently narrowed this milestone to the SafeArea API. The [current project scope](../PROJECT.md) supersedes the bar and scrolling proposals below.

## Executive Summary

The [approved milestone](../PROJECT.md) protects text and touch targets while backgrounds reach the window edges. Start with a page where an obstruction moves from left to right without a resize. The old side should return to its original spacing, navigation actions should remain usable and the first and last items should each be reachable at their respective scroll limits.

Trace that page from native insets through Uno window events to the rendered controls. The existing restore predates the SDK pin. A stale inset could originate in platform geometry, a Toolkit guard or a template. No device reproduction or upstream defect is established. Preserve the public API and defaults while isolating the first point where observed behavior diverges.

## Key Findings

### Recommended Stack

Keep .NET 10, Uno WinUI, Skia, XAML and sample-hosted MSTest. The [SDK pin](../../global.json) implies Uno.WinUI and mobile runtimes `7.1.0-dev.478` (commit `0c733a9ccb`). October assets show `7.0.0-dev.1574` (`21ac4e7512`). Restore each target and verify resolved packages, source commits and compiler symbols before diagnosis. Keep dependencies and targets unchanged.

### Expected Features

- **Required.** Handle asymmetric physical edges through rotation, resizing, split and freeform windows, folding and unfolding. Protect NavigationBar and TabBar content while surfaces and dividers span the bar. Allow scrolling beneath transparent bars between accessible endpoints.
- **Demonstrate.** Show the same controls alone and inside a partially protected parent, in both reading directions. Include short and virtualized collections in shared samples.
- **Deferred.** Additive spacing, gesture protection, contrast treatments, interior reserved regions, adaptive placement and vertical rails remain separate design questions.

### Architecture Approach

Uno supplies window bounds, visible bounds and keyboard occlusion. [SafeArea](../../src/Uno.Toolkit.UI/Controls/SafeArea/SafeArea.cs) shares per-owner logic between control and attached use. Preserve the defaults of no selected edges and padding mode. Each selected physical edge uses the greater of original spacing and remaining overlap. If a parent covers 24 of 40 units, a child with 16 units already clears the edge. Keep margin support and pixel rounding.

`VisibleBounds` covers four edges. `All` also selects `SoftInput`, which can introduce a ScrollViewer in the control template. Verify focus and keyboard dismissal separately. Templates determine which presenter receives spacing. A sibling overlay can cover content even when the OS reports a fully visible window.

### Critical Pitfalls

- An override can bypass the intended test inputs. The orientation check reads real rectangles before applying overrides. Measure actual element positions.
- Waiting for a resize can stall updates. Preserve the separate Android one-time deferral when the mask excludes `SoftInput` and check responsiveness with two owners sharing pending state.
- A style setter alone cannot prove reachability. Follow inherited styles and padding to actual hit targets.
- An inset viewport can prevent overlap during motion. Per-item spacing can survive recycling. Compare a stable content container with the viewport.

## Implications for Roadmap

The following groups describe dependencies. Phase count and order remain open for roadmap review.

### Group 1 — Establish reliable bounds

Restore first, then trace native insets, scale, origins, event order and final geometry. Pair a settled 800 × 780 window with a 730 × 780 visible rectangle, a square boundary and transient rotation. Test side swaps without resize, nested geometry, keyboard selection, unload and reuse. Determine whether the orientation guard rejects valid settled bounds while retaining protection against transient inflation.

### Group 2 — Protect bar content

Use known geometry to isolate template behavior. Base NavigationBar selects top. Material v2 horizontal TabBar styles select top or bottom and the vertical style selects all visible edges. Inspect effective styles across themes and explicit overrides before changing source dictionaries. Activate leading, trailing and overflow actions and measure labels, indicators and full-width surfaces.

### Group 3 — Verify scroll endpoints and combined pages

Use the measured bar edges to check real overlap. Compare ScrollViewer, horizontal carousels, ListView, GridView and ItemsRepeater. Check both endpoints at rest and drawing under bars in motion. Recycle items, change sides and return. Require bounded realization as data grows and verify item identity after inserts.

### Phase Ordering Rationale

Bounds feed both consumers. Scrolling experiments can start after group 1, while the combined sample depends on measured bars. Pair each change with shared examples, [consumer guidance](../../doc/controls/SafeArea.md) and failing then passing hosted regression tests for each fix. Record warning-free Release builds, Desktop and WebAssembly runs, affected mobile results and gaps. Check Debug hot reload where affected and generated C# Markup if attached properties change.

### Research Flags

Investigate real event sequences and test access for bounds, then scroll ownership and recycling for collections. Bar validation can follow existing style and runtime test patterns.

## Confidence Assessment

| Area | Confidence | Basis |
| --- | --- | --- |
| Stack | Medium | Pin and cached metadata differ. Fresh resolution is pending. |
| Features | High for scope | Maintainer selection and platform guidance agree. Acceptance details remain open. |
| Architecture | Medium | Source establishes data flow. Effective templates need measurement. |
| Pitfalls | Medium | Regression history supports the risks. Device behavior remains unverified. |

### Gaps to Address

- **Apple.** Record Xcode and SDK versions. Compare iPhone Duo side changes and native safe areas with Uno's legacy status bar height calculation. Excess top spacing is hypothetical.
- **Android.** Compare cutouts, caption bars, immersive transitions, gesture and three-button navigation. Toggle status bar backgrounds around API 35 and check for duplicate top spacing.
- **Coverage.** Add active nested geometry and collection checks because existing nested and generic leak cases are ignored. Track any confirmed upstream discrepancy separately.

## Sources

- [Stack and package evidence](STACK.md), [feature comparisons](FEATURES.md), [template and scroll paths](ARCHITECTURE.md) and [regression risks](PITFALLS.md).
- Apple guidance covers [Designing for iPhone Duo](https://developer.apple.com/design/human-interface-guidelines/designing-for-iphone-duo), [Preparing your app](https://developer.apple.com/documentation/technologyoverviews/preparing-your-app-for-iphone-duo) and [UIKit reserved regions](https://developer.apple.com/documentation/uikit/uiview/reservedregion).
- Android guidance covers [Compose insets](https://developer.android.com/develop/ui/compose/system/insets), [Android Views](https://developer.android.com/develop/ui/views/layout/edge-to-edge), [Edge-to-edge design](https://developer.android.com/design/ui/mobile/guides/layout-and-content/edge-to-edge), [System bars](https://developer.android.com/design/ui/mobile/guides/foundations/system-bars), [Android postures](https://developer.android.com/design/ui/mobile/guides/layout-and-content/postures-and-orientation), [content structure](https://developer.android.com/design/ui/mobile/guides/layout-and-content/content-structure) and [Navigation patterns](https://developer.android.com/design/ui/mobile/guides/layout-and-content/layout-and-nav-patterns).
