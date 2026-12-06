using System.Runtime.CompilerServices;
using Microsoft.FSharp.Core;

namespace InteropLab.Polyfills.Cs;

/// <summary>
/// Extension methods for the F# option type. The receiver is nullable,
/// because 'None' is a null reference at run time.
/// </summary>
public static class OptionExtensions
{
    public static bool IsSome<T>(this FSharpOption<T>? option) => FSharpOption<T>.get_IsSome(option);

    public static bool IsNone<T>(this FSharpOption<T>? option) => option is null;

    /// <summary>The value, or 'default' for 'None'.</summary>
    public static T? GetValueOrDefault<T>(this FSharpOption<T>? option) => option is null ? default : option.Value;

    /// <summary>The value, or the given fallback for 'None'.</summary>
    public static T GetValueOrDefault<T>(this FSharpOption<T>? option, T fallback) => option is null ? fallback : option.Value;

    public static FSharpOption<T>? Where<T>(this FSharpOption<T>? option, Func<T, bool> predicate) =>
        option is not null && predicate(option.Value) ? option : null;

    public static FSharpOption<TResult>? Map<T, TResult>(this FSharpOption<T>? option, Func<T, TResult> map) =>
        option is null ? null : FSharpOption<TResult>.Some(map(option.Value));

    public static FSharpOption<TResult>? Bind<T, TResult>(this FSharpOption<T>? option, Func<T, FSharpOption<TResult>?> bind) =>
        option is null ? null : bind(option.Value);

    /// <summary>Removes the option in one call. No null check and no 'Value' are necessary.</summary>
    public static TResult Match<T, TResult>(this FSharpOption<T>? option, Func<T, TResult> some, Func<TResult> none) =>
        option is null ? none() : some(option.Value);

    public static void Iterate<T>(this FSharpOption<T>? option, Action<T> action)
    {
        if (option is not null)
        {
            action(option.Value);
        }
    }

    /// <summary>Zero or one elements. This lets LINQ and 'foreach' handle 'None'.</summary>
    public static IEnumerable<T> ToEnumerable<T>(this FSharpOption<T>? option)
    {
        if (option is not null)
        {
            yield return option.Value;
        }
    }

    public static T? ToNullable<T>(this FSharpOption<T>? option) where T : struct => option is null ? null : option.Value;

    public static FSharpOption<T>? OfNullable<T>(T? value) where T : struct => value.HasValue ? FSharpOption<T>.Some(value.Value) : null;

    public static FSharpOption<T>? OfObj<T>(T? value) where T : class => value is null ? null : FSharpOption<T>.Some(value);

    /// <summary>
    /// A 'None' with the nullable type. 'FSharpOption&lt;T&gt;.None' has a platform
    /// type in G#, because FSharp.Core has no nullable annotations. G# checks for
    /// nil when that value is a receiver or goes into a non-null variable
    /// (see 'RawOptions' in the G# consumer).
    /// </summary>
    public static FSharpOption<T>? None<T>() => null;

    public static T? ToObj<T>(this FSharpOption<T>? option) where T : class => option is null ? null : option.Value;

    public static FSharpValueOption<T> ToValueOption<T>(this FSharpOption<T>? option) =>
        option is null ? FSharpValueOption<T>.ValueNone : FSharpValueOption<T>.NewValueSome(option.Value);
}

/// <summary>Extension methods for the F# ValueOption type.</summary>
public static class ValueOptionExtensions
{
    public static bool IsSome<T>(this FSharpValueOption<T> option) => option.IsValueSome;

    public static bool IsNone<T>(this FSharpValueOption<T> option) => option.IsValueNone;

    public static T GetValueOrDefault<T>(this FSharpValueOption<T> option) => option.IsValueSome ? option.Value : default!;

    public static FSharpValueOption<TResult> Map<T, TResult>(this FSharpValueOption<T> option, Func<T, TResult> map) =>
        option.IsValueSome ? FSharpValueOption<TResult>.NewValueSome(map(option.Value)) : FSharpValueOption<TResult>.ValueNone;

    public static TResult Match<T, TResult>(this FSharpValueOption<T> option, Func<T, TResult> some, Func<TResult> none) =>
        option.IsValueSome ? some(option.Value) : none();

    public static FSharpOption<T>? ToOption<T>(this FSharpValueOption<T> option) =>
        option.IsValueSome ? FSharpOption<T>.Some(option.Value) : null;

    public static T? ToNullable<T>(this FSharpValueOption<T> option) where T : struct => option.IsValueSome ? option.Value : null;
}
