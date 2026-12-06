using System.Diagnostics.CodeAnalysis;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Extension methods and factories for <see cref="FSharpOption{T}"/>, the F# <c>option</c> type.
/// </summary>
/// <remarks>
/// <para>
/// F# represents <c>None</c> as a null reference, so the type of an option value is nullable in
/// every other CLR language. Every method here takes a nullable receiver and accepts a
/// <c>None</c> without dereferencing it.
/// </para>
/// <para>
/// The combinators have the semantics of the F# <c>Option</c> module functions. They take a .NET
/// delegate instead of an F# function value, so a lambda goes directly into the call.
/// </para>
/// <para>
/// <see cref="TryGetValue{T}"/> and <see cref="GetValueOrDefault{T}(FSharpOption{T}?)"/>
/// have a nullable type parameter. F# code that calls them with a reference-type payload gets
/// the null state. With a value-type payload, the F# compiler warns with FS3265, because F# has
/// no <c>int | null</c>. F# code does not need the members: it has pattern matching.
/// </para>
/// </remarks>
public static class OptionExtensions
{
    /// <summary>Returns <see langword="true"/> when the option holds a value.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static bool IsSome<T>(this FSharpOption<T>? option) => option is not null;

    /// <summary>Returns <see langword="true"/> when the option is <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static bool IsNone<T>(this FSharpOption<T>? option) => option is null;

    /// <summary>
    /// Reads the value in one call, in the shape of <c>Dictionary.TryGetValue</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="value">The value when the method returns <see langword="true"/>. Otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the option holds a value.</returns>
    public static bool TryGetValue<T>(this FSharpOption<T>? option, [NotNullWhen(true)] out T? value)
    {
        if (option is null)
        {
            value = default;
            return false;
        }

        // FSharp.Core has no null state in its metadata. The "!" states the assumption of
        // F# that a Some holds a value. The same "!" is in the other TryGet members.
        value = option.Value!;
        return true;
    }

    /// <summary>Returns the value, or <see langword="default"/> for <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static T? GetValueOrDefault<T>(this FSharpOption<T>? option) =>
        option is null ? default : option.Value;

    /// <summary>Returns the value, or <paramref name="fallback"/> for <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="fallback">The value to use for <c>None</c>.</param>
    public static T GetValueOrDefault<T>(this FSharpOption<T>? option, T fallback) =>
        option is null ? fallback : option.Value;

    /// <summary>
    /// Keeps the option when its value satisfies <paramref name="predicate"/>. Returns <c>None</c>
    /// otherwise. This is <c>Option.filter</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="predicate">The condition for the value.</param>
    public static FSharpOption<T>? Where<T>(this FSharpOption<T>? option, Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return option is not null && predicate(option.Value) ? option : null;
    }

    /// <summary>
    /// Transforms the value with <paramref name="map"/>. <c>None</c> stays <c>None</c>. This is
    /// <c>Option.map</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the transformed value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="map">The transformation of the value.</param>
    public static FSharpOption<TResult>? Map<T, TResult>(this FSharpOption<T>? option, Func<T, TResult> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return option is null ? null : FSharpOption<TResult>.Some(map(option.Value));
    }

    /// <summary>
    /// Transforms the value with <paramref name="bind"/>, a function that returns an option
    /// itself. <c>None</c> stays <c>None</c>. This is <c>Option.bind</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the value of the returned option.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="bind">The function to apply to the value.</param>
    public static FSharpOption<TResult>? Bind<T, TResult>(this FSharpOption<T>? option, Func<T, FSharpOption<TResult>?> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);
        return option is null ? null : bind(option.Value);
    }

    /// <summary>
    /// Handles both cases in one call, so that no null check and no <c>Value</c> are necessary.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="some">Handles the value of <c>Some</c>.</param>
    /// <param name="none">Handles <c>None</c>.</param>
    public static TResult Match<T, TResult>(this FSharpOption<T>? option, Func<T, TResult> some, Func<TResult> none)
    {
        ArgumentNullException.ThrowIfNull(some);
        ArgumentNullException.ThrowIfNull(none);
        return option is null ? none() : some(option.Value);
    }

    /// <summary>Calls <paramref name="action"/> with the value. Does nothing for <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    /// <param name="action">The action for the value.</param>
    public static void Iterate<T>(this FSharpOption<T>? option, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (option is not null)
        {
            action(option.Value);
        }
    }

    /// <summary>
    /// The value as a sequence of zero or one elements, for LINQ and <see langword="foreach"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static IEnumerable<T> ToEnumerable<T>(this FSharpOption<T>? option)
    {
        if (option is not null)
        {
            yield return option.Value;
        }
    }

    /// <summary>Converts to <see cref="Nullable{T}"/>. <c>None</c> becomes a nullable without a value.</summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static T? ToNullable<T>(this FSharpOption<T>? option) where T : struct =>
        option is null ? null : new T?(option.Value);

    /// <summary>Converts to a nullable reference. <c>None</c> becomes <see langword="null"/>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static T? ToObj<T>(this FSharpOption<T>? option) where T : class =>
        option is null ? null : option.Value;

    /// <summary>Converts to the struct option type <see cref="FSharpValueOption{T}"/>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    public static FSharpValueOption<T> ToValueOption<T>(this FSharpOption<T>? option) =>
        option is null ? FSharpValueOption<T>.ValueNone : FSharpValueOption<T>.NewValueSome(option.Value);

    /// <summary>
    /// Wraps a value in <c>Some</c>. Unlike <see cref="FSharpOption{T}.Some"/>, the result has a
    /// non-nullable type, so no nil check is necessary in languages that check for null.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    public static FSharpOption<T> Some<T>(T value) => FSharpOption<T>.Some(value);

    /// <summary>
    /// A <c>None</c> with a nullable type. <c>FSharpOption&lt;T&gt;.None</c> has no null state in
    /// its metadata, and G# then checks the value for nil when it becomes a receiver or goes into
    /// a non-null variable. The value here has the nullable type, so G# does not check it.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    public static FSharpOption<T>? None<T>() => null;

    /// <summary>Converts a <see cref="Nullable{T}"/> without a value to <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="value">The nullable value.</param>
    public static FSharpOption<T>? OfNullable<T>(T? value) where T : struct =>
        value.HasValue ? FSharpOption<T>.Some(value.Value) : null;

    /// <summary>Converts a <see langword="null"/> reference to <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="value">The nullable reference.</param>
    public static FSharpOption<T>? OfObj<T>(T? value) where T : class =>
        value is null ? null : FSharpOption<T>.Some(value);

    /// <summary>
    /// Converts a <see cref="Nullable{T}"/> to an option. Without a value, the result is
    /// <c>None</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="value">The nullable value.</param>
    /// <remarks>
    /// The receiver must have a nullable type, such as <c>int?</c>. C# cannot infer the type
    /// argument from a value of the non-nullable type, so <c>5.ToOption()</c> does not compile.
    /// Use <see cref="Some{T}(T)"/> to wrap a value that is not nullable.
    /// </remarks>
    public static FSharpOption<T>? ToOption<T>(this T? value) where T : struct =>
        value.HasValue ? FSharpOption<T>.Some(value.Value) : null;

    /// <summary>Converts a nullable reference to an option. For <see langword="null"/>, the result is <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="value">The nullable reference.</param>
    public static FSharpOption<T>? ToOption<T>(this T? value) where T : class =>
        value is null ? null : FSharpOption<T>.Some(value);
}
