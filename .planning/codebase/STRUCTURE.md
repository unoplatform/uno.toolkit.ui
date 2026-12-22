---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Codebase Structure

**Analysis Date:** 2026-12-17

## Directory Layout

```
uno.toolkit.ui/
├── src/                                   # Libraries, runtime tests, central MSBuild config
│   ├── Uno.Toolkit.sln                    # Main solution (libraries + samples + runtime tests)
│   ├── Uno.Toolkit-packages.slnf          # Filter: the 8 packable projects (CI package build)
│   ├── Directory.Build.props              # Lineage, warnings-as-errors, analyzers, bin/obj layout
│   ├── Directory.Build.targets            # Imports metadata targets + pri-marker workaround
│   ├── Directory.Packages.props           # Central package versions (libraries/tests)
│   ├── Directory.UnoMetadata.targets      # NuGet metadata (authors, license, icon)
│   ├── tfms.props                         # NetCurrent (net10.0)
│   ├── tfm-common-winui.props             # Library TargetFrameworks + TargetFrameworkOverride expansion
│   ├── CrossTargeting.props               # Imports crosstargeting_override.props; NuGet cache override
│   ├── crosstargeting_override.props.sample  # Template for single-platform local builds
│   ├── PlatformItemGroups.props           # IsAndroid/IsIOS, platform constants, XAML includes
│   ├── xamlmerge.props                    # Uno.XamlMerge.Task reference + targets import
│   ├── winappsdk-workaround.targets       # PRI packaging workaround, imported by every UI csproj
│   ├── Uno.Toolkit/                       # Core primitives (netstandard2.0) → assembly Uno.Toolkit
│   ├── Uno.Toolkit.UI/                    # Base controls → assembly Uno.Toolkit.WinUI
│   │   ├── Controls/<Name>/               # One folder per control (code + default-style XAML)
│   │   ├── Behaviors/                     # Attached-property behavior classes (+ FlipView.xaml)
│   │   ├── Markup/                        # XAML markup extensions
│   │   ├── Helpers/                       # Static helpers (mostly internal)
│   │   ├── Extensions/                    # Extension-method classes (mostly internal)
│   │   ├── Layout/Yoga/                   # Vendored Yoga flexbox engine (read-only)
│   │   ├── Themes/Generic.xaml            # Intentionally empty
│   │   ├── Resources/values/Styles.xml    # Android resources (splash theme attributes)
│   │   ├── Generated/                     # XAML merge output (do not edit)
│   │   ├── build/Package.targets          # Shipped as buildTransitive targets (implicit usings)
│   │   ├── ToolkitResources.cs            # Resource entry point
│   │   ├── xamlmerge-toolkit.props        # XamlMergeInput globs for this project
│   │   └── Uno.Toolkit.WinUI.csproj
│   ├── Uno.Toolkit.Skia.WinUI/            # SkiaSharp-based controls (ShadowContainer)
│   │   ├── Controls/Shadows/
│   │   ├── Extensions/SKExtensions.cs
│   │   ├── Themes/Generic.xaml            # ShadowContainer default style (not merged)
│   │   └── SkiaCompat.cs
│   ├── library/
│   │   ├── Uno.Toolkit.Material/          # → Uno.Toolkit.WinUI.Material
│   │   │   ├── Styles/Controls/v1/        # Material 2 styles → Generated/mergedpages.v1.xaml
│   │   │   ├── Styles/Controls/v2/        # Material 3 styles → Generated/mergedpages.v2.xaml
│   │   │   ├── Themes/MaterialToolkitStyles.xaml   # Layered style source for MaterialToolkitTheme
│   │   │   ├── MaterialToolkitTheme.cs    # Entry point
│   │   │   ├── MaterialToolkitResources{,V1,V2}.cs # Deprecated entry points
│   │   │   └── xamlmerge-material.props
│   │   ├── Uno.Toolkit.Simple/            # → Uno.Toolkit.WinUI.Simple
│   │   │   ├── Styles/Controls/           # → Generated/mergedpages.xaml
│   │   │   ├── Themes/SimpleToolkitStyles.xaml
│   │   │   ├── SimpleToolkitTheme.cs
│   │   │   └── xamlmerge-simple.props
│   │   ├── Uno.Toolkit.Cupertino/         # → Uno.Toolkit.WinUI.Cupertino
│   │   │   ├── Styles/Controls/           # → Generated/mergedpages.WinUI.xaml
│   │   │   ├── Converters/
│   │   │   ├── CupertinoToolkitResources.cs
│   │   │   └── xamlmerge-cupertino.props
│   │   ├── Uno.Toolkit.WinUI.Markup/      # C# Markup: MarkupInit.cs + Theme/<Control>.cs keys
│   │   └── Uno.Toolkit.WinUI.Material.Markup/  # C# Markup: UseMaterialToolkit()
│   └── Uno.Toolkit.RuntimeTests/          # MSTest runtime tests (library, hosted in heads)
│       ├── Tests/                         # *Tests.cs, one area per file
│       │   ├── TestPages/                 # Reusable XAML pages for tests
│       │   ├── HotReload/                 # *HrTest.cs (Debug only)
│       │   └── Yoga/                      # Ported Yoga layout fixtures
│       ├── Helpers/                       # XamlHelper, ImageAssertHelper, HotReloadTestHelper, ...
│       ├── Extensions/
│       └── GlobalUsings.cs
├── samples/
│   ├── Uno.Toolkit.Samples.sln            # Samples-centric solution
│   ├── Directory.Build.props / .targets / Directory.Packages.props
│   ├── Uno.Toolkit.Samples/               # Shared project (.shproj + .projitems)
│   │   ├── Content/Controls/              # Sample pages (controls and behaviors)
│   │   ├── Content/Helpers/               # Sample pages for helpers/markup extensions
│   │   ├── Content/NestedSamples/         # Full-screen pages shown in the nested frame
│   │   ├── Content/TestPages/             # Pages for manual/UI test scenarios
│   │   ├── Content/RuntimeTestRunner.xaml # Hosts the runtime-test engine UI
│   │   ├── Controls/                      # SamplePageLayout, ControlExample, ModalDialog
│   │   ├── Entities/                      # Sample, SamplePageAttribute, Design, SampleCategory, Data/
│   │   ├── Converters/ + Converters.xaml
│   │   ├── Styles/                        # Sample-app styles (Application/Colors.xaml, ...)
│   │   ├── RuntimeTesting/RuntimeTestModeDetector.cs
│   │   ├── Helpers/, ViewModels/, Strings/en/, Assets/
│   │   ├── App.xaml.Navigation.cs         # Shared App partial (shell + sample discovery)
│   │   └── Shell.xaml(.cs)
│   ├── Uno.Toolkit.Samples.Material/      # Head: MaterialSampleApp.csproj (THEME_MATERIAL)
│   ├── Uno.Toolkit.Samples.Cupertino/     # Head: CupertinoSampleApp.csproj (THEME_CUPERTINO)
│   ├── Uno.Toolkit.Samples.Simple/        # Head: SimpleSampleApp.csproj (THEME_SIMPLE)
│   │   └── (each) App.xaml, App.xaml.cs, Platforms/{Android,Desktop,iOS,WebAssembly}/
│   └── Uno.Toolkit.Samples.ThemeWrapper/  # ToolkitSampleApp.csproj — ALC host (desktop + wasm)
│       ├── GuestHosting/                  # GuestAppLoader*.cs, GuestAssemblyLoadContext.cs, rules
│       ├── MainPage.xaml(.cs)
│       └── Platforms/{Desktop,WebAssembly}/
├── doc/                                   # Public docs (docfx `toc.yml`)
│   ├── controls/ + controls/walkthroughs/ # One page per control (+ *.howto.md)
│   ├── helpers/ + helpers/walkthroughs/   # One page per extension/helper
│   ├── assets/                            # Images
│   ├── controls-styles.md, lightweight-styling.md
│   └── getting-started.md, {material,cupertino,simple}-getting-started.md, migration docs
├── build/
│   ├── workflow/pipeline.yml              # Azure Pipelines root
│   ├── workflow/stage-*.yml               # One file per CI stage
│   ├── workflow/templates/                # Reusable step templates
│   ├── workflow/publish/                  # NuGet publish jobs
│   ├── workflow/scripts/                  # Runtime-test and build shell scripts
│   ├── workflow/copilot/                  # Agent environment setup scripts
│   ├── scripts/import-yoga.py             # Vendoring script for Layout/Yoga
│   └── sign-package.ps1, Install-WindowsSdkISO.ps1
├── specs/                                 # Per-topic plans (`<topic>/progress.md`, `spec.md`), lessons.md
├── ref/Uno.Themes/                        # Vendored Uno.Themes source (not mapped here)
├── .github/                               # Workflows, issue/PR templates, CODEOWNERS, agents
├── .claude/                               # Reviewer subagents + review-panel command
├── .devcontainer/, .vscode/, .run/        # Dev container, VS Code tasks/launch, Rider run configs
├── .planning/codebase/                    # Codebase map documents
├── Directory.Build.props                  # Root: imports src/CrossTargeting.props, Build_* switches
├── global.json                            # Pins Uno.Sdk.Private
├── version.json                           # Nerdbank.GitVersioning
├── nuget.config                           # Package sources
├── Settings.XamlStyler                    # XAML formatter config
├── AGENTS.md / CLAUDE.md                  # Contribution rules for agents
└── README.md, LICENSE.md, THIRD-PARTY-NOTICES.md, SECURITY.md, CODE_OF_CONDUCT.md
```

