/// <summary>
/// F# smoke checks of the library FSharp.Interop.Extensions against the F# API of the lab
/// (InteropLab.Fs). F# consumers are not the primary target of the package (F# libraries expose
/// F#-idiomatic APIs and F# has pattern matching), so this program verifies that opening the
/// namespace does not interfere with normal F# code and that common interop calls compile cleanly
/// with warnings as errors.
/// Each check prints "ok" or "FAIL". The exit code is the number of failed checks.
/// Run: dotnet run --project tests/FSharp.Interop.Extensions.Tests.Fs
/// </summary>
module FSharp.Interop.Extensions.Tests.Fs

open FSharp.Interop.Extensions
open InteropLab.Fs

let mutable failures = 0

let check (ok: bool) (label: string) =
    if ok then
        printfn "   ok: %s" label
    else
        failures <- failures + 1
        printfn " FAIL: %s" label

[<EntryPoint>]
let main _ =
    printfn "F# checks of FSharp.Interop.Extensions"

    printfn "== option =="
    check (Options.tryParseInt("42").IsSome()) "IsSome on Some"
    check (Options.tryParseInt("x").IsNone()) "IsNone on None"

    // TryGetValue uses [MaybeNullWhen(false)] out T (like Dictionary.TryGetValue), so both value
    // types and reference types compile cleanly with no FS3265 warning.
    let okInt, parsed = Options.tryParseInt("42").TryGetValue()
    check (okInt && parsed = 42) "TryGetValue on int option returns true and the value"

    let okOwner, owner = Options.findPerson("Ada").TryGetValue()
    check (okOwner && owner.Name = "Ada") "TryGetValue on Person option returns true and the value"

    let okNobody, _ = Options.findPerson("Nobody").TryGetValue()
    check (not okNobody) "TryGetValue on None returns false"

    printfn "== result =="
    let okErr, error = Options.validateAge(-1).TryGetError()
    check (okErr && error = "age must not be negative") "TryGetError on Error returns true and the message"

    let okNoErr, _ = Options.validateAge(36).TryGetError()
    check (not okNoErr) "TryGetError on Ok returns false"

    // With [MaybeNullWhen(false)] out T, TryGetOk on Result<int, string> compiles cleanly without FS3265.
    let isOkInt, age = Options.validateAge(36).TryGetOk()
    check (isOkInt && age = 36) "TryGetOk on Ok int returns true and the value"

    let fine: Result<string, string> = Ok "fine"
    let isOkStr, text = fine.TryGetOk()
    check (isOkStr && text = "fine") "TryGetOk on Ok string returns true and the value"

    printfn "== normal F# code with the namespace open =="
    // The F# module functions and the F# pattern matching must still resolve as before.
    check (Option.isSome (Option.map ((*) 2) (Some 21))) "Option.map and Option.isSome"
    check (List.sum [ 1; 2; 3 ] = 6) "List.sum"
    check (Options.tryParseInt ("42") |> Option.defaultValue 0 = 42) "Option.defaultValue"

    match Options.validateAge (1) with
    | Ok ageValue -> check (ageValue = 1) "F# pattern matching on Result"
    | Error _ -> check false "F# pattern matching on Result"

    // A value that the library authored in C# is an ordinary F# value.
    let authored = OptionExtensions.Some(5)
    check (authored = Some 5) "a value from the library equals the F# value"

    printfn ""
    printfn "failed checks: %d" failures
    failures
