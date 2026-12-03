using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// End-to-end tests of <see cref="BlazorWebView"/>: a Razor component rendered in the web view, with events flowing
/// from JavaScript to .NET and renders back.
/// </summary>
/// <remarks>
/// The host page is the sample heads' <c>wwwroot/index.html</c> (see <c>samples/Blazor.props</c>), which provides
/// the <c>#app</c> element and loads <c>_framework/blazor.webview.js</c>.
/// </remarks>
[TestClass]
[RunsOnUIThread]
public class BlazorWebViewHybridTests
{
	// Starting a web view and Blazor can take several seconds on CI.
	private static readonly TimeSpan RenderTimeout = TimeSpan.FromSeconds(30);

	[TestMethod]
	public async Task When_Component_Clicked_Then_Event_And_Render_Round_Trip()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: the fallback contract is covered by When_Hybrid_Not_Supported_Then_No_Dispatch.
			return;
		}

		var state = new CounterState();
		var SUT = CreateBlazorWebView(state);
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);

		await WaitForText(SUT, "Count: 0");

		await SUT.WebView.ExecuteScriptAsync($"document.getElementById('{CounterTestComponent.ButtonId}').click()");

		await UnitTestUIContentHelperEx.WaitFor(() => state.Count == 1, (int)RenderTimeout.TotalMilliseconds, "the click did not reach the .NET event handler");
		await WaitForText(SUT, "Count: 1");
	}

	[TestMethod]
	public async Task When_Running_Then_TryDispatchAsync_Reaches_Component_Services()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: the fallback contract is covered by When_Hybrid_Not_Supported_Then_No_Dispatch.
			return;
		}

		var state = new CounterState();
		var SUT = CreateBlazorWebView(state);
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);
		await WaitForText(SUT, "Count: 0");

		CounterState? resolved = null;
		var dispatched = await SUT.TryDispatchAsync(services => resolved = services.GetRequiredService<CounterState>());

		dispatched.Should().BeTrue();
		resolved.Should().BeSameAs(state);
	}

	[TestMethod]
	public async Task When_RootComponents_Cleared_Then_Components_Removed()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: there are no in-process root components.
			return;
		}

		var state = new CounterState();
		var SUT = CreateBlazorWebView(state);
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);
		await WaitForText(SUT, "Count: 0");

		// Clear raises Reset, which does not list the removed items.
		SUT.RootComponents.Clear();

		await UnitTestUIContentHelperEx.WaitFor(() => state.Disposals == 1, (int)RenderTimeout.TotalMilliseconds, "the cleared component was not removed");
	}

	[TestMethod]
	public async Task When_RootComponent_Replaced_For_Same_Selector_Then_Replacement_Renders()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: there are no in-process root components.
			return;
		}

		var state = new CounterState();
		var SUT = CreateBlazorWebView(state);
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);
		await WaitForText(SUT, "Count: 0");

		// WebViewManager rejects a selector that is still registered: the original must be removed first.
		SUT.RootComponents[0] = new RootComponent { Selector = "#app", ComponentType = typeof(ReplacementTestComponent) };

		await WaitForText(SUT, ReplacementTestComponent.Text);
		state.Disposals.Should().Be(1, "the replaced component is removed");
	}

#if !__ANDROID__ // Android serves content inside the web view only; BlazorWebViewTests covers the headers it is given.
	[TestMethod]
	public async Task When_Bridge_Script_Served_Then_Other_Origins_Are_Refused_It()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: there is no bridge script.
			return;
		}

		var SUT = CreateBlazorWebView(new CounterState());
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);
		await WaitForText(SUT, "Count: 0");

		// The bridge script carries the message token. Classic scripts load across origins without CORS, so a frame from
		// another origin could otherwise load it and send Blazor messages through the web view's message channel, which
		// does not tell frames apart. The policy makes the web view refuse it to other origins.
		var origin = await EvaluateString(SUT, "document.baseURI");
		using var client = new HttpClient();
		using var response = await client.GetAsync(new Uri(new Uri(origin!), "_framework/blazor.webview.js"));

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		response.Headers.TryGetValues("Cross-Origin-Resource-Policy", out var policy).Should().BeTrue();
		policy.Should().Equal("same-origin");
	}
