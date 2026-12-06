using FSharp.Interop.Extensions;
using InteropLab.Fs;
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
    public async Task AsTask_starts_the_computation()
    {
        Assert.Equal(7, await Asyncs.addAsync(3, 4).AsTask());
        Assert.Equal(7, await Asyncs.addAsync(3, 4).AsTask(CancellationToken.None));
    }

    [Fact]
    public async Task A_cancelled_token_cancels_the_task()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Asyncs.addAsync(3, 4).AsTask(cancellation.Token));
    }

    [Fact]
    public async Task ToAsync_turns_a_task_into_an_FSharp_Async()
    {
        var computation = Task.FromResult(5).ToAsync();
        Assert.Equal(5, await computation.AsTask());

        var ran = false;
        Task nonGenericTask = Task.Run(() => { ran = true; });
        var unitComputation = nonGenericTask.ToAsync();
        await unitComputation.AsTask();
        Assert.True(ran);
    }

    [Fact]
    public async Task A_null_argument_throws_ArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => ((Microsoft.FSharp.Control.FSharpAsync<int>)null!).AsTask());
        Assert.Throws<ArgumentNullException>(() => ((Microsoft.FSharp.Control.FSharpAsync<int>)null!).GetAwaiter());
        Assert.Throws<ArgumentNullException>(() => ((Task<int>)null!).ToAsync());
        Assert.Throws<ArgumentNullException>(() => ((Task)null!).ToAsync());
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
