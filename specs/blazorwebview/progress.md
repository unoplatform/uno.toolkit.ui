# BlazorWebView — Blazor Hybrid for Uno Toolkit

## Context

Proposal: unoplatform/uno#26145 (tracking request: unoplatform/uno#12582). Maintainers directed the control to Uno Toolkit.

`BlazorWebView` hosts Razor components (Blazor Hybrid) in an Uno app with the programming model of .NET MAUI's `BlazorWebView`. The components run in the app's .NET process and render into Uno's `WebView2` through ASP.NET Core's `WebViewManager` (`Microsoft.AspNetCore.Components.WebView`).

Reference implementation (Uno 6.7, outside Toolkit): https://github.com/samidip/UnoBlazorWebView. Verified there on Android (emulator, API 36), iOS (simulator), macOS desktop, Windows desktop and WebAssembly (fallback). On Linux X11 (Ubuntu 24.04) it builds and starts, but the web view does not paint (investigation pending; likely WebKitGTK rendering in Uno's reparented window, `WEBKIT_DISABLE_DMABUF_RENDERER`).

### Constraints from Uno 7 / Toolkit

- **Target frameworks:** libraries build `net10.0` (Skia desktop and WebAssembly) plus `-android`, `-ios` and `-windows10.0.19041`. There is no `-desktop` or `-browserwasm` library target, and `__WASM__` is not defined. Desktop vs. WebAssembly is decided at runtime (`OperatingSystem.IsBrowser()`), not with `#if`.
- **Missing WebView2 APIs:** Uno's `WebView2` still lacks custom `WebResourceRequested` responses, `AddScriptToExecuteOnDocumentCreatedAsync`, `PostWebMessageAsString` and `WebMessageReceivedEventArgs.Source`. The fix is in flight in unoplatform/uno#25395, but its PRs (#25592–#25599) are still drafts. The control keeps working around them behind one seam (`IBlazorContentServer`), so it can switch to `WebResourceRequested` when those land without changing its public API.
- **Android:** Uno master still creates the native `Android.Webkit.WebView` as the `WebViewTemplateRoot` presenter's content and installs its own `WebViewClient`, which the Android content server wraps.

## Design

### Package

- **Package:** a new package, `Uno.Toolkit.WinUI.BlazorWebView`, under `src/library/Uno.Toolkit.WinUI.BlazorWebView/`. It depends on `Uno.Toolkit.WinUI` and `Microsoft.AspNetCore.Components.WebView`. Keeping it separate keeps the ASP.NET Core dependency out of the base package.
- **Namespace:** `Uno.Toolkit.UI`, so XAML uses the existing `utu:` prefix (`utu:BlazorWebView`).
- **MSBuild integration:** `build/Package.targets`. The repo packs it automatically as `buildTransitive/Uno.Toolkit.WinUI.BlazorWebView.targets`.

### Public API (mirrors MAUI)

- **`BlazorWebView` control:**
  - `HostPage` (default `wwwroot/index.html`), `StartPath`, `RootComponents`
  - `UrlLoading`, `BlazorWebViewInitializing`, `BlazorWebViewInitialized`
  - `TryDispatchAsync`, `CreateFileProvider`
  - Uno-specific: `Services` / `DefaultServices` (Uno has no `MauiContext`), `WebView`, `FallbackSource` (WebAssembly), `IsHybridSupported`
- **Supporting types:**
  - `RootComponent` (`Selector`, `ComponentType`, `Parameters`), `RootComponentsCollection`
  - `UrlLoadingEventArgs` / `UrlLoadingStrategy`
  - `BlazorWebViewInitializingEventArgs` / `BlazorWebViewInitializedEventArgs`
- **Service registration:** `services.AddUnoBlazorWebView()`, `services.AddBlazorWebViewDeveloperTools()`.

### Runtime

- **Messaging:** `UnoWebViewManager : WebViewManager`.
  - JS → .NET goes through `WebMessageReceived`. Messages carry a per-instance token, which stands in for the missing `Source`.
  - .NET → JS goes through ordered, batched `ExecuteScriptAsync`.
  - The `window.external` bridge is put in front of `_framework/blazor.webview.js` when that file is served. An epilogue calls `Blazor.start()` for MAUI-style `autostart="false"` host pages.
  - The bridged script is served with `Cross-Origin-Resource-Policy: same-origin`: it carries the token, and classic scripts load across origins without CORS.
