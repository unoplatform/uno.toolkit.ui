using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;

namespace Uno.Toolkit.WrapperApp.GuestHosting;

/// <summary>
/// The reflection-based sweeps compensating verified Uno per-ALC cleanup gaps.
/// </summary>
/// <remarks>
/// The reference mitigations below have upstream reports; delete each sweep when its fix ships:
/// <list type="bullet">
/// <item>unoplatform/uno#24075 — guest finalizers re-populate swept per-ALC caches during unload.</item>
/// <item>unoplatform/uno#24073 — RemoveNonDefaultAlcEntries misses cross-ALC _getPropertyCache entries.</item>
/// <item>unoplatform/uno#24074 — ALC teardown does not prune SystemNavigationManager subscriptions.</item>
/// </list>
/// unoplatform/uno#24076 (native X11 window/GL context leak) has no host-side sweep.
/// Reference write-ups: ref/Uno.Themes/specs/05-alc-wrapper-app/upstream-issues.md.
/// The additional event-args retention gaps are tracked in specs/toolkit-wrapper/progress.md.
/// Internal API by necessity; expected reflection failures degrade to logged warnings
/// (memory may stay resident until the next guest exits).
/// </remarks>
internal sealed partial class GuestAppLoader
{
	// Same sweep ExitAlcApplication runs, needed a second time after guest finalizers finish.
	// Upstream: unoplatform/uno#24075.
	//
	// Uno 7 changed the signature from CleanupNonDefaultAlcCaches() to
	// CleanupNonDefaultAlcCaches(AssemblyLoadContext dyingAlc); invoking it with no arguments
	// throws TargetParameterCountException, which the catch below turns into a warning — the
	// sweep then silently never runs. Adapt to whichever arity the loaded Uno exposes.
	private static readonly MethodInfo? _cleanupNonDefaultAlcCaches =
		SafeGetMethod(typeof(Application), "CleanupNonDefaultAlcCaches", BindingFlags.Static | BindingFlags.NonPublic);
	private static readonly bool _cleanupTakesDyingAlc =
		_cleanupNonDefaultAlcCaches?.GetParameters().Length == 1;

