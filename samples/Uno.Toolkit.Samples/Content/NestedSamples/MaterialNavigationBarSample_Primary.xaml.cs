namespace Uno.Toolkit.Samples.Content.NestedSamples
{
	public sealed partial class MaterialNavigationBarSample_Primary : Page
	{
		public MaterialNavigationBarSample_Primary()
		{
			this.InitializeComponent();
		}


		private void NavigateBack(object sender, RoutedEventArgs e) => Shell.GetForCurrentView().BackNavigateFromNestedSample();
	}
}
