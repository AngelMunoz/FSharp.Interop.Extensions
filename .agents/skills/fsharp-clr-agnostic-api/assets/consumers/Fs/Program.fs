// An F# probe — not a consumer, and not a user of the FSharp.Interop.Extensions package.
// F# calls an F# library directly, with pattern matching; it never needs the package. Copy this
// project only to prove that a change made for C#/G# (such as a delegate twin) has not broken
// your own F# callers, and that F# nullability checking still builds clean.
// 3. Change the namespace in the open statements.
module Consumer.Fs

open YourLibrary

let mutable failures = 0

let check (ok: bool) (label: string) =
    if ok then
        printfn "   ok: %s" label
    else
        failures <- failures + 1
        printfn " FAIL: %s" label

[<EntryPoint>]
let main _ =
    // 4. One check for each public member.
    let ada = { Name = "Ada"; Age = 36 }
    check (ada.Age = 36) "record"

    match Options.tryParseInt "42" with
    | Some value -> check (value = 42) "option with pattern matching"
    | None -> check false "option with pattern matching"

    printfn "failed checks: %d" failures
    failures
