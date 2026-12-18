---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Technology Stack

**Analysis Date:** 2026-12-17

## Languages

**Primary:**
- C# (`LangVersion=latest`, `Nullable=enable`, `AllowUnsafeBlocks=true`) - all controls, behaviors, helpers, runtime tests and sample apps. Set in `src/Directory.Build.props` and `Directory.Build.props`.
- XAML (WinUI dialect) - control templates and styles under `src/Uno.Toolkit.UI/Controls/**`, `src/Uno.Toolkit.UI/Behaviors/**`, `src/library/Uno.Toolkit.{Material,Cupertino,Simple}/Styles/**`, and sample pages under `samples/Uno.Toolkit.Samples/Content/`.
- MSBuild XML - `*.csproj`, `*.props`, `*.targets`. Central build logic lives in `Directory.Build.props`, `src/Directory.Build.props`, `src/Directory.Build.targets`, `src/tfm-common-winui.props`, `src/PlatformItemGroups.props`, `src/CrossTargeting.props`.

**Secondary:**
- YAML - Azure Pipelines (`build/workflow/**/*.yml`) and GitHub Actions (`.github/workflows/*.yml`).
- Bash - CI and dev scripts in `build/workflow/scripts/`, `build/workflow/copilot/`, `.devcontainer/*.sh`.
- PowerShell - `build/sign-package.ps1`, `build/Install-WindowsSdkISO.ps1`, inline steps in `build/workflow/stage-determine-changes.yml` and `build/workflow/templates/*.yml`.
- Python 3 - `build/scripts/import-yoga.py` (vendored-engine import script) and inline result validation in `build/workflow/scripts/linux-skia-runtime-tests.sh` / `wasm-runtime-tests.sh`.
- JavaScript - WASM sample glue only: `samples/Uno.Toolkit.Samples.*/Platforms/WebAssembly/WasmScripts/{AppManifest.js,TestRunner.js}`.
- Inline C# MSBuild tasks (`RoslynCodeTaskFactory`) - `FilterGuestWasmPayload` in `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`, `_XmlUpdate` in `build/workflow/build.csproj`.

## Runtime

**Environment:**
- .NET 10. `NetCurrent` = `net10.0` in `src/tfms.props`.
- `global.json` pins only the MSBuild SDK (`Uno.Sdk.Private` `7.1.0-dev.478`) and sets `sdk.allowPrerelease=false`. It has no `sdk.version`, so the .NET SDK version is not pinned by the repo.
- CI pins the .NET SDK: Azure Pipelines uses `10.0.101` together with `uno.check` `1.34.1` (`build/workflow/templates/dotnet-workload-install-{linux,mac,windows}.yml`; do not bump one without the other, see the comment in those files). `build/workflow/templates/dotnet-install.yml` defaults to `10.0.100` when called directly. GitHub Actions uses `10.0.x` with an unpinned `uno.check` (`.github/workflows/azure-static-webapp.yml`).
- Rendering: Uno Platform 7 Skia renderer on every non-Windows target (`<UnoFeatures>SkiaRenderer;</UnoFeatures>` in the sample heads).

**Library target frameworks** (`src/tfm-common-winui.props`):
- `net10.0` always.
- `net10.0-ios` when `Build_iOS=true`, `net10.0-android` when `Build_Android=true`, `net10.0-windows10.0.19041` when `Build_Windows=true`.
- `Build_Android` and `Build_iOS` default to `true`; `Build_Windows` is `true` only on `Windows_NT` (`Directory.Build.props`).
- `TargetFrameworkOverride` (a list of platform suffixes: `windows`, `ios`, `android`, `browserwasm`, `desktop`) narrows the set to `net10.0` plus the named mobile/windows flavors.
- Under the hot-reload workspace (`UnoIsHotReloadHost=True`) with no override, libraries evaluate as `net10.0` only.
- `src/Uno.Toolkit/Uno.Toolkit.csproj` is the exception: `netstandard2.0`, plain `Microsoft.NET.Sdk`.

**Sample head target frameworks:**
- `samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj`, `samples/Uno.Toolkit.Samples.Cupertino/CupertinoSampleApp.csproj`: `net10.0-android;net10.0-ios;net10.0-browserwasm;net10.0-desktop`.
- `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj`: `net10.0-browserwasm;net10.0-desktop`, plus ios/android when `Build_iOS` / `Build_Android` are true.
- `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`: `net10.0-browserwasm;net10.0-desktop` only.
- No sample head declares a `-windows` TFM.

**Minimum OS versions** (`src/PlatformItemGroups.props`): iOS `12.2`, Android API `21.0`. Windows: `10.0.19041`, with `WindowsSdkPackageMinimumRevision=87` (`Directory.Build.props`).

