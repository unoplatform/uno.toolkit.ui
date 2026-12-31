using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uno.Disposables;
using Windows.Foundation.Collections;

#if IS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
#else
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
#endif

namespace Uno.Toolkit.UI
{
	public partial class NavigationBarPresenter : Control, INavigationBarPresenter
	{
		private const string XamlNavigationBarCommandBar = "XamlNavigationBarCommandBar";

		private CommandBar? _commandBar;
		private WeakReference<NavigationBar?>? _weakNavBar;
		private SerialDisposable _navBarCommandsChangedHandler = new SerialDisposable();
		private SerialDisposable _MainCommandClickedHandler = new SerialDisposable();

		public NavigationBarPresenter()
		{
			DefaultStyleKey = typeof(NavigationBarPresenter);
		}

		public void SetOwner(NavigationBar? owner)
		{
			if (GetNavBar() == owner)
			{
				return;
			}

			_weakNavBar = new WeakReference<NavigationBar?>(owner);

			SetBindings();
			RegisterEvents();
		}

		internal void ReleaseOwner()
		{
			UnregisterEvents();
			ReleaseCommands();

			_weakNavBar = null;
		}

		protected override void OnApplyTemplate()
		{
			base.OnApplyTemplate();

			InitializeCommandBar();
		}

		private void InitializeCommandBar()
		{
			UnregisterEvents();
			ReleaseCommands();

			_commandBar = GetTemplateChild(XamlNavigationBarCommandBar) as CommandBar;
			SetBindings();

			RegisterEvents();
		}

		/// <summary>
		/// Takes the commands of the NavigationBar out of the current CommandBar, so that another one can show them.
		/// </summary>
		private void ReleaseCommands()
		{
			if (_commandBar != null
				&& GetNavBar() is { } navigationBar)
			{
#if HAS_UNO
				// Temporary workaround, remove once the minimum Uno has the fix: Uno's ItemsControl sets a null DataContext on every
				// item it lets go of, and the overflow menu also clears its Style. Removing one command makes the CommandBar let go
				// of all of them, so read them all before the first removal, and put them back afterwards.
				var savedValues = navigationBar.PrimaryCommands
					.Concat(navigationBar.SecondaryCommands)
					.OfType<FrameworkElement>()
					.Select(x => (Command: x, DataContext: x.ReadLocalValue(FrameworkElement.DataContextProperty), Style: GetOwnStyle(x)))
					.ToArray();
#endif

				foreach (var command in navigationBar.PrimaryCommands)
				{
					_commandBar.PrimaryCommands.Remove(command);
				}

				foreach (var command in navigationBar.SecondaryCommands)
				{
					_commandBar.SecondaryCommands.Remove(command);
				}

#if HAS_UNO
				foreach (var (command, dataContext, style) in savedValues)
				{
					if (style != null && command.Style != style)
					{
						command.Style = style;
					}

					// Nothing to put back when Uno left it alone. Setting it anyway could replace a binding.
					if (ReferenceEquals(command.ReadLocalValue(FrameworkElement.DataContextProperty), dataContext))
					{
						continue;
					}

					// Uno keeps a binding when a value is set, but not when it is cleared.
					if (dataContext != DependencyProperty.UnsetValue)
					{
						command.DataContext = dataContext;
					}
					else if (command.GetBindingExpression(FrameworkElement.DataContextProperty) is null)
					{
						command.ClearValue(FrameworkElement.DataContextProperty);
					}
				}

				// Not the style that the overflow menu gives to the commands without one: it belongs to the old template.
				static Style? GetOwnStyle(FrameworkElement command)
					=> command.ReadLocalValue(FrameworkElement.StyleProperty) is Style style
						&& style != ItemsControl.ItemsControlFromItemContainer(command)?.ItemContainerStyle
						? style
						: null;
#endif
			}
		}

