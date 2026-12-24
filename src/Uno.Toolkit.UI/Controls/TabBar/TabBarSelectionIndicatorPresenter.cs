using System;
using System.Numerics;
using Uno.Disposables;
using Windows.Foundation;
using Uno.Extensions;

#if IS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media.Animation;
#else
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Markup;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.UI;
using Windows.UI.Xaml.Media.Animation;
#endif

namespace Uno.Toolkit.UI
{
	/// <summary>
	/// Displays the the selection indicator of a <see cref="TabBar"/> and animates it with any change in the selection.
	/// </summary>
	[TemplatePart(Name = TemplateParts.ContentPresenterName, Type = typeof(ContentPresenter))]
	[TemplatePart(Name = TemplateParts.RootName, Type = typeof(Grid))]
	public partial class TabBarSelectionIndicatorPresenter : ContentControl
	{
		public static class TemplateParts
		{
			public const string ContentPresenterName = "IndicatorPresenter";
			public const string RootName = "Root";
			public const string VerticalStoryboardName = "IndicatorTransitionVerticalStoryboard";
			public const string HorizontalStoryboardName = "IndicatorTransitionHorizontalStoryboard";
		}

		private ContentPresenter? _contentPresenter;
		private Grid? _root;
		private Storyboard? _verticalStoryboard;
		private Storyboard? _horizontalStoryboard;
		private bool _isTemplateApplied;
		private bool _isLoaded;

		private readonly SerialDisposable _indicatorSubscriptions = new SerialDisposable();
		private readonly SerialDisposable _ownerSubscriptions = new SerialDisposable();
		private (int Index, UIElement Container, TabBarItem Item)? _selection;
		private (Vector3 Panel, Vector3 Container, Vector3 Item, Vector3 Indicator, Thickness Padding, Vector2 BarSize)? _lastLayout;
		private Point? _lastItemPosition;

		/// <summary>
		/// Returns the view within the presenter being used as the selection indicator
		/// </summary>
		/// <returns></returns>
		public FrameworkElement? GetSelectionIndicator() => _contentPresenter as FrameworkElement;

		private bool _isSelectorPresent => TabBarSelectorBehavior.GetSelector(Owner) != null;

		public TabBarSelectionIndicatorPresenter()
		{
			DefaultStyleKey = typeof(TabBarSelectionIndicatorPresenter);
			TemplateSettings = new TabBarSelectionIndicatorPresenterTemplateSettings();
			Unloaded += OnUnloaded;
			Loaded += OnLoaded;
		}

		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			_isLoaded = true;

			if (IsReady)
			{
				SetupOwner();
				SetupIndicator();

				UpdateIndicator();
			}
		}

		private void OnUnloaded(object sender, RoutedEventArgs e)
		{
			_isLoaded = false;

			ResetOwner();
			ResetIndicator();
		}

		protected override void OnApplyTemplate()
		{
			ResetIndicator();

			base.OnApplyTemplate();

			_root = GetTemplateChild(TemplateParts.RootName) as Grid;
			_contentPresenter = GetTemplateChild(TemplateParts.ContentPresenterName) as ContentPresenter;
			_verticalStoryboard = GetTemplateChild(TemplateParts.VerticalStoryboardName) as Storyboard;
			_horizontalStoryboard = GetTemplateChild(TemplateParts.HorizontalStoryboardName) as Storyboard;

			_isTemplateApplied = true;

			if (IsReady)
			{
				SetupOwner();
				SetupIndicator();

				UpdateIndicator();
			}
		}

		private void SetupIndicator()
		{
			if (!IsReady || _indicatorSubscriptions.Disposable != null)
			{
				return;
			}

			if (_contentPresenter is { } selectionIndicator)
			{
				selectionIndicator.LayoutUpdated += OnIndicatorLayoutUpdated;
				_indicatorSubscriptions.Disposable = Disposable.Create(() => selectionIndicator.LayoutUpdated -= OnIndicatorLayoutUpdated);
			}
		}

		private void OnIndicatorLayoutUpdated(object? sender, object e)
		{
			// A sibling can move the selected tab without changing the size of the tab or the bar.
			UpdateIndicator();
		}

		private void OnPropertyChanged(DependencyPropertyChangedEventArgs args)
		{
			var property = args.Property;
			if (property == OwnerProperty)
			{
				_selection = null;
				SetupOwner(forceRewire: true);
				UpdateIndicator();
			}
		}