## Directory Purposes

**`src/Uno.Toolkit/`:**
- Purpose: UI-independent primitives every other project references.
- Contains: `ILoadable.cs`, `AssemblyInfo.cs`
- Key files: `src/Uno.Toolkit/Uno.Toolkit.csproj` (`netstandard2.0`, plain `Microsoft.NET.Sdk`)

**`src/Uno.Toolkit.UI/Controls/`:**
- Purpose: One folder per control family; code and default-style XAML side by side.
- Contains: `AutoLayout`, `Card`, `CardContentControl`, `Chips`, `Divider`, `DrawerControl`, `DrawerFlyout`, `ExtendedSplashScreen`, `FlexPanel`, `LoadingView`, `NavigationBar`, `ResponsiveView`, `SafeArea`, `SkeletonView`, `TabBar`, `ZoomContentControl`
- Key files: `Controls/TabBar/TabBar.cs` + `TabBar.Properties.cs` + `TabBar.Events.cs` + `TabBar.HotReload.cs` + `TabBar.xaml` + `TabBarAutomationPeer.cs` (the full partial set). Panels (`AutoLayout`, `FlexPanel`) and style-less controls (`Card`, `CardContentControl`) have no XAML here; their styles live in the design-system libraries.

**`src/Uno.Toolkit.UI/Behaviors/`:**
- Purpose: Static attached-property classes that extend existing WinUI controls.
- Contains: `CommandExtensions.cs`, `InputExtensions.cs`, `ItemsRepeaterExtensions.cs` (+ `.IncrementalLoading.cs`), `SelectorExtensions.cs`, `FlipViewExtensions.cs` + `FlipView.xaml`, `GridExtensions.cs`, `ProgressExtensions.cs`, `ResourceExtensions.cs`, `StatusBar.cs`, `TabBarItemExtensions.cs`, `TabBarSelectorBehavior*.cs`, `VisualStateManagerExtensions.cs`, `DrawerControlBehavior.cs`
- Key files: `Behaviors/InputExtensions.cs` (canonical attached-DP shape)

