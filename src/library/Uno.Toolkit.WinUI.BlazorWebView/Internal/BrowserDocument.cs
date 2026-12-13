using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.JavaScript;

namespace Uno.Toolkit.UI;

/// <summary>
/// Reads the document hosting the Uno app on WebAssembly.
/// </summary>
internal static class BrowserDocument
{
	/// <summary>
	/// Gets the base URI of the document hosting the Uno app.
	/// </summary>
	/// <param name="baseUri">The document's base URI, used to resolve relative addresses.</param>
	/// <returns><c>false</c> when the app runs inside a frame, or outside a browser.</returns>
	public static bool TryGetTopLevelBaseUri([NotNullWhen(true)] out Uri? baseUri)
	{
		baseUri = null;
		if (!OperatingSystem.IsBrowser())
		{
			return false;
		}

		var window = JSHost.GlobalThis;
		if (window.GetPropertyAsJSObject("frameElement") is not null)
		{
			return false;
		}

		var documentBase = window.GetPropertyAsJSObject("document")?.GetPropertyAsString("baseURI");
		if (!Uri.TryCreate(documentBase, UriKind.Absolute, out var uri))
		{
			return false;
		}

		baseUri = uri;
		return true;
	}
}
