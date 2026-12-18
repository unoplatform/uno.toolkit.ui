---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Testing Patterns

**Analysis Date:** 2026-12-17

All automated tests are runtime tests: MSTest-attributed classes in `src/Uno.Toolkit.RuntimeTests/`, executed inside a running sample app by `Uno.UI.RuntimeTests.Engine`. There is no `dotnet test` entry point and no separate unit-test project. Code samples below are indented with spaces; the real `.cs` and `.xaml` files use tabs.

## Test Framework

**Runner:**

- `Uno.UI.RuntimeTests.Engine` 3.0.0-dev.16, hosted in the sample apps. It supplies the runner UI (`UnitTestsControl`), `UnitTestsUIContentHelper`, `UIHelper`, `HotReloadHelper` and the attributes `[RunsOnUIThread]`, `[RequiresFullWindow]`, `[RunsInSecondaryApp]`.
- `MSTest.TestFramework` 4.3.3 for `[TestClass]`, `[TestMethod]`, `[DataRow]`, `[DynamicData]`, `[TestInitialize]`, `[TestCleanup]`, `[Ignore]` and `Assert`.
- Versions are pinned in `src/Directory.Packages.props`.
- Config: `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` (`Uno.Sdk.Private`, `OutputType=Library`, `ImplicitUsings=enable`, defines `IS_WINUI`, and `WINDOWS_WINUI` on WinAppSDK). There is no `.runsettings` or `testconfig.json`.
- `Uno.WinUI.DevServer` is referenced in Debug only; it enables the hot-reload tests.
- The test project references `Uno.Toolkit.WinUI`, `Uno.Toolkit.WinUI.Material`, `Uno.Toolkit.WinUI.Simple`, `Uno.Toolkit.WinUI.Markup` and `Uno.Toolkit.Skia.WinUI`. It does not reference the Cupertino library.
- `src/Directory.Build.props` treats the project as a test project (name contains `Test`), so the NetAnalyzers performance rules are off. `TreatWarningsAsErrors` and `Nullable=enable` apply to test code.

**Hosting:**

- All three heads reference the test project (`samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj`, `samples/Uno.Toolkit.Samples.Cupertino/CupertinoSampleApp.csproj`, `samples/Uno.Toolkit.Samples.Simple/SimpleSampleApp.csproj`), and the shared sample page `samples/Uno.Toolkit.Samples/Content/RuntimeTestRunner.xaml` embeds `<rtt:UnitTestsControl />`.
- Only the Material head starts the runner from launch arguments: `TryStartRuntimeTests` in `samples/Uno.Toolkit.Samples.Material/App.xaml.cs` calls `RuntimeTestModeDetector.IsRuntimeTestMode` (`samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs`) and sets `MainWindow.Content = new RuntimeTestRunner()`. `samples/Uno.Toolkit.Samples.Cupertino/App.xaml.cs` and `samples/Uno.Toolkit.Samples.Simple/App.xaml.cs` have no such hook. Use `MaterialSampleApp` for every scripted or headless run.
- The runner page is registered as a sample page with `SupportedDesigns = new[] { Design.Material, Design.Cupertino }` (`samples/Uno.Toolkit.Samples/Content/RuntimeTestRunner.xaml.cs`); Simple is not listed.
- Detected arguments: `--mode=rt`, `--runtime-tests`, `--runtime-tests=<path>`, or launch arguments containing `mode=rt` / `UNO_RUNTIME_TESTS_RUN_TESTS`.

**Assertion Library:**

- MSTest `Assert` / `CollectionAssert` is the primary style, with a failure message on each assertion. Use it by default (`Tests/DividerTests.cs`, `Tests/TabBarDefaultStyleTests.cs`, `Tests/ChipDefaultStyleTests.cs` use nothing else).
- `FluentAssertions` 5.10.3 is used where a tolerance or collection predicate reads better: `.Should().BeApproximately(expected, Tolerance)`, `.Should().HaveCount(n)`, `.Should().OnlyContain(...)` (`Tests/SkeletonViewTests.cs`, `Tests/FlexPanelTests.cs`). Stay on the 5.x API.
- Do not mix both styles for the same kind of check within one file; follow the file you are editing.
- `Tests/Yoga/YogaAssert.cs` is the single assertion entry point for the vendored Yoga corpus.