**`src/Uno.Toolkit.UI/Markup/`:**
- Purpose: `MarkupExtension` implementations.
- Contains: `ResponsiveExtension.cs`, `AncestorBindingExtension.cs`, `ItemsControlBindingExtension.cs`

**`src/Uno.Toolkit.UI/Helpers/` and `src/Uno.Toolkit.UI/Extensions/`:**
- Purpose: Shared utilities. `Helpers/` holds static helper classes (`ResponsiveHelper`, `SystemThemeHelper`, `VisualTreeHelperEx`, `WeakEventHelper`, `DispatcherCompat`, `RuntimeInfoHelper`, `ScrollableHelper`, `ItemsSelectionHelper`, `PrettyPrint`) and polyfill attributes (`LinkerAttributes.cs`, `NullableAttributes.cs`). `Extensions/` holds `<Type>Extensions.cs` extension-method classes.
- Key files: `Helpers/WeakEventHelper.cs`, `Extensions/DependencyObjectExtensions.cs`

**`src/Uno.Toolkit.UI/Layout/Yoga/`:**
- Purpose: Vendored C# port of the Yoga flexbox engine used by `Controls/FlexPanel/`. Namespace `Uno.Toolkit.UI.Yoga`.
- Key files: `README.md` (provenance, pinned upstream commit), own `.editorconfig`. Re-import with `build/scripts/import-yoga.py`; do not hand-edit.

