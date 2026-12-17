---
last_mapped_commit: af1974d94be16f8c837f07133d696f4efbb5ec44
last_mapped_at: 2026-12-17
---
# Testing Patterns

**Analysis Date:** 2026-12-17

## Test Framework

**Runner:**
- `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj` builds a library hosted inside sample apps, not a `dotnet test` entry point. `src/Directory.Packages.props` pins MSTest.TestFramework 4.3.3 and Uno.UI.RuntimeTests.Engine 3.0.0-dev.16.
- `samples/Uno.Toolkit.Samples/RuntimeTesting/RuntimeTestModeDetector.cs` handles runner activation. Use `--mode=rt` for interactive selection.

**Assertion Library:**
- Use MSTest `Assert` and `CollectionAssert` as in `src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs`. FluentAssertions 5.10.3 is also available; see `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs`.

**Run Commands:** From the repository root, choose interactive or headless execution for `samples/Uno.Toolkit.Samples.Material/MaterialSampleApp.csproj`.

```bash
# Interactive
app=Uno.Toolkit.Samples.Material
dotnet run --project "samples/$app/MaterialSampleApp.csproj" -f net10.0-desktop -- --mode=rt
```

```bash
# Headless desktop, all tests available in this configuration
app=Uno.Toolkit.Samples.Material
dotnet build "samples/$app/MaterialSampleApp.csproj" -c Release -f net10.0-desktop -p:TargetFrameworkOverride=desktop
export UNO_RUNTIME_TESTS_RUN_TESTS="{}"
export UNO_RUNTIME_TESTS_OUTPUT_PATH="$PWD/results.xml"
cd "samples/$app/bin/Release/net10.0-desktop"
dotnet MaterialSampleApp.dll --runtime-tests="$UNO_RUNTIME_TESTS_OUTPUT_PATH"
```

- Set both variables: the argument alone opens the runner without starting XML output. For a subset, replace `{}` with `{"Filter":{"Value":"DividerTests"}}`. Check for `RunTests: Starting test execution` and fresh XML containing the expected cases, not just a successful process exit. See `specs/lessons.md` and `build/workflow/scripts/linux-skia-runtime-tests.sh`.
- Watch mode: not detected. Hot reload is a separate Debug test job in `build/workflow/stage-runtime-tests-hotreload.yml`.

## Test File Organization

**Location:** Keep tests outside shipping projects, in `src/Uno.Toolkit.RuntimeTests/Tests/`. Use `src/Uno.Toolkit.RuntimeTests/Helpers/` for shared host and XAML utilities.

**Naming:** Use a feature name plus `Tests`, `LeakTests` or `HrTest`. Name methods by scenario and expected outcome, e.g. `When_SourceIsNull_Then_RemainsInLoadingState` in `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs`.

**Structure:** Examples relative to `src/Uno.Toolkit.RuntimeTests/`:

```text
Tests/
  LoadingViewTests.cs
  FlexPanelLeakTests.cs
  HotReload/LoadingViewHRTest.cs
  TestPages/LoadingViewPage.xaml
  TestPages/LoadingViewPage.xaml.cs
Helpers/
  UnitTestUIContentHelperEx.cs
  XamlHelper.cs
```

## Test Structure

**Suite Organization:** Abridged from `src/Uno.Toolkit.RuntimeTests/Tests/DividerTests.cs`:

```csharp
[TestClass]
[RunsOnUIThread]
public sealed class DividerTests
{
    [TestCleanup]
    public async Task Cleanup()
    {
        UnitTestsUIContentHelper.Content = null;
        await UnitTestsUIContentHelper.WaitForIdle();
    }

    [TestMethod]
    public async Task When_DividerForegroundOverriddenInScope_LineUsesIt()
    {
        var color = Microsoft.UI.Colors.Red;
        var divider = new Divider();
        var scope = new Grid { Children = { divider } };
        scope.Resources["DividerForeground"] = new SolidColorBrush(color);

        await Load(scope);

        Assert.AreEqual(color, ColorOf(divider.GetDescendants().OfType<Rectangle>().Single().Fill));
    }
}
```

**Patterns:**
- Arrange the control and theme scope, act through the host, then assert the rendered part. Use `[DataRow]` for light/dark variants. Clear shared content and await idle during cleanup (`src/Uno.Toolkit.RuntimeTests/Tests/DividerTests.cs`).
- For subscriptions and caches, drop strong references in a helper, detach, allow layout, collect and assert the weak reference is dead while keeping the owner alive (`src/Uno.Toolkit.RuntimeTests/Tests/FlexPanelLeakTests.cs`).