**Run Commands:**

```bash
# Build the Material desktop head (Debug includes the hot-reload tests)
dotnet build samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj -c Debug -f net10.0-desktop

# Headless run: both variables are required
cd samples/Uno.Toolkit.Samples.Material/bin/Debug/net10.0-desktop
export UNO_RUNTIME_TESTS_OUTPUT_PATH=/abs/path/to/results.xml
export UNO_RUNTIME_TESTS_RUN_TESTS='{}'
dotnet MaterialSampleApp.dll --runtime-tests=$UNO_RUNTIME_TESTS_OUTPUT_PATH

# Filtered run (substring filter)
export UNO_RUNTIME_TESTS_RUN_TESTS='{"Filter":{"Value":"DividerTests"}}'

# Interactive runner UI
dotnet run --project samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj -f net10.0-desktop -- --mode=rt
```

- `UNO_RUNTIME_TESTS_OUTPUT_PATH` must be set even though `--runtime-tests=` names the file. Without it the app logs "Application has not been configured with output destination" and waits in the interactive runner (`src/Uno.Toolkit.RuntimeTests/Tests/Yoga/README.md`).
- Results are an NUnit-format XML file. Read it for failures: the process exit code is not a verdict.
- There is no watch mode and no coverage command.

## Test File Organization

**Location:**

- Separate project, flat folder: `src/Uno.Toolkit.RuntimeTests/Tests/<Subject>Tests.cs`. Tests are not co-located with source.
- Tests reach library internals through `[assembly: InternalsVisibleTo("Uno.Toolkit.RuntimeTests")]` in `src/Uno.Toolkit.UI/AssemblyInfo.cs`.

**Naming:**

- File and class: `<Subject>Tests` (`TabBarTests`, `CommandExtensionsTests`). The singular `Test` also exists (`AutoLayoutTest.cs`, `ZoomContentControlTest.cs`, `ResourceExtensionsTest.cs`); use `Tests` for a new file and do not rename existing ones.
- One aspect per file when a subject is large:
  - `<Subject>LeakTests.cs` for leak guards (`FlexPanelLeakTests.cs`, `NavigationBarLeakTests.cs`, `ResponsiveExtensionsLeakTests.cs`).
  - `<Subject>DefaultStyleTests.cs` for the base (Fluent) style (`TabBarDefaultStyleTests.cs`, `ChipDefaultStyleTests.cs`, `NavigationBarDefaultStyleTests.cs`).
  - `<Subject>AutomationPeerTests.cs` / `<Subject>AutomationTests.cs` for accessibility (`ZoomContentControlAutomationPeerTests.cs`, `CardAutomationTests.cs`).
  - Partial classes split by feature: `NavigationBarTests.cs`, `NavigationBarTests.PrimaryCommands.cs`, `NavigationBarTests.CommandBarProperties.cs`; `ItemsRepeaterExtensionTests.ISelectionInfo.cs`.
- Hot-reload tests: `Tests/HotReload/<Subject>HrTest.cs`, class `<Subject>HrTest`.
- Test pages: `Tests/TestPages/<Subject>Page.xaml` + `.xaml.cs`, numbered when a subject needs several (`TabBarPage.xaml` to `TabBarPage6.xaml`).
- Test methods: `When_<Condition>_<Expectation>` or `When_<Condition>_Then<Expectation>`, in PascalCase segments joined by underscores:
  - `When_NoStyle_LineUsesFluentDividerStroke` (`Tests/DividerTests.cs`)
  - `When_ChildRemovedAndRelaidOut_ThenChildIsCollectable` (`Tests/FlexPanelLeakTests.cs`)
  - `When_TransformPatternInvoked_Then_ZoomLevelChanges` (`Tests/ZoomContentControlAutomationPeerTests.cs`)
  - Free-form names also exist (`ListView_ItemClick_Without_CommandParameter_Uses_ClickedItem`, `Initial_Selection`). Use the `When_` form for a new test.
- Namespace: `Uno.Toolkit.RuntimeTests.Tests` (file-scoped), with `.HotReload`, `.TestPages` and `.Yoga` sub-namespaces. Test namespaces follow the test folder, not the library folder.

