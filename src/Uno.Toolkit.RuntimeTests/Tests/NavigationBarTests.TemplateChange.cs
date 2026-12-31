using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Uno.Toolkit.RuntimeTests.Helpers;
using Uno.Toolkit.RuntimeTests.Tests.TestPages;
using Uno.Toolkit.UI;
using Uno.UI.RuntimeTests;

namespace Uno.Toolkit.RuntimeTests.Tests;

/// <summary>
/// Guards that a new template takes the commands over from the CommandBar of the previous one. An element can't have
/// two parents, so a command that the old CommandBar still has can't be shown by the new one.
/// </summary>
public partial class NavigationBarTests
{
	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public async Task When_Template_Changes_Commands_Move_To_The_New_CommandBar(bool changePresenterTemplate)
	{
		var primary = new AppBarButton { Label = "Primary", Icon = new SymbolIcon(Symbol.Add) };
		var secondary = new AppBarButton { Label = "Secondary" };
		var navigationBar = new NavigationBar { Content = "Title", PrimaryCommands = { primary }, SecondaryCommands = { secondary } };
		await UnitTestUIContentHelperEx.SetContentAndWait(navigationBar);
		var oldCommandBar = GetCommandBar(navigationBar);

		await ReapplyTemplate(changePresenterTemplate ? navigationBar.GetFirstDescendant<NavigationBarPresenter>()! : navigationBar);

		AssertCommandsMoved(oldCommandBar, GetCommandBar(navigationBar), primary, secondary);
	}

	[TestMethod]
	public async Task When_Command_Added_After_Template_Change()
	{
		var navigationBar = new NavigationBar { Content = "Title" };
		await UnitTestUIContentHelperEx.SetContentAndWait(navigationBar);
		var oldCommandBar = GetCommandBar(navigationBar);

		await ReapplyTemplate(navigationBar);
		var primary = new AppBarButton { Label = "Primary", Icon = new SymbolIcon(Symbol.Add) };
		var secondary = new AppBarButton { Label = "Secondary" };
		navigationBar.PrimaryCommands.Add(primary);
		navigationBar.SecondaryCommands.Add(secondary);
		await UnitTestUIContentHelperEx.WaitForIdle();

		AssertCommandsMoved(oldCommandBar, GetCommandBar(navigationBar), primary, secondary);
	}

	[TestMethod]
	[DataRow("Inherited", "page", "other page")]
	[DataRow("Local", "own", "own")]
	[DataRow("BoundToInherited", "4", "10")] // the length of "page" and "other page"
	[DataRow("BoundToSource", "source", "other source")]
	public async Task When_Template_Changes_Commands_Keep_Their_DataContext(string kind, string expected, string expectedAfterChange)
	{
		var source = new TextBlock { Text = "source" };
		var primary = SetDataContext(CreateBoundCommand());
		var text = CreateBoundText();
		var container = SetDataContext(new AppBarElementContainer { Content = text });
		var secondary = SetDataContext(CreateBoundCommand());
		var navigationBar = new NavigationBar
		{
			Content = "Title",
			DataContext = "page",
			PrimaryCommands = { primary, container },
			SecondaryCommands = { secondary },
		};
		await UnitTestUIContentHelperEx.SetContentAndWait(navigationBar);
		await OpenOverflowMenu();
		AssertValues(expected, "before the template change");

		await ReapplyTemplate(navigationBar);
		await OpenOverflowMenu();
		AssertValues(expected, "after the template change");

		navigationBar.DataContext = "other page";
		source.Text = "other source";
		await UnitTestUIContentHelperEx.WaitForIdle();
		AssertValues(expectedAfterChange, "after the DataContext changed");

		T SetDataContext<T>(T command) where T : FrameworkElement
		{
			switch (kind)
			{
				case "Local":
					command.DataContext = "own";
					break;
				case "BoundToInherited":
					command.SetBinding(FrameworkElement.DataContextProperty, new Binding { Path = new PropertyPath("Length") });
					break;
				case "BoundToSource":
					command.SetBinding(FrameworkElement.DataContextProperty, new Binding { Source = source, Path = new PropertyPath("Text") });
					break;
			}

			return command;
		}

		// The secondary commands are only in the visual tree of the CommandBar once the overflow menu has been open.
		async Task OpenOverflowMenu()
		{
			navigationBar.IsOpen = true;
			await UnitTestUIContentHelperEx.WaitFor(() => secondary.IsLoaded, message: "secondary command loaded");
			navigationBar.IsOpen = false;
			await UnitTestUIContentHelperEx.WaitForIdle();
		}

		void AssertValues(string value, string when)
			=> Assert.AreEqual($"{value}, {value}, {value}", $"{primary.Label}, {text.Text}, {secondary.Label}", $"Primary command, container content and secondary command {when}.");
	}