**Package Manager:**
- NuGet with Central Package Management (`ManagePackageVersionsCentrally=true`).
  - `src/Directory.Packages.props` - library and test pins.
  - `samples/Directory.Packages.props` - sample-only pins.
- Sources (`nuget.config`, `<clear />` first): `nuget.org` and `uno-dev` (Azure Artifacts feed `unoplatformdev`).
- Lockfile: missing (no `packages.lock.json`; `NU1507` is suppressed in `Directory.Build.targets`).
- Versioning: Nerdbank.GitVersioning via `version.json` (`11.1-dev.{height}`, SemVer 2.0). Local builds stamp `Version=255.255.255.255` (`src/Directory.Build.props`); CI passes `PackageVersion=$(NBGV_SemVer2)`.

## Frameworks

**Core:**
- Uno Platform via `Uno.Sdk.Private` `7.1.0-dev.478` (`global.json`) - every project except `src/Uno.Toolkit/Uno.Toolkit.csproj` uses `<Project Sdk="Uno.Sdk.Private">` with `UnoSingleProject=true`. The SDK supplies `Uno.WinUI`, SkiaSharp, `Uno.Wasm.Bootstrap`, `Microsoft.Extensions.Logging`, fonts and AndroidX implicitly; those versions are not pinned in this repo.
- WinUI 3 / Windows App SDK - API surface and the `net10.0-windows10.0.19041` flavor (`FrameworkLineage=WinUI`, `IS_WINUI` define; UWP is dropped).
- Uno Themes `9.1.0-dev.8` - `UnoThemesVersion` in `src/Directory.Packages.props` and `samples/Directory.Packages.props`. Consumed through `UnoFeatures` (`Material` in `src/library/Uno.Toolkit.Material/Uno.Toolkit.WinUI.Material.csproj`, `Cupertino` in `src/library/Uno.Toolkit.Cupertino/Uno.Toolkit.WinUI.Cupertino.csproj`) and through the explicit `Uno.Simple.WinUI` reference in `src/library/Uno.Toolkit.Simple/Uno.Toolkit.WinUI.Simple.csproj`.
- Uno C# Markup `7.1.0-dev.5` - `UnoCSharpMarkupVersion` in `src/Directory.Packages.props`; enabled with `<UnoFeatures>CSharpMarkup</UnoFeatures>` in the two Markup projects. Keep it on the same build as Uno Themes' Markup packages; the canary updater does not touch this property.

**Testing:**
- `Uno.UI.RuntimeTests.Engine` `3.0.0-dev.16` - in-app test runner; tests live in `src/Uno.Toolkit.RuntimeTests/` and are hosted by the sample heads. There is no `dotnet test` entry point.
- `MSTest.TestFramework` `4.3.3` - attributes and asserts.
- `FluentAssertions` `5.10.3` - assertion library.
- `Uno.WinUI.DevServer` `7.1.0-dev.478` - Debug-only reference in `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj`, required by the hot-reload tests.
- `Uno.UI.RuntimeTests.Engine.Wasm.Runner` `2.0.0-dev.42` (dotnet tool) + Playwright Chromium - `build/workflow/scripts/wasm-runtime-tests.sh`. The CI job that calls it has `condition: false`.

**Build/Dev:**
- `Uno.XamlMerge.Task` `1.34.0-dev.3` - merges XAML into `Generated/mergedpages*.xaml`. Wiring: `src/xamlmerge.props` plus one props file per project (`src/Uno.Toolkit.UI/xamlmerge-toolkit.props`, `src/library/Uno.Toolkit.Material/xamlmerge-material.props`, `src/library/Uno.Toolkit.Cupertino/xamlmerge-cupertino.props`, `src/library/Uno.Toolkit.Simple/xamlmerge-simple.props`). `src/xamlmerge.props` also carries `_Uno_XamlMerge_Task_Version` = `1.1.0-dev.12` for a conditional cross-targeting import; that value differs from the central pin.
- `Microsoft.CodeAnalysis.NetAnalyzers` `9.0.0` - added to every non-test project with `AnalysisLevel=latest` and `AnalysisModePerformance=AllEnabledByDefault` (`src/Directory.Build.props`).
- `Microsoft.SourceLink.GitHub` `1.0.0` - non-Debug, non-test, non-sample projects.
- Nerdbank.GitVersioning CLI `nbgv` `3.6.139` - `build/workflow/templates/gitversion.yml`.
- `uno.check` - workload provisioning in CI, the devcontainer and Copilot setup.
- `sign` dotnet tool `0.9.1-beta.25278.1` - `build/sign-package.ps1`.
- XamlStyler (`dotnet dnx XamlStyler.Console`) - config `Settings.XamlStyler` at the repo root.
- `cspell` `8.3.2` and `markdownlint-cli` `0.38.0` on Node 18 - `build/workflow/stage-docs-validations.yml`, configs `build/workflow/cspell.json` and `build/workflow/.markdownlint.json`.
- commitsar `0.11.2` - `.github/workflows/conventional-commits.yml`.