		private void ResetIndicator()
		{
			_selection = null;
			StopStoryboards();
			ResetPosition();
			_indicatorSubscriptions.Disposable = null;
		}

		private void ResetPosition()
		{
			_lastLayout = null;
			_lastItemPosition = null;
		}

		private void ResetOwner()
		{
			_ownerSubscriptions.Disposable = null;
		}

		private void SetupOwner(bool forceRewire = false)
		{
			if (!IsReady || (_ownerSubscriptions.Disposable != null && !forceRewire))
			{
				return;
			}

			var disposables = new CompositeDisposable();
			_ownerSubscriptions.Disposable = disposables;

			if (Owner is TabBar tabBar)
			{
				tabBar.RegisterDisposablePropertyChangedCallback(TabBar.OrientationProperty, OnTabBarOrientationChanged)
					.DisposeWith(disposables);

				tabBar.RegisterDisposablePropertyChangedCallback(SelectorExtensions.SelectionOffsetProperty, OnSelectionOffsetChanged)
					.DisposeWith(disposables);

				tabBar.SelectionChanged += OnTabBarSelectionChanged;
				Disposable
					.Create(() => tabBar.SelectionChanged -= OnTabBarSelectionChanged)
					.DisposeWith(disposables);

				tabBar.Items.VectorChanged += OnTabBarItemsChanged;
				Disposable
					.Create(() => tabBar.Items.VectorChanged -= OnTabBarItemsChanged)
					.DisposeWith(disposables);
			}
		}

		private void OnTabBarItemsChanged(Windows.Foundation.Collections.IObservableVector<object> sender, Windows.Foundation.Collections.IVectorChangedEventArgs @event)
		{
			_selection = null;
			UpdateIndicator();
		}

		private (int Index, UIElement Container, TabBarItem Item)? GetSelection(TabBar tabBar)
		{
			var index = tabBar.SelectedIndex;
			// ContainerFromIndex writes a new weak reference on Uno. Reuse the pair until
			// the selection changes or a template replaces the inner TabBarItem.
			if (_selection is { Item.IsLoaded: true } cached && cached.Index == index)
			{
				return cached;
			}

			// A generated container or its template child may only appear on a later layout.
			_selection = index >= 0 && index < tabBar.Items.Count &&
				tabBar.ContainerFromIndex(index) is UIElement container &&
				tabBar.GetInnerContainer(container) is TabBarItem item
					? (index, container, item)
					: null;
			return _selection;
		}

		private void UpdateIndicator()
		{
			if (!IsReady || Visibility != Visibility.Visible || _contentPresenter is not { } indicator)
			{
				return;
			}

			if ((Content ?? ContentTemplate) is null ||
				Owner is not { } tabBar ||
				GetSelection(tabBar) is not { Container: var container, Item: { Visibility: Visibility.Visible } item })
			{
				if (Opacity > 0)
				{
					Opacity = 0;
				}
				ResetPosition();
				return;
			}

			var size = new Size(item.ActualWidth, item.ActualHeight);
			if (TemplateSettings.IndicatorMaxSize != size)
			{
				TemplateSettings.IndicatorMaxSize = size;
			}

			if (indicator is not { ActualWidth: > 0, ActualHeight: > 0 })
			{
				return;
			}

			// LayoutUpdated also fires for unrelated changes. Avoid allocating a transform on
			// those passes, accounting for an ItemTemplate wrapping the tab in a ContentPresenter.
			var offset = indicator.ActualOffset;
			var layout = (tabBar.ItemsPanelRoot?.ActualOffset ?? default, container.ActualOffset,
				item.ActualOffset, offset, tabBar.Padding, tabBar.ActualSize);
			if (_lastLayout is { } previous && previous.Equals(layout))
			{
				return;
			}
			_lastLayout = layout;

			// The presenter may center the indicator on the cross axis. Account for its arranged
			// origin before applying the translation, including when the bar has uneven padding.
			var origin = item.TransformToVisual(_root ?? (UIElement)this).TransformPoint(default);
			var position = new Point(origin.X - offset.X, origin.Y - offset.Y);
			if (_lastItemPosition == position)
			{
				return;
			}

			_lastItemPosition = position;
			Opacity = 1;
			if (indicator.RenderTransform is CompositeTransform transform)
			{
				// The storyboard animates only the primary axis.
				if (tabBar.Orientation == Orientation.Horizontal)
				{
					transform.TranslateY = position.Y;
				}
				else
				{
					transform.TranslateX = position.X;
				}
			}

			UpdateSelectionIndicatorPosition(position);
		}