	[TestMethod]
	public async Task When_Template_Changes_Unresolved_xBind_DataContext_Still_Updates()
	{
		// The path has no value yet, so the binding hasn't set anything on the commands.
		var page = new NavigationBarBoundCommandsPage();
		await UnitTestUIContentHelperEx.SetContentAndWait(page);
		var command = (AppBarButton)page.TestNavigationBar.PrimaryCommands.Single();

		await ReapplyTemplate(page.TestNavigationBar);
		page.Item = new TextBlock { Text = "resolved" };
		await UnitTestUIContentHelperEx.WaitForIdle();

		Assert.AreEqual("resolved", command.Label);
	}

	[TestMethod]
	public async Task When_Template_Changes_Secondary_Command_Keeps_Its_Style()
	{
		var style = new Style(typeof(AppBarButton)) { Setters = { new Setter(FrameworkElement.MinHeightProperty, 77d) } };
		var styled = new AppBarButton { Label = "Styled", Style = style };
		var plain = new AppBarButton { Label = "Plain" };
		var navigationBar = new NavigationBar { Content = "Title", SecondaryCommands = { styled, plain } };
		await UnitTestUIContentHelperEx.SetContentAndWait(navigationBar);
		navigationBar.IsOpen = true;
		await UnitTestUIContentHelperEx.WaitFor(() => styled.IsLoaded, message: "secondary command loaded");
		navigationBar.IsOpen = false;
		await UnitTestUIContentHelperEx.WaitForIdle();

		await ReapplyTemplate(navigationBar);

		Assert.AreSame(style, styled.Style);
		Assert.AreEqual(DependencyProperty.UnsetValue, plain.ReadLocalValue(FrameworkElement.StyleProperty), "The style of the old overflow menu shouldn't stay.");
	}

	[TestMethod]
	public async Task When_Template_Changes_MainCommand_Goes_Back_Once()
	{
		var frame = new Frame { Width = 400, Height = 400 };
		await UnitTestUIContentHelperEx.SetContentAndWait(frame);
		frame.Navigate(typeof(FirstPage));
		frame.Navigate(typeof(LabelTitlePage));
		frame.Navigate(typeof(LabelTitlePage));
		await UnitTestUIContentHelperEx.WaitForIdle();
		var navigationBar = ((Page)frame.Content).GetFirstDescendant<NavigationBar>()!;

		await ReapplyTemplate(navigationBar);
		((IInvokeProvider)new AppBarButtonAutomationPeer(navigationBar.MainCommand)).Invoke();
		await UnitTestUIContentHelperEx.WaitForIdle();

		Assert.AreEqual(1, frame.BackStackDepth, "One click should go back one page.");
	}

	private static AppBarButton CreateBoundCommand()
	{
		var command = new AppBarButton { Icon = new SymbolIcon(Symbol.Add) };
		command.SetBinding(AppBarButton.LabelProperty, new Binding());
		return command;
	}

	private static TextBlock CreateBoundText()
	{
		var text = new TextBlock();
		text.SetBinding(TextBlock.TextProperty, new Binding());
		return text;
	}

	private static CommandBar GetCommandBar(NavigationBar navigationBar)
		=> navigationBar.GetFirstDescendant<CommandBar>() ?? throw new AssertFailedException("The NavigationBar should have a CommandBar.");

	private static async Task ReapplyTemplate(Control control)
	{
		var template = control.Template;
		control.Template = null;
		await UnitTestUIContentHelperEx.WaitForIdle();
		control.Template = template;
		await UnitTestUIContentHelperEx.WaitForIdle();
	}

	private static void AssertCommandsMoved(CommandBar oldCommandBar, CommandBar newCommandBar, AppBarButton primary, AppBarButton secondary)
	{
		Assert.AreNotSame(oldCommandBar, newCommandBar, "The new template should have its own CommandBar.");
		Assert.AreEqual(0, oldCommandBar.PrimaryCommands.Count, "The old CommandBar should have released the primary command.");
		Assert.AreEqual(0, oldCommandBar.SecondaryCommands.Count, "The old CommandBar should have released the secondary command.");
		Assert.AreSame(primary, newCommandBar.PrimaryCommands.Single(), "The new CommandBar should have the primary command.");
		Assert.AreSame(secondary, newCommandBar.SecondaryCommands.Single(), "The new CommandBar should have the secondary command.");
		Assert.IsTrue(primary.ActualWidth > 0, "The primary command should be laid out by the new CommandBar.");
	}
}
