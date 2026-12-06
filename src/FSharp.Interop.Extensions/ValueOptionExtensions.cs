using System.Diagnostics.CodeAnalysis;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Extension methods and factories for <see cref="FSharpValueOption{T}"/>, the F# <c>voption</c>
/// type. It is a struct, so <c>ValueNone</c> is not a null reference and no null check is necessary.
/// </summary>
/// <remarks>
/// <para>
/// The combinators have the semantics of the F# <c>ValueOption</c> module functions. They take
/// a .NET delegate instead of an F# function value, so a lambda goes directly into the call.
/// </para>
/// <para>
/// <see cref="TryGetValue{T}"/> uses <see cref="MaybeNullWhenAttribute"/> in the shape of
/// <c>Dictionary&lt;TKey, TValue&gt;.TryGetValue</c>, so nullable payloads such as
/// <c>FSharpValueOption&lt;string?&gt;</c> keep their nullability in C#.
/// <see cref="GetValueOrDefault{T}(FSharpValueOption{T})"/> has a nullable type parameter; F# code
/// does not need these members because it has pattern matching.
/// </para>
/// </remarks>
public static class ValueOptionExtensions
{
    /// <summary>Returns <see langword="true"/> when the option holds a value.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    public static bool IsSome<T>(this FSharpValueOption<T> option) => option.IsValueSome;

    /// <summary>Returns <see langword="true"/> when the option is <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    public static bool IsNone<T>(this FSharpValueOption<T> option) => option.IsValueNone;

