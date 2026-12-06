namespace InteropLab.Polyfills.Fs

open System
open System.Runtime.CompilerServices
open Microsoft.FSharp.Core

/// <summary>Extension methods for the F# Result type.</summary>
[<Extension; Sealed; AbstractClass>]
type ResultExtensions =

    [<Extension>]
    static member Map(result: Result<'T, 'TError>, map: Func<'T, 'TResult>) : Result<'TResult, 'TError> =
        Result.map map.Invoke result

    [<Extension>]
    static member MapError
        (result: Result<'T, 'TError>, mapError: Func<'TError, 'TResultError>)
        : Result<'T, 'TResultError> =
        Result.mapError mapError.Invoke result

    [<Extension>]
    static member Bind
        (result: Result<'T, 'TError>, bind: Func<'T, Result<'TResult, 'TError>>)
        : Result<'TResult, 'TError> =
        Result.bind bind.Invoke result

    /// <summary>
    /// Removes the result in one call. The two wrong-field reads
    /// ('ErrorValue' on Ok, 'ResultValue' on Error) cannot occur.
    /// </summary>
    [<Extension>]
    static member Match
        (result: Result<'T, 'TError>, ok: Func<'T, 'TResult>, error: Func<'TError, 'TResult>)
        : 'TResult =
        match result with
        | Ok value -> ok.Invoke value
        | Error e -> error.Invoke e

    [<Extension>]
    static member GetOkOrDefault(result: Result<'T, 'TError>, fallback: 'T) : 'T =
        match result with
        | Ok value -> value
        | Error _ -> fallback

    /// <summary>The Ok value, or an exception that holds the error.</summary>
    [<Extension>]
    static member Unwrap(result: Result<'T, 'TError>) : 'T =
        match result with
        | Ok value -> value
        | Error e -> raise (InvalidOperationException(sprintf "Result is Error: %O" e))

    [<Extension>]
    static member Iterate(result: Result<'T, 'TError>, action: Action<'T>) : unit =
        match result with
        | Ok value -> action.Invoke value
        | Error _ -> ()

    [<Extension>]
    static member ToOption(result: Result<'T, 'TError>) : 'T option =
        match result with
        | Ok value -> Some value
        | Error _ -> None

/// <summary>Extension methods for the F# Choice types with two and three cases.</summary>
[<Extension; Sealed; AbstractClass>]
type ChoiceExtensions =

    [<Extension>]
    static member Match
        (choice: Choice<'T1, 'T2>, choice1: Func<'T1, 'TResult>, choice2: Func<'T2, 'TResult>)
        : 'TResult =
        match choice with
        | Choice1Of2 value -> choice1.Invoke value
        | Choice2Of2 value -> choice2.Invoke value

    [<Extension>]
    static member Match
        (
            choice: Choice<'T1, 'T2, 'T3>,
            choice1: Func<'T1, 'TResult>,
            choice2: Func<'T2, 'TResult>,
            choice3: Func<'T3, 'TResult>
        ) : 'TResult =
        match choice with
        | Choice1Of3 value -> choice1.Invoke value
        | Choice2Of3 value -> choice2.Invoke value
        | Choice3Of3 value -> choice3.Invoke value