**Structure:**

```text
src/Uno.Toolkit.RuntimeTests/
├── Uno.Toolkit.RuntimeTests.csproj
├── GlobalUsings.cs               # Microsoft.UI.Xaml.*, logging, System.Collections.Immutable
├── Extensions/                   # test-only extension methods (FakeTapItemAt, Toggle)
├── Helpers/                      # XamlHelper, UnitTestUIContentHelperEx, ImageAssertHelper,
│                                 # InkHelper, ThemeDictionaryHelper, HotReloadTestHelper
└── Tests/
    ├── <Subject>Tests.cs         # 59 files
    ├── HotReload/                # #if DEBUG, [RunsInSecondaryApp]
    ├── TestPages/                # XAML pages loaded by tests
    └── Yoga/                     # vendored conformance corpus, do not edit
```

Size: about 477 `[TestMethod]`s and 317 `[DataRow]`s outside `Tests/Yoga/`, plus 590 vendored Yoga methods.

## Test Structure

**Suite Organization:**

```csharp
namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Covers the default (Fluent) Divider style shipped by <see cref="ToolkitResources"/>,
/// scoped to the test root so the host app's design system does not supply the implicit style or the Divider keys.
/// </summary>
[TestClass]
[RunsOnUIThread]
public sealed class DividerTests
{
    private const string SubHeaderTextBlockName = "SubHeaderTextBlock";
    private const double LineHeight = 1;

    [TestCleanup]
    public async Task Cleanup()
    {
        UnitTestsUIContentHelper.Content = null;
        await UnitTestsUIContentHelper.WaitForIdle();
    }

    [TestMethod]
    public async Task When_NoStyle_SubHeaderVisibilityFollowsText()
    {
        var divider = new Divider { SubHeader = "Section" };

        await Load(divider);

        var subHeader = GetSubHeader(divider);
        Assert.AreEqual(Visibility.Visible, subHeader.Visibility, "Set before the template is applied");

        divider.SubHeader = string.Empty;
        await UnitTestsUIContentHelper.WaitForIdle();
        Assert.AreEqual(Visibility.Collapsed, subHeader.Visibility, "Cleared");
    }

    private static async Task<Grid> Load(FrameworkElement content, ElementTheme theme = ElementTheme.Light)
    {
        var root = new Grid { RequestedTheme = theme, Width = 300 };
        root.Resources.MergedDictionaries.Add(new ToolkitResources());
        root.Children.Add(content);

        await UnitTestUIContentHelperEx.SetContentAndWait(root);
        return root;
    }
}
```

(abridged from `src/Uno.Toolkit.RuntimeTests/Tests/DividerTests.cs`)

**Patterns:**

- Put `[RunsOnUIThread]` on the class for anything that touches XAML types (60 uses). Pure-logic tests omit it (`Tests/Yoga/*`, `Is_Sane` in `Tests/SanityTest.cs`).
- Arrange / Act / Assert, separated by blank lines. Name the subject `SUT` (the common form) or after its type (`divider` in `Tests/DividerTests.cs`); stay consistent within a file.
- Load the subject into the test window and wait for layout:
  - `await UnitTestUIContentHelperEx.SetContentAndWait(element);` sets `UnitTestsUIContentHelper.Content`, then awaits `WaitForIdle()` and `WaitForLoaded(element)` (`Helpers/UnitTestUIContentHelperEx.cs`). This is the default (about 300 call sites).
  - `await UIHelper.Load(element)` / `await UIHelper.Load(page, ct)` from the engine is used by the hot-reload tests and by `Tests/AutoLayoutTest.cs`, `Tests/DrawerTests.cs` and `Tests/ResponsiveExtensionsTests.cs`.
