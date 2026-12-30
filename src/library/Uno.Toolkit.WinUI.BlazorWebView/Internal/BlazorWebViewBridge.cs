using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Uno.Toolkit.UI;

/// <summary>
/// The JavaScript side of the bridge between <c>blazor.webview.js</c> and Uno's <c>WebView2</c>.
/// </summary>
/// <remarks>
/// Uno's <c>CoreWebView2</c> implements neither <c>AddScriptToExecuteOnDocumentCreatedAsync</c> nor
/// <c>PostWebMessageAsString</c>, so the bridge is served around <c>_framework/blazor.webview.js</c> itself: a prelude
/// that maps <c>window.external</c> onto Uno's message channels, and an epilogue that starts Blazor for host pages
/// using <c>autostart="false"</c> (as .NET MAUI host pages do).
/// </remarks>
internal static class BlazorWebViewBridge
{
	/// <summary>The script the bridge wraps, relative to the app origin.</summary>
	public const string ScriptPath = "_framework/blazor.webview.js";

	// Replaced in the prelude by the per-instance message token.
	private const string TokenPlaceholder = "__UNO_BLAZOR_TOKEN__";
	private const string TokenPrefix = "__unobwv:";
	private const string PreludeResource = "Uno.Toolkit.UI.BlazorWebView.Scripts.prelude.js";
	private const string EpilogueResource = "Uno.Toolkit.UI.BlazorWebView.Scripts.epilogue.js";

	private static readonly Lazy<string> s_prelude = new(() => ReadScript(PreludeResource));
	private static readonly Lazy<string> s_epilogue = new(() => ReadScript(EpilogueResource));

	/// <summary>
	/// Creates the prefix of the messages a page sends to one manager. Only the script served by that manager knows it,
	/// so frames from other origins cannot inject Blazor messages.
	/// </summary>
	public static string CreateMessageToken() => $"{TokenPrefix}{Convert.ToHexString(RandomNumberGenerator.GetBytes(16))}:";

	/// <summary>
	/// Whether <paramref name="requestUri"/> is <see cref="ScriptPath"/> within <paramref name="appBaseUri"/>.
	/// </summary>
	public static bool IsBridgedScript(Uri appBaseUri, string requestUri)
		=> Uri.TryCreate(requestUri, UriKind.Absolute, out var uri)
			&& appBaseUri.IsBaseOf(uri)
			&& string.Equals(appBaseUri.MakeRelativeUri(uri).OriginalString, ScriptPath, StringComparison.OrdinalIgnoreCase);

	/// <summary>
	/// Returns the response headers of <see cref="ScriptPath"/>, which carries the message token.
	/// </summary>
	/// <remarks>
	/// Classic scripts load across origins without CORS, so a frame from another origin could otherwise load the script,
	/// learn the token and send Blazor messages through the web view's message channel, which does not tell frames
	/// apart. <c>Cross-Origin-Resource-Policy</c> makes the web view refuse the script to any other origin.
	/// </remarks>
	public static IDictionary<string, string> WithBridgedScriptHeaders(IDictionary<string, string> headers)
		=> new Dictionary<string, string>(headers, StringComparer.OrdinalIgnoreCase)
		{
			["Cross-Origin-Resource-Policy"] = "same-origin",
		};

	/// <summary>
	/// Returns <paramref name="original"/> (which is disposed) wrapped between the bridge prelude and epilogue.
	/// </summary>
	public static Stream Wrap(Stream original, string messageToken)
	{
		var result = new MemoryStream();
		using (var writer = new StreamWriter(result, new UTF8Encoding(false), leaveOpen: true))
		{
			writer.Write(s_prelude.Value.Replace(TokenPlaceholder, messageToken, StringComparison.Ordinal));
			writer.Write('\n');
			writer.Flush();

			using (original)
			{
				original.CopyTo(result);
			}

			writer.Write('\n');
			writer.Write(s_epilogue.Value);
		}

		result.Position = 0;
		return result;
	}

	private static string ReadScript(string resourceName)
	{
		using var stream = typeof(BlazorWebViewBridge).Assembly.GetManifestResourceStream(resourceName)
			?? throw new InvalidOperationException($"Missing embedded resource '{resourceName}'.");
		using var reader = new StreamReader(stream);
		return reader.ReadToEnd();
	}
}
