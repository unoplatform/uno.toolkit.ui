namespace Uno.Toolkit.RuntimeTests.Tests.TestPages;

public sealed partial class NavigationBarBoundCommandsPage : Page
{
	public static readonly DependencyProperty ItemProperty =
		DependencyProperty.Register(nameof(Item), typeof(TextBlock), typeof(NavigationBarBoundCommandsPage), new PropertyMetadata(null));

	public NavigationBarBoundCommandsPage()
	{
		this.InitializeComponent();
	}

	public TextBlock? Item
	{
		get => (TextBlock?)GetValue(ItemProperty);
		set => SetValue(ItemProperty, value);
	}
}