- After changing a property, `await UnitTestsUIContentHelper.WaitForIdle();` before asserting.
- Setup: per-test, inside the method or a private `Load(...)` / `Get...(...)` helper at the bottom of the class. `[TestInitialize]` is used only to raise hot-reload timeouts.
- Teardown: `[TestCleanup]` that clears `UnitTestsUIContentHelper.Content` when tests add resources or themes to the root (`Tests/DividerTests.cs`, `Tests/ThemeCompatibilityTests.cs`). Tests that mutate static state restore it in `try/finally` (`Tests/SafeAreaTests.cs`).
- Give assertions a message that states the expectation: `Assert.IsNotNull(line, "A Divider without a Style must get the toolkit template.");`.
- Find template elements through the library's visual-tree helpers in `src/Uno.Toolkit.UI/Helpers/VisualTreeHelperEx.cs` (`GetDescendants()`, `GetFirstDescendant<T>(predicate)`), or `UIHelper.GetChild<T>(name: "...")` for named elements on a test page.
- Mark tests that need the real window bounds with `[RequiresFullWindow]` (32 uses; `Tests/SafeAreaTests.cs`).
- Isolate a design system by merging it into the test root's `Resources` rather than relying on the host app: `root.Resources.MergedDictionaries.Add(new ToolkitResources())`, `new MaterialToolkitTheme()`.

**Parameterized tests:**

```csharp
[TestMethod]
[DataRow(ElementTheme.Light, 0x0F, 0x00)] // WinUI DividerStrokeColorDefault, Light: #0F000000
[DataRow(ElementTheme.Dark, 0x15, 0xFF)] // WinUI DividerStrokeColorDefault, Dark: #15FFFFFF
public async Task When_NoStyle_LineUsesFluentDividerStroke(ElementTheme theme, int alpha, int rgb)
```

Use `[DataRow]` with a trailing comment naming the source of each expected value. For a generated matrix use `[DynamicData(nameof(<Method>_Test_Matrix))]` with a `public static IEnumerable<object[]>` method (`Tests/AutoLayoutTest.cs`, `When_Collapsed_With_Spacing_Margin`).

**Inline XAML:**

```csharp
ItemTemplate = XamlHelper.LoadXaml<DataTemplate>("""
    <DataTemplate>
        <TextBlock Text="{Binding Name}" utu:CommandExtensions.CommandParameter="{Binding Name}" />
    </DataTemplate>
    """),
```

`XamlHelper.LoadXaml<T>` (`Helpers/XamlHelper.cs`) injects the default, `x`, `utu`, `muxc` and `uuxc` xmlns declarations when the markup uses them, then asserts the result type. Write XAML and other multiline expected values as raw string literals (`"""..."""`); do not normalize newlines by hand.

**Platform gating:**

- Gate with `#if`, never `Assert.Inconclusive`: `#if !WINDOWS_WINUI // SafeArea is not supported there (no VisibleBounds API)`, `#if DEBUG && !__ANDROID__ && !WINDOWS_WINUI`, `#if HAS_UNO`.
- Use `OperatingSystem.IsIOS()` / `OperatingSystem.IsAndroid()` for a runtime difference inside one test (`Tests/LeakTest.cs`).

## Mocking

**Framework:** None. No mocking library is referenced. Tests run against real controls in a real visual tree.

**Patterns:**

Hand-written fakes nested in the test class:

```csharp
private sealed class RecordingCommand : ICommand
{
#pragma warning disable CS0067 // never raised: the command is always executable
    public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

    public List<object?> Parameters { get; } = new();

    public bool CanExecute(object? parameter) => true;
```

(`src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs`). Other fakes: `InfiniteSource<T> : ObservableCollection<T>, ISupportIncrementalLoading` and `SelectionSource : List<SelectionData>, ISelectionInfo` in the `ItemsRepeaterExtensionTests.*.cs` partials.

Internal test hooks expose or seed private state, restored in `finally`:

```csharp
var savedBounds = SafeArea.SafeAreaDetails.TestHook_LastKnownBounds;
try
{
    SafeArea.SafeAreaDetails.TestHook_LastKnownBounds = currentBounds;
    SafeArea.SafeAreaDetails.TestHook_BoundsTransitionPending = true;

    details.TestHook_InvokeUpdateInsets(forceUpdate: false);

    Assert.IsTrue(SafeArea.SafeAreaDetails.TestHook_BoundsTransitionPending, "...");
}
finally
{
    SafeArea.SafeAreaDetails.TestHook_LastKnownBounds = savedBounds;
}
```