## Key Dependencies

**Critical (referenced by shipped libraries):**
- `Uno.Core.Extensions.Collections` `5.0.0`, `Uno.Core.Extensions.Logging` `5.0.0`, `Uno.Core.Extensions.Logging.Singleton` `5.0.0` - referenced by `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` and `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj`. Logging in library code goes through `typeof(T).Log()` from these packages.
- `Xamarin.AndroidX.Core.SplashScreen` `1.0.1.14` - Android flavor of `Uno.Toolkit.WinUI` only (`Condition="$(IsAndroid)"`), used by `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs`.
- `Uno.Simple.WinUI` / `Uno.Themes.WinUI` at `$(UnoThemesVersion)` - Simple style library.
- SkiaSharp (supplied by `Uno.Sdk.Private`, not pinned) - `src/Uno.Toolkit.Skia.WinUI/` (`ShadowContainer`). That project sets `<UnoFeatures>Skia</UnoFeatures>` and `UnoEnableSkiaOnWinAppSdk=true` so SkiaSharp is also available on WinAppSDK.

**Vendored source:**
- Yoga flexbox engine (C# port from `microsoft/microsoft-ui-reactor`, tag `v0.1.0-preview.13`) - `src/Uno.Toolkit.UI/Layout/Yoga/`, compiled into `Uno.Toolkit.WinUI`, namespace `Uno.Toolkit.UI.Yoga`, all internal. Do not hand-edit; re-import with `build/scripts/import-yoga.py`. Both MIT notices are in `THIRD-PARTY-NOTICES.md`, which is packed into the `Uno.Toolkit.WinUI` nupkg.
- `ref/Uno.Themes` - a checked-in copy of the Uno.Themes repo (own `global.json`, `nuget.config`, solution, pipeline). No project in `src/` or `samples/` references it; the themes are consumed as NuGet packages. Treat as vendored reference source.

**Sample-only:**
- `Uno.Core.Extensions.Compatibility` `5.0.0` (`samples/Directory.Packages.props`) - referenced by the Material, Cupertino and Simple heads.

**Pinned but unreferenced** (versions exist in `src/Directory.Packages.props`, no project references them):
- `NUnit`, `NUnit3TestAdapter`, `NunitXml.TestLogger`, `Microsoft.NET.Test.Sdk`, `Uno.UITest`, `Uno.UITest.Helpers`, `Uno.UITest.Selenium`, `Uno.UITest.Xamarin`, `Xamarin.UITest`, `Newtonsoft.Json`, `Uno.SourceGenerationTasks`. Do not treat these as part of the active stack. "NUnit" in CI refers only to the results XML format the runtime-test engine writes.

## Projects and Packages

`src/Uno.Toolkit-packages.slnf` is what CI packs. It lists eight projects:

| Project | Assembly / PackageId |
|---|---|
| `src/Uno.Toolkit/Uno.Toolkit.csproj` | `Uno.Toolkit` |
| `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` | `Uno.Toolkit.WinUI` (root namespace `Uno.Toolkit.UI`) |
| `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj` | `Uno.Toolkit.Skia.WinUI` |
| `src/library/Uno.Toolkit.Material/Uno.Toolkit.WinUI.Material.csproj` | `Uno.Toolkit.WinUI.Material` |
| `src/library/Uno.Toolkit.Cupertino/Uno.Toolkit.WinUI.Cupertino.csproj` | `Uno.Toolkit.WinUI.Cupertino` |
| `src/library/Uno.Toolkit.Simple/Uno.Toolkit.WinUI.Simple.csproj` | `Uno.Toolkit.WinUI.Simple` |
| `src/library/Uno.Toolkit.WinUI.Markup/Uno.Toolkit.WinUI.Markup.csproj` | `Uno.Toolkit.WinUI.Markup` |
| `src/library/Uno.Toolkit.WinUI.Material.Markup/Uno.Toolkit.WinUI.Material.Markup.csproj` | `Uno.Toolkit.WinUI.Material.Markup` |

Not packed: `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` (`IsPackable=false`) and the four sample heads.

Each packable project ships `build/Package.targets` as `buildTransitive/$(PackageId).targets` (adds implicit `Using` items for consumers), for example `src/Uno.Toolkit.UI/build/Package.targets`.

## Configuration

**Environment:**
- No `.env` files and no application configuration files (`appsettings*.json`) exist. The libraries read no environment variables.
- Runtime-test mode in the sample heads is detected from the `--mode=rt` / `--runtime-tests=<path>` arguments or a `UNO_RUNTIME_TESTS_RUN_TESTS` token in the launch arguments (`samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs`). CI also exports `UNO_RUNTIME_TESTS_RUN_TESTS` and `UNO_RUNTIME_TESTS_OUTPUT_PATH` for the engine (`build/workflow/scripts/linux-skia-runtime-tests.sh`).
- Local platform selection: copy `src/crosstargeting_override.props.sample` to `src/crosstargeting_override.props` (git-ignored) and set `TargetFrameworkOverride`; or pass `-p:TargetFrameworkOverride=<suffix>` on the CLI. `NugetOverrideVersion` in the same file copies build output over a package in the local NuGet cache (`src/CrossTargeting.props`).

**Build:**
- `global.json` - MSBuild SDK pin.
- `nuget.config` - package sources.
- `version.json` - Nerdbank.GitVersioning.
- `Directory.Build.props` / `Directory.Build.targets` (root) - `Build_*` switches, `UnoEnableXamlFuzzyMatching=false`, Windows SDK revision, imports `src/CrossTargeting.props`.
- `src/Directory.Build.props` - `TreatWarningsAsErrors=true`, `Nullable=enable`, analyzers, SourceLink, global `NoWarn` list, `UnoDisableHotDesign=true`, per-project `bin\$(MSBuildProjectName)` / `obj\$(MSBuildProjectName)` output paths.
- `src/Directory.Build.targets` - imports `src/Directory.UnoMetadata.targets` (package metadata, Apache-2.0 license expression, icon download) and the `_WorkaroundBuildFlakiness` target.
- `src/PlatformItemGroups.props` - platform defines (`__ANDROID__`, `XAMARIN_IOS`, ...), platform-suffixed file globs (`*.Android.cs`, `*.iOS.cs`, `*.netstd.cs`, `*.skia.cs`, `*.wasm.cs`), `mobile` / `not_mobile` XAML namespaces.
- `src/winappsdk-workaround.targets` - PRI-file exclusion workaround imported by every library project.
- `samples/Directory.Build.props` / `samples/Directory.Build.targets` - `ImplicitUsings=enable`, `UnoDisableHotDesign=true`, `UnoDisableMCPSupport=true`, removes the MSTest global using.
- `.editorconfig` (repo root) - CRLF; tabs for `.cs`/`.xaml`/`.xml`/`.targets`/`.props`; 2-wide tabs for `.csproj`; spaces for `.yml`/`.md`. There is no `src/.editorconfig`.
- `Settings.XamlStyler` (repo root only).

**Solutions:**
- `src/Uno.Toolkit.sln` - libraries, runtime tests, shared sample project and all four sample heads.
- `samples/Uno.Toolkit.Samples.sln` - samples plus the library projects they reference.
- `src/Uno.Toolkit-packages.slnf` - packable projects only.

## Platform Requirements

**Development:**
- .NET 10 SDK plus Uno workloads; provision with `uno-check` (`--tfm net10.0-desktop`, `--tfm net10.0-browserwasm`, etc.).
- Windows is required for the `net10.0-windows10.0.19041` flavor; macOS with Xcode for `net10.0-ios` (CI uses `/Applications/Xcode_26.1.1.app`); JDK 17 for Android (`build/workflow/templates/jdk-setup.yml`).
- Linux desktop runs need X11; headless runs use `xvfb` + `fluxbox`.
- Devcontainer: `.devcontainer/Dockerfile` (base `mcr.microsoft.com/dotnet/sdk:10.0`, Node 20, Playwright Chromium deps, `wasm-tools` workload, `uno-check`, GitHub CLI) with a DNS allow-list firewall in `.devcontainer/init-firewall.sh`. Linux / WSL hosts only.
- IDE support: `.vscode/tasks.json` (`build-`/`publish-` tasks for `desktop` and `wasm` x Material/Cupertino/Simple), `.vscode/launch.json`, `.vscode/extensions.json` (`unoplatform.vscode`), `.run/` (Rider).
- Single-platform commands:

```bash
dotnet restore src/Uno.Toolkit.sln -p:TargetFrameworkOverride=desktop
dotnet build src/Uno.Toolkit.sln -c Release -p:TargetFrameworkOverride=desktop "/clp:WarningsOnly;Summary"
dotnet build samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj -c Debug -f net10.0-desktop
```

**Production:**
- Deliverable: NuGet packages built from `src/Uno.Toolkit-packages.slnf` in Release with `GeneratePackageOnBuild=true`, consumed by Uno Platform / WinUI apps on Windows (WinAppSDK), Skia desktop (Win32, X11, Linux framebuffer, macOS), WebAssembly, Android and iOS.
- Sample apps: WASM build of `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj` deployed to Azure Static Web Apps; Android `.apk`/`.aab`, iOS `.ipa` and desktop publish outputs are CI artifacts only.

---

*Stack analysis: 2026-12-17*