- **Root components:** on every change of `RootComponents`, the manager matches its registered components to the collection, removing before adding. `Clear()` (a `Reset` without items) and a replacement for the same selector both work.
- **Content servers (`IBlazorContentServer`):**
  - Android: `https://0.0.0.1/`, served by a `WebViewClient` that wraps Uno's own client and forwards its callbacks.
  - iOS and Skia desktop: a loopback `HttpListener` on `127.0.0.1` with a random port, `Host` header checking, and `GET`/`HEAD` only.
  - WebAssembly: no hybrid mode. Load `FallbackSource` (a published Blazor WebAssembly app). Refuse to load it when already inside a frame, to prevent self-nesting.
- **Lifecycle:** dispose the Blazor app on `Unloaded`, start again on `Loaded`, with a generation counter guarding against races. Startup owns the content server until the manager is attached, so a failure disposes it; the manager disposes the server even when components fail to dispose.

### Build integration (`build/Package.targets`)

- **App heads only:** the targets also flow (`buildTransitive`) into class libraries, so serving at the origin root (`StaticWebAssetBasePath=/`, `Root` mode) and the packaging targets only apply when `OutputType` is `Exe` or `WinExe`. Razor class libraries keep `_content/{PackageId}/`.
- **Expected head setup:** the head adds `<Sdk Name="Microsoft.NET.Sdk.Razor" />` on top of `Uno.Sdk`, as in a MAUI Blazor app.
- **Packaging:** static web assets go out as `AndroidAsset` on Android, `BundleResource` on iOS, and `$(OutDir)wwwroot` on desktop (publish is handled by the SDK).
- **Interop fixes with Uno and the platform SDKs:**
  - declare `RazorComponent` items explicitly;
  - hide `wwwroot` content from Uno's asset retargeting;
  - hide Razor-managed `Content` from the iOS bundler and Android's `_CheckForContent`, only after static web assets discovery;
  - disable static web assets in Android per-RID inner builds;
  - drop referenced Razor class libraries' `*.staticwebassets.*.json` from the output (they break `WasmAppHost`);
  - keep the hybrid host page out of the WebAssembly site.

## Plan

- [x] Port the library into `src/library/Uno.Toolkit.WinUI.BlazorWebView/`:
  - [x] project file on Toolkit conventions (`tfm-common-winui.props`, `winappsdk-workaround.targets`, central package versions, `IS_WINUI`). The root namespace is `Uno.Toolkit.WinUI.BlazorWebView`, so the generated `GlobalStaticResources` doesn't collide with `Uno.Toolkit.WinUI`'s; the types themselves declare `Uno.Toolkit.UI`.
  - [x] runtime instead of compile-time WebAssembly checks (`OperatingSystem.IsBrowser()`); the loopback server and file providers are selected at runtime on `net10.0`
  - [x] platform code in partials (`*.Android.cs`, file providers) and an internal `IBlazorWebViewHost` seam, so `BlazorWebView.cs` has no hybrid-only types
  - [x] repo rules: XML docs on the public surface, `try/catch` in `async void`, debug/trace logging guarded by `IsEnabled`, constants for script resources and messages, Release zero-warning
- [x] Windows App SDK: hybrid files excluded in the csproj; the control shows a not-supported message (decision 2)
- [x] `build/Package.targets`, ported from the reference implementation (packed as `buildTransitive`)
- [x] Added to `Uno.Toolkit.sln`, `Uno.Toolkit-packages.slnf` and `samples/Uno.Toolkit.Samples.sln`; package versions in `src/` and `samples/Directory.Packages.props`
- [x] Sample:
  - [x] `samples/Uno.Toolkit.Samples.Blazor` (Razor class library: router, counter sharing `BlazorSampleState` with native UI, host-info page, host page)
  - [x] `BlazorWebViewSamplePage` in the shared samples
  - [x] `samples/Blazor.props`, imported by the Material, Cupertino and Simple heads, which also add the Razor SDK and the `WebView` feature
