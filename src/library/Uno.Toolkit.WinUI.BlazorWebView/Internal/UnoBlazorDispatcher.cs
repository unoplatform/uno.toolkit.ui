using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.UI.Dispatching;

namespace Uno.Toolkit.UI;

/// <summary>
/// A Blazor <see cref="Dispatcher"/> that runs work items on the UI thread owning the web view, which is
/// where Uno's WebView2 must be called from. Work requested from the UI thread runs inline, matching the
/// synchronous-when-possible semantics of Blazor's renderer dispatcher.
/// </summary>
internal sealed class UnoBlazorDispatcher : Dispatcher
{
	private readonly DispatcherQueue _queue;

	public UnoBlazorDispatcher(DispatcherQueue queue)
	{
		_queue = queue ?? throw new ArgumentNullException(nameof(queue));
	}

	public override bool CheckAccess() => _queue.HasThreadAccess;

	public override Task InvokeAsync(Action workItem)
	{
		ArgumentNullException.ThrowIfNull(workItem);

		if (CheckAccess())
		{
			workItem();
			return Task.CompletedTask;
		}

		var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Enqueue(() =>
		{
			try
			{
				workItem();
				tcs.SetResult();
			}
			catch (Exception ex)
			{
				tcs.SetException(ex);
			}
		}, ex => tcs.TrySetException(ex));
		return tcs.Task;
	}

	public override Task InvokeAsync(Func<Task> workItem)
	{
		ArgumentNullException.ThrowIfNull(workItem);

		if (CheckAccess())
		{
			return workItem();
		}

		var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Enqueue(async () =>
		{
			try
			{
				await workItem();
				tcs.SetResult();
			}
			catch (Exception ex)
			{
				tcs.SetException(ex);
			}
		}, ex => tcs.TrySetException(ex));
		return tcs.Task;
	}

	public override Task<TResult> InvokeAsync<TResult>(Func<TResult> workItem)
	{
		ArgumentNullException.ThrowIfNull(workItem);

		if (CheckAccess())
		{
			return Task.FromResult(workItem());
		}

		var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
		Enqueue(() =>
		{
			try
			{
				tcs.SetResult(workItem());
			}
			catch (Exception ex)
			{
				tcs.SetException(ex);
			}
		}, ex => tcs.TrySetException(ex));
		return tcs.Task;
	}

	public override Task<TResult> InvokeAsync<TResult>(Func<Task<TResult>> workItem)
	{
		ArgumentNullException.ThrowIfNull(workItem);

		if (CheckAccess())
		{
			return workItem();
		}

		var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
		Enqueue(async () =>
		{
			try
			{
				tcs.SetResult(await workItem());
			}
			catch (Exception ex)
			{
				tcs.SetException(ex);
			}
		}, ex => tcs.TrySetException(ex));
		return tcs.Task;
	}

	private void Enqueue(DispatcherQueueHandler handler, Action<Exception> onFailure)
	{
		if (!_queue.TryEnqueue(handler))
		{
			onFailure(new InvalidOperationException("The UI dispatcher queue is shut down; the work item cannot be scheduled."));
		}
	}
}
