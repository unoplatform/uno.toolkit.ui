using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Extensions;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Tests for the building blocks of <see cref="BlazorWebView"/> that do not need a running web view: URL loading
/// policy, the <c>blazor.webview.js</c> bridge, the UI-thread dispatcher and the loopback content server.
/// </summary>
[TestClass]
[RunsOnUIThread]
public class BlazorWebViewTests
{
	private static readonly Uri AppOrigin = new("https://0.0.0.1/");

	[TestMethod]
	public void When_Url_Within_App_Origin_Then_Opens_In_WebView()
	{
		var args = UrlLoadingEventArgs.CreateWithDefaultLoadingStrategy(new Uri(AppOrigin, "counter?x=1"), AppOrigin);

		args.UrlLoadingStrategy.Should().Be(UrlLoadingStrategy.OpenInWebView);
	}

	[TestMethod]
	public void When_Url_Outside_App_Origin_Then_Opens_Externally()
	{
		var args = UrlLoadingEventArgs.CreateWithDefaultLoadingStrategy(new Uri("https://platform.uno/"), AppOrigin);

		args.UrlLoadingStrategy.Should().Be(UrlLoadingStrategy.OpenExternally);
	}

#if !WINDOWS_WINUI // The bridge scripts are not embedded there: the hybrid runtime is not supported yet.
	[TestMethod]
	public void When_BlazorWebView_Script_Served_Then_Bridge_Wraps_It()
	{
		const string Original = "/* blazor.webview.js */";
		var token = BlazorWebViewBridge.CreateMessageToken();

		using var wrapped = BlazorWebViewBridge.Wrap(new MemoryStream(Encoding.UTF8.GetBytes(Original)), token);
		using var reader = new StreamReader(wrapped);
		var script = reader.ReadToEnd();

		var tokenAt = script.IndexOf(token, StringComparison.Ordinal);
		var originalAt = script.IndexOf(Original, StringComparison.Ordinal);
		var startAt = script.IndexOf("Blazor.start()", StringComparison.Ordinal);

		tokenAt.Should().BeGreaterThan(-1, "the prelude carries the message token");
		originalAt.Should().BeGreaterThan(tokenAt, "the original script follows the prelude");
		startAt.Should().BeGreaterThan(originalAt, "the epilogue that starts Blazor follows the original script");
		script.Should().NotContain("__UNO_BLAZOR_TOKEN__", "the token placeholder is replaced");
	}
#endif

	[TestMethod]
	public void When_BlazorWebView_Script_Served_Then_Other_Origins_Cannot_Load_It()
	{
		var original = new Dictionary<string, string> { ["Content-Type"] = "text/javascript" };

		var headers = BlazorWebViewBridge.WithBridgedScriptHeaders(original);

		headers.Should().Contain("Cross-Origin-Resource-Policy", "same-origin", "the script carries the message token");
		headers.Should().Contain("Content-Type", "text/javascript");
		original.Should().NotContainKey("Cross-Origin-Resource-Policy", "the headers of the WebViewManager are not modified");
	}

	[TestMethod]
	public void When_Message_Tokens_Created_Then_Each_Is_Unique()
	{
		BlazorWebViewBridge.CreateMessageToken().Should().NotBe(BlazorWebViewBridge.CreateMessageToken());
	}

	[TestMethod]
	public void When_Request_Is_Not_BlazorWebView_Script_Then_Not_Bridged()
	{
		BlazorWebViewBridge.IsBridgedScript(AppOrigin, "https://0.0.0.1/_framework/blazor.webview.js").Should().BeTrue();
		BlazorWebViewBridge.IsBridgedScript(AppOrigin, "https://0.0.0.1/_framework/other.js").Should().BeFalse();
		BlazorWebViewBridge.IsBridgedScript(AppOrigin, "https://example.com/_framework/blazor.webview.js").Should().BeFalse("a script from another origin is never wrapped");
	}

#if !WINDOWS_WINUI // UnoBlazorDispatcher is part of the hybrid runtime, not compiled there yet.
	[TestMethod]
	public async Task When_Dispatcher_Invoked_On_UI_Thread_Then_Runs_Inline()
	{
		var dispatcher = new UnoBlazorDispatcher(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());
		var ran = false;

		var task = dispatcher.InvokeAsync(() => ran = true);

		ran.Should().BeTrue("work requested from the UI thread runs before InvokeAsync returns");
		await task;
	}

	[TestMethod]
	public async Task When_Dispatcher_Invoked_From_Background_Then_Runs_On_UI_Thread_In_Order()
	{
		if (OperatingSystem.IsBrowser())
		{
			// Explicit platform gate: WebAssembly has no background thread to dispatch from.
			return;
		}

		var dispatcher = new UnoBlazorDispatcher(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());
		var order = new List<int>();
		var onUIThread = new List<bool>();

		await Task.Run(async () =>
		{
			var first = dispatcher.InvokeAsync(() => { order.Add(1); onUIThread.Add(dispatcher.CheckAccess()); });
			var second = dispatcher.InvokeAsync(() => { order.Add(2); onUIThread.Add(dispatcher.CheckAccess()); });
			await Task.WhenAll(first, second);
		});

		order.Should().Equal(1, 2);
		onUIThread.Should().Equal(true, true);
	}