## Mocking

**Framework:** No dedicated mocking package in `src/Uno.Toolkit.RuntimeTests/Uno.Toolkit.RuntimeTests.csproj`. Use small test doubles.

**Patterns:** `RecordingCommand` in `src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs` implements `ICommand` and records calls:

```csharp
public List<object?> Parameters { get; } = new();
public bool CanExecute(object? parameter) => true;
public void Execute(object? parameter) => Parameters.Add(parameter);
```

**What to Mock:** Control application inputs such as command execution or loading state. `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/LoadingViewHRTest.cs` defines `TestLoadable` implementing `ILoadable`.

**What NOT to Mock:** Exercise real templates, bindings, resources and automation peers. `src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs` invokes an item through `IInvokeProvider` and verifies the recorded parameter sequence.

## Fixtures and Factories

**Test Data:** Use local records and small arrays, as in `src/Uno.Toolkit.RuntimeTests/Tests/CommandExtensionsTests.cs`:

```csharp
public sealed record TestItem(int Id, string Name);
// Inside the ListView initializer:
// ItemsSource = new[] { new TestItem(1, "Item 1"), new TestItem(2, "Item 2"), new TestItem(3, "Item 3") },
```

**Location:** Use `src/Uno.Toolkit.RuntimeTests/Helpers/XamlHelper.cs` for inline raw-string templates. Put reusable page fixtures beside their code-behind as in `src/Uno.Toolkit.RuntimeTests/Tests/TestPages/LoadingViewPage.xaml`.

## Coverage

**Requirements:** `AGENTS.md` requires runtime coverage of new public behavior: happy path and edge case for controls, set/clear and subscription teardown for attached properties, and a failing reproduction before a fix followed by a passing rerun. Preserve existing cases; do not ignore tests or use `Assert.Inconclusive`. No numeric coverage threshold detected in `build/workflow/stage-runtime-tests.yml`.

**View Coverage:** No coverage report command detected. Inspect executed test cases in the results XML; `build/workflow/scripts/linux-skia-runtime-tests.sh` parses `test-case` elements. These are outcomes, not line coverage.

## Test Types

**Unit Tests:** `src/Uno.Toolkit.RuntimeTests/Tests/Yoga/YogaAlignSelfTest.cs` checks layout coordinates and dimensions with `YogaAssert.Equal` in the runtime suite.

**Integration Tests:** `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs` drives source changes and verifies presenter opacity. Disable transitions when the final state is the subject.

**E2E Tests:** `build/workflow/stage-runtime-tests.yml` exercises sample-hosted tests on desktop and WASM. `build/workflow/scripts/linux-skia-runtime-tests.sh` uses Xvfb and Fluxbox; `build/workflow/scripts/wasm-runtime-tests.sh` installs Playwright Chromium for browser execution. These jobs host the runtime suite rather than defining separate browser specs.

## Common Patterns

**Async Testing:** Await attachment and idle instead of sleeping. `src/Uno.Toolkit.RuntimeTests/Helpers/UnitTestUIContentHelperEx.cs` supplies the host helpers used by `src/Uno.Toolkit.RuntimeTests/Tests/LoadingViewTests.cs`:

```csharp
await UnitTestUIContentHelperEx.SetContentAndWait(lv);
loadable.IsExecuting = false;
await UnitTestUIContentHelperEx.WaitForIdle();
```

For hot reload, use Debug, `[RunsInSecondaryApp]` and `await using` with `HotReloadTestHelper.UpdateSourceFile` and a cancellation token. Preserve relative paths and workspace timeouts in `src/Uno.Toolkit.RuntimeTests/Tests/HotReload/Given_HotReload.cs`. CI filters on `_HotReload` in `build/workflow/stage-runtime-tests-hotreload.yml`. Check fixtures for leftover edits after interrupted runs (`specs/lessons.md`).

**Error Testing:** Assert the exact exception when the contract requires it, as in `src/Uno.Toolkit.RuntimeTests/Tests/ChipGroupTests.cs`:

```csharp
Assert.ThrowsExactly<InvalidOperationException>(selectionItem.RemoveFromSelection);
```

---

*Testing analysis: 2026-12-17*
