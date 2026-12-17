---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Technology Stack

**Analysis Date:** 2026-12-17

## Languages

**Primary:**
- C# (`LangVersion=latest`, nullable enabled) implements controls and layout. See `src/Directory.Build.props` and `src/Uno.Toolkit.UI/Controls/FlexPanel/FlexPanel.cs`.
- WinUI XAML defines control templates and styles. The base library discovers control and behavior dictionaries through `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`.

**Secondary:**
- JavaScript bridges browser automation to .NET exports in `samples/Uno.Toolkit.Samples.Material/Platforms/WebAssembly/WasmScripts/TestRunner.js`.
- Bash drives headless tests in `build/workflow/scripts/linux-skia-runtime-tests.sh`. Python 3 imports the Yoga engine and tests in `build/scripts/import-yoga.py`.

## Runtime

**Environment:**
- .NET 10: `src/tfms.props` sets `NetCurrent`. `src/tfm-common-winui.props` includes `net10.0` plus selected Android, iOS and Windows 10.0.19041 targets.
- The UI-independent core targets .NET Standard 2.0 in `src/Uno.Toolkit/Uno.Toolkit.csproj`; see `src/Uno.Toolkit/ILoadable.cs` for a shared contract.

**Package Manager:**
- NuGet via the .NET SDK. Use central package management in `src/Directory.Packages.props` and `samples/Directory.Packages.props`; restore sources are in `nuget.config`.
- Lockfile: no tracked NuGet lockfile detected. `global.json` pins the Uno MSBuild SDK, not a specific .NET SDK patch.

## Frameworks

**Core:**
- Uno Platform (`Uno.Sdk.Private` 7.1.0-dev.478 in `global.json`) supplies the WinUI programming model. `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` builds assembly `Uno.Toolkit.WinUI` with root namespace `Uno.Toolkit.UI`.
- The Skia extension references the base controls in `src/Uno.Toolkit.Skia.WinUI/Uno.Toolkit.Skia.WinUI.csproj`. See `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.Paint.cs` for rendering.

**Testing:**
- MSTest.TestFramework 4.3.3, FluentAssertions 5.10.3 and Uno.UI.RuntimeTests.Engine 3.0.0-dev.16 are referenced by `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` and versioned in `src/Directory.Packages.props`.
- Run tests inside a sample head, not via `dotnet test`. `samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs` selects runner mode. The test project references Uno.WinUI.DevServer only in Debug.

**Build/Dev:**
- MSBuild and Uno.XamlMerge.Task (central version 1.34.0-dev.3 in `src/Directory.Packages.props`) process dictionaries via `src/xamlmerge.props`. Change inputs in `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`, not generated output.
- `src/Directory.Build.props` treats warnings as errors and disables HotDesign to avoid a dependency cycle with the package built from source.

## Key Dependencies

**Critical:**
- Uno Themes 9.1.0-dev.8 is selected in `src/Directory.Packages.props` and `samples/Directory.Packages.props`. Material uses an SDK feature in `src/library/Uno.Toolkit.Material/Uno.Toolkit.WinUI.Material.csproj`; Simple references Uno.Simple.WinUI directly in `src/library/Uno.Toolkit.Simple/Uno.Toolkit.WinUI.Simple.csproj`.
- Keep Uno C# Markup 7.1.0-dev.5 aligned with Themes per `src/Directory.Packages.props`. The generator feature is enabled in `src/library/Uno.Toolkit.WinUI.Markup/Uno.Toolkit.WinUI.Markup.csproj`.
- FlexPanel embeds the C# Yoga port from Microsoft Reactor v0.1.0-preview.13. Use `build/scripts/import-yoga.py` rather than editing the vendored engine; see `src/Uno.Toolkit.UI/Layout/Yoga/README.md` and `THIRD-PARTY-NOTICES.md`.

**Infrastructure:**
- Uno.Core.Extensions collections and logging packages 5.0.0 support base controls. Xamarin.AndroidX.Core.SplashScreen 1.0.1.14 is Android-only. Check references in `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj` against `src/Directory.Packages.props`.

## Configuration

**Environment:**
- `Directory.Build.props` enables Android and iOS by default and selects Windows on Windows hosts. Use `-p:TargetFrameworkOverride=desktop` for a desktop-only session; `src/tfm-common-winui.props` retains the plain library target.

**Build:**
- Use `src/Uno.Toolkit.sln` for full development, `samples/Uno.Toolkit.Samples.sln` for samples, and `src/Uno.Toolkit-packages.slnf` for the package project set, including both markup libraries.

## Platform Requirements

**Development:**
- Install the .NET 10 SDK and workloads for the selected head. CI uses Uno.Check; see `build/workflow/templates/dotnet-workload-install-mac.yml` and `build/workflow/templates/dotnet-workload-install-linux.yml`.
- Linux desktop tests use Xvfb and Fluxbox in `build/workflow/scripts/linux-skia-runtime-tests.sh`; browser tests use Playwright Chromium in `build/workflow/scripts/wasm-runtime-tests.sh`.

**Production:**
- Consumers reference NuGet libraries built by `build/workflow/stage-build-packages.yml`. Sample apps target desktop, browser WebAssembly, Android and iOS as shown in `samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj`.

---

*Stack analysis: 2026-12-17*