	[TestMethod]
	public async Task When_Dispatched_Work_Throws_Then_Task_Faults()
	{
		var dispatcher = new UnoBlazorDispatcher(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());

		var act = () => dispatcher.InvokeAsync(new Func<Task>(() => throw new InvalidOperationException("boom")));

		await act.Should().ThrowAsync<InvalidOperationException>();
	}
#endif

	// Android serves content from the web view itself (AndroidInterceptingContentServer); the Windows App SDK target
	// has no hybrid runtime yet.
#if !__ANDROID__ && !WINDOWS_WINUI
	[TestMethod]
	public async Task When_Loopback_Server_Serves_Then_Responses_Come_From_Responder()
	{
		if (OperatingSystem.IsBrowser())
		{
			// Explicit platform gate: there is no loopback server on WebAssembly (no Blazor Hybrid).
			return;
		}

		var fallbacks = new List<(string Path, bool AllowFallback)>();
		using var server = await StartLoopbackServer(fallbacks);
		using var client = new HttpClient();

		using var file = await client.GetAsync(new Uri(server.AppBaseUri, "css/app.css"));
		using var page = await client.GetAsync(new Uri(server.AppBaseUri, "counter"));
		using var missing = await client.GetAsync(new Uri(server.AppBaseUri, "missing.js"));

		file.StatusCode.Should().Be(HttpStatusCode.OK);
		file.Content.Headers.ContentType?.MediaType.Should().Be("text/css");
		(await file.Content.ReadAsStringAsync()).Should().Be("body{}");

		page.StatusCode.Should().Be(HttpStatusCode.OK, "a page URL falls back to the host page for the Blazor router");
		(await page.Content.ReadAsStringAsync()).Should().Contain("id=\"app\"");

		missing.StatusCode.Should().Be(HttpStatusCode.NotFound);

		fallbacks.Should().Contain(("/counter", true)).And.Contain(("/missing.js", false));
	}

	[TestMethod]
	public async Task When_Loopback_Request_Has_Foreign_Host_Then_Not_Served()
	{
		if (OperatingSystem.IsBrowser())
		{
			// Explicit platform gate: there is no loopback server on WebAssembly (no Blazor Hybrid).
			return;
		}

		var requests = new List<(string Path, bool AllowFallback)>();
		using var server = await StartLoopbackServer(requests);
		using var client = new HttpClient();
		using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(server.AppBaseUri, "css/app.css"));
		request.Headers.Host = "attacker.example";

		using var response = await client.SendAsync(request);

		// A Host other than the loopback endpoint means DNS rebinding. HttpListener may refuse it before the server sees
		// it (its prefix is bound to 127.0.0.1), otherwise the server answers 403: either way nothing is served.
		response.IsSuccessStatusCode.Should().BeFalse();
		requests.Should().BeEmpty("the content must never be read for a foreign Host");
	}

	[TestMethod]
	public async Task When_Loopback_Request_Is_Not_Get_Then_Method_Not_Allowed()
	{
		if (OperatingSystem.IsBrowser())
		{
			// Explicit platform gate: there is no loopback server on WebAssembly (no Blazor Hybrid).
			return;
		}

		using var server = await StartLoopbackServer(new List<(string, bool)>());
		using var client = new HttpClient();

		using var body = new StringContent("x");
		using var response = await client.PostAsync(new Uri(server.AppBaseUri, "css/app.css"), body);

		response.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
	}

	private static async Task<LoopbackContentServer> StartLoopbackServer(List<(string Path, bool AllowFallback)> requests)
	{
		var server = new LoopbackContentServer(typeof(BlazorWebViewTests).Log());
		var origin = server.AppBaseUri;

		bool Responder(string requestUri, bool allowFallbackOnHostPage, out int statusCode, out string statusMessage, out Stream content, out IDictionary<string, string> headers)
		{
			var path = new Uri(requestUri).AbsolutePath;
			lock (requests)
			{
				requests.Add((path, allowFallbackOnHostPage));
			}

			(statusCode, statusMessage, var body, var contentType) = path switch
			{
				"/css/app.css" => (200, "OK", "body{}", "text/css"),
				_ when allowFallbackOnHostPage => (200, "OK", "<div id=\"app\"></div>", "text/html"),
				_ => (404, "Not found", "Not found", "text/plain"),
			};

			content = new MemoryStream(Encoding.UTF8.GetBytes(body));
			headers = new Dictionary<string, string> { ["Content-Type"] = contentType };
			return origin.IsBaseOf(new Uri(requestUri));
		}

		await server.StartAsync(new WebView2(), Responder, _ => false);
		return server;
	}
#endif
}
