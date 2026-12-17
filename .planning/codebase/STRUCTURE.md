---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Codebase Structure

**Analysis Date:** 2026-12-17

## Directory Layout

```text
uno.toolkit.ui/
├── src/
│   ├── Uno.Toolkit/                  UI-independent contracts
│   ├── Uno.Toolkit.UI/               Base WinUI controls and behaviors
│   ├── Uno.Toolkit.Skia.WinUI/        Shadow rendering
│   ├── library/                      Themes and C# Markup
│   ├── Uno.Toolkit.RuntimeTests/      In-app tests and fixtures
│   └── Uno.Toolkit.sln               Development solution
├── samples/
│   ├── Uno.Toolkit.Samples/          Shared gallery source
│   ├── Uno.Toolkit.Samples.Material/ Material application
│   ├── Uno.Toolkit.Samples.Cupertino/ Cupertino application
│   ├── Uno.Toolkit.Samples.Simple/   Simple application
│   └── Uno.Toolkit.Samples.ThemeWrapper/ Guest host
├── doc/                             Consumer documentation
├── specs/                           Engineering notes and lessons
├── build/workflow/                  Pipeline stages and scripts
└── .github/workflows/               GitHub automation
```

## Directory Purposes

**Product libraries:**
- `src/Uno.Toolkit/` contains the shared contract `src/Uno.Toolkit/ILoadable.cs`. Keep UI dependencies in `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj`.
- `src/Uno.Toolkit.UI/Controls/` groups control logic and templates by feature. `src/Uno.Toolkit.UI/Behaviors/` extends existing elements. `src/Uno.Toolkit.UI/Markup/` contains XAML markup extensions, not C# builders.
- `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/` separates drawing, properties and caching. Start at `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/ShadowContainer.cs`.
- `src/library/` holds Material, Cupertino, Simple and the two C# Markup projects. `src/Uno.Toolkit-packages.slnf` lists the library build inputs.

**Applications and tests:**
- `samples/Uno.Toolkit.Samples/Uno.Toolkit.Samples.projitems` includes shared Content, Controls, Styles and ViewModels in each design head. `samples/Uno.Toolkit.Samples/Shell.xaml` defines the gallery shell.
- `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/` contains guest discovery and lifetime management. `samples/Uno.Toolkit.Samples.ThemeWrapper/GuestHosting/GuestAppLoader.cs` coordinates platform partials.
- `src/Uno.Toolkit.RuntimeTests/Tests/` contains MSTest suites. `src/Uno.Toolkit.RuntimeTests/Helpers/` provides reusable visual-tree, image and theme helpers.

**Documentation and automation:**
- `doc/toc.yml` indexes consumer guidance. `specs/lessons.md` records implementation lessons. `AGENTS.md` defines contribution requirements.
- `build/workflow/pipeline.yml` orchestrates pipeline stages. `build/workflow/stage-build-packages.yml` covers libraries; `build/workflow/stage-runtime-tests.yml` covers hosted tests. `.github/workflows/conventional-commits.yml` checks commit conventions.

## Key File Locations

**Entry Points:**
- `src/Uno.Toolkit.sln`: full development solution. `samples/Uno.Toolkit.Samples.sln`: sample-focused solution.
- `samples/Uno.Toolkit.Samples.Material/App.xaml` and `samples/Uno.Toolkit.Samples.Material/App.xaml.cs`: example resource setup and launch routing.
- `samples/Uno.Toolkit.Samples.Cupertino/CupertinoSampleApp.csproj` and `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj`: alternate design heads.
- `samples/Uno.Toolkit.Samples.ThemeWrapper/ToolkitSampleApp.csproj`: separate guest-host build.

**Configuration:**
- `global.json` and `Directory.Build.props`: SDK selection and common build switches.
- `src/tfms.props` and `src/tfm-common-winui.props`: framework baseline and target expansion.
- `src/Directory.Build.props` and `src/Directory.Packages.props`: library build rules and package versions. Check `samples/Directory.Build.props` and `samples/Directory.Packages.props` for app settings.
- `.editorconfig` and `Settings.XamlStyler`: code and XAML formatting.

**Core Logic:**
- `src/Uno.Toolkit.UI/ToolkitResources.cs`: default dictionary entry. `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`: source globs. `src/xamlmerge.props`: shared task import.
- `src/Uno.Toolkit.UI/Controls/FlexPanel/FlexPanel.cs`: layout adapter. `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs`: attached layout behavior.
- `src/library/Uno.Toolkit.Material/Themes/MaterialToolkitStyles.xaml`: Material dictionary precedence.

