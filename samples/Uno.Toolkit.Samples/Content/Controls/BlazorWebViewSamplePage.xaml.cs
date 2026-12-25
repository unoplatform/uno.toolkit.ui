using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Uno.Toolkit.Samples.Blazor;
using Uno.Toolkit.UI;

namespace Uno.Toolkit.Samples.Content.Controls;

[SamplePage(SampleCategory.Controls, nameof(BlazorWebView), SourceSdk.UnoToolkit,
	Description = "Hosts Razor components (Blazor Hybrid) in the app, sharing services with native UI.",
	SupportedDesigns = new[] { Design.Agnostic })]
public sealed partial class BlazorWebViewSamplePage : Page
{
	// Services shared by the native page and the Razor components. A real app would register these with its host.
	private static readonly Lazy<IServiceProvider> s_services = new(() => new ServiceCollection()
		.AddUnoBlazorWebView()
		.AddSingleton<BlazorSampleState>()
		.BuildServiceProvider());

	private readonly BlazorSampleState _state = s_services.Value.GetRequiredService<BlazorSampleState>();
	private BlazorWebView? _blazorView;
	private TextBlock? _countText;

	public BlazorWebViewSamplePage()
	{
		this.InitializeComponent();

		Loaded += OnLoaded;
		Unloaded += (_, _) => _state.Changed -= OnStateChanged;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (_blazorView is null)
		{
			_blazorView = SamplePageLayout.GetSampleChild<BlazorWebView>(Design.Agnostic, "BlazorView");
			_blazorView.Services = s_services.Value;
			_countText = SamplePageLayout.GetSampleChild<TextBlock>(Design.Agnostic, "CountText");

			SamplePageLayout.GetSampleChild<Button>(Design.Agnostic, "IncrementButton").Click += (_, _) => _state.Increment("XAML");
			SamplePageLayout.GetSampleChild<Button>(Design.Agnostic, "HostInfoButton").Click += OnOpenHostInfoClick;
		}

		_state.Changed += OnStateChanged;
		UpdateCount();
	}

	private void OnStateChanged() => DispatcherQueue.TryEnqueue(UpdateCount);

	private void UpdateCount()
	{
		if (_countText is { } countText)
		{
			countText.Text = _state.LastChangedBy is { } source
				? $"Count: {_state.Count} (last change: {source})"
				: $"Count: {_state.Count}";
		}
	}

	private async void OnOpenHostInfoClick(object sender, RoutedEventArgs e)
	{
		try
		{
			// Native UI driving Blazor navigation through the components' scoped services.
			if (_blazorView is { } blazorView)
			{
				await blazorView.TryDispatchAsync(services => services.GetRequiredService<NavigationManager>().NavigateTo("info"));
			}
		}
		catch (InvalidOperationException ex)
		{
			// NavigationManager is missing or not initialized yet.
			System.Diagnostics.Debug.WriteLine($"Failed to navigate the BlazorWebView: {ex}");
		}
	}
}
