using System.Diagnostics.CodeAnalysis;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Extension methods for <see cref="FSharpResult{T,TError}"/>, the F# <c>Result</c> type.
/// </summary>
/// <remarks>
/// <para>
/// <c>Result</c> is a struct. A read of the field of the other case, such as <c>ErrorValue</c> on
/// <c>Ok</c>, gives <see langword="null"/> or the default value and no exception. The methods here
/// read a field only in the case where it holds a value.
/// </para>
/// <para>
/// The combinators have the semantics of the F# <c>Result</c> module functions. They take a .NET
/// delegate instead of an F# function value, so a lambda goes directly into the call.
/// </para>
/// <para>
/// <see cref="TryGetOk{T, TError}"/> and
/// <see cref="TryGetError{T, TError}"/> have a nullable type
/// parameter. F# code that calls them with a reference-type payload gets the null state. With a
/// value-type payload, the F# compiler warns with FS3265, because F# has no <c>int | null</c>.
/// F# code does not need the members: it has pattern matching.
/// </para>
/// </remarks>
public static class ResultExtensions
{
    /// <summary>
    /// Transforms the <c>Ok</c> value with <paramref name="map"/>. <c>Error</c> stays unchanged.
    /// This is <c>Result.map</c>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TResult">The type of the transformed <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="map">The transformation of the <c>Ok</c> value.</param>
    public static FSharpResult<TResult, TError> Map<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, TResult> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return result.IsOk
            ? FSharpResult<TResult, TError>.NewOk(map(result.ResultValue))
            : FSharpResult<TResult, TError>.NewError(result.ErrorValue);
    }

    /// <summary>
    /// Transforms the <c>Error</c> value with <paramref name="mapError"/>. <c>Ok</c> stays
    /// unchanged. This is <c>Result.mapError</c>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <typeparam name="TResultError">The type of the transformed <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="mapError">The transformation of the <c>Error</c> value.</param>
    public static FSharpResult<T, TResultError> MapError<T, TError, TResultError>(this FSharpResult<T, TError> result, Func<TError, TResultError> mapError)
    {
        ArgumentNullException.ThrowIfNull(mapError);
        return result.IsOk
            ? FSharpResult<T, TResultError>.NewOk(result.ResultValue)
            : FSharpResult<T, TResultError>.NewError(mapError(result.ErrorValue));
    }

    /// <summary>
    /// Transforms the <c>Ok</c> value with <paramref name="bind"/>, a function that returns a
    /// result itself. <c>Error</c> stays unchanged. This is <c>Result.bind</c>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TResult">The type of the <c>Ok</c> value of the returned result.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="bind">The function to apply to the <c>Ok</c> value.</param>
    public static FSharpResult<TResult, TError> Bind<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, FSharpResult<TResult, TError>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);
        return result.IsOk ? bind(result.ResultValue) : FSharpResult<TResult, TError>.NewError(result.ErrorValue);
    }

    /// <summary>
    /// Handles both cases in one call. The two wrong-field reads, <c>ErrorValue</c> on <c>Ok</c>
    /// and <c>ResultValue</c> on <c>Error</c>, cannot occur.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="ok">Handles the <c>Ok</c> value.</param>
    /// <param name="error">Handles the <c>Error</c> value.</param>
    public static TResult Match<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, TResult> ok, Func<TError, TResult> error)
    {
        ArgumentNullException.ThrowIfNull(ok);
        ArgumentNullException.ThrowIfNull(error);
        return result.IsOk ? ok(result.ResultValue) : error(result.ErrorValue);
    }

    /// <summary>
    /// Reads the <c>Ok</c> value in one call, in the shape of <c>Dictionary.TryGetValue</c>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="value">The <c>Ok</c> value when the method returns <see langword="true"/>. Otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the result is <c>Ok</c>.</returns>
    public static bool TryGetOk<T, TError>(this FSharpResult<T, TError> result, [NotNullWhen(true)] out T? value)
    {
        if (result.IsOk)
        {
            value = result.ResultValue!;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Reads the <c>Error</c> value in one call, in the shape of <c>Dictionary.TryGetValue</c>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="error">The <c>Error</c> value when the method returns <see langword="true"/>. Otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the result is <c>Error</c>.</returns>
    public static bool TryGetError<T, TError>(this FSharpResult<T, TError> result, [NotNullWhen(true)] out TError? error)
    {
        if (result.IsError)
        {
            error = result.ErrorValue!;
            return true;
        }

        error = default;
        return false;
    }

    /// <summary>Returns the <c>Ok</c> value, or <paramref name="fallback"/> for <c>Error</c>.</summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="fallback">The value to use for <c>Error</c>.</param>
    public static T GetOkOrDefault<T, TError>(this FSharpResult<T, TError> result, T fallback) =>
        result.IsOk ? result.ResultValue : fallback;

    /// <summary>
    /// Returns the <c>Ok</c> value. Throws for <c>Error</c>. Use it when the <c>Error</c> case is
    /// not recoverable, the same as <see cref="Enumerable.First{TSource}(IEnumerable{TSource})"/>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <exception cref="InvalidOperationException">The result is <c>Error</c>. The message holds the <c>Error</c> value.</exception>
    public static T Unwrap<T, TError>(this FSharpResult<T, TError> result) =>
        result.IsOk ? result.ResultValue : throw new InvalidOperationException($"Result is Error: {result.ErrorValue}");

    /// <summary>Calls <paramref name="action"/> with the <c>Ok</c> value. Does nothing for <c>Error</c>.</summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="action">The action for the <c>Ok</c> value.</param>
    public static void Iterate<T, TError>(this FSharpResult<T, TError> result, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (result.IsOk)
        {
            action(result.ResultValue);
        }
    }

    /// <summary>
    /// The <c>Ok</c> value as a sequence of zero or one elements, for LINQ and
    /// <see langword="foreach"/>.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    public static IEnumerable<T> ToEnumerable<T, TError>(this FSharpResult<T, TError> result)
    {
        if (result.IsOk)
        {
            yield return result.ResultValue;
        }
    }

    /// <summary>Keeps the <c>Ok</c> value as an option. <c>Error</c> becomes <c>None</c>.</summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    public static FSharpOption<T>? ToOption<T, TError>(this FSharpResult<T, TError> result) =>
        result.IsOk ? FSharpOption<T>.Some(result.ResultValue) : null;

    /// <summary>
    /// Deconstructs to a flag and both fields, so that <c>var (isOk, value, error) = result</c>
    /// and the positional pattern <c>result is (true, var value, _)</c> work. Read a field only
    /// in the case where it holds a value.
    /// </summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="isOk"><see langword="true"/> when the result is <c>Ok</c>.</param>
    /// <param name="value">The <c>Ok</c> value for <c>Ok</c>. Otherwise <see langword="null"/>.</param>
    /// <param name="error">The <c>Error</c> value for <c>Error</c>. Otherwise <see langword="null"/>.</param>
    public static void Deconstruct<T, TError>(this FSharpResult<T, TError> result, out bool isOk, out T? value, out TError? error)
    {
        if (result.IsOk)
        {
            isOk = true;
            value = result.ResultValue;
            error = default;
        }
        else
        {
            isOk = false;
            value = default;
            error = result.ErrorValue;
        }
    }
}