(abridged from `src/Uno.Toolkit.RuntimeTests/Tests/SafeAreaTests.cs`)

User input is simulated through automation peers or by calling the handler the control would call:

```csharp
var container = lvb.ContainerFromIndex(index) as ListViewItem ?? throw new AssertFailedException($"Container at index {index} not found.");
var peer = FrameworkElementAutomationPeer.CreatePeerForElement(container);
var invoker = peer?.GetPattern(PatternInterface.Invoke) as IInvokeProvider ?? throw new AssertFailedException("ListViewItem should support the Invoke pattern.");

invoker.Invoke();
```

(`Tests/CommandExtensionsTests.cs`). `Extensions/ItemsRepeaterTestExtensions.cs` (`FakeTapItemAt`) and `Extensions/ToggleButtonExtensions.cs` (`Toggle`) do the same for `ItemsRepeater` items. No test uses pointer injection.

**What to Mock:**

- App-supplied collaborators: `ICommand`, `ISupportIncrementalLoading`, `ISelectionInfo`, `ILoadable`, item view-models (`public sealed record TestItem(int Id, string Name);`).
- Unreachable platform state, through a `TestHook_*` internal added to the library.

**What NOT to Mock:**

- Toolkit controls, WinUI controls, `VisualStateManager`, resource dictionaries, layout. Load the real element and assert on rendered state.
- Another library's types resolved by reflection: `specs/lessons.md` records stub-based tests that never ran against the real consumer.

## Fixtures and Factories

**Test Data:**

```csharp
var SUT = new ListView
{
    ItemsSource = new[] { new TestItem(1, "Item 1"), new TestItem(2, "Item 2"), new TestItem(3, "Item 3") },
    IsItemClickEnabled = true,
    SelectionMode = selectionMode,
};
```

Data is built inline with object initializers. Shared constants are `private const` fields on the test class (`Tolerance`, `LineHeight`). There is no fixture library, builder package or data file.

**Location:**

- Helpers: `src/Uno.Toolkit.RuntimeTests/Helpers/`
  - `UnitTestUIContentHelperEx.cs`: `SetContentAndWait`, `WaitForIdle`, `WaitFor(condition, timeoutMS = 1000, message)`.
  - `XamlHelper.cs`: `LoadXaml<T>`.
  - `ImageAssertHelper.cs`: `TakeScreenshot()`, `AssertColorAt(expected, x, y)`, `IsScreenshotSupported()` for pixel checks via `RenderTargetBitmap`.
  - `InkHelper.cs`: `CountInk`, `RightShare` to tell a mirrored (RTL) rendering from a normal one.
  - `ThemeDictionaryHelper.cs`: `FindUnresolvedBrushes(root, theme, minimumCount, prefixes)` to check that theme keys resolve.
  - `HotReloadTestHelper.cs`: `UpdateSourceFile` wrappers that wait for the edited assembly's delta.
- Reusable XAML pages: `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/`. A test page is a plain `Page` with `x:Name`d elements and a code-behind that only calls `InitializeComponent()`:

```xml
<Page
    x:Class="Uno.Toolkit.RuntimeTests.Tests.TestPages.DrawerFlyoutPage"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:utu="using:Uno.Toolkit.UI"
    Background="{ThemeResource ApplicationPageBackgroundThemeBrush}">

    <Grid Padding="12">
        <Button x:Name="OpenButton" Content="Open Drawer">
            <Button.Flyout>
                <Flyout utu:DrawerFlyoutPresenter.OpenDirection="Left" utu:DrawerFlyoutPresenter.DrawerLength="300" utu:DrawerFlyoutPresenter.IsGestureEnabled="True">
                    <TextBlock x:Name="DrawerContent" Text="Drawer content" />
                </Flyout>
            </Button.Flyout>
        </Button>
    </Grid>
</Page>
```

(`src/Uno.Toolkit.RuntimeTests/Tests/TestPages/DrawerFlyoutPage.xaml`). Hot-reload tests need a test page, because they edit its `.xaml` source on disk; the attribute text in the page (`OpenDirection="Left"`) is what the test searches and replaces.

## Coverage

**Requirements:** No coverage tool and no numeric target. Coverage is enforced by review against the `AGENTS.md` §5 table:

