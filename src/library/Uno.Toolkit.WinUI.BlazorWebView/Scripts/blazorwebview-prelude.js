// Uno Toolkit BlazorWebView bridge (prelude).
//
// Served in front of _framework/blazor.webview.js. blazor.webview.js is agnostic of the web view
// technology and talks to the host only through window.external.sendMessage/receiveMessage; this
// adapts those calls to the Uno WebView2 messaging channels:
//   - JS -> .NET: the same channels as Uno's documented postWebViewMessage() helper.
//   - .NET -> JS: the host calls window.__unoBlazorWebView.receive(message) via ExecuteScriptAsync.
//
// Every outgoing message is prefixed with a per-WebViewManager token that only content served by
// the host knows, so frames from other origins cannot inject Blazor IPC messages.
(function () {
	'use strict';

	if (window.__unoBlazorWebView) {
		return;
	}

	var token = '__UNO_BLAZOR_TOKEN__';
	var post;

	if (window.chrome && window.chrome.webview && typeof window.chrome.webview.postMessage === 'function') {
		// WebView2 (Windows)
		post = function (message) { window.chrome.webview.postMessage(message); };
	} else if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.unoWebView) {
		// WKWebView (iOS, Mac Catalyst, macOS) and WebKitGTK (Linux)
		post = function (message) { window.webkit.messageHandlers.unoWebView.postMessage(JSON.stringify(message)); };
	} else if (window.unoWebView && typeof window.unoWebView.postMessage === 'function') {
		// Android WebView
		post = function (message) { window.unoWebView.postMessage(JSON.stringify(message)); };
	} else {
		console.error('Uno BlazorWebView: no native message channel was found; Blazor cannot start.');
		post = function () { };
	}

	var callbacks = [];
	var pending = [];

	window.__unoBlazorWebView = {
		receive: function (message) {
			if (callbacks.length === 0) {
				pending.push(message);
				return;
			}

			for (var i = 0; i < callbacks.length; i++) {
				callbacks[i](message);
			}
		}
	};

	window.external = window.external || {};
	window.external.sendMessage = function (message) {
		post(token + message);
	};
	window.external.receiveMessage = function (callback) {
		callbacks.push(callback);

		var queued = pending;
		pending = [];
		for (var i = 0; i < queued.length; i++) {
			callback(queued[i]);
		}
	};
})();
