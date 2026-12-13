using System;
using System.IO;
using System.Linq;
using System.Collections;
using Android.Content.Res;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace Uno.Toolkit.UI;

/// <summary>
/// An <see cref="IFileProvider"/> over the APK's assets, rooted at <c>contentRootDir</c>. Ported from
/// .NET MAUI's <c>AndroidMauiAssetFileProvider</c>.
/// </summary>
internal sealed class AndroidAssetFileProvider : IFileProvider
{
	private readonly AssetManager _assets;
	private readonly string _contentRootDir;

	public AndroidAssetFileProvider(AssetManager? assets, string contentRootDir)
	{
		_assets = assets ?? throw new ArgumentNullException(nameof(assets));
		_contentRootDir = contentRootDir.Trim('/');
	}

	public IDirectoryContents GetDirectoryContents(string subpath) => NotFoundDirectoryContents.Singleton;

	public IFileInfo GetFileInfo(string subpath)
	{
		var relative = subpath.Replace('\\', '/').TrimStart('/');
		if (relative.Split('/').Any(segment => segment == ".."))
		{
			return new NotFoundFileInfo(subpath);
		}

		var path = string.IsNullOrEmpty(_contentRootDir) ? relative : $"{_contentRootDir}/{relative}";
		return new AssetFileInfo(_assets, path);
	}

	public IChangeToken Watch(string filter) => NullChangeToken.Singleton;

	private sealed class AssetFileInfo : IFileInfo
	{
		private readonly AssetManager _assets;
		private readonly string _path;
		private readonly Lazy<bool> _exists;

		public AssetFileInfo(AssetManager assets, string path)
		{
			_assets = assets;
			_path = path;
			Name = System.IO.Path.GetFileName(path);
			_exists = new Lazy<bool>(() =>
			{
				try
				{
					using var stream = _assets.Open(_path);
					return true;
				}
				catch (Java.IO.IOException)
				{
					// AssetManager.Open throws FileNotFoundException (a Java IOException) for a missing asset.
					return false;
				}
			});
		}

		public bool Exists => _exists.Value;

		// The asset stream is not seekable and BlazorWebView never asks for the length.
		public long Length => -1;

		public string? PhysicalPath => null;

		public string Name { get; }

		public DateTimeOffset LastModified => DateTimeOffset.FromUnixTimeSeconds(0);

		public bool IsDirectory => false;

		public Stream CreateReadStream() => _assets.Open(_path);
	}
}