**`src/library/Uno.Toolkit.{Material,Simple,Cupertino}/`:**
- Purpose: Design-system styles for the base controls.
- Contains: `Styles/Controls/**/<Control>.xaml`, `_Common.xaml` for shared resources, an entry-point class at the project root, `build/Package.targets`, `LinkerConfig.xamarin.winui.xml`
- Key files: `MaterialToolkitTheme.cs`, `SimpleToolkitTheme.cs`, `CupertinoToolkitResources.cs`, `xamlmerge-<name>.props`

**`src/library/Uno.Toolkit.WinUI.Markup/`:**
- Purpose: C# Markup surface.
- Contains: `MarkupInit.cs`; `Theme/<Control>.cs` — one `partial class ToolkitTheme` file per control exposing `ThemeResourceKey<T>` members that mirror XAML resource keys.

**`src/Uno.Toolkit.RuntimeTests/`:**
- Purpose: All automated tests.
- Contains: `Tests/<Area>Tests.cs`, `Tests/<Area>LeakTests.cs`, `Tests/TestPages/<Name>Page.xaml(.cs)`, `Tests/HotReload/<Area>HrTest.cs`, `Tests/Yoga/Yoga<Feature>Test.cs`
- Key files: `Helpers/XamlHelper.cs`, `Helpers/UnitTestUIContentHelperEx.cs`, `Tests/LeakTest.cs`, `Tests/HotReload/Given_HotReload.cs`

**`samples/Uno.Toolkit.Samples/`:**
- Purpose: Shared gallery UI compiled into each theme head.
- Contains: sample pages, shell, discovery attribute, converters, styles, assets.
- Key files: `Uno.Toolkit.Samples.projitems` (globs `Content\**`, `Controls\**`, `Converters\**`, `Entities\**`, `Helpers\**`, `RuntimeTesting\**`, `ViewModels\**`, `Styles\**`; `Shell.xaml`, `Converters.xaml`, `App.xaml.Navigation.cs`, `GlobalUsings.cs` are listed explicitly)

**`samples/Uno.Toolkit.Samples.{Material,Cupertino,Simple}/`:**
- Purpose: Runnable single-project Uno heads (`net10.0-desktop`, `-browserwasm`, `-android`, `-ios`).
- Contains: `App.xaml`, `App.xaml.cs`, `Package.appxmanifest`, `app.manifest`, `Platforms/<Platform>/`, `Properties/launchSettings.json`
- Key files: `<Theme>SampleApp.csproj` (defines `THEME_<NAME>`, imports the shared `.projitems`, references one design-system library + `Uno.Toolkit.Skia.WinUI` + `Uno.Toolkit.RuntimeTests`)

**`samples/Uno.Toolkit.Samples.ThemeWrapper/`:**
- Purpose: Host that loads the theme heads in-process via secondary `AssemblyLoadContext`s. Root namespace `Uno.Toolkit.WrapperApp`.
- Key files: `ToolkitSampleApp.csproj` (guest payload targets), `GuestHosting/GuestAppLoader.cs` (+ `.Desktop.cs`, `.Wasm.cs`, `.Sweeps.cs`), `GuestHosting/GuestAppCatalog.cs`, `GuestHosting/GuestSharedAssemblies.txt`

**`doc/`:**
- Purpose: Public documentation published with the Uno docs site.
- Key files: `toc.yml`, `controls-styles.md`, `lightweight-styling.md`

**`build/workflow/`:**
- Purpose: Azure Pipelines definition.
- Key files: `pipeline.yml`, `stage-build-packages.yml`, `stage-build-{desktop,wasm,ios,android}.yml`, `stage-runtime-tests.yml`, `stage-runtime-tests-hotreload.yml`, `scripts/linux-skia-runtime-tests.sh`, `scripts/wasm-runtime-tests.sh`, `scripts/build-wasm-guest-heads.sh`

**`specs/`:**
- Purpose: Working plans and postmortems required by `AGENTS.md`.
- Key files: `specs/lessons.md`, `specs/<topic>/progress.md`, `specs/<topic>/spec.md`

## Key File Locations

