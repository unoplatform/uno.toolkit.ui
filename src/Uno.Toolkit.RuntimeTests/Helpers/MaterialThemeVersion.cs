using System.Linq;
using Uno.Material;
using Uno.Toolkit.UI.Material;

namespace Uno.Toolkit.RuntimeTests.Helpers;

/// <summary>
/// Selects the Material style set the Material sample head and the runtime tests use: v2
/// (<see cref="MaterialToolkitTheme"/>) or v3 (<see cref="MaterialExpressiveToolkitTheme"/>). The
/// startup value comes from <see cref="EnvironmentVariable"/>, the same variable Uno.Themes uses, so
/// CI runs the same runtime tests against both.
/// </summary>
public static class MaterialThemeVersion
{
	/// <summary>Set to <c>3</c> to run on the Material v3 style set.</summary>
	public const string EnvironmentVariable = "UNO_THEMES_MATERIAL_VERSION";

	/// <summary>Gets or sets whether the Material v3 style set is selected.</summary>
	public static bool IsExpressive { get; set; } = Environment.GetEnvironmentVariable(EnvironmentVariable) == "3";

	/// <summary>Creates a toolkit Material theme of the selected version.</summary>
	public static MaterialTheme CreateToolkitTheme()
		=> IsExpressive ? new MaterialExpressiveToolkitTheme() : new MaterialToolkitTheme();

	/// <summary>Creates a Uno.Material theme of the selected version, without the toolkit styles.</summary>
	public static MaterialTheme CreateMaterialTheme()
		=> IsExpressive ? new MaterialExpressiveTheme() : new MaterialTheme();

	/// <summary>
	/// Replaces the toolkit Material theme merged into <paramref name="resources"/> with one of the
	/// selected version, keeping its colors (override and seeds). Elements realized afterwards pick it up.
	/// </summary>
	public static void Apply(ResourceDictionary resources)
	{
		var merged = resources.MergedDictionaries;
		if (merged.FirstOrDefault(d => d is MaterialToolkitTheme or MaterialExpressiveToolkitTheme) is not MaterialTheme current
			|| (current is MaterialExpressiveToolkitTheme) == IsExpressive)
		{
			return;
		}

		var replacement = CreateToolkitTheme();
		replacement.Colors = current.Colors;

		var index = merged.IndexOf(current);
		merged.RemoveAt(index);
		merged.Insert(index, replacement);
	}
}
