---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# External Integrations

**Analysis Date:** 2026-12-17

This repo ships UI control libraries. The shipped assemblies make no network calls, use no database and no auth provider. Every external integration is on the build, CI, publishing or sample-hosting side.

## APIs & External Services

**Runtime (shipped libraries):**
- None. No `HttpClient`, sockets, JSON serialization or telemetry SDK is used in `src/`.

**Package feeds (restore):**
- nuget.org - `https://api.nuget.org/v3/index.json`, declared in `nuget.config`.
- Uno dev feed (Azure Artifacts `unoplatformdev`, key `uno-dev`) - declared in `nuget.config`; source of the `-dev` prerelease packages (`Uno.Sdk.Private`, Uno Themes, `Uno.UI.RuntimeTests.Engine`, `Uno.XamlMerge.Task`).
  - Auth: no credentials are configured in `nuget.config`.
- When adding a dependency that exists only as a `-dev` build, it resolves from `uno-dev`; add the pin to `src/Directory.Packages.props` or `samples/Directory.Packages.props`.

**Build-time downloads:**
- `https://uno-assets.platform.uno/logos/uno.png` - the `DownloadAndSetPackageIcon` target in `src/Directory.UnoMetadata.targets` downloads the package icon after every build of a project without `PackageIcon`. Builds of packable projects therefore need network access.
- SourceLink to GitHub - `Microsoft.SourceLink.GitHub`, enabled for non-Debug library builds in `src/Directory.Build.props`. `PackageProjectUrl` and `RepositoryUrl` come from the `BUILD_REPOSITORY_URI` pipeline variable.

**Upstream source imports:**
- `microsoft/microsoft-ui-reactor` (GitHub) - source of the vendored Yoga engine in `src/Uno.Toolkit.UI/Layout/Yoga/`. Imported manually with `build/scripts/import-yoga.py` from a local clone given by `REACTOR_SRC`; the script itself makes no network calls.
- `ref/Uno.Themes` - checked-in copy of the Uno.Themes repo. Not referenced by any project here.

## Data Storage

**Databases:**
- Not applicable.

**File Storage:**
- Local application package only.
  - `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.cross.cs` reads the app manifest and splash assets through `StorageFile.GetFileFromApplicationUriAsync("ms-appx:///...")`.
  - `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.Wasm.cs` reads the packaged `GuestApps/<app>/manifest.txt` and `*.dll.bin` payloads through `StorageFile` and writes them to the in-memory WASM filesystem under `/GuestApps`.

**Caching:**
- None at runtime.
- CI: Azure Pipelines `Cache@2` for the .NET install dir and the EMSDK cache (`build/workflow/templates/dotnet-install.yml`); GitHub `actions/cache@v4` for EMSDK (`.github/workflows/azure-static-webapp.yml`).

## Authentication & Identity

**Auth Provider:**
- Not applicable to the libraries or samples.
- CI credentials only: see "Environment Configuration" below.

## Monitoring & Observability

**Error Tracking:**
- None.

**Logs:**
- Libraries: `Microsoft.Extensions.Logging` abstractions through `Uno.Core.Extensions.Logging` (`typeof(T).Log()` / `this.Log()`), for example `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` and `src/Uno.Toolkit.UI/Extensions/DependencyObjectExtensions.cs`. The libraries never configure a provider; the host app does.
- Sample heads configure the factory in `InitializeLogging()` (`samples/Uno.Toolkit.Samples.{Material,Cupertino,Simple}/App.xaml.cs`, `samples/Uno.Toolkit.Samples.ThemeWrapper/App.xaml.cs`): console provider on native/desktop, `Uno.Extensions.Logging.WebAssembly.WebAssemblyConsoleLoggerProvider` on WASM, then assign `Uno.Extensions.LogExtensionPoint.AmbientLoggerFactory` and call `Uno.UI.Adapter.Microsoft.Extensions.Logging.LoggingAdapter.Initialize()`.
- CI diagnostics: every build step writes an MSBuild binlog (`-bl:`) that is published as a pipeline artifact.

## CI/CD & Deployment