**Entry Points:**
- `src/Uno.Toolkit.UI/ToolkitResources.cs`: base styles entry point
- `src/library/Uno.Toolkit.Material/MaterialToolkitTheme.cs`: Material entry point
- `src/library/Uno.Toolkit.Simple/SimpleToolkitTheme.cs`: Simple entry point
- `src/library/Uno.Toolkit.Cupertino/CupertinoToolkitResources.cs`: Cupertino entry point
- `src/library/Uno.Toolkit.WinUI.Markup/MarkupInit.cs`, `src/library/Uno.Toolkit.WinUI.Material.Markup/MarkupInit.cs`: C# Markup initializers
- `samples/Uno.Toolkit.Samples.Material/App.xaml.cs`: sample app launch (and the runtime-test mode switch)
- `samples/Uno.Toolkit.Samples.<Theme>/Platforms/Desktop/Program.cs`: desktop host bootstrap
- `samples/Uno.Toolkit.Samples/App.xaml.Navigation.cs`: shell construction and sample discovery

**Configuration:**
- `global.json`: `Uno.Sdk.Private` version (controls the Uno Platform version)
- `src/tfms.props`, `src/tfm-common-winui.props`: target frameworks
- `src/crosstargeting_override.props` (git-ignored; copy from `.sample`): local single-platform override
- `src/Directory.Build.props`: compiler/analyzer policy, project classification by name
- `src/PlatformItemGroups.props`: platform constants and suffix-based includes
- `src/Directory.Packages.props`, `samples/Directory.Packages.props`: package versions
- `src/Uno.Toolkit.UI/xamlmerge-toolkit.props`, `src/library/*/xamlmerge-*.props`, `src/xamlmerge.props`: XAML merge
- `.editorconfig`, `samples/.editorconfig`, `Settings.XamlStyler`: formatting (no `.editorconfig` exists directly under `src/`; the two Yoga folders carry their own)
- `version.json`: package versioning
- `.vscode/tasks.json`: `build-<desktop|wasm>-<Theme>` / `publish-...` tasks

**Core Logic:**
- `src/Uno.Toolkit.UI/Controls/`: controls
- `src/Uno.Toolkit.UI/Behaviors/`: attached behaviors
- `src/Uno.Toolkit.UI/Markup/`: markup extensions
- `src/Uno.Toolkit.UI/Helpers/ResponsiveHelper.cs`: responsive breakpoint engine
- `src/Uno.Toolkit.Skia.WinUI/Controls/Shadows/`: shadow rendering

**Testing:**
- `src/Uno.Toolkit.RuntimeTests/Tests/`: test classes
- `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/`: XAML fixtures
- `samples/Uno.Toolkit.Samples/Content/RuntimeTestRunner.xaml`: in-app runner
- `build/workflow/scripts/linux-skia-runtime-tests.sh`, `build/workflow/scripts/wasm-runtime-tests.sh`: headless runs

## Naming Conventions

**Files:**
- Control class: `<Control>.cs`; DP partial: `<Control>.Properties.cs` (older files use `<Control>.Members.cs`); events: `<Control>.Events.cs`; hot-reload handler: `<Control>.HotReload.cs`; feature partials: `<Control>.<Feature>.cs` (`AutoLayout.Layouting.Measure.cs`, `SkeletonView.ListStandIns.cs`)
- Default style: `<Control>.xaml` next to the class; alternate templates `<Control>.<Variant>.xaml` (`DrawerControl.Enhanced.xaml`)
- Automation peer: `<Control>AutomationPeer.cs`
- Enums / event args: one type per file named after the type (`DrawerOpenDirection.cs`, `TabBarSelectionChangedEventArgs.cs`)
- Behaviors: `<Target>Extensions.cs` (`SelectorExtensions.cs`); markup extensions: `<Name>Extension.cs`; helpers: `<Name>Helper.cs`
- Platform partials: `<Type>.Android.cs` / `<Type>.iOS.cs`, always with a file-level `#if __ANDROID__` / `#if __IOS__` guard; `<Type>.cross.cs` / `<Type>.Others.cs` for the all-platform half
- Design-system style: `Styles/Controls/[v1|v2/]<Control>.xaml`; shared resources `_Common.xaml`
- C# Markup keys: `Theme/<Control>.cs`
- Tests: `<Area>Tests.cs`, `<Area>LeakTests.cs`, `<Area>HrTest.cs`, partial splits `<Area>Tests.<Aspect>.cs`; test pages `<Area>Page[N].xaml`
- Samples: `<Feature>SamplePage.xaml(.cs)`; nested pages `<Feature>Sample[_]NestedPage[N].xaml` under `Content/NestedSamples/`; WinUI-only samples carry `.WinUI.xaml`
- MSBuild: `xamlmerge-<library>.props`, `stage-<name>.yml`, `build/Package.targets`

