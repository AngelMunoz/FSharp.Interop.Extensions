using Microsoft.FSharp.Core;

namespace InteropLab.Polyfills.Cs;

/// <summary>Extension methods for the F# Result type.</summary>
public static class ResultExtensions
{
    public static FSharpResult<TResult, TError> Map<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, TResult> map) =>
        result.IsOk
            ? FSharpResult<TResult, TError>.NewOk(map(result.ResultValue))
            : FSharpResult<TResult, TError>.NewError(result.ErrorValue);

    public static FSharpResult<T, TResultError> MapError<T, TError, TResultError>(this FSharpResult<T, TError> result, Func<TError, TResultError> mapError) =>
        result.IsOk
            ? FSharpResult<T, TResultError>.NewOk(result.ResultValue)
            : FSharpResult<T, TResultError>.NewError(mapError(result.ErrorValue));

    public static FSharpResult<TResult, TError> Bind<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, FSharpResult<TResult, TError>> bind) =>
        result.IsOk ? bind(result.ResultValue) : FSharpResult<TResult, TError>.NewError(result.ErrorValue);

    /// <summary>
    /// Removes the result in one call. The two wrong-field reads
    /// ('ErrorValue' on Ok, 'ResultValue' on Error) cannot occur.
    /// </summary>
    public static TResult Match<T, TResult, TError>(this FSharpResult<T, TError> result, Func<T, TResult> ok, Func<TError, TResult> error) =>
        result.IsOk ? ok(result.ResultValue) : error(result.ErrorValue);

    public static T GetOkOrDefault<T, TError>(this FSharpResult<T, TError> result, T fallback) =>
        result.IsOk ? result.ResultValue : fallback;

    /// <summary>The Ok value, or an exception that holds the error.</summary>
    public static T Unwrap<T, TError>(this FSharpResult<T, TError> result) =>
        result.IsOk ? result.ResultValue : throw new InvalidOperationException($"Result is Error: {result.ErrorValue}");

    public static void Iterate<T, TError>(this FSharpResult<T, TError> result, Action<T> action)
    {
        if (result.IsOk)
        {
            action(result.ResultValue);
        }
    }

    public static FSharpOption<T>? ToOption<T, TError>(this FSharpResult<T, TError> result) =>
        result.IsOk ? FSharpOption<T>.Some(result.ResultValue) : null;
}

/// <summary>Extension methods for the F# Choice types with two and three cases.</summary>
public static class ChoiceExtensions
{
    public static TResult Match<T1, T2, TResult>(this FSharpChoice<T1, T2> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2) =>
        choice.IsChoice1Of2
            ? choice1(((FSharpChoice<T1, T2>.Choice1Of2)choice).Item)
            : choice2(((FSharpChoice<T1, T2>.Choice2Of2)choice).Item);

    public static TResult Match<T1, T2, T3, TResult>(this FSharpChoice<T1, T2, T3> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3) =>
        choice switch
        {
            FSharpChoice<T1, T2, T3>.Choice1Of3 c => choice1(c.Item),
            FSharpChoice<T1, T2, T3>.Choice2Of3 c => choice2(c.Item),
            _ => choice3(((FSharpChoice<T1, T2, T3>.Choice3Of3)choice).Item),
        };
}