**Testing:**
- `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj`: library hosted inside the samples, not a standalone dotnet test target.
- `samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs`: runner selection. `build/workflow/scripts/linux-skia-runtime-tests.sh`: headless invocation.
- `src/Uno.Toolkit.RuntimeTests/Helpers/UnitTestUIContentHelperEx.cs`: UI test support. `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/LoadingViewHRTest.cs`: Debug hot-reload example.

## Naming Conventions

**Files:**
- Pair a control with its dictionary where templated: `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.cs` and `src/Uno.Toolkit.UI/Controls/LoadingView/LoadingView.xaml`.
- Name partials by responsibility or platform: `src/Uno.Toolkit.UI/Controls/FlexPanel/FlexPanel.Properties.cs` and `src/Uno.Toolkit.UI/Controls/ExtendedSplashScreen/ExtendedSplashScreen.Android.cs`.
- Use a feature name plus Tests for suites and Page for fixtures: `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs` and `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/LoadingViewPage.xaml`.

**Directories:**
- Group control-specific types under the control name, for example `src/Uno.Toolkit.UI/Controls/LoadingView/`. Project folder and assembly names need not match: see `src/Uno.Toolkit.UI/Uno.Toolkit.WinUI.csproj`.
- Keep theme styles in design-specific folders. Material splits versions as configured by `src/library/Uno.Toolkit.Material/xamlmerge-material.props`.

## Where to Add New Code

**New Feature:**
- Add a control folder under `src/Uno.Toolkit.UI/Controls/`. Companion dictionaries are globbed by `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`; do not add explicit Page items.
- Add happy-path and edge tests in `src/Uno.Toolkit.RuntimeTests/Tests/`, reusable XAML under `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/` and hot-reload cases in `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/` when relevant.
- Add a shared page under `samples/Uno.Toolkit.Samples/Content/Controls/`. Follow the SamplePage metadata in `samples/Uno.Toolkit.Samples/Content/Controls/LoadingViewSample.xaml.cs`; `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs` filters by supported design.
- Document behavior under `doc/controls/`. For resource keys update `doc/controls-styles.md` and `doc/lightweight-styling.md`.

**New Component/Module:**
- For attached properties, follow `src/Uno.Toolkit.UI/Behaviors/GridExtensions.cs` and test set, clear and teardown in `src/Uno.Toolkit.RuntimeTests/Tests/GridExtensionsTests.cs`.
- Put design overrides beside `src/library/Uno.Toolkit.Material/Styles/Controls/v2/NavigationBar.xaml`, `src/library/Uno.Toolkit.Cupertino/Styles/Controls/BottomTabBar.xaml` or `src/library/Uno.Toolkit.Simple/Styles/Controls/NavigationBar.xaml` according to the target design.
- Put XAML extensions beside `src/Uno.Toolkit.UI/Markup/AncestorBindingExtension.cs`. Put C# resource accessors in `src/library/Uno.Toolkit.WinUI.Markup/Theme/` and Material-specific builder setup in `src/library/Uno.Toolkit.WinUI.Material.Markup/MarkupInit.cs`.

**Utilities:**
- Reuse `src/Uno.Toolkit.UI/Helpers/` for shared implementation helpers and `src/Uno.Toolkit.UI/Extensions/` for extension methods. Keep test-only support in `src/Uno.Toolkit.RuntimeTests/Helpers/` and public helper guidance in `doc/helpers/`.

## Special Directories

**`src/Uno.Toolkit.UI/Generated/`:**
- Purpose: merged base resources. Edit source dictionaries, not `src/Uno.Toolkit.UI/Generated/mergedpages.xaml`.
- Generated: Yes. Committed: Yes for the base dictionary. See `specs/lessons.md` for configuration-dependent output.

**`src/Uno.Toolkit.UI/Layout/Yoga/`:**
- Purpose: vendored flexbox engine. Follow `src/Uno.Toolkit.UI/Layout/Yoga/README.md` for updates and preserve `THIRD-PARTY-NOTICES.md`.
- Generated: No. Committed: Yes. Keep Toolkit changes in `src/Uno.Toolkit.UI/Controls/FlexPanel/`.

---

*Structure analysis: 2026-12-17*