**CI Pipeline - Azure Pipelines (primary):**
- Entry: `build/workflow/pipeline.yml`. Triggers on `main`, `servicing/*`, `beta`, `release/beta/*`, `stable`, `release/stable/*`, `feature/*` (push and PR).
- Stages:
  - `Determine_Changes` (`stage-determine-changes.yml`) - classifies a change as docs-only / mixed / code. Docs = `doc/`, `specs/`, root `*.md`, `.github/**/*.md`, `markdownlint.json`, `cspell.json`.
  - `Conflict_Markers` (`stage-conflict-markers.yml`) - fails on `<<<<<<<` / `>>>>>>>` anywhere in the tree.
  - `Docs_Validations` (`stage-docs-validations.yml`) - cspell and markdownlint.
  - `Packages` (`stage-build-packages.yml`) - `windows-2022`, MSBuild Release of `src/Uno.Toolkit-packages.slnf`, Authenticode signing, artifact `NuGet_Packages`.
  - `Build_Samples` - desktop and WASM on `ubuntu-latest`, iOS on `macOS-15`, Android on `windows-2022` (`stage-build-{desktop,wasm,ios,android}.yml`). Matrix: Material and Cupertino heads; WASM also builds the `ThemeWrapper` host. Includes the `HostingSmoke_Desktop` job (`ToolkitSampleApp.dll --smoke` under `xvfb-run`).
  - `RuntimeTests` (`stage-runtime-tests.yml`) - desktop runtime tests from the `desktop-material` artifact via `build/workflow/scripts/linux-skia-runtime-tests.sh`. The `RuntimeTests_Wasm` job is present with `condition: false`.
  - `RuntimeTests_HotReload` (`stage-runtime-tests-hotreload.yml`) - Debug desktop build of `MaterialSampleApp`, filter `_HotReload`; writes `src/crosstargeting_override.props` on the agent first.
  - `Publish_Dev`, `Publish_Prod_Dev`, `Publish_Prod_Public` - see publishing below.
- Test results are published in NUnit XML format (`PublishTestResults@2`) from `build/desktop-runtime-tests-results.xml`.
- Canary: `build/workflow/templates/canary-updater.yml` runs the `unoplatformCanaryUpdater@1` task on `canaries/*` branches (merges `main`, updates Uno packages from nuget.org and the Uno dev feed).
- Versioning: `build/workflow/templates/gitversion.yml` runs `nbgv cloud -a`; `build/workflow/templates/set-app-versions.yml` runs `build/workflow/build.csproj` to stamp `AndroidManifest.xml` / `Info.plist` versions in the sample heads.

**NuGet publishing (Azure Pipelines):**
- `main`, `servicing/*` -> Uno dev feed (internal Azure Artifacts) and nuget.org. Environment `Uno Toolkit Development` (`build/workflow/publish/publish-nuget-dev.yml`).
- `feature/*` -> Uno feature feed (internal Azure Artifacts) only (`build/workflow/templates/nuget-publish-dev.yml`; the nuget.org step excludes feature branches).
- `release/*` -> Uno dev feed (`release/stable/*` only), then nuget.org, then a git tag `$(NBGV_SimpleVersion)` pushed to GitHub by the `Tag_Release` job. Environment `Uno Toolkit Production` (`build/workflow/publish/publish-nuget-prod-dev.yml`, `publish-nuget-prod.yml`).
- nuget.org push uses the Azure DevOps service connection named `nuget.org uno packages` with NuGet `7.9.0` (`build/workflow/templates/nuget-publish-public.yml`).
- Publishing never runs for PR builds.

**Code signing:**
- Azure Key Vault Authenticode signing of `*.nupkg` with the `sign` dotnet tool (`build/sign-package.ps1`), run from `build/workflow/stage-build-packages.yml`. Skipped on PRs and when the vault secret is absent.

**Hosting:**
- Azure Static Web Apps - `.github/workflows/azure-static-webapp.yml` publishes the WASM build of `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj` (one host carrying the Material, Cupertino and Simple guests). Production on push to `main`; preview environments for same-repo PRs, closed when the PR closes. Routing and cache headers: `samples/Uno.Toolkit.Samples.ThemeWrapper/Platforms/WebAssembly/wwwroot/staticwebapp.config.json`.
- Guest heads are built first with `build/workflow/scripts/build-wasm-guest-heads.sh`; they cannot be `ProjectReference`s on WASM.

**GitHub Actions (secondary):**
- `.github/workflows/conventional-commits.yml` - commitsar on PRs to `main`, `servicing/*`, `release/*`, `feature/*`.
- `.github/workflows/copilot-setup-steps.yml` - Copilot agent environment: `build/workflow/copilot/run-uno-check.sh`, `setup-virtual-display.sh`, `restore-solution.sh`.
- `.github/workflows/labeler.yml` - `actions/labeler@v2`, gated by `github.repository == 'unoplatform/uno'`, so it does nothing in this repo.
- `.github/actions/host-cleanup-linux/action.yml` - composite action wrapping `build/workflow/scripts/host-cleanup-linux.sh` (shared with the Azure template `build/workflow/templates/host-cleanup-linux.yml`).