    /// <summary>
    /// Reads the value in one call, in the shape of <c>Dictionary.TryGetValue</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="value">The value when the method returns <see langword="true"/>. Otherwise <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when the option holds a value.</returns>
    public static bool TryGetValue<T>(this FSharpValueOption<T> option, [MaybeNullWhen(false)] out T value)
    {
        if (option.IsValueSome)
        {
            value = option.Value;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Returns the value, or <see langword="default"/> for <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    public static T? GetValueOrDefault<T>(this FSharpValueOption<T> option) =>
        option.IsValueSome ? option.Value : default;

    /// <summary>Returns the value, or <paramref name="fallback"/> for <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="fallback">The value to use for <c>ValueNone</c>.</param>
    public static T GetValueOrDefault<T>(this FSharpValueOption<T> option, T fallback) =>
        option.IsValueSome ? option.Value : fallback;

    /// <summary>
    /// Keeps the option when its value satisfies <paramref name="predicate"/>. Returns
    /// <c>ValueNone</c> otherwise. This is <c>ValueOption.filter</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="predicate">The condition for the value.</param>
    public static FSharpValueOption<T> Where<T>(this FSharpValueOption<T> option, Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return option.IsValueSome && predicate(option.Value) ? option : FSharpValueOption<T>.ValueNone;
    }

    /// <summary>
    /// Transforms the value with <paramref name="map"/>. <c>ValueNone</c> stays <c>ValueNone</c>.
    /// This is <c>ValueOption.map</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the transformed value.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="map">The transformation of the value.</param>
    public static FSharpValueOption<TResult> Map<T, TResult>(this FSharpValueOption<T> option, Func<T, TResult> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return option.IsValueSome ? FSharpValueOption<TResult>.NewValueSome(map(option.Value)) : FSharpValueOption<TResult>.ValueNone;
    }

    /// <summary>
    /// Transforms the value with <paramref name="bind"/>, a function that returns a value option
    /// itself. <c>ValueNone</c> stays <c>ValueNone</c>. This is <c>ValueOption.bind</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the value of the returned option.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="bind">The function to apply to the value.</param>
    public static FSharpValueOption<TResult> Bind<T, TResult>(this FSharpValueOption<T> option, Func<T, FSharpValueOption<TResult>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);
        return option.IsValueSome ? bind(option.Value) : FSharpValueOption<TResult>.ValueNone;
    }

    /// <summary>
    /// Handles both cases in one call. The wrong-field read of <c>Value</c> on <c>ValueNone</c>,
    /// which throws, cannot occur.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="some">Handles the value of <c>ValueSome</c>.</param>
    /// <param name="none">Handles <c>ValueNone</c>.</param>
    public static TResult Match<T, TResult>(this FSharpValueOption<T> option, Func<T, TResult> some, Func<TResult> none)
    {
        ArgumentNullException.ThrowIfNull(some);
        ArgumentNullException.ThrowIfNull(none);
        return option.IsValueSome ? some(option.Value) : none();
    }

    /// <summary>Calls <paramref name="action"/> with the value. Does nothing for <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    /// <param name="action">The action for the value.</param>
    public static void Iterate<T>(this FSharpValueOption<T> option, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (option.IsValueSome)
        {
            action(option.Value);
        }
    }

    /// <summary>
    /// The value as a sequence of zero or one elements, for LINQ and <see langword="foreach"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    public static IEnumerable<T> ToEnumerable<T>(this FSharpValueOption<T> option)
    {
        if (option.IsValueSome)
        {
            yield return option.Value;
        }
    }

    /// <summary>Converts to <see cref="Nullable{T}"/>. <c>ValueNone</c> becomes a nullable without a value.</summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="option">The option.</param>
    public static T? ToNullable<T>(this FSharpValueOption<T> option) where T : struct =>
        option.IsValueSome ? new T?(option.Value) : null;

    /// <summary>Converts to a nullable reference. <c>ValueNone</c> becomes <see langword="null"/>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="option">The option.</param>
    public static T? ToObj<T>(this FSharpValueOption<T> option) where T : class =>
        option.IsValueSome ? option.Value : null;

    /// <summary>Converts to the reference option type <see cref="FSharpOption{T}"/>. <c>ValueNone</c> becomes <c>None</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    public static FSharpOption<T>? ToOption<T>(this FSharpValueOption<T> option) =>
        option.IsValueSome ? FSharpOption<T>.Some(option.Value) : null;

    /// <summary>Wraps a value in <c>ValueSome</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    public static FSharpValueOption<T> Some<T>(T value) => FSharpValueOption<T>.NewValueSome(value);

    /// <summary>A <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    public static FSharpValueOption<T> None<T>() => FSharpValueOption<T>.ValueNone;

    /// <summary>Converts a <see cref="Nullable{T}"/> without a value to <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="value">The nullable value.</param>
    public static FSharpValueOption<T> OfNullable<T>(T? value) where T : struct =>
        value.HasValue ? FSharpValueOption<T>.NewValueSome(value.Value) : FSharpValueOption<T>.ValueNone;

    /// <summary>Converts a <see langword="null"/> reference to <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="value">The nullable reference.</param>
    public static FSharpValueOption<T> OfObj<T>(T? value) where T : class =>
        value is null ? FSharpValueOption<T>.ValueNone : FSharpValueOption<T>.NewValueSome(value);

    /// <summary>
    /// Converts a <see cref="Nullable{T}"/> to a value option. Without a value, the result is
    /// <c>ValueNone</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value. It must be a value type.</typeparam>
    /// <param name="value">The nullable value.</param>
    /// <remarks>
    /// The receiver must have a nullable type, such as <c>int?</c>. C# cannot infer the type
    /// argument from a value of the non-nullable type, so <c>5.ToValueOption()</c> does not
    /// compile. Use <see cref="Some{T}(T)"/> to wrap a value that is not nullable.
    /// </remarks>
    public static FSharpValueOption<T> ToValueOption<T>(this T? value) where T : struct =>
        value.HasValue ? FSharpValueOption<T>.NewValueSome(value.Value) : FSharpValueOption<T>.ValueNone;

    /// <summary>Converts a nullable reference to a value option. For <see langword="null"/>, the result is <c>ValueNone</c>.</summary>
    /// <typeparam name="T">The type of the value. It must be a reference type.</typeparam>
    /// <param name="value">The nullable reference.</param>
    public static FSharpValueOption<T> ToValueOption<T>(this T? value) where T : class =>
        value is null ? FSharpValueOption<T>.ValueNone : FSharpValueOption<T>.NewValueSome(value);
}
