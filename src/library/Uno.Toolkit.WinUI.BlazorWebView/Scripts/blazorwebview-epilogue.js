
// Uno Toolkit BlazorWebView bridge (epilogue).
//
// Host pages written for .NET MAUI load blazor.webview.js with autostart="false" and rely on the
// platform to call Blazor.start(). Do the same here once the document is parsed, unless the page
// opts out with data-manual-start to call Blazor.start() itself.
(function () {
	'use strict';

	var script = document.currentScript;
	if (!script || script.getAttribute('autostart') !== 'false' || script.hasAttribute('data-manual-start')) {
		return;
	}

	var start = function () {
		if (window.__unoBlazorWebViewStarted) {
			return;
		}

		window.__unoBlazorWebViewStarted = true;
		Promise.resolve()
			.then(function () { return window.Blazor.start(); })
			.catch(function (err) { console.error('Uno BlazorWebView: Blazor.start() failed', err); });
	};

	if (document.readyState === 'loading') {
		document.addEventListener('DOMContentLoaded', start);
	} else {
		start();
	}
})();
