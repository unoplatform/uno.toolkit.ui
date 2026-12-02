namespace Uno.Toolkit.Samples.Blazor;

/// <summary>
/// State shared by the native sample page and the Razor components: both resolve the same singleton.
/// </summary>
public sealed class BlazorSampleState
{
	private int _count;

	/// <summary>Raised after <see cref="Count"/> changes, on the thread that changed it.</summary>
	public event Action? Changed;

	public int Count => _count;

	public string? LastChangedBy { get; private set; }

	public void Increment(string source)
	{
		Interlocked.Increment(ref _count);
		LastChangedBy = source;
		Changed?.Invoke();
	}
}