		private void OnTabBarOrientationChanged(DependencyObject sender, DependencyProperty dp)
		{
			if (Owner is { } tabBar)
			{
				StopStoryboards();
				ResetPosition();
				VisualStateManager.GoToState(this, tabBar.Orientation == Orientation.Vertical ? "Vertical" : "Horizontal", false);
			}
		}

		private void OnSelectionOffsetChanged(DependencyObject sender, DependencyProperty dp)
		{
			if (sender is TabBar tabBar
				&& GetSelectionIndicator() is { } selectionIndicator
				&& _isSelectorPresent
				&& IndicatorTransitionMode == IndicatorTransitionMode.Slide)
			{
				var templateSettings = TemplateSettings;

				var destinationPoint = tabBar.Orientation switch
				{
					Orientation.Horizontal => new Point(SelectorExtensions.GetSelectionOffset(tabBar), templateSettings.IndicatorTransitionFrom.Y),
					Orientation.Vertical => new Point(templateSettings.IndicatorTransitionFrom.X, SelectorExtensions.GetSelectionOffset(tabBar)),
					_ => throw new ArgumentOutOfRangeException(nameof(tabBar.Orientation))
				};

				UpdateSelectionIndicatorPosition(destinationPoint);
			}
		}

		private void OnTabBarSelectionChanged(TabBar sender, TabBarSelectionChangedEventArgs args)
		{
			_selection = null;
			UpdateIndicator();
		}

		private Storyboard? GetStoryboardForCurrentOrientation()
		{
			return Owner?.Orientation switch
			{
				Orientation.Horizontal => _horizontalStoryboard,
				Orientation.Vertical => _verticalStoryboard,
				_ => throw new ArgumentOutOfRangeException(nameof(Owner.Orientation))
			};
		}

		private void StopStoryboards()
		{
			_horizontalStoryboard?.Stop();
			_verticalStoryboard?.Stop();
		}

		private double TranslateOffset
		{
			get
			{
				if (GetSelectionIndicator() is not { RenderTransform: CompositeTransform transform }) return 0;
				{
					return Owner?.Orientation == Orientation.Horizontal ? transform.TranslateX : transform.TranslateY;
				}
			}
			set
			{
				if (GetSelectionIndicator() is not { RenderTransform: CompositeTransform transform }) return;
				if (Owner?.Orientation == Orientation.Horizontal)
				{
					transform.TranslateX = value;
				}
				else
				{
					transform.TranslateY = value;
				}
			}
		}

		private bool TryStopRunningAnimation(out Point animatedOffset)
		{
			animatedOffset = default;

			var storyboard = GetStoryboardForCurrentOrientation();

			if (storyboard != null && storyboard.GetCurrentState() != ClockState.Stopped)
			{
				// Pause and snapshot the current animated offset so subsequent animations start from the visible state.
				storyboard.Pause();
				var currentOffset = TranslateOffset;
				storyboard.Stop();
				TranslateOffset = currentOffset;

				animatedOffset = Owner?.Orientation == Orientation.Horizontal
					? TemplateSettings.IndicatorTransitionTo with { X = currentOffset }
					: TemplateSettings.IndicatorTransitionTo with { Y = currentOffset };

				return true;
			}

			return false;
		}

		private void UpdateSelectionIndicatorPosition(Point destination)
		{
			if (GetSelectionIndicator() is not { ActualWidth: > 0, ActualHeight: > 0 } ||
				GetStoryboardForCurrentOrientation() is not { } storyboard ||
				TemplateSettings is not { } templateSettings)
			{
				return;
			}

			TemplateSettings.IndicatorTransitionFrom = TryStopRunningAnimation(out var animatedOffset)
				? animatedOffset
				: TemplateSettings.IndicatorTransitionTo;
			templateSettings.IndicatorTransitionTo = destination;

			storyboard.BeginTime = TimeSpan.FromMilliseconds(0);

			storyboard.Begin();
			if (IndicatorTransitionMode == IndicatorTransitionMode.Snap)
			{
				storyboard.SkipToFill();
			}
		}

		private bool IsReady => _isLoaded && _isTemplateApplied;
	}
}