	// DependencyProperty._getPropertyCache memoizes (targetType, "ns:Owner.Property") -> DP
	// lookups from style/VSM target paths. A guest style targeting an attached property on a
	// framework element caches a DEFAULT-ALC key (e.g. Button) with a GUEST-ALC value, which
	// Uno's per-key ALC sweep can never remove — pinning the whole guest ALC (verified via
	// heap dump). It is a pure cache over DependencyPropertyRegistry, so clearing it wholesale
	// is safe; it repopulates on demand. Upstream: unoplatform/uno#24073.
	private static readonly FieldInfo? _getPropertyCacheField =
		SafeGetField(typeof(DependencyProperty), "_getPropertyCache", BindingFlags.Static | BindingFlags.NonPublic);
	private static readonly MethodInfo? _getPropertyCacheClear =
		_getPropertyCacheField is { } cacheField
			? SafeGetMethod(cacheField.FieldType, "Clear", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
			: null;

	// Missing or ambiguous members surface at the sweep call sites (which log), so an Uno
	// rename or new overload does not become a TypeInitializationException at app launch.
	private static MethodInfo? SafeGetMethod(Type type, string name, BindingFlags flags)
	{
		try
		{
			return type.GetMethod(name, flags);
		}
		catch (AmbiguousMatchException)
		{
			return null;
		}
	}

	private static FieldInfo? SafeGetField(Type type, string name, BindingFlags flags)
	{
		try
		{
			return type.GetField(name, flags);
		}
		catch (AmbiguousMatchException)
		{
			return null;
		}
	}

	private void SweepNonDefaultAlcCaches(AssemblyLoadContext dyingAlc)
	{
		// Each mitigation is independent: one failing must not skip the others.
		try
		{
			if (_cleanupNonDefaultAlcCaches is { } cleanup)
			{
				cleanup.Invoke(null, _cleanupTakesDyingAlc ? new object?[] { dyingAlc } : null);
			}
			else if (_logger.IsEnabled(LogLevel.Warning))
			{
				_logger.LogWarning("Application.CleanupNonDefaultAlcCaches was not found; guest ALC memory may stay resident until the next guest exits.");
			}
		}
		catch (Exception ex) when (ex is TargetInvocationException or TargetParameterCountException or MethodAccessException or ArgumentException)
		{
			_logger.LogWarning(ex, "Application.CleanupNonDefaultAlcCaches failed; guest ALC memory may stay resident.");
		}

		try
		{
			if (_getPropertyCacheField?.GetValue(null) is { } propertyCache && _getPropertyCacheClear is { } clear)
			{
				clear.Invoke(propertyCache, null);
			}
			else if (_logger.IsEnabled(LogLevel.Warning))
			{
				_logger.LogWarning("DependencyProperty._getPropertyCache was not reachable; cross-ALC cache entries may pin the guest ALC.");
			}
		}
		catch (Exception ex) when (ex is TargetInvocationException or TargetParameterCountException or MethodAccessException or FieldAccessException or ArgumentException)
		{
			_logger.LogWarning(ex, "Clearing DependencyProperty._getPropertyCache failed; cross-ALC cache entries may pin the guest ALC.");
		}

		ClearDependencyPropertyChangedEventArgsPool();
		ClearIsEnabledChangedEventArgs();
		PruneGuestNavigationHandlers();
		PruneGuestAccentColorHandlers();
	}

	// Every Application subscribes OnAccentColorChanged to the process-wide
	// AccentColorHelper.AccentColorChanged (Application.InitializationCompleted), but Uno's
	// ALC teardown only prunes the sibling SystemThemeHelper events, so the handler keeps the
	// guest App, and with it the whole guest ALC, rooted. Verified via heap dump on Uno
	// 7.1.0-dev.735: static AccentColorHelper._accentColorChanged -> guest App -> LoaderAllocator.
	// TODO: Remove when Uno's CleanupNonDefaultAlcCaches also prunes AccentColorChanged handlers.
	private static readonly FieldInfo? _accentColorChangedField =
		Type.GetType("Uno.Helpers.Theming.AccentColorHelper, Uno.WinRT") is { } accentColorHelper
			? SafeGetField(accentColorHelper, "_accentColorChanged", BindingFlags.Static | BindingFlags.NonPublic)
			: null;

	private void PruneGuestAccentColorHandlers()
	{
		try
		{
			if (_accentColorChangedField is not { } field)
			{
				if (_logger.IsEnabled(LogLevel.Warning))
				{
					_logger.LogWarning("AccentColorHelper's AccentColorChanged event field was not found; guest accent-color handlers may keep the guest ALC rooted.");
				}

				return;
			}

			if (field.GetValue(null) is MulticastDelegate handlers)
			{
				var pruned = (Delegate?)handlers;
				foreach (var handler in handlers.GetInvocationList())
				{
					var originAssembly = handler.Target?.GetType().Assembly ?? handler.Method.Module.Assembly;
					var targetAlc = AssemblyLoadContext.GetLoadContext(originAssembly);
					if (targetAlc is not null && targetAlc != AssemblyLoadContext.Default)
					{
						pruned = Delegate.Remove(pruned, handler);
					}
				}

				if (!ReferenceEquals(pruned, handlers))
				{
					field.SetValue(null, pruned);
				}
			}
		}
		catch (Exception ex) when (ex is FieldAccessException or ArgumentException)
		{
			_logger.LogWarning(ex, "Pruning guest accent-color handlers failed; the guest ALC may stay rooted.");
		}
	}

	// The shared event-args pool clears values after callbacks but retains PropertyInternal.
	// An idle pool slot can therefore keep a guest dependency property's OwnerType alive
	// indefinitely. Verified with a heap dump after unloading Material: the only strong root
	// was this pool -> ExtendedSplashScreen.PlatformsProperty -> the guest LoaderAllocator.
	// TODO: Remove this workaround when Uno clears PropertyInternal on return to the pool.
	private static readonly FieldInfo? _dpChangedEventArgsPoolField =
		SafeGetField(typeof(DependencyObject), "_dpChangedEventArgsPool", BindingFlags.Static | BindingFlags.NonPublic);

	private static void ClearDependencyPropertyChangedEventArgsPool()
	{
		try
		{
			if (_dpChangedEventArgsPoolField?.GetValue(null) is { } pool
				&& SafeGetField(pool.GetType(), "_elements", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(pool) is Array elements
				&& pool.GetType().GetConstructor([typeof(int)]) is { } constructor)
			{
				// Runs on the UI thread after Exit, outside property callbacks. Replace only
				// unused pooled args and preserve capacity (the pool has one extra spare slot).
				_dpChangedEventArgsPoolField.SetValue(null, constructor.Invoke([elements.Length + 1]));
			}
			else
			{
				_logger.LogWarning("DependencyObject's property-change event-args pool was not reachable; pooled guest properties may pin the guest ALC.");
			}
		}
		catch (Exception ex) when (ex is ArgumentException or MemberAccessException or TargetInvocationException)
		{
			_logger.LogWarning(ex, "Clearing the property-change event-args pool failed; guest ALC memory may stay resident.");
		}
	}

	// Control caches these args in a UI-thread static. SourceEvent holds a pooled
	// DependencyPropertyChangedEventArgs that is reused for unrelated properties, so it
	// can retain a guest dependency property even after replacing the shared args pool.
	// Verified by enumerating thread-static roots after unload: Control -> SourceEvent ->
	// guest DependencyProperty -> RuntimeType -> LoaderAllocator. Clear only at teardown,
	// outside property callbacks; Control lazily recreates the args on its next change.
	// TODO: Remove when Uno clears SourceEvent after dispatching IsEnabledChanged.
	private static readonly FieldInfo? _isEnabledChangedEventArgsField =
		SafeGetField(typeof(global::Microsoft.UI.Xaml.Controls.Control), "_isEnabledChangedEventArgs", BindingFlags.Static | BindingFlags.NonPublic);

	private static void ClearIsEnabledChangedEventArgs()
	{
		try
		{
			if (_isEnabledChangedEventArgsField is { } field)
			{
				field.SetValue(null, null);
			}
			else
			{
				_logger.LogWarning("Control's IsEnabledChanged event-args cache was not reachable; cached guest properties may pin the guest ALC.");
			}
		}
		catch (Exception ex) when (ex is ArgumentException or FieldAccessException)
		{
			_logger.LogWarning(ex, "Clearing the IsEnabledChanged event-args cache failed; guest ALC memory may stay resident.");
		}
	}

	// The samples' Shell subscribes to the process-wide SystemNavigationManager.BackRequested
	// and nothing unsubscribes it when a hosted guest is torn down (Uno's per-ALC sweep does
	// not cover this singleton's event fields), so the whole guest visual tree stays rooted —
	// verified via heap dump. Remove any handler whose origin lives in a collectible ALC.
	// Upstream: unoplatform/uno#24074.
	private static readonly string[] _navigationManagerEventFields = ["_backRequested", "InternalBackRequested"];

	private void PruneGuestNavigationHandlers()
	{
		try
		{
			var manager = global::Windows.UI.Core.SystemNavigationManager.GetForCurrentView();
			var anyFieldFound = false;
			foreach (var fieldName in _navigationManagerEventFields)
			{
				var field = typeof(global::Windows.UI.Core.SystemNavigationManager)
					.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
				if (field is null)
				{
					continue;
				}

				anyFieldFound = true;
				if (field.GetValue(manager) is not MulticastDelegate handlers)
				{
					continue;
				}

				var pruned = (Delegate?)handlers;
				foreach (var handler in handlers.GetInvocationList())
				{
					// Closed delegates carry their target's assembly; a static (open) guest
					// handler has a null Target and only reveals its origin through the
					// declaring method's module.
					var originAssembly = handler.Target?.GetType().Assembly ?? handler.Method.Module.Assembly;
					var targetAlc = System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(originAssembly);
					if (targetAlc is not null && targetAlc != System.Runtime.Loader.AssemblyLoadContext.Default)
					{
						pruned = Delegate.Remove(pruned, handler);
					}
				}

				if (!ReferenceEquals(pruned, handlers))
				{
					field.SetValue(manager, pruned);
				}
			}

			// Mirror the sibling sweeps: a silent no-op after an Uno rename would let the guest
			// visual tree stay rooted with nothing in the logs to say why.
			if (!anyFieldFound && _logger.IsEnabled(LogLevel.Warning))
			{
				_logger.LogWarning("SystemNavigationManager event fields were not found; guest navigation handlers may keep the guest visual tree rooted.");
			}
		}
		catch (Exception ex) when (ex is AmbiguousMatchException or FieldAccessException or ArgumentException)
		{
			_logger.LogWarning(ex, "Pruning guest navigation handlers failed; the guest visual tree may stay rooted.");
		}
	}
}
