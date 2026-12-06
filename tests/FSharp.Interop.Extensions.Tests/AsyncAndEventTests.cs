using FSharp.Interop.Extensions;
using InteropLab.Fs;
using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

public class AsyncExtensionsTests
{
    [Fact]
    public async Task An_FSharp_Async_can_be_awaited_directly()
    {
        Assert.Equal(7, await Asyncs.addAsync(3, 4));
    }

    [Fact]
    public async Task AsTask_starts_the_computation_with_optional_creation_options_and_cancellation()
    {
        Assert.Equal(7, await Asyncs.addAsync(3, 4).AsTask());
        Assert.Equal(7, await Asyncs.addAsync(3, 4).AsTask(CancellationToken.None));

        var withOptions = Asyncs.addAsync(3, 4).AsTask(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.Equal(7, await withOptions);

        using var cts = new CancellationTokenSource();
        CancellationToken observed = default;
        var computation = AsyncExtensions.FromTask(ct =>
        {
            observed = ct;
            return Task.FromResult(11);
        });

        Assert.Equal(11, await computation.AsTask(TaskCreationOptions.None, cts.Token));
        Assert.Equal(cts.Token, observed);
    }

    [Fact]
    public async Task A_cancelled_token_cancels_the_task()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Asyncs.addAsync(3, 4).AsTask(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Asyncs.addAsync(3, 4).AsTask(TaskCreationOptions.None, cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Asyncs.addAsync(3, 4).StartImmediateAsTask(cancellation.Token));
    }

    [Fact]
    public async Task StartImmediateAsTask_starts_on_the_calling_thread_and_forwards_cancellation()
    {
        var callingThread = Environment.CurrentManagedThreadId;
        var startedOnThread = -1;
        var gate = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        var immediate = AsyncExtensions.FromTask(async ct =>
        {
            startedOnThread = Environment.CurrentManagedThreadId;
            return await gate.Task.WaitAsync(ct);
        });

        var running = immediate.StartImmediateAsTask();
        Assert.Equal(callingThread, startedOnThread);
        gate.SetResult(99);
        Assert.Equal(99, await running);

        using var cts = new CancellationTokenSource();
        CancellationToken observed = default;
        var withToken = AsyncExtensions.FromTask(ct =>
        {
            observed = ct;
            return Task.FromResult(42);
        });

        Assert.Equal(42, await withToken.StartImmediateAsTask(cts.Token));
        Assert.Equal(cts.Token, observed);
    }

    [Fact]
    public void RunSynchronously_returns_value_unwraps_exceptions_and_honors_timeout_and_cancellation()
    {
        Assert.Equal(7, Asyncs.addAsync(3, 4).RunSynchronously());
        Assert.Equal(7, Asyncs.addAsync(3, 4).RunSynchronously(CancellationToken.None));
        Assert.Equal(7, Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5)));
        Assert.Equal(7, Asyncs.addAsync(3, 4).RunSynchronously(Timeout.InfiniteTimeSpan));
        Assert.Equal(7, Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5), CancellationToken.None));

        var failing = AsyncExtensions.FromTask<int>(() => throw new InvalidOperationException("boom"));
        var ex = Assert.Throws<InvalidOperationException>(() => failing.RunSynchronously());
        Assert.Equal("boom", ex.Message);

        var slow = FSharpAsync.Sleep(5000);
        Assert.Throws<TimeoutException>(() => slow.RunSynchronously(TimeSpan.FromMilliseconds(20)));

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => Asyncs.addAsync(3, 4).RunSynchronously(cts.Token));
        Assert.ThrowsAny<OperationCanceledException>(() => Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5), cts.Token));

        Assert.Throws<ArgumentOutOfRangeException>(() => Asyncs.addAsync(1, 2).RunSynchronously(TimeSpan.FromMilliseconds(-2)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Asyncs.addAsync(1, 2).RunSynchronously(TimeSpan.FromTicks(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Asyncs.addAsync(1, 2).RunSynchronously(TimeSpan.FromMilliseconds((double)int.MaxValue + 1)));
    }

    [Fact]
    public async Task Start_and_StartImmediate_run_unit_computations_and_forward_cancellation()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncExtensions.FromTask(() =>
        {
            started.SetResult();
            return Task.CompletedTask;
        }).Start();
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        using var startCts = new CancellationTokenSource();
        var observedByStart = new TaskCompletionSource<CancellationToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncExtensions.FromTask(ct =>
        {
            observedByStart.SetResult(ct);
            return Task.CompletedTask;
        }).Start(startCts.Token);
        Assert.Equal(startCts.Token, await observedByStart.Task.WaitAsync(TimeSpan.FromSeconds(5)));

        var callingThread = Environment.CurrentManagedThreadId;
        var immediateThread = -1;
        AsyncExtensions.FromTask(() =>
        {
            immediateThread = Environment.CurrentManagedThreadId;
            return Task.CompletedTask;
        }).StartImmediate();
        Assert.Equal(callingThread, immediateThread);

        using var immediateCts = new CancellationTokenSource();
        CancellationToken observedByImmediate = default;
        AsyncExtensions.FromTask(ct =>
        {
            observedByImmediate = ct;
            return Task.CompletedTask;
        }).StartImmediate(immediateCts.Token);
        Assert.Equal(immediateCts.Token, observedByImmediate);
    }

    [Fact]
    public async Task StartWithContinuations_dispatches_success_error_and_cancellation()
    {
        var successResult = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        Asyncs.addAsync(3, 4).StartWithContinuations(
            value => successResult.SetResult(value),
            ex => successResult.SetException(ex),
            canceled => successResult.SetException(canceled));
        Assert.Equal(7, await successResult.Task.WaitAsync(TimeSpan.FromSeconds(5)));

        var errorResult = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        var failing = AsyncExtensions.FromTask<int>(() => throw new InvalidOperationException("failed"));
        failing.StartWithContinuations(
            _ => errorResult.SetException(new InvalidOperationException("unexpected success")),
            ex => errorResult.SetResult(ex),
            canceled => errorResult.SetException(canceled));
        var error = await errorResult.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("failed", error.Message);

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var cancelResult = new TaskCompletionSource<OperationCanceledException>(TaskCreationOptions.RunContinuationsAsynchronously);
        Asyncs.addAsync(3, 4).StartWithContinuations(
            _ => cancelResult.SetException(new InvalidOperationException("unexpected success")),
            ex => cancelResult.SetException(ex),
            canceled => cancelResult.SetResult(canceled),
            cts.Token);
        Assert.IsAssignableFrom<OperationCanceledException>(await cancelResult.Task.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task Ignore_and_Catch_compose_computations()
    {
        var runs = 0;
        var ignored = AsyncExtensions.FromTask(() =>
        {
            runs++;
            return Task.FromResult(123);
        }).Ignore();

        await ignored.AsTask();
        Assert.Equal(1, runs);

        var okChoice = await Asyncs.addAsync(3, 4).Catch().AsTask();
        Assert.Equal("value:7", okChoice.Match(v => $"value:{v}", ex => $"error:{ex.Message}"));

        var failing = AsyncExtensions.FromTask<int>(() => throw new InvalidOperationException("oops"));
        var errChoice = await failing.Catch().AsTask();
        Assert.Equal("error:oops", errChoice.Match(v => $"value:{v}", ex => $"error:{ex.Message}"));
    }

    [Fact]
    public async Task ToAsync_and_FromTask_support_tasks_and_cold_cancellable_factories()
    {
        var computation = Task.FromResult(5).ToAsync();
        Assert.Equal(5, await computation.AsTask());

        var ran = false;
        Task nonGenericTask = Task.Run(() => { ran = true; });
        var unitComputation = nonGenericTask.ToAsync();
        await unitComputation.AsTask();
        Assert.True(ran);

        // Cold Func<Task<T>> runs fresh on each start.
        var valueRuns = 0;
        Func<Task<int>> valueFactory = () => Task.FromResult(++valueRuns);
        var coldValue = valueFactory.ToAsync();
        Assert.Equal(0, valueRuns);
        Assert.Equal(1, await coldValue.AsTask());
        Assert.Equal(2, await coldValue.AsTask());

        // Cold Func<Task> runs fresh on each start.
        var unitRuns = 0;
        Func<Task> unitFactory = () =>
        {
            unitRuns++;
            return Task.CompletedTask;
        };
        var coldUnit = unitFactory.ToAsync();
        Assert.Equal(0, unitRuns);
        await coldUnit.AsTask();
        await coldUnit.AsTask();
        Assert.Equal(2, unitRuns);

        // Cancellation-aware Func<CancellationToken, Task<T>> receives F#'s implicit token.
        using var valueCts = new CancellationTokenSource();
        var cancellableValue = AsyncExtensions.FromTask(async ct =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return 1;
        });
        var valueTask = cancellableValue.AsTask(valueCts.Token);
        valueCts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => valueTask);

        // Cancellation-aware Func<CancellationToken, Task> receives F#'s implicit token.
        using var unitCts = new CancellationTokenSource();
        var cancellableUnit = AsyncExtensions.FromTask(async ct =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
        });
        var unitTask = cancellableUnit.AsTask(unitCts.Token);
        unitCts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => unitTask);

        // Factory returning null throws ArgumentNullException when started.
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncExtensions.FromTask<int>(_ => (Task<int>)null!).AsTask());
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncExtensions.FromTask(_ => (Task)null!).AsTask());
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncExtensions.FromTask<int>(() => (Task<int>)null!).AsTask());
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncExtensions.FromTask(() => (Task)null!).AsTask());
    }

    [Fact]
    public async Task A_null_argument_throws_ArgumentNullException()
    {
        FSharpAsync<int> nullIntAsync = null!;
        FSharpAsync<Unit> nullUnitAsync = null!;
        Action<int> ok = _ => { };
        Action<Exception> err = _ => { };
        Action<OperationCanceledException> cancel = _ => { };

        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.AsTask());
        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.AsTask(CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.AsTask(TaskCreationOptions.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.AsTask(TaskCreationOptions.None, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.StartImmediateAsTask());
        await Assert.ThrowsAsync<ArgumentNullException>(() => nullIntAsync.StartImmediateAsTask(CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.GetAwaiter());
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.RunSynchronously());
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.RunSynchronously(CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.RunSynchronously(TimeSpan.FromSeconds(1)));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.RunSynchronously(TimeSpan.FromSeconds(1), CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullUnitAsync.Start());
        Assert.Throws<ArgumentNullException>(() => nullUnitAsync.Start(CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullUnitAsync.StartImmediate());
        Assert.Throws<ArgumentNullException>(() => nullUnitAsync.StartImmediate(CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.StartWithContinuations(ok, err, cancel));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(null!, err, cancel));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(ok, null!, cancel));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(ok, err, null!));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.StartWithContinuations(ok, err, cancel, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(null!, err, cancel, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(ok, null!, cancel, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => Asyncs.addAsync(1, 2).StartWithContinuations(ok, err, null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.Ignore());
        Assert.Throws<ArgumentNullException>(() => nullIntAsync.Catch());
        Assert.Throws<ArgumentNullException>(() => ((Task<int>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Task)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Func<CancellationToken, Task<int>>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Func<CancellationToken, Task>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Func<Task<int>>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Func<Task>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => AsyncExtensions.FromTask((Func<CancellationToken, Task<int>>)null!));
        Assert.Throws<ArgumentNullException>(() => AsyncExtensions.FromTask((Func<CancellationToken, Task>)null!));
        Assert.Throws<ArgumentNullException>(() => AsyncExtensions.FromTask((Func<Task<int>>)null!));
        Assert.Throws<ArgumentNullException>(() => AsyncExtensions.FromTask((Func<Task>)null!));
    }
}

public class EventExtensionsTests
{
    [Fact]
    public void Subscribe_takes_a_lambda_and_returns_a_subscription()
    {
        var counter = new Counter(10);
        var seen = new List<int>();
        using var subscription = counter.RawChanged.Subscribe(seen.Add);

        counter.Increment();
        Assert.Equal(new[] { 11 }, seen);

        subscription.Dispose();
        counter.Increment();
        Assert.Equal(new[] { 11 }, seen);
    }

    [Fact]
    public void ActionObserver_passes_each_callback_to_its_delegate()
    {
        var seen = new List<int>();
        Exception? seenError = null;
        var completed = false;
        var observer = new ActionObserver<int>(seen.Add, e => seenError = e, () => completed = true);

        observer.OnNext(1);
        observer.OnError(new InvalidOperationException("boom"));
        observer.OnCompleted();

        Assert.Equal(new[] { 1 }, seen);
        Assert.Equal("boom", seenError?.Message);
        Assert.True(completed);
    }

    [Fact]
    public void ActionObserver_preserves_the_stack_trace_without_a_handler()
    {
        var observer = new ActionObserver<int>(_ => { });
        Exception captured;
        try
        {
            ThrowOrigin();
            throw new InvalidOperationException("unreachable");
        }
        catch (InvalidOperationException ex)
        {
            captured = ex;
        }

        var rethrown = Assert.Throws<InvalidOperationException>(() => observer.OnError(captured));
        Assert.Contains(nameof(ThrowOrigin), rethrown.StackTrace);
        observer.OnCompleted();

        static void ThrowOrigin() => throw new InvalidOperationException("boom");
    }

    [Fact]
    public void A_null_argument_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((Microsoft.FSharp.Control.IEvent<Microsoft.FSharp.Control.FSharpHandler<int>, int>)null!).Subscribe(_ => { }));

        // A plain null binds to the instance method IObservable<T>.Subscribe(IObserver<T>), which
        // comes before an extension method. Call the extension directly.
        Assert.Throws<ArgumentNullException>(() => EventExtensions.Subscribe(new Counter(10).RawChanged, null!));
        Assert.Throws<ArgumentNullException>(() => new ActionObserver<int>(null!));
        Assert.Throws<ArgumentNullException>(() => new ActionObserver<int>(_ => { }).OnError(null!));
    }
}