- [x] Runtime tests:
  - [x] `BlazorWebViewTests` (12): URL loading policy, bridge wrapping, token and response headers, dispatcher (inline, background ordering, faults), loopback server (responses, host-page fallback, 404, foreign `Host`, non-GET)
  - [x] `BlazorWebViewHybridTests` (7): JS → .NET event and .NET → JS render round trip, `TryDispatchAsync` reaching scoped services, clearing and replacing root components, the bridged script's `Cross-Origin-Resource-Policy`, WebAssembly fallback contract, unload stops Blazor and the control is collectable
- [x] PR review fixes (#1722): root-component `Reset`/replace, `Cross-Origin-Resource-Policy` on the bridged script, ownership of the server and manager on startup and teardown failures, `Package.targets` scoped to app heads, Windows App SDK guards in the tests
- [x] Linux CI: `linux-skia-runtime-tests.sh` installs `libwebkit2gtk-4.1-0` for the end-to-end tests
- [x] Docs: `doc/controls/BlazorWebView.md`, `doc/toc.yml`

## Decisions (2026-12-02)

1. **Sample heads:** the Material, Cupertino and Simple heads all get `<Sdk Name="Microsoft.NET.Sdk.Razor" />`, so the shared sample page and the end-to-end tests run in every head.
2. **Windows App SDK:** Skia targets first. The Windows App SDK build compiles, but the control shows a not-supported message there. Native WebView2 support (`WebResourceRequested` + `CreateWebResourceResponse`, as in MAUI's WinUI handler) comes in a follow-up PR.
3. **WebAssembly:** keep `FallbackSource`; without one, the control shows a short explanation. The sample shows the explanation, since no published app is checked in.
4. **Naming:** package `Uno.Toolkit.WinUI.BlazorWebView`, namespace `Uno.Toolkit.UI`.

## Review

- **Runtime tests on macOS desktop (Material head, headless filter `BlazorWebView`):** 19/19 pass (after the PR review fixes).
- **Full suite on the branch (before the PR review fixes):** 1,215 passed, 105 skipped, 4 failed. **On `main` (same machine):** 1,200 passed, 105 skipped, 4 failed. The same 4 fail on both, so no regressions:
  - `SplashScreen_IsCollectible_AfterUnloaded`
  - `When_UseLayoutRoundingTrue_ThenArrangeSnapsToPixelGrid`
  - `Reset_TearsDown_DefaultProvider`
  - `DefaultProvider_IsCollectible_WhileXamlRootAlive`
- **Release builds, zero warnings:** library (desktop, Android, iOS overrides); runtime tests (desktop).
- **Sample head builds:**
  - Material: desktop, WebAssembly, Android, iOS. The iOS build needed `-p:ValidateXcodeVersion=false`, a local Xcode mismatch.
  - Cupertino and Simple: desktop.
  - Every hybrid build packages `wwwroot` (host page, `_framework/blazor.webview.js`, `_content/...`); rechecked on Android (APK assets) and iOS (app bundle) after `Package.targets` was scoped to app heads.
  - A Razor class library evaluating `Package.targets` now keeps its own `StaticWebAssetBasePath` (it got `/` and `Root` before).
  - The WebAssembly output keeps only the app's own static-web-assets manifests.
- **Docs:** `cspell` and `markdownlint` pass on the new doc and on this spec.

### Not verified locally

- **Runtime tests on Android, iOS, WebAssembly and Linux:** none were run, and Linux X11 rendering is still under investigation (#26145). CI runs the Linux and WebAssembly suites.
- **Windows App SDK:** builds require Windows.

### Known limitations

- **Unloading stops the Blazor app:** it restarts on load, so component state is lost.
- **No hot reload** of static web assets.
- **ThemeWrapper head:** `ToolkitSampleApp` hosts the sample apps in separate load contexts. There, `AppContext.BaseDirectory` is the wrapper's folder, so the BlazorWebView sample finds no `wwwroot`.
- **Build props reach the WebAssembly head:** `Microsoft.AspNetCore.Components.WebView`'s build props apply to the WebAssembly head too, because libraries share one `net10.0` target. This sets `CompressionEnabled=false` and adds `_framework/blazor.webview.js` to the site.