		private void SetBindings()
		{
			var navigationBar = GetNavBar(); 
			if (_commandBar != null
				&& navigationBar != null)
			{
				void setBinding(UIElement target, object source, DependencyProperty property, string path, BindingMode mode = BindingMode.TwoWay, IValueConverter? converter = null)
				{
					var binding = new Binding
					{
						Path = new PropertyPath(path),
						Source = source,
						Mode = mode,
						Converter = converter,
					};

					BindingOperations.SetBinding(target, property, binding);
				}

				foreach (var command in navigationBar.PrimaryCommands)
				{
					_commandBar.PrimaryCommands.Add(command);
				}

				foreach (var command in navigationBar.SecondaryCommands)
				{
					_commandBar.SecondaryCommands.Add(command);
				}

				setBinding(_commandBar, navigationBar, CommandBar.IsStickyProperty, nameof(navigationBar.IsSticky));
				setBinding(_commandBar, navigationBar, CommandBar.IsOpenProperty, nameof(navigationBar.IsOpen));
				setBinding(_commandBar, navigationBar, CommandBar.LightDismissOverlayModeProperty, nameof(navigationBar.LightDismissOverlayMode));
				setBinding(_commandBar, navigationBar, CommandBar.IsDynamicOverflowEnabledProperty, nameof(navigationBar.IsDynamicOverflowEnabled));
				setBinding(_commandBar, navigationBar, CommandBar.ForegroundProperty, nameof(navigationBar.Foreground));
				setBinding(_commandBar, navigationBar, CommandBar.BackgroundProperty, nameof(navigationBar.Background));
				setBinding(_commandBar, navigationBar, CommandBar.BorderThicknessProperty, nameof(navigationBar.BorderThickness));
				setBinding(_commandBar, navigationBar, CommandBar.PaddingProperty, nameof(navigationBar.Padding));
				setBinding(_commandBar, navigationBar, CommandBar.HorizontalAlignmentProperty, nameof(navigationBar.HorizontalAlignment));
				setBinding(_commandBar, navigationBar, CommandBar.HorizontalContentAlignmentProperty, nameof(navigationBar.HorizontalContentAlignment));
				setBinding(_commandBar, navigationBar, CommandBar.VerticalAlignmentProperty, nameof(navigationBar.VerticalAlignment));
				setBinding(_commandBar, navigationBar, CommandBar.VerticalContentAlignmentProperty, nameof(navigationBar.VerticalContentAlignment));
				setBinding(_commandBar, navigationBar, CommandBar.FontFamilyProperty, nameof(navigationBar.FontFamily));
				setBinding(_commandBar, navigationBar, CommandBar.FontSizeProperty, nameof(navigationBar.FontSize));
				setBinding(_commandBar, navigationBar, CommandBar.WidthProperty, nameof(navigationBar.Width));
				setBinding(_commandBar, navigationBar, CommandBar.UseSystemFocusVisualsProperty, nameof(navigationBar.UseSystemFocusVisuals));
				setBinding(_commandBar, navigationBar, CommandBarExtensions.MainCommandProperty, nameof(navigationBar.MainCommand));
				setBinding(_commandBar, navigationBar, CommandBar.ClosedDisplayModeProperty, nameof(navigationBar.ClosedDisplayMode), BindingMode.OneWay, CommandBarEnumConverter.Instance);
				setBinding(_commandBar, navigationBar, CommandBar.DefaultLabelPositionProperty, nameof(navigationBar.DefaultLabelPosition), BindingMode.OneWay, CommandBarEnumConverter.Instance);
				setBinding(_commandBar, navigationBar, CommandBar.OverflowButtonVisibilityProperty, nameof(navigationBar.OverflowButtonVisibility), BindingMode.OneWay, CommandBarEnumConverter.Instance);

				var MainCommand = CommandBarExtensions.GetMainCommand(_commandBar);
				if (MainCommand != null)
				{
					setBinding(MainCommand, navigationBar, AppBarButton.StyleProperty, nameof(navigationBar.MainCommandStyle));
				}
			}
		}


		/// <summary>
		/// Maps the NavigationBar enums onto their <see cref="CommandBar"/> counterparts, which a binding can't convert on its own.
		/// </summary>
		private sealed class CommandBarEnumConverter : IValueConverter
		{
			public static CommandBarEnumConverter Instance { get; } = new();

			public object Convert(object value, Type targetType, object parameter, string language) => value switch
			{
				NavigationBarClosedDisplayMode mode => mode switch
				{
					NavigationBarClosedDisplayMode.Compact => AppBarClosedDisplayMode.Compact,
					NavigationBarClosedDisplayMode.Minimal => AppBarClosedDisplayMode.Minimal,
					NavigationBarClosedDisplayMode.Hidden => AppBarClosedDisplayMode.Hidden,
					_ => DependencyProperty.UnsetValue,
				},
				NavigationBarDefaultLabelPosition position => position switch
				{
					NavigationBarDefaultLabelPosition.Bottom => CommandBarDefaultLabelPosition.Bottom,
					NavigationBarDefaultLabelPosition.Right => CommandBarDefaultLabelPosition.Right,
					NavigationBarDefaultLabelPosition.Collapsed => CommandBarDefaultLabelPosition.Collapsed,
					_ => DependencyProperty.UnsetValue,
				},
				NavigationBarOverflowButtonVisibility visibility => visibility switch
				{
					NavigationBarOverflowButtonVisibility.Auto => CommandBarOverflowButtonVisibility.Auto,
					NavigationBarOverflowButtonVisibility.Visible => CommandBarOverflowButtonVisibility.Visible,
					NavigationBarOverflowButtonVisibility.Collapsed => CommandBarOverflowButtonVisibility.Collapsed,
					_ => DependencyProperty.UnsetValue,
				},
				_ => DependencyProperty.UnsetValue,
			};

