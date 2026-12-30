#if !__ANDROID__
using System;
using System.IO;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;

namespace Uno.Toolkit.UI;

public partial class BlazorWebView
{
	// Static web assets are packaged next to the app: in the bundle's resources on iOS, in the output folder elsewhere.
	private partial IFileProvider CreatePlatformFileProvider(string contentRootDir)
	{
#if __IOS__
		var packageRoot = global::Foundation.NSBundle.MainBundle.ResourcePath ?? AppContext.BaseDirectory;
#else
		var packageRoot = AppContext.BaseDirectory;
#endif
		var root = Path.Combine(packageRoot, contentRootDir);
		if (!Directory.Exists(root))
		{
			_logger.LogError(
				"The BlazorWebView content root '{Root}' does not exist. The app project must use the Razor SDK so the static web assets are packaged with the app.",
				root);
			return new NullFileProvider();
		}

		return new PhysicalFileProvider(root);
	}
}
#endif