**Repo automation config (present; verify before relying on it):**
- `.mergify.yml` - rules target `base=master` and the check `Uno.UI - CI`; this repo's default branch is `main`.
- `.github/settings.yml` (probot settings) - `default_branch: master` and template description text.
- `.dependabot/config.yml` - legacy v1 format (`dotnet:nuget`, weekly).
- `.github/no-response.yml`, `.github/invite-contributors.yml`, `.github/config.yml` - probot app configs.
- `.github/CODEOWNERS` - `* @unoplatform/maintainers`.
- `build/workflow/scripts/macos-build.sh` and `build/workflow/scripts/local-ios-uitest-run.sh` - not called by any pipeline; the latter calls an `ios-uitest-run.sh` that is not in the repo.

**AI agent tooling:**
- `AGENTS.md` / `CLAUDE.md` - contributor rules.
- `.claude/agents/*.md` (architect, contract, operability, performance, quality, security, skeptic) and `.claude/commands/review-panel.md`.
- `.github/agents/toolkit-bug-fix.agent.md` - Copilot agent definition.
- `.devcontainer/` - installs Claude Code and GitHub Copilot CLI; `init-firewall.sh` restricts DNS to an allow-list (GitHub, npm, Anthropic, NuGet, Azure DevOps, Microsoft, Uno, Figma, Playwright domains).

## Environment Configuration

**Required env vars (names only):**
- Runtime tests: `UNO_RUNTIME_TESTS_RUN_TESTS` (JSON filter, `'{}'` for all), `UNO_RUNTIME_TESTS_OUTPUT_PATH` (results file; without it the app opens the interactive runner and writes nothing), `DOTNET_MODIFIABLE_ASSEMBLIES=debug`.
- Runtime-test scripts: `BUILD_SOURCESDIRECTORY`, `SamplesAppArtifactPath`, `SAMPLES_APP_DLL`, `UNO_WASM_RUNTIME_TESTS_RUNNER_VERSION` (optional), `BINLOG_DIR` (optional, `build-wasm-guest-heads.sh`).
- Build: `TargetFrameworkOverride`, `Build_Android`, `Build_iOS`, `Build_Windows`, `NugetOverrideVersion`, `BUILD_REPOSITORY_URI`.
- Signing: `VaultSignTenantId`, `VaultSignClientId`, `VaultSignClientSecret`, `VaultSignCertificate`, `VaultSignUrl`, `SignPackageName`, `SignPackageDescription`, `ArtifactDirectory`.
- Devcontainer: `GH_TOKEN` (mapped from the host's `GH_TOKEN_READONLY`), `DISPLAY`, `CLAUDE_CONFIG_DIR`.
- Import script: `REACTOR_SRC`, `TOOLKIT_ROOT` (optional).

**Secrets location:**
- Azure DevOps variable group `uno-codesign-vault` (signing) and the `nuget.org uno packages` service connection.
- GitHub Actions secrets: `AZURE_STATIC_WEB_APPS_API_TOKEN_STAGING`, `GITHUB_TOKEN`.
- No secrets, `.env` files, keystores or certificates are checked in. `src/crosstargeting_override.props` is git-ignored and holds build switches only.

## Webhooks & Callbacks

**Incoming:**
- None. (CI is triggered by Azure Pipelines and GitHub Actions on push / pull request.)

**Outgoing:**
- None from the libraries.
- CI: `Azure/static-web-apps-deploy@v1` posts the preview URL back to the pull request (`pull-requests: write`); the `Tag_Release` job pushes a git tag to GitHub.

## Platform Integrations in Code

**Android:**
- `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs` - AndroidX SplashScreen API (`Xamarin.AndroidX.Core.SplashScreen`).
- Sample heads request only `android.permission.INTERNET` (`samples/Uno.Toolkit.Samples.Material/Platforms/Android/AndroidManifest.xml`).

**WebAssembly (sample heads only):**
- `[JSExport]` methods on `App` under `#if __WASM__` exist only in `samples/Uno.Toolkit.Samples.Simple/App.xaml.cs`. `samples/Uno.Toolkit.Samples.*/Platforms/WebAssembly/WasmScripts/TestRunner.js` looks the exports up with `Module.getAssemblyExports(...)`; the Material and Cupertino `App.xaml.cs` files declare no `[JSExport]` members.
- `__WASM__` is defined in app heads only, never in the `net10.0` libraries; library code has no JS interop.

**Desktop (sample heads):**
- `UnoPlatformHostBuilder` with `.UseX11().UseLinuxFrameBuffer().UseMacOS().UseWin32()` in `samples/Uno.Toolkit.Samples.*/Platforms/Desktop/Program.cs`.

**In-process guest hosting (sample host):**
- `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/` loads the three theme heads into secondary `AssemblyLoadContext`s (`UnoEnableAlcAppSupport=true`). Sharing rules are data in `GuestHosting/GuestSharedAssemblies.txt`, read both at runtime and by the `FilterGuestWasmPayload` MSBuild task in `ToolkitSampleApp.csproj`.

---

*Integration audit: 2026-12-17*