			public object ConvertBack(object value, Type targetType, object parameter, string language)
				=> throw new NotSupportedException();
		}

		private void OnCommandBarMainCommandClicked(object sender, RoutedEventArgs e)
		{
			GetNavBar()?.TryPerformMainCommand();
		}

		private void RegisterEvents()
		{
			var navigationBar = GetNavBar();
			if (navigationBar != null)
			{
				UnregisterEvents();

				var disposables = new CompositeDisposable(2);
				navigationBar.PrimaryCommands.VectorChanged += OnNavBarPrimaryCommandsChanged;
				navigationBar.SecondaryCommands.VectorChanged += OnNavBarSecondaryCommandsChanged;

				disposables.Add(() => navigationBar.PrimaryCommands.VectorChanged -= OnNavBarPrimaryCommandsChanged);
				disposables.Add(() => navigationBar.SecondaryCommands.VectorChanged -= OnNavBarSecondaryCommandsChanged);

				_navBarCommandsChangedHandler.Disposable = disposables;
			}

			
			var commandBarMainCommand = CommandBarExtensions.GetMainCommand(_commandBar);
			if (commandBarMainCommand != null)
			{
				commandBarMainCommand.Click += OnCommandBarMainCommandClicked;
				_MainCommandClickedHandler.Disposable = Disposable.Create(() => commandBarMainCommand.Click -= OnCommandBarMainCommandClicked);
			}

			if (_commandBar != null)
			{
				_commandBar.Opened += OnCommandBarOpened;
				_commandBar.Opening += OnCommandBarOpening;
				_commandBar.Closed += OnCommandBarClosed;
				_commandBar.Closing += OnCommandBarClosing;
				_commandBar.DynamicOverflowItemsChanging += OnCommandBarDynamicOverflowItemsChanging;
			}
		}

		private void OnCommandBarDynamicOverflowItemsChanging(CommandBar sender, DynamicOverflowItemsChangingEventArgs args)
		{
			GetNavBar()?.RaiseDynamicOverflowItemsChanging(args);
		}

		private void OnCommandBarClosing(object? sender, object e)
		{
			GetNavBar()?.RaiseClosingEvent(e);
		}

		private void OnCommandBarClosed(object? sender, object e)
		{
			GetNavBar()?.RaiseClosedEvent(e);
		}

		private void OnCommandBarOpening(object? sender, object e)
		{
			GetNavBar()?.RaiseOpeningEvent(e);
		}

		private void OnCommandBarOpened(object? sender, object e)
		{
			GetNavBar()?.RaiseOpenedEvent(e);
		}

		private void UnregisterEvents()
		{
			if (GetNavBar() != null)
			{
				_navBarCommandsChangedHandler.Disposable = null;
			}

			if (CommandBarExtensions.GetMainCommand(_commandBar) != null)
			{
				_MainCommandClickedHandler.Disposable = null;
			}
		}

		private NavigationBar? GetNavBar()
		{
			if (_weakNavBar == null)
			{
				return null;
			}

			NavigationBar? targetNavBar = null;
			if (_weakNavBar.TryGetTarget(out targetNavBar))
			{
				return targetNavBar;
			}

			return null;
		}

		private void OnNavBarPrimaryCommandsChanged(IObservableVector<ICommandBarElement> sender, IVectorChangedEventArgs args)
			=> OnCommandsChanged(sender, args, CommandBar.PrimaryCommandsProperty);

		private void OnNavBarSecondaryCommandsChanged(IObservableVector<ICommandBarElement> sender, IVectorChangedEventArgs args) 
			=> OnCommandsChanged(sender, args, CommandBar.SecondaryCommandsProperty);

		private void OnCommandsChanged(IObservableVector<ICommandBarElement> sender, IVectorChangedEventArgs args, DependencyProperty prop)
		{
			if (_commandBar == null) return;
			var change = args.CollectionChange;
			var changeIndex = args.Index;
			if (_commandBar.GetValue(prop) is not IObservableVector<ICommandBarElement> commands) return;
			if (change == CollectionChange.Reset)
			{
				commands.Clear();
			}
			else if (change == CollectionChange.ItemInserted)
			{
				var element = sender[(int)changeIndex];
				if (element != null)
				{
					commands.Insert((int)changeIndex, element);
				}
			}
			else if (change == CollectionChange.ItemChanged)
			{
				if (changeIndex < commands.Count)
				{
					var element = sender[(int)changeIndex];
					if (element != null)
					{
						commands[(int)changeIndex] = element;
					}
				}
			}
			else if (change == CollectionChange.ItemRemoved)
			{
				if (changeIndex < commands.Count)
				{
					commands.RemoveAt((int)changeIndex);
				}
			}
		}
	}
}
