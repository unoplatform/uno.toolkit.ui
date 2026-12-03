using Microsoft.Extensions.FileProviders;

namespace Uno.Toolkit.UI;

public partial class BlazorWebView
{
	// Static web assets are packaged as APK assets under the content root.
	private partial IFileProvider CreatePlatformFileProvider(string contentRootDir)
		=> new AndroidAssetFileProvider(global::Android.App.Application.Context.Assets, contentRootDir);
}
