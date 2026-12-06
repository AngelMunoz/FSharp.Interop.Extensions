using System.Runtime.CompilerServices;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;

namespace InteropLab.Polyfills.Cs;

/// <summary>Builders for the F# immutable collections from .NET sequences.</summary>
public static class CollectionExtensions
{
    public static FSharpList<T> ToFSharpList<T>(this IEnumerable<T> source) => ListModule.OfSeq(source);

    public static FSharpMap<TKey, TValue> ToFSharpMap<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source) =>
        MapModule.OfSeq(source.Select(pair => Tuple.Create(pair.Key, pair.Value)));

    public static FSharpSet<T> ToFSharpSet<T>(this IEnumerable<T> source) => SetModule.OfSeq(source);

    /// <summary>Prepends one element. 'tail.Cons(head)'.</summary>
    public static FSharpList<T> Cons<T>(this FSharpList<T> tail, T head) => FSharpList<T>.Cons(head, tail);

    /// <summary>The list as a read-only collection, for code that needs 'Count'.</summary>
    public static IReadOnlyCollection<T> AsReadOnlyCollection<T>(this FSharpList<T> list) => list;
}

/// <summary>Conversions between F# Async and Task.</summary>
public static class AsyncExtensions
{
    /// <summary>An F# Async as a Task, so that 'await' works.</summary>
    public static Task<T> AsTask<T>(this FSharpAsync<T> computation) =>
        FSharpAsync.StartAsTask(computation, null, null);

    public static Task<T> AsTask<T>(this FSharpAsync<T> computation, CancellationToken cancellationToken) =>
        FSharpAsync.StartAsTask(computation, null, cancellationToken);

    public static FSharpAsync<T> ToAsync<T>(this Task<T> task) => FSharpAsync.AwaitTask(task);
}

/// <summary>Subscriptions for F# events that are not CLI events.</summary>
public static class EventExtensions
{
    /// <summary>
    /// Adds a handler to an F# 'IEvent'. The event is also IObservable&lt;T&gt;.
    /// Dispose the result to remove the handler.
    /// </summary>
    public static IDisposable Subscribe<T>(this IEvent<FSharpHandler<T>, T> source, Action<T> handler) =>
        source.Subscribe(new ActionObserver<T>(handler));

    private sealed class ActionObserver<T>(Action<T> action) : IObserver<T>
    {
        public void OnNext(T value) => action(value);

        public void OnError(Exception error) => throw error;

        public void OnCompleted()
        {
        }
    }
}
