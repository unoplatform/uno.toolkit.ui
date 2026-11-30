using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.Samples.RuntimeTesting;

namespace Uno.Toolkit.Samples;

public partial class App : Application
{
	private Shell _shell;
	private static App? _instance;

	// Application.Current belongs to the wrapper when this app runs in a secondary ALC.
	public static App Instance => _instance ?? throw new InvalidOperationException("The sample application has not been initialized.");

	public App()
	{
		_instance = this;
		SamplePageLayout.ActiveDesign = Design.Material;
		this.InitializeComponent();

		MaterialThemeVersion.Apply(Resources);
		Shell.VariantSwitch = new(
			"Material v3",
			() => MaterialThemeVersion.IsExpressive,
			isExpressive =>
			{
				MaterialThemeVersion.IsExpressive = isExpressive;
				MaterialThemeVersion.Apply(Resources);
				// Deferred: the toggle raising this is part of the shell being replaced.
				MainWindow?.DispatcherQueue.TryEnqueue(RebuildShell);
			});
	}

	public Window? MainWindow { get; private set; }

	protected override void OnLaunched(LaunchActivatedEventArgs e)
	{
		MainWindow = new Window();
#if DEBUG
		// Registers the window for hot reload; Hot Design (UseStudio) has no Uno 7 build yet.
		MainWindow.EnableHotReload();
#endif

		if (TryStartRuntimeTests(e))
		{
			return;
		}

		if (MainWindow.Content is null)
		{
			var loadable = new ManualLoadable { IsExecuting = true };
			var splash = new ExtendedSplashScreen
			{
				Window = MainWindow,
				Source = loadable
			};
			MainWindow.Content = splash;
			MainWindow.Activate();

			// Finish launch synchronously so a hosted app cannot resume after it is unloaded.
			splash.Content = _shell = BuildShell();
			loadable.IsExecuting = false;
		}
	}

	/// <summary>
	/// Rebuilds the shell so every element re-resolves its implicit style against the current theme,
	/// keeping the open sample. The light/dark choice lives on the splash screen root and is kept as is.
	/// </summary>
	private void RebuildShell()
	{
		if (MainWindow?.Content is not ExtendedSplashScreen splash)
		{
			return;
		}

		var openSample = _shell?.NavigationView.Content?.GetType();
		splash.Content = _shell = BuildShell();

		if (GetSamples().FirstOrDefault(sample => sample.ViewType == openSample) is { } sample)
		{
			ShellNavigateTo(sample, trySynchronizeCurrentItem: true);
		}
	}

	private bool TryStartRuntimeTests(LaunchActivatedEventArgs args)
	{
		var isRuntimeTestMode = RuntimeTestModeDetector.IsRuntimeTestMode(
			args?.Arguments,
			Environment.GetCommandLineArgs());

		if (!isRuntimeTestMode)
		{
			return false;
		}

		MainWindow.Content = new RuntimeTestRunner();
		MainWindow.Activate();
		return true;
	}

		private class ManualLoadable : ILoadable
		{
			private bool isExecuting;

			public bool IsExecuting
			{
				get => isExecuting;
				set
				{
					isExecuting = value;
					IsExecutingChanged?.Invoke(this, EventArgs.Empty);
				}
			}

			public event EventHandler IsExecutingChanged;
		}

	public static void InitializeLogging()
	{
#if DEBUG
		var factory = LoggerFactory.Create(builder =>
		{
#if __WASM__
			builder.AddProvider(new global::Uno.Extensions.Logging.WebAssembly.WebAssemblyConsoleLoggerProvider());
#elif __IOS__
			builder.AddProvider(new global::Uno.Extensions.Logging.OSLogLoggerProvider());
#else
			builder.AddConsole();
#endif

			builder.SetMinimumLevel(LogLevel.Information);

			builder.AddFilter("Uno", LogLevel.Warning);
			builder.AddFilter("Uno.UI.RuntimeTests", LogLevel.Trace);
			builder.AddFilter("Uno.UI.RemoteControl", LogLevel.Trace);
			builder.AddFilter("Windows", LogLevel.Warning);
			builder.AddFilter("Microsoft", LogLevel.Warning);
		});

		global::Uno.Extensions.LogExtensionPoint.AmbientLoggerFactory = factory;

#if HAS_UNO
		global::Uno.UI.Adapter.Microsoft.Extensions.Logging.LoggingAdapter.Initialize();
#endif
#endif
	}

}
