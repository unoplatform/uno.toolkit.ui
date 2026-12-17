# Technical constraints from prior work

## Uno 7 library targets

- source: `specs/uno7-groundwork/progress.md`
- type: schema
- content: WinUI libraries keep `net10.0`, `net10.0-android`, `net10.0-ios` and `net10.0-windows10.0.19041` with the Windows build switch. The port drops Mac Catalyst. Skia mobile heads load platform assets that preserve plain Skia behavior.

## SafeArea bounds on Skia

- source: `specs/uno7-groundwork/progress.md`
- type: protocol
- content: `SafeArea` uses `Bounds` and `VisibleBounds` on all targets. The Android guard remains because Uno 7 raises `VisibleBoundsChanged` before updating `Bounds`.

## Mobile rendering and splash startup

- source: `specs/uno7-groundwork/progress.md`
- type: api-contract
- content: The managed `NavigationBar` template replaces the native presenters and styles. Android and iOS use the Skia splash implementation. `ExtendedSplashScreen.Init(Activity)` keeps its signature and installs the Android OS splash.

## Responsive provider and markup lifetime

- source: `specs/alc-weak-subscription-sweeps/recap.md`
- type: protocol
- content: `ResponsiveHelper` weakly observes `XamlRoot.Changed`. Its internal `Reset()` clears both providers, subscriptions and `WindowSize`. `ResponsiveExtension` uses a weak resize handler, cleans up on unload and sweeps dead instances on connection.

## Collectible types and control teardown

- source: `specs/alc-weak-subscription-sweeps/recap.md`
- type: nfr
- content: The reflection cache uses weak `Type` keys. `NavigationBar` weakly handles `BackRequested` and detaches on unload. Disposing nested element subscriptions invokes each unsubscribe action. `ExtendedSplashScreen` releases its static instance and splash content.

## Sample isolation and packaging

- source: `specs/toolkit-wrapper/progress.md`
- type: protocol
- content: Material, Cupertino and Simple each use isolated Toolkit and theme assemblies with a shared Uno runtime. The wrapper preserves standalone heads and packages shared assets and WebAssembly guest payloads after building the guests.

## Guest reclamation

- source: `specs/toolkit-wrapper/progress.md`
- type: nfr
- content: Release desktop allows up to five collection passes before loading a new guest. The retarget records an exception for one retained Cupertino context with a warning. Other survivors cause a load error. Debug and WebAssembly collection checks are diagnostic.

## Fluent control templates

- source: `specs/fluent-styles/progress.md`
- type: api-contract
- content: The design keeps the public C# API unchanged. Chip retains `PART_RemoveButton` and icon bindings. TabBar retains `TabBarListPanel`, both indicator presenters and neutral base styles. NavigationBar preserves the CommandBar parts and column order used for header alignment.

## Fluent resources

- source: `specs/fluent-styles/progress.md`
- type: schema
- content: Per-control color keys use Default, Light and HighContrast dictionaries. The Chip review records removed focus, overlay, elevation and size keys and changed metrics. The default pill has a flat border that disappears when checked.

## FlexPanel layout

- source: `specs/flexpanel-import/spec.md`
- type: api-contract
- content: `FlexPanel` is a separate XAML `Panel` that leaves `AutoLayout` unchanged. Its dependency properties invalidate measure. Child margins, dimensions, minimums, maximums and collapsed visibility participate. Explicit flex minimums apply to physical axes with a default floor of zero. The platform mirrors using `FlowDirection`.

## FlexPanel rounding and lifetime

- source: `specs/flexpanel-import/spec.md`
- type: nfr
- content: The Skia conformance target covers desktop, WebAssembly and mobile with documented rounding differences. `UseLayoutRounding` selects the rasterization scale or zero. The adapter reuses scratch collections, measures unchanged children at most once per pass and releases removed children after layout.

## Yoga provenance

- source: `specs/flexpanel-import/spec.md`
- type: nfr
- content: The adapter and the vendored Yoga engine stay separate. Imported files carry provenance and MIT attribution. `THIRD-PARTY-NOTICES.md` records both licenses and the pinned upstream revision. FlexPanel owns its public enums.

## ZoomContentControl margin changes

- source: `specs/zoomcontentcontrol-refit-on-additionalmargin/spec.md`
- type: api-contract
- content: The specification calls for `AdditionalMargin` changes to run `UpdateScrollDetails()` before raising `ViewportSizeChanged`. Fit and centering independently follow their auto flags in the reduced viewport. With both off, zoom and position stay unchanged. Scrollbars still update.
