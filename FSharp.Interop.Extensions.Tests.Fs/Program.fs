/// <summary>
/// F# checks of the library FSharp.Interop.Extensions against the F# API of the lab
/// (InteropLab.Fs). F# code does not need the library: it has pattern matching. The checks are
/// here for two other reasons. (1) The F# code that calls a C# member of the library gets the
/// null state, and a dereference without a null check is a warning. Warnings are errors in this
/// project. (2) To open the namespace of the library must not get in the way of normal F# code.
/// Each check prints "ok" or "FAIL". The exit code is the number of failed checks.
/// Run: dotnet run --project FSharp.Interop.Extensions.Tests.Fs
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

    // An out parameter becomes the second element of a tuple. For a reference type, the type of
    // that element is 'Person | null'. The compiler gives no warning here: nothing is
    // dereferenced.
    let ok, owner = Options.findPerson("Ada").TryGetValue()
    check ok "TryGetValue on Some returns true"

    match owner with
    | null -> check false "TryGetValue on Some gives null"
    | person -> check (person.Name = "Ada") "TryGetValue on Some gives the value"

    // The None case. The null state is kept, so a dereference is a warning. A pattern match
    // removes it. The project treats a warning as an error, so the line that fails is a comment.
    match Options.findPerson("Nobody").TryGetValue() with
    | true, _ -> check false "TryGetValue on None returns true"
    | false, nobody ->
        // FAILS with FS3261: Nullness warning: The types 'Person' and 'Person | null' do not
        // have compatible nullability.
        // ignore nobody.Name
        match nobody with
        | null -> check true "TryGetValue on None returns false and gives null"
        | _ -> check false "TryGetValue on None gives a value"

    printfn "== result =="
    match Options.validateAge(-1).TryGetError() with
    | true, error ->
        // FAILS with FS3261: Nullness warning: Possible dereference of a null value when
        // accessing member 'Length' on the nullable value 'error' of type 'string | null'.
        // ignore error.Length
        match error with
        | null -> check false "TryGetError on Error gives null"
        | message -> check (message = "age must not be negative") "TryGetError on Error gives the message"
    | false, _ -> check false "TryGetError on Error returns false"

    match Options.validateAge(36).TryGetError() with
    | true, _ -> check false "TryGetError on Ok returns true"
    | false, _ -> check true "TryGetError on Ok returns false"

    // A member with a nullable type parameter, such as TryGetOk, is a warning in F# when the
    // payload is a value type: F# has no 'int | null'. The project treats a warning as an error,
    // so the line that fails is a comment. F# code does not need the member: it has the
    // pattern matching above. Use a result with a reference type for the check.
    // FAILS with FS3265: Application of method 'TryGetOk' attempted to create a nullable type
    // ('T | null) for 'System.Int32'. Nullness warnings won't be reported correctly for such types.
    // let isOk, value = Options.validateAge(36).TryGetOk()
    let fine: Result<string, string> = Ok "fine"
    match fine.TryGetOk() with
    | true, value ->
        match value with
        | null -> check false "TryGetOk on Ok gives null"
        | text -> check (text = "fine") "TryGetOk on Ok gives the value"
    | false, _ -> check false "TryGetOk on Ok returns false"

    printfn "== normal F# code with the namespace open =="
    // The F# module functions and the F# pattern matching must still resolve as before.
    check (Option.isSome(Option.map ((*) 2) (Some 21))) "Option.map and Option.isSome"
    check (List.sum [ 1; 2; 3 ] = 6) "List.sum"
    check (Options.tryParseInt("42") |> Option.defaultValue 0 = 42) "Option.defaultValue"

    match Options.validateAge(1) with
    | Ok age -> check (age = 1) "F# pattern matching on Result"
    | Error _ -> check false "F# pattern matching on Result"

    // A value that the library authored in C# is an ordinary F# value.
    let authored = OptionExtensions.Some(5)
    check (authored = Some 5) "a value from the library equals the F# value"

    printfn ""
    printfn "failed checks: %d" failures
    failures