**Directories:**
- Control folders are PascalCase, named after the control or family (`Chips`, `TabBar`, `DrawerFlyout`)
- Library folder names keep the legacy short form while csproj/assembly names carry `WinUI`: folder `src/library/Uno.Toolkit.Material/` → `Uno.Toolkit.WinUI.Material.csproj`; folder `src/Uno.Toolkit.UI/` → `Uno.Toolkit.WinUI.csproj`
- Sample heads: `samples/Uno.Toolkit.Samples.<Theme>/` → `<Theme>SampleApp.csproj`
- Specs: `specs/<kebab-case-topic>/`

**Code identifiers that tie files together:**
- Namespace `Uno.Toolkit.UI` for all base and Skia controls; `Uno.Toolkit.UI.<Design>` for design-system libraries; `Uno.Toolkit.UI.Markup` / `Uno.Toolkit.UI.Material.Markup`; `Uno.Toolkit.RuntimeTests.Tests`; `Uno.Toolkit.Samples[.Content.Controls]`
- XAML prefix `utu` = `using:Uno.Toolkit.UI`
- Style keys: `Default<Control>Style`; lightweight keys `<Control><Part><Property><State>`
- Template parts: `PART_<Name>`

## Where to Add New Code

**New control:**
- Code: `src/Uno.Toolkit.UI/Controls/<Name>/<Name>.cs` (+ `<Name>.Properties.cs`, `<Name>AutomationPeer.cs`), namespace `Uno.Toolkit.UI`
- Default style: `src/Uno.Toolkit.UI/Controls/<Name>/<Name>.xaml` as a `ResourceDictionary` with `Default<Name>Style` and an implicit `BasedOn` style. No csproj edit; the `XamlMergeInput` glob includes it.
- Material / Simple / Cupertino styles: `src/library/Uno.Toolkit.Material/Styles/Controls/v2/<Name>.xaml`, `src/library/Uno.Toolkit.Simple/Styles/Controls/<Name>.xaml`, `src/library/Uno.Toolkit.Cupertino/Styles/Controls/<Name>.xaml`
- C# Markup keys (when lightweight-styling keys are added): `src/library/Uno.Toolkit.WinUI.Markup/Theme/<Name>.cs`
- Sample: `samples/Uno.Toolkit.Samples/Content/Controls/<Name>SamplePage.xaml(.cs)` with `[SamplePage(..., SupportedDesigns = new[] { ... })]`
- Tests: `src/Uno.Toolkit.RuntimeTests/Tests/<Name>Tests.cs` (+ `Tests/TestPages/<Name>Page.xaml(.cs)`)
- Docs: `doc/controls/<Name>.md`, entry in `doc/toc.yml`; update `doc/controls-styles.md` and `doc/lightweight-styling.md` for new keys

**New attached behavior / extension:**
- Implementation: `src/Uno.Toolkit.UI/Behaviors/<Target>Extensions.cs` (static class, `RegisterAttached` + `Get`/`Set`, `[DynamicDependency]` on the DP getter)
- Companion styles, if any: `src/Uno.Toolkit.UI/Behaviors/<Target>.xaml`
- Tests: `src/Uno.Toolkit.RuntimeTests/Tests/<Target>ExtensionsTests.cs` plus a leak guard when it subscribes to events
- Sample: `samples/Uno.Toolkit.Samples/Content/Controls/<Target>ExtensionsSamplePage.xaml(.cs)` with `SampleCategory.Behaviors`
- Docs: `doc/helpers/<target>-extensions.md`

**New markup extension:**
- Implementation: `src/Uno.Toolkit.UI/Markup/<Name>Extension.cs`
- Sample: `samples/Uno.Toolkit.Samples/Content/Helpers/`
- Docs: `doc/helpers/`