#endif

	[TestMethod]
	public async Task When_Hybrid_Not_Supported_Then_No_Dispatch()
	{
		if (BlazorWebView.IsHybridSupported)
		{
			// Hybrid platforms are covered by the other tests of this class.
			return;
		}

		var SUT = new BlazorWebView { Width = 300, Height = 200 };
		await UnitTestUIContentHelperEx.SetContentAndWait(SUT);

		(await SUT.TryDispatchAsync(_ => { })).Should().BeFalse("no Blazor app runs in-process on WebAssembly");
	}

	[TestMethod]
	public async Task When_Unloaded_Then_Blazor_Stops_And_Control_Is_Collectable()
	{
		if (!BlazorWebView.IsHybridSupported)
		{
			// WebAssembly: there is no in-process Blazor app to release.
			return;
		}

		var host = new Grid { Width = 400, Height = 300 };
		await UnitTestUIContentHelperEx.SetContentAndWait(host);

		var (controlRef, state) = await AddRunningBlazorWebView(host);

		host.Children.Clear();
		await UnitTestsUIContentHelper.WaitForIdle();

		await CollectAndWait(controlRef);

		controlRef.IsAlive.Should().BeFalse(
			"an unloaded BlazorWebView disposes its WebViewManager and content server; if it survives, one of them still references it");
		GC.KeepAlive(state);
	}

	// Kept in a separate non-inlined frame so the control never stays alive through a caller local.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static async Task<(WeakReference Control, CounterState State)> AddRunningBlazorWebView(Grid host)
	{
		var state = new CounterState();
		var control = CreateBlazorWebView(state);
		host.Children.Add(control);

		await WaitForText(control, "Count: 0");

		return (new WeakReference(control), state);
	}

	private static BlazorWebView CreateBlazorWebView(CounterState state)
	{
		var services = new ServiceCollection()
			.AddUnoBlazorWebView()
			.AddSingleton(state)
			.BuildServiceProvider();

		var control = new BlazorWebView { Width = 400, Height = 300, Services = services };
		control.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(CounterTestComponent) });
		return control;
	}

	private static async Task WaitForText(BlazorWebView control, string expected)
	{
		var stopwatch = Stopwatch.StartNew();
		string? actual = null;
		while (stopwatch.Elapsed < RenderTimeout)
		{
			actual = await EvaluateString(control, $"(document.getElementById('{CounterTestComponent.TextId}') || {{}}).textContent || null");

			if (actual == expected)
			{
				return;
			}

			await Task.Delay(100);
		}

		Assert.Fail($"The web view did not render '{expected}' within {RenderTimeout.TotalSeconds}s (last value: '{actual ?? "<none>"}').");
	}

	private static async Task<string?> WaitForScriptResult(BlazorWebView control, string script)
	{
		var stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < RenderTimeout)
		{
			if (await EvaluateString(control, script) is { } result)
			{
				return result;
			}

			await Task.Delay(100);
		}

		return null;
	}

	// ExecuteScriptAsync returns the JSON encoding of the value: a quoted string, or null.
	private static async Task<string?> EvaluateString(BlazorWebView control, string script)
		=> await control.WebView.ExecuteScriptAsync(script) is { } json && json != "null" ? json.Trim('"') : null;

	private static async Task CollectAndWait(WeakReference reference)
	{
		// Disposal of the WebViewManager completes asynchronously after Unloaded.
		for (var i = 0; i < 20 && reference.IsAlive; i++)
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
			await Task.Delay(100);
		}
	}

	/// <summary>
	/// State the test component and the test share through dependency injection.
	/// </summary>
	public sealed class CounterState
	{
		private int _count;
		private int _disposals;

		public int Count => _count;

		public int Disposals => _disposals;

		public void Increment() => Interlocked.Increment(ref _count);

		public void OnDisposed() => Interlocked.Increment(ref _disposals);
	}

	/// <summary>
	/// A Razor component written in C#, so the test project needs no Razor compiler.
	/// </summary>
	public sealed class CounterTestComponent : ComponentBase, IDisposable
	{
		public const string TextId = "uno-bwv-test-text";
		public const string ButtonId = "uno-bwv-test-button";

		[Inject]
		public CounterState? State { get; set; }

		protected override void BuildRenderTree(RenderTreeBuilder builder)
		{
			builder.OpenElement(0, "p");
			builder.AddAttribute(1, "id", TextId);
			builder.AddContent(2, $"Count: {State?.Count ?? -1}");
			builder.CloseElement();

			builder.OpenElement(3, "button");
			builder.AddAttribute(4, "id", ButtonId);
			builder.AddAttribute(5, "onclick", EventCallback.Factory.Create(this, () => State?.Increment()));
			builder.AddContent(6, "Increment");
			builder.CloseElement();
		}

		public void Dispose() => State?.OnDisposed();
	}

	/// <summary>
	/// A component that replaces <see cref="CounterTestComponent"/> at the same selector.
	/// </summary>
	public sealed class ReplacementTestComponent : ComponentBase
	{
		public const string Text = "Replaced";

		protected override void BuildRenderTree(RenderTreeBuilder builder)
		{
			builder.OpenElement(0, "p");
			builder.AddAttribute(1, "id", CounterTestComponent.TextId);
			builder.AddContent(2, Text);
			builder.CloseElement();
		}
	}
}
