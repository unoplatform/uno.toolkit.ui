---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# External Integrations

**Analysis Date:** 2026-12-17

## APIs & External Services

**Runtime platform APIs:**
- No hosted application API client detected in the base controls or sample heads. The Android splash screen integrates directly with the activity in `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs`.
  - SDK/Client: Xamarin.AndroidX.Core.SplashScreen, conditional in `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj`.
  - Auth: Not applicable.

**Package and source inputs:**
- NuGet restores from nuget.org and uno-dev per `nuget.config`.
  - SDK/Client: .NET SDK restore, with package versions in `src/Directory.Packages.props` and `samples/Directory.Packages.props`.
  - Auth: No application-level authentication required by the library for package restore.
- The Yoga sync reads a local checkout of microsoft/microsoft-ui-reactor via `build/scripts/import-yoga.py`. This is a maintenance input, not a runtime network dependency; see `src/Uno.Toolkit.UI/Layout/Yoga/README.md`.

## Data Storage

**Databases:**
- Not detected. No database connection or ORM configuration identified in `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` or `samples/Directory.Packages.props`.

**File Storage:**
- `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs` uses Windows.Storage to read packaged manifests and images through application URIs.
- `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.Wasm.cs` reads guest manifests and payload streams. `build/workflow/scripts/build-wasm-guest-heads.sh` prepares the guest builds.

**Caching:**
- `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs` caches Skia images in a concurrent dictionary with time- and hit-based cleanup. No distributed cache detected.

## Authentication & Identity

**Auth Provider:**
- Not detected for toolkit consumers or sample users. `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` configures the sample host; publishing authorization belongs to CI, not the UI library.

## Monitoring & Observability

**Error Tracking:**
- No external crash-reporting provider detected in `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` or `samples/Uno.Toolkit.Samples.Cupertino/App.xaml.cs`.

**Logs:**
- `samples/Uno.Toolkit.Samples.Simple/App.xaml.cs` installs an ambient Microsoft.Extensions.Logging factory with WebAssembly console, OSLog or console providers by platform. Use the Uno logging extensions and guard trace formatting as in `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowsCache.cs`.

## CI/CD & Deployment

**Hosting:**
- `.github/workflows/azure-static-webapp.yml` publishes the WebAssembly wrapper from `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj` to Azure Static Web Apps. It distinguishes main-branch deployment from pull-request previews and closes previews on PR closure.
- Package destinations are the Uno development and feature feeds in `build/workflow/templates/nuget-publish-dev.yml` and NuGet.org in `build/workflow/templates/nuget-publish-public.yml`.

**CI Pipeline:**
- Azure Pipelines coordinates documentation checks, packages, platform samples, runtime tests, hot reload and conditional publishing in `build/workflow/pipeline.yml`. Production publication also tags GitHub through `build/workflow/publish/publish-nuget-prod.yml`.
- `build/workflow/scripts/wasm-runtime-tests.sh` drives Chromium through Uno.UI.RuntimeTests.Engine.Wasm.Runner and passes the test selection as a query parameter.

## Environment Configuration

**Required env vars:**
- No mandatory service variables detected for normal control use. For headless desktop tests set both `UNO_RUNTIME_TESTS_RUN_TESTS` (selection JSON) and `UNO_RUNTIME_TESTS_OUTPUT_PATH` (XML destination); see `build/workflow/scripts/linux-skia-runtime-tests.sh`.
- Set `REACTOR_SRC` only for an upstream Yoga import. `TOOLKIT_ROOT` optionally overrides the destination in `build/scripts/import-yoga.py`.

**Secrets location:**
- GitHub Actions secrets supply deployment authorization to `.github/workflows/azure-static-webapp.yml`. Azure Pipelines uses a NuGet service connection in `build/workflow/templates/nuget-publish-public.yml`. Keep publishing access outside sample configuration.

## Webhooks & Callbacks

**Incoming:**
- No application webhook endpoint detected. GitHub push and pull-request events trigger `.github/workflows/azure-static-webapp.yml`. Browser automation calls managed sample exports through `samples/Uno.Toolkit.Samples.Material/Platforms/WebAssembly/WasmScripts/TestRunner.js`, not an HTTP endpoint.

**Outgoing:**
- No application webhook sender detected. `build/workflow/publish/publish-nuget-prod.yml` pushes a Git tag as a release step, separate from runtime behavior.

---

*Integration audit: 2026-12-17*
