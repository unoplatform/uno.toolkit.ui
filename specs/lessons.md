# Lessons

Corrections worth not repeating. Newest first. Per `AGENTS.md` §3, corrections that should bind
every agent on this repo go here (or in `AGENTS.md` / a skill's `SKILL.md`), never in personal memory.

## Uno applies the implicit style underneath an explicit one; keep implicit styles free of visuals

**2026-11-17 — Fluent TabBar (#1327).**

**Context:** The implicit `TabBar` style was based on a new bottom-bar style that set `Background`, `BorderBrush` and `BorderThickness`. A TabBar with an explicit `Style` that did not set them (the new top and vertical styles) came out with the bottom bar's surface and top divider. A walk over the Material and Simple style chains showed the same would happen to every one of their bars, since none sets `BorderBrush` or `BorderThickness`. A first leak test rendered those styles with an empty implicit style in a nearer scope and passed, because Uno resolves the implicit style from the application resources, so the override never took effect. A negative control (the toolkit's own top style, known to leak) passed too, which is what exposed the test as blind.

**How to apply:** Do not set visual properties in the implicit style of a control that design-system styles derive from or sit beside. Test it at the source: walk the implicit style's `BasedOn` chain and assert it does not set those properties. Before trusting a detector, run it on a case that is known to be bad and see it fail.

## Judge a control's default style in the app it is for, against the guidance for its purpose

**2026-11-17 — Fluent TabBar (#1327).**

**Context:** The first TabBar styles passed review as rows of states next to a WinUI reference control. Put in a phone shell and a desktop shell they did not fit their purpose: the bottom bar showed selection only as a small pill, the vertical bar split the full height into 130px cells, and the segmented bar had two selection marks. Fluent's own sources use color for selection on a phone bottom bar, and `NavigationView`'s left pane for a vertical bar. I had copied the look of the nearest WinUI control for each row instead of asking what the Fluent control for that job looks like.

**How to apply:** For a control with several roles, render each role inside a realistic page (shell, content, neighbours) before polishing states. Read the platform guidance for the role (Fluent 2 sources, `NavigationView` resources) and write down what it says about indicators and sizes first. Check whether the control's panel or template forces a layout the guidance does not use, and whether a style alone can change it.

## A design reference linked from an issue is a source: open it before saying none exists

**2026-11-16 — Fluent Chip style (#1328).**

**Context:** #1328 points at the Pill in the Windows UI Kit Figma file and attaches an image of it. The audit only searched the WinUI source, found no chip or pill control there, and reported that there was no primary source for the look. The first Chip style was modelled on `ToggleButton` alone and shipped the button's elevation border, which the Pill does not have. The user had to point back at the link.

**How to apply:** Read every link and attachment in the issue before auditing code. When the reference is an image, download it (`gh auth token` works for `user-attachments` URLs) and measure fills, borders and text per state against the theme tokens instead of eyeballing it. "Not in the WinUI source" and "no reference exists" are different findings; report which one was checked.

## A `StaticResource` alias in a template is fixed at parse time; test the override you document

**2026-11-16 — Fluent NavigationBar style (#1326).**

**Context:** The default NavigationBar template aliased `AppBarThemeCompactHeight` to a new `NavigationBarHeight` key with `<StaticResource>` and the docs told users to override `NavigationBarHeight`. A runtime test that put the override on a parent `Grid` showed the bar stayed 48: the alias is resolved where the template is defined, and the CommandBar sizes itself from its own `Height`, which `NavigationBar` does not pass down. Replacing the template's `ThemeResource AppBarThemeCompactHeight` uses with `NavigationBarHeight` moved the template content but not the bar (a probe showed `ContentRoot` 56, CommandBar 48). Only a `Height` setter in the inner CommandBar style, resolved in the element tree like the font setters, fixed it.

**How to apply:** Do not document a lightweight-styling key as overridable until a runtime test overrides it on a parent element and asserts the rendered result. When a toolkit control passes only some properties down to an inner framework control, set the rest with style setters on that inner control. Use `ThemeResource`, not a `StaticResource` alias, where an override must follow the element tree.

## No convention-by-reflection API without a consumer that needs it

**2026-10-27 — SkeletonView (#1669).**

**Context:** `Skeleton.IsEnabled` found a control's `ProgressTemplate`/`ValueTemplate` dependency properties by name, through reflection, so the toolkit could inject a skeleton into `FeedView` without referencing Uno.Extensions. The only real consumer, `SkeletonFeedViewStyle`, never used it: it template-binds `SkeletonPresenter.ContentTemplate` to `ValueTemplate` directly. The reflection still cost a trimming suppression, a `logMissing` flag on a shared helper, two public attached properties, a Markup generator workaround, and stub-based tests that never ran against a real `FeedView`. The maintainer asked for the reflection to be removed entirely.

**How to apply:** Before resolving another library's members by name, check whether that library can wire itself to a public toolkit type instead (a style, a template binding, a `ContentTemplate`). Ship the reflection path only when a named consumer needs it and it has been exercised against that consumer, not a stub.

## A Release build rewrites `Generated/mergedpages.xaml`

**2026-09-29 — FlexPanel review (#1639).**

**Context:** `f0eeef12` committed the Release-merged `src/Uno.Toolkit.UI/Generated/mergedpages.xaml` (+2,019 lines) alongside an unrelated test change. On `main` that file is the Debug version — a small dictionary pointing at each control's XAML so hot reload works — and `AGENTS.md` forbids editing anything under `Generated/`. Nobody wrote it by hand; a Release build did, and `git add` of a directory swept it in.

**How to apply:** After any Release build, run `git status` and restore `Generated/` (`git checkout <base> -- src/Uno.Toolkit.UI/Generated/`) before staging. Stage by explicit path, not by directory.

## Fold a fix into an old commit against that commit's parent, never against `main`

**2026-09-29 — FlexPanel review (#1639).**

**Context:** Folding a revert into an earlier branch commit was done with `git rebase -i --autosquash main`. `main` had moved ~100 commits past the branch's base, so the "squash" silently rebased the whole branch onto the unrelated Uno 7 groundwork, which then had to be undone by hand.

**How to apply:** `git commit --fixup=<sha>` then `GIT_SEQUENCE_EDITOR=: git rebase -i --autosquash <sha>^`. The base is the target commit's parent, which keeps every earlier SHA and the branch's base untouched. Confirm afterwards with `git merge-base HEAD main` (unchanged) and `git diff <old-tip> HEAD` (only the intended change).

## Enumerate thread-static roots before blaming native ALC lifetime

**2026-09-29 — Toolkit sample wrapper (#1654).**

An ordinary heap-root scan showed only the runtime's native handle to a guest ALC.
Explicit thread-static enumeration revealed `Control._isEnabledChangedEventArgs` holding
a pooled property-change argument that had been reused for a guest dependency property.
Replacing the property-change pool alone left this alias alive. Separately, starting the
next guest before finalization completed let the binding resolver cache a getter from
an unloaded-but-not-collected assembly, retaining that context through the new app.

**Rules:**

- Inspect thread-static fields on every relevant thread when the heap tool's root list
  finds no ordinary root. A native ALC handle is not evidence of a native runtime leak.
- Inspect aliases of pooled mutable event arguments as well as the pool itself.
- Run cleanup on the thread that owns a thread-static cache, outside active callbacks.
- For release-before-load hosting, yield out of teardown frames and verify collection
  before loading the next app. One collection/finalization/collection sequence may
  need another pass to finish collectible allocator finalization; keep a bounded, observable failure path.

## Never name an `AppBarButton` template part `Content` unless it must show `Icon ?? Content`

**2026-09-29 — Simple NavigationBar primary commands (#1652).**

An `AppBarButton` in `NavigationBar.PrimaryCommands` whose `Content` was a `UIElement` rendered an
empty slot under the Simple theme, while a string `Content` and an `Icon` rendered fine. Uno's
`AppBarButton` (`AppBarButton.uno.cs`, `SetupContentUpdate`) looks up the template part named
`Content` and force-sets it to `Icon ?? Content` on every change of either property, so WinUI's
icon-only template still shows something when only `Content` is set. The toolkit's own
`SimpleAppBarButtonStyle` in `Uno.Toolkit.Simple/Styles/Controls/NavigationBar.xaml` used that name
for the icon presenter inside the `Viewbox` that collapses when `Icon` is null; with no `Icon`,
Uno moved the user's `Content` into that hidden presenter, and a `UIElement` can only have one
visual parent, so it vanished from the visible `ContentPresenter`. Strings passed every sample and
test because a string can be shown by two presenters at once. Same root cause as
unoplatform/Uno.Themes#1735.

**Rules:**

- In an `AppBarButton` template, the part named `Content` is owned by Uno. Name the icon presenter
  `IconPresenter` (and the content presenter `ContentPresenter`); only an icon-only template that
  deliberately wants the `Icon ?? Content` fallback may keep the name `Content`.
- A template that splits a control's properties across several presenters needs a runtime test that
  puts a `UIElement`, not a string, into each of them — strings hide re-parenting bugs.
- Before naming a part in a re-templated framework control, grep the Uno implementation for
  `GetTemplateChild("...")`; Uno adds lookups WinUI does not have.
- The toolkit ships its own `SimpleAppBarButtonStyle`, same key as `Uno.Simple.WinUI`'s. Fixes to
  the Uno.Themes copy do not reach the NavigationBar, which resolves the toolkit copy at parse time.

## A headless runtime-test run needs the output path in the environment

**2026-09-25 — MSTest 4 bump (#1649).**

A local headless run launched the Material desktop head with `UNO_RUNTIME_TESTS_RUN_TESTS='{}'` and
`--runtime-tests=<results.xml>`, but without `UNO_RUNTIME_TESTS_OUTPUT_PATH`. The app opened the
interactive runner and sat idle, and the user noticed the tests were not running.
`RuntimeTestEmbeddedRunner.AutoStartTests` reads the output destination only from the environment
and aborts without one. The argument only makes `RuntimeTestModeDetector` show the runner UI.

**Rules:**

- Export both `UNO_RUNTIME_TESTS_RUN_TESTS` and `UNO_RUNTIME_TESTS_OUTPUT_PATH`, exactly as
  `build/workflow/scripts/linux-skia-runtime-tests.sh` does.
- Within a minute of launch, confirm the run started: the log shows
  `RunTests: Starting test execution`, and the process CPU time keeps rising.

## A hot-reload run that is killed leaves its fixture edits on disk

**2026-09-17 — Uno 7.0 retarget.**

A timed-out local hot-reload run left `StatusBarPage.xaml` edited ("Updated page"). The next
Debug build compiled that text into the page, so the test failed on its initial assertion before
any hot reload happened.

**Rules:**

- After any interrupted hot-reload run, `git status src/Uno.Toolkit.RuntimeTests/Tests` and restore
  the fixtures before building. A diff that flips a baseline literal is leftover test state.
- When a CI version pin "does not take effect", check the cache keys of the steps that install it
  before anything else: a key without the version restores the old install unchanged.

## A Skia mobile head did not run your mobile asset before Uno 7 — now it does

**2026-09-17 — Uno 7.0 retarget.**

The first plan for the mobile port kept the native `ExtendedSplashScreen.Android.cs`/`.iOS.cs`
implementations alive and set out to make them work under Skia. The maintainer pointed out that
Skia Android should keep using the plain Skia path the toolkit already used. The reason is in the
Uno SDK, not in this repo: in Uno 6 a Skia Android/iOS head replaced every Uno-referencing
library's `-android`/`-ios` asset with its plain `netX.0` build (`RuntimeAssetsSelectorTask`). Every
Skia mobile user of the toolkit has therefore always run the plain build — `not_mobile` XAML, no
`__ANDROID__`/`__IOS__` code. Uno 7 commit `bc6254848a` removed that swap, so the mobile assets now
run for the first time on Skia.

**Rules:**

- When deciding what a mobile TFM build should do on Uno 7, start from what the plain build did:
  that is the behavior Skia mobile users already have. Keep a native-only path only as a justified
  OS-level exception, and list it.
- Before reasoning about which asset of a package an app loads, read the SDK task that selects
  assets for the Uno version in use. NuGet's `project.assets.json` is not the final answer on Uno 6.

## Verify with the command CI runs, not an equivalent-looking one

**2026-09-08 — Uno 7.0 retarget.**

A `uno.themes` retarget built with **0 errors** via
`dotnet build Uno.Themes.sln -c Release -p:TargetFrameworkOverride=desktop`, then failed
immediately in CI with `CS0413` and, behind it, 29 XAML errors.

Cause: MSBuild resolves `msbuild-sdks` from the `global.json` nearest the **entry point**.
A solution build at the repo root reads the root `global.json`; CI's
`dotnet publish src/samples/<head>/<head>.csproj` reads `src/samples/global.json`. That repo has
both, and only the root one had been bumped — so the libraries compiled against Uno 7 and the
sample heads against Uno 6. Same source, same flags, opposite results.

The `CS0413` was a real portability bug the wrong-SDK build happened to expose:
`where T : class, DependencyObject` is illegal once `DependencyObject` is a class (CS0450), but
plain `where T : DependencyObject` breaks `child as T` while it is still an interface (CS0413).
A type pattern (`child is T typed`) needs no class constraint and compiles either way.

**Rules:**

- Before claiming a build is green, run the *literal* command from the pipeline YAML. For this
  repo that is `dotnet publish samples/<head>/<head>.csproj -c Release -f net10.0-desktop
  -p:TargetFrameworkOverride=desktop` for the sample jobs, and the `Uno.Toolkit-packages.slnf`
  build for the Packages job — not a convenient solution-wide build.
- `grep -rn "global.json"` before an SDK bump. Nested `global.json` files are invisible to a
  solution build and authoritative for a direct project build.
- When a local build and CI disagree, dump `obj/**/project.assets.json` and compare resolved
  package versions before theorising. It named the exact culprit in one step here.

## Read the shipped package, not the source checkout

**2026-09-08 — Uno 7.0 retarget.**

`D:\Work\uno` was ~5 weeks behind the build the toolkit consumes. `uno.winui.nuspec` for
`7.0.0-dev.679` pins commit `d1710cafb14428664bc3eadd5bd6d4ee49cc7395`. Greps of the working tree
returned types that are **not** in the shipped assemblies (`IDependencyObjectStoreProvider`,
`Generic.Native.xaml`, `Style.IsNativeStyle`), which is exactly backwards from what the build
errors said.

**Rule:** for "was this API removed?", read the assembly in `D:\Packages\NuGet\<pkg>\<version>\`
or `git show <nuspec-commit>:<path>`. A working-tree grep is a hypothesis, not evidence.

## Compiling is not the same as working

**2026-09-08 — Uno 7.0 retarget.**

Two separate bugs in one day that a green build would have hidden:

- `xmlns:toolkit="using:Uno.UI.Extras"` compiled fine — the namespace exists, holding only a
  generated `GlobalStaticResources` — while the XAML generator emitted references to
  `Uno.UI.Extras.ElevatedView`, a type that does not exist. It would have failed at runtime, in
  every affected template.
- Adding `SkiaSharp.Views.Uno.WinUI` made `ShadowContainer` compile, but that package is itself
  Uno-6-built and binds `Uno.UI.Toolkit`, so the app died at startup with a `FileNotFoundException`
  before a single runtime test ran.

**Rules:**

- After a namespace/xmlns migration, disassemble the output and check the emitted type references
  actually resolve — a `TypeReference` to a non-existent type is not a build error.
- Check what a dependency binds to, not just that it restores:
  list its `AssemblyReferences` and look for the assemblies the new major version removed.
- Launch the app (`--runtime-tests=`) before claiming a port works. A clean build proved nothing
  here.

## Documentation ownership

- Public migration guidance should describe release-level behavior without pinning the explanation to an exact prerelease NuGet build. Package provenance belongs in PR and validation notes.
- Inherited APIs do not need a second usage guide in Toolkit. Keep Toolkit setup and control-specific caveats locally, and link shared `BaseTheme` behavior to Uno Themes so changes have one documentation owner.
- Apply documentation ownership decisions to the entire branch diff, including XML summaries. Avoid maintaining lists of inherited members in Toolkit; link to their owner and retain only local integration details.

## Compatibility test ownership

- Test Toolkit's inheritance of upstream token generation against the upstream theme with identical inputs. Keep arithmetic tables and default asset names in the owning Themes tests.
- Reuse Toolkit's existing visual-tree helpers in runtime tests instead of introducing a second traversal implementation.

## Never state a ratio, percentage, or proportion you did not compute

**Context:** While comparing `AutoLayout` coverage against the proposed `FlexPanel` (`specs/flexpanel-import/`), a summary claimed "for the ~70% of AutoLayout that is stack-things-in-a-line, FlexPanel is strictly better… the Figma-parity 30% isn't". Neither number came from anything. Asked where they came from, there was no answer, because they were invented to sound decisive.

**Why it matters:** A fabricated number is worse than an admitted unknown — it is load-bearing for a scoping decision, it looks derived, and it survives into specs and PR descriptions where nobody re-checks it. In the same answer, the one claim that *was* counted ("roughly half the tests can't port") turned out to be wrong too, which only surfaced because someone asked about the fake number.

**How to apply:** Either count it and say what was counted (`2 of 19 active test methods`, `~130 DataRow cases`), or write "most" / "the majority" and move on. Any figure with a digit in it needs a derivation the reader could re-run. This includes counts, percentages, LOC estimates, and effort splits.

## Behavior lives in arithmetic, not in doc warnings or variable names

**Context:** `doc/controls/AutoLayoutControl.md` carries a bold **WARNING** that `AutoLayout`'s `Padding` is Figma-anchored — "the anchor points determine which sides of the Padding will be taken into consideration" — and `InnerArrange` really does gate padding behind `haveStartPadding` / `haveEndPadding`. Both were taken as proof that padding semantics diverge from CSS, and nine runtime tests were declared non-portable on that basis.

The gating does not survive contact with the arithmetic. `PrimaryAxisAlignmentOffsetSize` receives the **raw** padding values, not the gated ones, and adds them back — so `Start` / `Center` / `End` all reduce algebraically to CSS content-box alignment. Confirmed against `When_Axis_Are_Center_With_No_Homogeneous_Padding` (`Padding="150,20,100,50"`, the one test built to break symmetry): its asserted offsets are exactly the CSS results. The real count of non-portable tests was 2, not 9, and padding was not among the reasons.

**Why it matters:** This repo's layout code is full of alarming-looking names (`filledAsHug`, `IsReverseZIndex`, `haveStartPadding`) and docs that describe *intent* rather than *effect* — `IsReverseZIndex`'s doc claim that it "does not change layout order" is likewise contradicted by its own arrange loop. Reasoning from those names produces confident, wrong answers.

**How to apply:** Before asserting that a layout behavior diverges, reduce both sides to a formula and check it against a test's asserted numbers — preferably the test whose inputs are *asymmetric*, since symmetric fixtures make divergent models agree by coincidence. If the numbers can't be reproduced by hand, the claim isn't ready. And when the code contradicts the doc, the doc is the bug: say so separately, and fix it separately.

## Grep an unfamiliar base class before claiming what a type inherits

**Context:** Establishing what `FlexPanel : Panel` would lose relative to `AutoLayout : RelativePanel` required knowing where `Padding` / `BorderBrush` / `BorderThickness` / `CornerRadius` are actually declared. They are public on `RelativePanel` (Uno's `RelativePanel.Properties.cs`); `Panel` carries only the `internal` `PaddingInternal` / `BorderThicknessInternal` / `CornerRadiusInternal` plumbing, unreachable from `Uno.Toolkit.UI`. A `Panel` subclass therefore cannot draw a border at all — a materially different limitation from "Yoga doesn't measure borders".

**How to apply:** Use a local clone of [unoplatform/uno](https://github.com/unoplatform/uno) (`src/Uno.UI`, with `Generated/3.0.0.0/**` for the WinUI surface). Two greps there settle any "does this base type expose X?" question. `AutoLayout` compiling against `Padding` without declaring it is a hint, not an answer — it does not tell you whether the member is public, protected, or where it comes from.

## A platform-specific hide needs a platform-specific fix

**Context:** `FlexPanel.LayoutDirection` failed the Android build with CS0114, because the base `View` on that platform declares a `LayoutDirection` of its own. The obvious fix - add `new` - is only half right: no other target has a base member to hide, so a bare `new` raises CS0109 there ("the new keyword is not required"). Under `TreatWarningsAsErrors` that trades one broken platform for five. The CI logs were what settled it: Android reported CS0114 and CA1822, while iOS, WASM and Desktop reported CA1822 alone.

**How to apply:** When a member collides with a base member, first establish *which* targets actually see that base member - per-platform CI logs answer this directly, and a green build on one target proves nothing about the others. Then pick a fix that is correct on every target: either `#pragma warning disable CS0109` with a comment, or bracket the keyword in `#if __ANDROID__`. Verify both sides - one build on an affected target and one on an unaffected target - because the two errors are mutually exclusive and neither build alone can catch both.

## A new public attached property also goes through the C# Markup generator

**Context:** `Skeleton.PlaceholderTemplate` was the toolkit's first attached property of type `DataTemplate`. The desktop sample and runtime-test builds were green, but CI's `Build_Packages` failed: `Uno.Toolkit.WinUI.Markup` generates a builder for every public attached property, and the generator's `DataTemplate` overloads don't compile (missing `DataTemplateSelector` import, CS8602 on a missing null check). The same CI run also failed markdownlint (hard tabs in a doc's code blocks) and cspell on `specs/` text.

**How to apply:** Before pushing a change that adds or retypes a public attached property, build `src/library/Uno.Toolkit.WinUI.Markup` in Release; it is not part of the sample or runtime-test builds. Before pushing `.md` changes, run `npx markdownlint-cli -c build/workflow/.markdownlint.json <files>` and `npx cspell --config build/workflow/cspell.json "**/*.md"`. CI lints `specs/` too, and `.md` code blocks indent with spaces, never tabs. An `.editorconfig` severity override does not reach this generator's output, so a workaround has to be project-scoped in the Markup csproj (the `PlaceholderTemplate` one was removed with that property).

## In runtime tests, check web content from .NET rather than from page scripts

**Context:** A `BlazorWebView` test needed to check a response header as seen by the web view. On the macOS desktop test host, script-initiated `fetch`/XHR issued through `ExecuteScriptAsync` after the page loaded never settled. Their requests reached the loopback server, which answered them in milliseconds, while a `data:` fetch from the same script resolved. `srcdoc` frames added the same way sometimes never loaded, and their `postMessage` never reached the parent. DOM reads and `ExecuteScriptAsync` itself kept working, so the end-to-end render and event tests were unaffected.

**How to apply:** Drive and read the DOM with `ExecuteScriptAsync`, but don't build a web view test on network requests or frames started from it. To check what a page is served, request the page's own origin (`document.baseURI`) from .NET with `HttpClient`, which goes through the same server. Also, `ExecuteScriptAsync` on WKWebView rejects a script whose last expression is a promise ("unsupported type"): end such scripts with a plain value.