| Change type | Required tests |
|-------------|----------------|
| New control / behavior | Happy path + 1 failure/edge case, ideally with a `Tests/TestPages/` page |
| New attached property / extension | Set/clear scenario + a leak guard if it subscribes to events |
| Bug fix | Failing repro test committed with the fix (red / fix / green) + non-regression guard |
| Hot-reload-sensitive change | Add or update a `Tests/HotReload/*HrTest.cs` case |

Rules:

- Never add `Assert.Inconclusive`.
- Never `[Ignore]`, skip or delete an existing test unless the feature itself is removed. A test that stops compiling after a refactor is updated, not removed.
- Run the runtime tests for every UI or control change before calling the work done.
- Before trusting a new detector-style test, run it against a case known to be bad and watch it fail (`specs/lessons.md`).

Existing exceptions — do not copy them, and do not count them as precedent:

- `Assert.Inconclusive("This test is not valid on Wasm")` in `Tests/AutoLayoutTest.cs:261`.
- `[Ignore]` on `Tests/LeakTest.cs` (class, #429), `Tests/ResponsiveExtensionsTests.cs:25` (class, uno#14620), `Tests/AutoLayoutTest.cs:854` (#1203), `Tests/SafeAreaTests.cs:45` (#1467), `Tests/HotReload/LoadingViewHRTest.cs:19` (class).
- 46 `[Ignore]`d methods in `Tests/Yoga/` mirror tests skipped in upstream Yoga and stay as imported.

**View Coverage:**

```bash
# Not available: no coverage collector is configured.
```

## Test Types

**Unit Tests:**

- Pure-logic tests run in the same host without `[RunsOnUIThread]`: the Yoga conformance corpus (`Tests/Yoga/`, about 6 seconds for the whole corpus), `Tests/ResponsiveHelperTests.cs`.
- Style-structure tests inspect resources without rendering: walk a style's `BasedOn` chain and assert which setters it has (`When_ToolkitResourcesLoaded_ImplicitDividerStyleSetsOnlyKnownProperties` in `Tests/DividerTests.cs`); check that Markup resource keys exist in each theme (`Tests/MarkupThemeKeyTests.cs`).

**Integration Tests:**

- The bulk of the suite: load a control into the live window, drive it, assert on layout (`ActualWidth`, `TransformToVisual(...).TransformBounds(...)`), visual state, resolved brushes, automation peers and attached-property effects.
- Leak guards for anything that caches children or subscribes to events (see Common Patterns).
- Theme tests load `ToolkitResources`, `MaterialToolkitTheme` or the Simple theme into a scoped root and assert in Light and Dark (`Tests/ThemeCompatibilityTests.cs`, `Tests/ThemeInitTests.cs`, `Tests/MaterialToolkitResourcesTests.cs`).

**Hot-reload Tests:**

- `Tests/HotReload/*.cs`: each test class file is wrapped in `#if DEBUG` and the class is marked `[RunsInSecondaryApp(ignoreIfNotSupported: true)]`. A Release build drops them. `Tests/HotReload/HotReloadTarget.cs` (the method body edited by `Given_HotReload`) is not wrapped.
- `[TestInitialize]` raises `HotReloadHelper.DefaultWorkspaceTimeout` to 180 s and `DefaultMetadataUpdateTimeout` to 60 s.
- Name each method with the `_HotReload` suffix (`ChangeOpenDirection_Via_Xaml_HotReload`): the CI job runs the filter `{"Filter": {"Value": "_HotReload"}}`.
- Edit source through `HotReloadTestHelper.UpdateSourceFile` (not `HotReloadHelper` directly): it waits until the delta for the edited assembly is applied, on edit and on revert.
- File paths passed to the non-generic overload are relative to the app head project: `"../../src/Uno.Toolkit.RuntimeTests/Tests/HotReload/HotReloadTarget.cs"`. Keep that layout.

```csharp
[TestMethod]
public async Task ChangeOpenDirection_Via_Xaml_HotReload(CancellationToken ct)
{
    await UIHelper.Load(new DrawerFlyoutPage(), ct);

    var btn = UIHelper.GetChild<Button>(name: "OpenButton");
    var flyout = (Flyout)btn.Flyout!;
    Assert.AreEqual(DrawerOpenDirection.Left, DrawerFlyoutPresenter.GetOpenDirection(flyout));

    await using (await HotReloadTestHelper.UpdateSourceFile<DrawerFlyoutPage>(
        originalText: "OpenDirection=\"Left\"",
        replacementText: "OpenDirection=\"Right\"",
        ct))
    {
        var btnDuring = UIHelper.GetChild<Button>(name: "OpenButton");
        var flyoutDuring = (Flyout)btnDuring.Flyout!;
        Assert.AreEqual(DrawerOpenDirection.Right, DrawerFlyoutPresenter.GetOpenDirection(flyoutDuring),
            "OpenDirection should be Right after HR.");
    }

    var btnAfter = UIHelper.GetChild<Button>(name: "OpenButton");
    var flyoutAfter = (Flyout)btnAfter.Flyout!;
    Assert.AreEqual(DrawerOpenDirection.Left, DrawerFlyoutPresenter.GetOpenDirection(flyoutAfter),
        "OpenDirection should be restored to Left after dispose.");
}
```

(`src/Uno.Toolkit.RuntimeTests/Tests/HotReload/DrawerFlyoutHrTest.cs`). Re-query elements after each edit; hot reload replaces the page instance.

**E2E Tests:**

- Not used. There is no UI-test project in `src/` or `samples/`. `src/Directory.Packages.props` pins `Uno.UITest*` and `Xamarin.UITest` versions and `build/workflow/scripts/local-ios-uitest-run.sh` exists, with nothing in the tree consuming them.
- `HostingSmoke_Desktop` in `build/workflow/stage-build-desktop.yml` runs `ToolkitSampleApp.dll --smoke` (`samples/Uno.Toolkit.Samples.ThemeWrapper/`) to load and unload each hosted theme.

**CI (Azure Pipelines, `build/workflow/pipeline.yml`):**

| Job | File | What runs |
|-----|------|-----------|
| `RuntimeTests_Desktop` | `build/workflow/stage-runtime-tests.yml` | The Release `desktop-material` artifact (published by `stage-build-desktop.yml`) under `xvfb-run` via `build/workflow/scripts/linux-skia-runtime-tests.sh`, filter `{}`. Hot-reload tests are not in this binary. |
| `RuntimeTests_HotReload` | `build/workflow/stage-runtime-tests-hotreload.yml` | Debug build of `MaterialSampleApp` for `net10.0-desktop`, filter `_HotReload`. Writes `src/crosstargeting_override.props` so the dev-server workspace also targets desktop only. |
| `RuntimeTests_Wasm` | `build/workflow/stage-runtime-tests.yml` | Disabled (`condition: false`, "WASM runtime tests are hanging"). Script: `build/workflow/scripts/wasm-runtime-tests.sh`. |

- Android, iOS and WASM heads are built in CI (`stage-build-android.yml`, `stage-build-ios.yml`, `stage-build-wasm.yml`), but `stage-runtime-tests.yml` runs tests on desktop only. Tests gated to `__ANDROID__` / `__IOS__` do not run in CI.
- `linux-skia-runtime-tests.sh` ignores the app's exit code (`|| true`) and fails only when the results file is missing or has no `test-case`. Test failures fail the build through `PublishTestResults@2` (`testResultsFormat: NUnit`, `failTaskOnFailedTests: true`).
- A test under `#if DEBUG` whose name lacks `_HotReload` runs in no CI job: the Release desktop job compiles it out and the hot-reload job filters it out. `BoundsTransitionGuard_NotActive_OnNonAndroid` and `BoundsTransitionGuard_IgnoredForAllStates_OnNonAndroid` in `Tests/SafeAreaTests.cs` (`#if DEBUG && !__ANDROID__ && !WINDOWS_WINUI`) are in that position. Do not put a non-hot-reload test under `#if DEBUG`.

## Common Patterns

**Async Testing:**

Test methods are `public async Task`. Wait for the dispatcher, not for wall-clock time:

```csharp
await UIHelper.Load(SUT);
await UnitTestUIContentHelperEx.WaitFor(() => SUT.ActualHeight == ItemLength + SUT.Spacing + ItemLength);
```

(`src/Uno.Toolkit.RuntimeTests/Tests/AutoLayoutTest.cs`). `WaitFor` polls `WaitForIdle()` until the condition holds and throws `AssertFailedException` after `timeoutMS` (default 1000) with the caller name and line; pass `message:` when one test waits more than once. Prefer `WaitForIdle()` / `WaitFor(...)` to a fixed `Task.Delay`; `Task.Delay` appears in eight test files (for example `Tests/ShadowContainerTests.cs`, `Tests/DrawerFlyoutTests.cs`, `Tests/VisualStateExtensionsTests.cs`), where the test waits on something the dispatcher does not signal. Hot-reload tests take a `CancellationToken ct` parameter and pass it on.

**Error Testing:**

```csharp
Assert.ThrowsExactly<InvalidOperationException>(
    selectionItem1.AddToSelection,
    "AddToSelection should reject a second selection");
```

(`src/Uno.Toolkit.RuntimeTests/Tests/TabBarTests.cs`). Use `Assert.ThrowsExactly<T>` with a method group and a message. When a helper cannot find a required element, throw from the helper so the failure names the cause: `?? throw new AssertFailedException("...")` or `?? throw new InvalidOperationException("SafeAreaDetails not found")`.

**Leak Testing:**

```csharp
[TestMethod]
public async Task When_ChildRemovedAndRelaidOut_ThenChildIsCollectable()
{
    var SUT = new FlexPanel { Width = 200, Height = 200 };
    await UnitTestUIContentHelperEx.SetContentAndWait(SUT);

    var childRef = AddChildAndDropReference(SUT);
    await UnitTestsUIContentHelper.WaitForIdle();

    SUT.Children.Clear();
    SUT.InvalidateMeasure();
    await UnitTestsUIContentHelper.WaitForIdle();

    await CollectAndWait();

    Assert.IsFalse(childRef.IsAlive, "A child removed from a FlexPanel must be collectable once the panel has laid out again; ...");

    GC.KeepAlive(SUT);
}

// Kept in separate non-inlined frames so the child never stays alive through a caller local.
[MethodImpl(MethodImplOptions.NoInlining)]
private static WeakReference AddChildAndDropReference(FlexPanel panel)
{
    var child = new Border { Width = 50, Height = 50 };
    panel.Children.Add(child);

    return new WeakReference(child);
}

private static async Task CollectAndWait()
{
    for (var i = 0; i < 3; i++)
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        GC.WaitForPendingFinalizers();
        await UnitTestsUIContentHelper.WaitForIdle();
    }
}
```

(abridged from `src/Uno.Toolkit.RuntimeTests/Tests/FlexPanelLeakTests.cs`). Rules: create the tracked object in a `[MethodImpl(MethodImplOptions.NoInlining)]` helper that returns only a `WeakReference`; collect three times with `WaitForIdle()` between passes; `GC.KeepAlive` the owner so the test proves the owner released the child. The generic `Tests/LeakTest.cs` is `[Ignore]`d, so each subject needs its own `<Subject>LeakTests.cs`.

**Visual / Pixel Testing:**

`await element.TakeScreenshot()` then `await bitmap.AssertColorAt(expected, x, y)` (`Helpers/ImageAssertHelper.cs`, used by `Tests/ShadowContainerTests.cs`, `Tests/ShadowContainerReloadTests.cs` and `Tests/TabBarTests.cs`). Prefer layout and brush assertions; use pixels only when the rendered output is the behavior (shadows, RTL mirroring via `InkHelper`).

**Vendored Yoga corpus:**

`src/Uno.Toolkit.RuntimeTests/Tests/Yoga/` (26 files) is generated by `build/scripts/import-yoga.py`. Do not edit it, rename its classes or methods, or change an expectation to make a test pass; a red test there is an engine regression in `src/Uno.Toolkit.UI/Layout/Yoga/`. Its local `.editorconfig` keeps 4-space indentation. Run only this corpus with the filter `{"Filter":{"Value":"Tests.Yoga."}}` (`Tests/Yoga/README.md`).

---

*Testing analysis: 2026-12-17*
