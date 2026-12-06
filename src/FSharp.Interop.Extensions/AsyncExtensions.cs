using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Running, starting, composing, and converting <see cref="FSharpAsync{T}"/>, the F# <c>Async</c>
/// type, with .NET <see cref="Task"/>, <see cref="Task{TResult}"/>, and
/// <see cref="CancellationToken"/>.
/// </summary>
/// <remarks>
/// <para>
/// C# and G# cannot await an F# <c>Async</c> value directly because it has no awaiter.
/// <see cref="GetAwaiter{T}(FSharpAsync{T})"/> supplies one for C#. G# does not use extension
/// methods in <c>await</c>, so G# calls <see cref="AsTask{T}(FSharpAsync{T})"/> or
/// <see cref="StartImmediateAsTask{T}(FSharpAsync{T})"/> first.
/// </para>
/// <para>
/// An F# <c>Async</c> value is a cold description of a computation, not a running operation, and
/// it threads a <see cref="CancellationToken"/> implicitly through every step. Each start or
/// conversion to a task runs the computation fresh. Prefer the <see cref="CancellationToken"/>
/// overloads whenever cancellation matters, and prefer
/// <see cref="FromTask{T}(Func{CancellationToken, Task{T}})"/> /
/// <see cref="ToAsync{T}(Func{CancellationToken, Task{T}})"/> over awaiting an already-started
/// <see cref="Task"/> so F#'s implicit cancellation token reaches the underlying .NET work.
/// </para>
/// <para>
/// <see cref="AsTask{T}(FSharpAsync{T})"/> wraps <c>Async.StartAsTask</c>, which queues the
/// computation on the thread pool. <see cref="StartImmediateAsTask{T}(FSharpAsync{T})"/> wraps
/// <c>Async.StartImmediateAsTask</c>, which starts on the calling thread up to the first
/// suspension (preserving the current <see cref="SynchronizationContext"/>, closer to C#
/// <see langword="async"/>).
/// </para>
/// </remarks>
public static class AsyncExtensions
{
    /// <summary>
    /// Starts the computation on the thread pool and returns its task, so that
    /// <see langword="await"/> works in G# and in C#. This is <c>Async.StartAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static Task<T> AsTask<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartAsTask(computation, null, null);
    }

    /// <summary>
    /// Starts the computation on the thread pool and returns its task. The cancellation token
    /// becomes the computation's implicit cancellation token. This is <c>Async.StartAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static Task<T> AsTask<T>(this FSharpAsync<T> computation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartAsTask(computation, null, cancellationToken);
    }

    /// <summary>
    /// Starts the computation on the thread pool with <paramref name="taskCreationOptions"/> and
    /// returns its task. This is <c>Async.StartAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="taskCreationOptions">Options for creating the underlying task.</param>
    public static Task<T> AsTask<T>(this FSharpAsync<T> computation, TaskCreationOptions taskCreationOptions)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartAsTask(computation, taskCreationOptions, null);
    }

    /// <summary>
    /// Starts the computation on the thread pool with <paramref name="taskCreationOptions"/> and
    /// <paramref name="cancellationToken"/> and returns its task. This is <c>Async.StartAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="taskCreationOptions">Options for creating the underlying task.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static Task<T> AsTask<T>(
        this FSharpAsync<T> computation,
        TaskCreationOptions taskCreationOptions,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartAsTask(computation, taskCreationOptions, cancellationToken);
    }

    /// <summary>
    /// Starts the computation immediately on the calling thread up to its first asynchronous
    /// suspension and returns its task. Preserves the current <see cref="SynchronizationContext"/>.
    /// This is <c>Async.StartImmediateAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static Task<T> StartImmediateAsTask<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartImmediateAsTask(computation, null);
    }

    /// <summary>
    /// Starts the computation immediately on the calling thread up to its first asynchronous
    /// suspension and returns its task. Preserves the current <see cref="SynchronizationContext"/>,
    /// and binds the computation's implicit cancellation token to
    /// <paramref name="cancellationToken"/>. This is <c>Async.StartImmediateAsTask</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static Task<T> StartImmediateAsTask<T>(this FSharpAsync<T> computation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartImmediateAsTask(computation, cancellationToken);
    }

    /// <summary>
    /// The awaiter that lets C# await an F# <c>Async</c> value directly:
    /// <c>await computation</c>. It starts the computation via <see cref="AsTask{T}(FSharpAsync{T})"/>
    /// with no <see cref="CancellationToken"/>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static TaskAwaiter<T> GetAwaiter<T>(this FSharpAsync<T> computation) =>
        computation.AsTask().GetAwaiter();

    /// <summary>
    /// Runs the computation and blocks the calling thread until it completes. Unwraps exceptions
    /// directly without <see cref="AggregateException"/>. This is <c>Async.RunSynchronously</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static T RunSynchronously<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.RunSynchronously(computation, null, null);
    }

    /// <summary>
    /// Runs the computation with <paramref name="cancellationToken"/> and blocks the calling thread
    /// until it completes. This is <c>Async.RunSynchronously</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static T RunSynchronously<T>(this FSharpAsync<T> computation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.RunSynchronously(computation, null, cancellationToken);
    }

    /// <summary>
    /// Runs the computation and blocks the calling thread until it completes or
    /// <paramref name="timeout"/> elapses. Throws <see cref="TimeoutException"/> on timeout.
    /// This is <c>Async.RunSynchronously</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="timeout">The timeout, or <see cref="Timeout.InfiniteTimeSpan"/>.</param>
    public static T RunSynchronously<T>(this FSharpAsync<T> computation, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.RunSynchronously(computation, ToTimeoutMilliseconds(timeout), null);
    }

    /// <summary>
    /// Runs the computation with <paramref name="timeout"/> and <paramref name="cancellationToken"/>
    /// and blocks the calling thread until it completes. This is <c>Async.RunSynchronously</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="timeout">The timeout, or <see cref="Timeout.InfiniteTimeSpan"/>.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static T RunSynchronously<T>(this FSharpAsync<T> computation, TimeSpan timeout, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.RunSynchronously(computation, ToTimeoutMilliseconds(timeout), cancellationToken);
    }

    /// <summary>
    /// Starts an <c>Async&lt;unit&gt;</c> computation on the thread pool without awaiting its
    /// completion. This is <c>Async.Start</c>.
    /// </summary>
    /// <param name="computation">The F# computation.</param>
    public static void Start(this FSharpAsync<Unit> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        FSharpAsync.Start(computation, null);
    }

    /// <summary>
    /// Starts an <c>Async&lt;unit&gt;</c> computation on the thread pool with
    /// <paramref name="cancellationToken"/> without awaiting its completion. This is
    /// <c>Async.Start</c>.
    /// </summary>
    /// <param name="computation">The F# computation.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static void Start(this FSharpAsync<Unit> computation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        FSharpAsync.Start(computation, cancellationToken);
    }

    /// <summary>
    /// Starts an <c>Async&lt;unit&gt;</c> computation immediately on the calling thread up to its
    /// first asynchronous suspension. This is <c>Async.StartImmediate</c>.
    /// </summary>
    /// <param name="computation">The F# computation.</param>
    public static void StartImmediate(this FSharpAsync<Unit> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        FSharpAsync.StartImmediate(computation, null);
    }

    /// <summary>
    /// Starts an <c>Async&lt;unit&gt;</c> computation immediately on the calling thread with
    /// <paramref name="cancellationToken"/> up to its first asynchronous suspension. This is
    /// <c>Async.StartImmediate</c>.
    /// </summary>
    /// <param name="computation">The F# computation.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static void StartImmediate(this FSharpAsync<Unit> computation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        FSharpAsync.StartImmediate(computation, cancellationToken);
    }

    /// <summary>
    /// Starts the computation immediately on the calling thread and dispatches its outcome to
    /// <paramref name="onSuccess"/>, <paramref name="onError"/>, or <paramref name="onCancel"/>.
    /// This is <c>Async.StartWithContinuations</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="onSuccess">Called with the result when the computation succeeds.</param>
    /// <param name="onError">Called with the exception when the computation faults.</param>
    /// <param name="onCancel">Called when the computation is cancelled.</param>
    public static void StartWithContinuations<T>(
        this FSharpAsync<T> computation,
        Action<T> onSuccess,
        Action<Exception> onError,
        Action<OperationCanceledException> onCancel)
    {
        ArgumentNullException.ThrowIfNull(computation);
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onError);
        ArgumentNullException.ThrowIfNull(onCancel);
        FSharpAsync.StartWithContinuations(
            computation,
            onSuccess.ToFSharpFunc(),
            onError.ToFSharpFunc(),
            onCancel.ToFSharpFunc(),
            null);
    }

    /// <summary>
    /// Starts the computation immediately on the calling thread with
    /// <paramref name="cancellationToken"/> and dispatches its outcome to
    /// <paramref name="onSuccess"/>, <paramref name="onError"/>, or <paramref name="onCancel"/>.
    /// This is <c>Async.StartWithContinuations</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    /// <param name="onSuccess">Called with the result when the computation succeeds.</param>
    /// <param name="onError">Called with the exception when the computation faults.</param>
    /// <param name="onCancel">Called when the computation is cancelled.</param>
    /// <param name="cancellationToken">The token that cancels the computation.</param>
    public static void StartWithContinuations<T>(
        this FSharpAsync<T> computation,
        Action<T> onSuccess,
        Action<Exception> onError,
        Action<OperationCanceledException> onCancel,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(computation);
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onError);
        ArgumentNullException.ThrowIfNull(onCancel);
        FSharpAsync.StartWithContinuations(
            computation,
            onSuccess.ToFSharpFunc(),
            onError.ToFSharpFunc(),
            onCancel.ToFSharpFunc(),
            cancellationToken);
    }

    /// <summary>
    /// Returns an <c>Async&lt;unit&gt;</c> that runs <paramref name="computation"/> and discards
    /// its result. Useful before <see cref="Start(FSharpAsync{Unit})"/> or
    /// <see cref="StartImmediate(FSharpAsync{Unit})"/>. This is <c>Async.Ignore</c>.
    /// </summary>
    /// <typeparam name="T">The type of the discarded result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static FSharpAsync<Unit> Ignore<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.Ignore(computation);
    }

    /// <summary>
    /// Returns an <c>Async</c> that catches any exception thrown by <paramref name="computation"/>
    /// and returns either the value or the exception as a <see cref="FSharpChoice{T1, T2}"/>.
    /// Cancellation still propagates as cancellation. This is <c>Async.Catch</c>.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static FSharpAsync<FSharpChoice<T, Exception>> Catch<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.Catch(computation);
    }

    /// <summary>
    /// Converts an already-started task to an F# <c>Async</c> value that awaits the task.
    /// Because the task is already running, F#'s implicit <see cref="CancellationToken"/> cannot
    /// cancel it; prefer <see cref="FromTask{T}(Func{CancellationToken, Task{T}})"/> or
    /// <see cref="ToAsync{T}(Func{CancellationToken, Task{T}})"/> for cancellable work.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="task">The task.</param>
    public static FSharpAsync<T> ToAsync<T>(this Task<T> task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return FSharpAsync.AwaitTask(task);
    }

    /// <summary>
    /// Converts an already-started non-generic task to an F# <c>Async&lt;unit&gt;</c> value that
    /// awaits the task. Because the task is already running, F#'s implicit
    /// <see cref="CancellationToken"/> cannot cancel it; prefer
    /// <see cref="FromTask(Func{CancellationToken, Task})"/> or
    /// <see cref="ToAsync(Func{CancellationToken, Task})"/> for cancellable work.
    /// </summary>
    /// <param name="task">The task.</param>
    public static FSharpAsync<Unit> ToAsync(this Task task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return FSharpAsync.AwaitTask(task);
    }

    /// <summary>
    /// Wraps a cancellation-aware task factory as a cold F# <c>Async</c>. When started, the
    /// computation passes F#'s implicit <c>Async.CancellationToken</c> to
    /// <paramref name="factory"/> and awaits the returned task.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="factory">The delegate that starts the task for a given cancellation token.</param>
    public static FSharpAsync<T> ToAsync<T>(this Func<CancellationToken, Task<T>> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return ExtraTopLevelOperators.DefaultAsyncBuilder.Bind(
            FSharpAsync.CancellationToken,
            FSharpFunc<CancellationToken, FSharpAsync<T>>.FromConverter(cancellationToken =>
            {
                var task = factory(cancellationToken);
                ArgumentNullException.ThrowIfNull(task, nameof(factory));
                return FSharpAsync.AwaitTask(task);
            }));
    }

    /// <summary>
    /// Wraps a cancellation-aware non-generic task factory as a cold F# <c>Async&lt;unit&gt;</c>.
    /// When started, the computation passes F#'s implicit <c>Async.CancellationToken</c> to
    /// <paramref name="factory"/> and awaits the returned task.
    /// </summary>
    /// <param name="factory">The delegate that starts the task for a given cancellation token.</param>
    public static FSharpAsync<Unit> ToAsync(this Func<CancellationToken, Task> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return ExtraTopLevelOperators.DefaultAsyncBuilder.Bind(
            FSharpAsync.CancellationToken,
            FSharpFunc<CancellationToken, FSharpAsync<Unit>>.FromConverter(cancellationToken =>
            {
                var task = factory(cancellationToken);
                ArgumentNullException.ThrowIfNull(task, nameof(factory));
                return FSharpAsync.AwaitTask(task);
            }));
    }

    /// <summary>
    /// Wraps a task factory as a cold F# <c>Async</c> whose task is not started until the F#
    /// computation runs.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="factory">The delegate that starts the task.</param>
    public static FSharpAsync<T> ToAsync<T>(this Func<Task<T>> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return ExtraTopLevelOperators.DefaultAsyncBuilder.Delay(
            FSharpFunc<Unit, FSharpAsync<T>>.FromConverter(_ =>
            {
                var task = factory();
                ArgumentNullException.ThrowIfNull(task, nameof(factory));
                return FSharpAsync.AwaitTask(task);
            }));
    }

    /// <summary>
    /// Wraps a non-generic task factory as a cold F# <c>Async&lt;unit&gt;</c> whose task is not
    /// started until the F# computation runs.
    /// </summary>
    /// <param name="factory">The delegate that starts the task.</param>
    public static FSharpAsync<Unit> ToAsync(this Func<Task> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return ExtraTopLevelOperators.DefaultAsyncBuilder.Delay(
            FSharpFunc<Unit, FSharpAsync<Unit>>.FromConverter(_ =>
            {
                var task = factory();
                ArgumentNullException.ThrowIfNull(task, nameof(factory));
                return FSharpAsync.AwaitTask(task);
            }));
    }

    /// <summary>
    /// Creates a cold, cancellation-aware F# <c>Async</c> from a lambda or delegate that accepts a
    /// <see cref="CancellationToken"/>. Same as
    /// <see cref="ToAsync{T}(Func{CancellationToken, Task{T}})"/>, usable with bare lambdas.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="factory">The delegate that starts the task for a given cancellation token.</param>
    public static FSharpAsync<T> FromTask<T>(Func<CancellationToken, Task<T>> factory) =>
        factory.ToAsync();

    /// <summary>
    /// Creates a cold, cancellation-aware F# <c>Async&lt;unit&gt;</c> from a lambda or delegate
    /// that accepts a <see cref="CancellationToken"/>. Same as
    /// <see cref="ToAsync(Func{CancellationToken, Task})"/>, usable with bare lambdas.
    /// </summary>
    /// <param name="factory">The delegate that starts the task for a given cancellation token.</param>
    public static FSharpAsync<Unit> FromTask(Func<CancellationToken, Task> factory) =>
        factory.ToAsync();

    /// <summary>
    /// Creates a cold F# <c>Async</c> from a task-returning lambda or delegate. Same as
    /// <see cref="ToAsync{T}(Func{Task{T}})"/>, usable with bare lambdas.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="factory">The delegate that starts the task.</param>
    public static FSharpAsync<T> FromTask<T>(Func<Task<T>> factory) =>
        factory.ToAsync();

    /// <summary>
    /// Creates a cold F# <c>Async&lt;unit&gt;</c> from a task-returning lambda or delegate. Same
    /// as <see cref="ToAsync(Func{Task})"/>, usable with bare lambdas.
    /// </summary>
    /// <param name="factory">The delegate that starts the task.</param>
    public static FSharpAsync<Unit> FromTask(Func<Task> factory) =>
        factory.ToAsync();

    private static int ToTimeoutMilliseconds(TimeSpan timeout)
    {
        if (timeout == Timeout.InfiniteTimeSpan)
        {
            return Timeout.Infinite;
        }

        var totalMilliseconds = (long)timeout.TotalMilliseconds;
        if (timeout < TimeSpan.Zero || totalMilliseconds > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeout),
                timeout,
                "Timeout must be non-negative and at most Int32.MaxValue milliseconds, or Timeout.InfiniteTimeSpan.");
        }

        return (int)totalMilliseconds;
    }
}
