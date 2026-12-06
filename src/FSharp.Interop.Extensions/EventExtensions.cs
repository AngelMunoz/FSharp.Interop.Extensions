using System.Runtime.ExceptionServices;
using Microsoft.FSharp.Control;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Subscription to F# events that are not CLI events.
/// </summary>
/// <remarks>
/// <para>
/// An F# event with the <c>CLIEvent</c> attribute is a standard .NET event. <c>+=</c> works in
/// C# and in G#. An event without the attribute is an <see cref="IEvent{TDelegate,TArgs}"/>,
/// which is also an <see cref="IObservable{T}"/>. It has no <c>Add</c> in the other languages.
/// <see cref="Subscribe{TDelegate,TArgs}(IEvent{TDelegate,TArgs}, Action{TArgs})"/> takes a
/// lambda, where the raw way needs an <see cref="IObserver{T}"/>.
/// </para>
/// <para>
/// The observer here is public, for code that needs an <see cref="IObserver{T}"/> directly.
/// </para>
/// </remarks>
public static class EventExtensions
{
    /// <summary>
    /// Adds a handler to an F# event. Dispose the result to remove the handler.
    /// </summary>
    /// <typeparam name="TDelegate">The delegate type of the event, such as <see cref="FSharpHandler{T}"/>.</typeparam>
    /// <typeparam name="TArgs">The type of the event argument.</typeparam>
    /// <param name="source">The F# event.</param>
    /// <param name="handler">The handler for the event argument.</param>
    public static IDisposable Subscribe<TDelegate, TArgs>(this IEvent<TDelegate, TArgs> source, Action<TArgs> handler)
        where TDelegate : Delegate
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(handler);
        return source.Subscribe(new ActionObserver<TArgs>(handler));
    }
}

/// <summary>
/// An <see cref="IObserver{T}"/> made of delegates, for the interfaces of the reactive
/// extensions that F# events implement.
/// </summary>
/// <typeparam name="T">The type of the values.</typeparam>
/// <remarks>
/// <para>
/// Without <paramref name="onError"/>, an error is rethrown with its original stack trace to the
/// code that published it, the same as an observer without a handler in the reactive extensions.
/// Without <paramref name="onCompleted"/>, the completion does nothing.
/// </para>
/// </remarks>
public sealed class ActionObserver<T>(
    Action<T> onNext,
    Action<Exception>? onError = null,
    Action? onCompleted = null) : IObserver<T>
{
    private readonly Action<T> _onNext = onNext ?? throw new ArgumentNullException(nameof(onNext));

    /// <inheritdoc />
    public void OnNext(T value) => _onNext(value);

    /// <inheritdoc />
    public void OnError(Exception error)
    {
        ArgumentNullException.ThrowIfNull(error);
        if (onError is not null)
        {
            onError(error);
            return;
        }

        ExceptionDispatchInfo.Throw(error);
    }

    /// <inheritdoc />
    public void OnCompleted() => onCompleted?.Invoke();
}