**New Skia-drawn control:**
- Implementation: `src/Uno.Toolkit.Skia.WinUI/Controls/<Area>/`, namespace `Uno.Toolkit.UI`
- Style: `src/Uno.Toolkit.Skia.WinUI/Themes/Generic.xaml` (this project has no XAML merge)

**Change to an existing control's look for one design system:**
- Edit `src/library/Uno.Toolkit.<Design>/Styles/Controls/.../<Control>.xaml`; keep key names aligned with `src/library/Uno.Toolkit.WinUI.Markup/Theme/<Control>.cs` (`MarkupThemeKeyTests` checks every theme defines them)

**Platform-specific code:**
- Prefer a runtime check (`OperatingSystem.IsAndroid()`, `RuntimeInfoHelper.IsBrowser`) inside the shared file
- When platform APIs are required: `<Type>.Android.cs` / `<Type>.iOS.cs` partial wrapped in `#if __ANDROID__` / `#if __IOS__`

**Utilities:**
- Shared internal helpers: `src/Uno.Toolkit.UI/Helpers/<Name>Helper.cs`
- Extension methods: `src/Uno.Toolkit.UI/Extensions/<Type>Extensions.cs`
- Test-only helpers: `src/Uno.Toolkit.RuntimeTests/Helpers/`, `src/Uno.Toolkit.RuntimeTests/Extensions/`
- UI-free primitives usable from view-models: `src/Uno.Toolkit/`

**Hot-reload coverage:**
- `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/<Area>HrTest.cs` (inside `#if DEBUG`), state handler in `src/Uno.Toolkit.UI/Controls/<Name>/<Name>.HotReload.cs`

**New package dependency:**
- Version in `src/Directory.Packages.props` (or `samples/Directory.Packages.props`), `PackageReference` without version in the csproj

**New CI step:**
- Stage file `build/workflow/stage-<name>.yml`, referenced from `build/workflow/pipeline.yml`; scripts under `build/workflow/scripts/`

**Plans and lessons:**
- `specs/<topic>/progress.md`; corrections in `specs/lessons.md`

## Special Directories

**`src/Uno.Toolkit.UI/Generated/`:**
- Purpose: `mergedpages.xaml` produced by `Uno.XamlMerge.Task`
- Generated: Yes (rewritten each build; Debug output references source files, Release output is fully merged)
- Committed: Yes (`mergedpages.xaml` is tracked even though the `mergedpages.xaml` rule in `.gitignore` matches it); builds rewrite it, so do not edit it, rely on its contents, or commit the resulting diff

**`src/library/Uno.Toolkit.{Material,Simple,Cupertino}/Generated/`:**
- Purpose: `mergedpages.v1.xaml` / `mergedpages.v2.xaml`, `mergedpages.xaml`, `mergedpages.WinUI.xaml`
- Generated: Yes
- Committed: No (ignored by `mergedpages.xaml` / `mergedpages.*.xaml` rules in `.gitignore`)

**`bin/<ProjectName>/`, `obj/<ProjectName>/` under each project:**
- Purpose: Build output; `src/Directory.Build.props` nests them by project name
- Generated: Yes
- Committed: No

**`src/Uno.Toolkit.UI/Layout/Yoga/`:**
- Purpose: Vendored third-party layout engine (MIT; notice in `THIRD-PARTY-NOTICES.md`, packed into the nupkg)
- Generated: No (imported by `build/scripts/import-yoga.py`)
- Committed: Yes — read-only

**`ref/Uno.Themes/`:**
- Purpose: Vendored copy of the sibling Uno.Themes repository (own solution, build files and `AGENTS.md`)
- Generated: No
- Committed: Yes — treat as vendored source; not part of `src/Uno.Toolkit.sln`

**`src/crosstargeting_override.props`:**
- Purpose: Local `TargetFrameworkOverride` / `NugetOverrideVersion`
- Generated: No (developer-created from `src/crosstargeting_override.props.sample`)
- Committed: No (git-ignored)

**`.planning/codebase/`:**
- Purpose: Codebase map documents consumed by planning/execution commands
- Generated: Yes (by the codebase mapper)
- Committed: Yes

**`specs/`:**
- Purpose: Task plans, specs, recaps and `lessons.md`
- Generated: No
- Committed: Yes

---

*Structure analysis: 2026-12-17*
