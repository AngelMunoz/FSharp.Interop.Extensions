using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Conversions between <see cref="FSharpAsync{T}"/>, the F# <c>Async</c> type, and
/// <see cref="Task"/> / <see cref="Task{TResult}"/>.
/// </summary>
/// <remarks>
/// <para>
/// C# and G# cannot await an F# <c>Async</c> value. It has no awaiter. <see cref="GetAwaiter{T}(FSharpAsync{T})"/>
/// supplies one for C#. G# does not use extension methods in <c>await</c>, so G# calls
/// <see cref="AsTask{T}(FSharpAsync{T})"/> first.
/// </para>
/// <para>
/// An F# <c>Async</c> value is a description of a computation, not a running operation. Each
/// conversion to a task starts the computation. To await the same value twice runs it twice.
/// </para>
/// </remarks>
public static class AsyncExtensions
{
    /// <summary>
    /// Starts the computation and returns its task, so that <see langword="await"/> works in G#
    /// and in C#.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static Task<T> AsTask<T>(this FSharpAsync<T> computation)
    {
        ArgumentNullException.ThrowIfNull(computation);
        return FSharpAsync.StartAsTask(computation, null, null);
    }

    /// <summary>
    /// Starts the computation and returns its task. The cancellation token cancels the task.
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
    /// The awaiter that lets C# await an F# <c>Async</c> value directly:
    /// <c>await computation</c>. It starts the computation.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="computation">The F# computation.</param>
    public static TaskAwaiter<T> GetAwaiter<T>(this FSharpAsync<T> computation) =>
        computation.AsTask().GetAwaiter();

    /// <summary>Converts a task to an F# <c>Async</c> value that awaits the task.</summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="task">The task.</param>
    public static FSharpAsync<T> ToAsync<T>(this Task<T> task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return FSharpAsync.AwaitTask(task);
    }

    /// <summary>Converts a non-generic task to an F# <c>Async&lt;unit&gt;</c> value that awaits the task.</summary>
    /// <param name="task">The task.</param>
    public static FSharpAsync<Unit> ToAsync(this Task task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return FSharpAsync.AwaitTask(task);
    }
}
