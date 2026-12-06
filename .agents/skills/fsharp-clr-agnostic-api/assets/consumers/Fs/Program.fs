// An F# consumer. F# code does not need the helpers of C#: it has pattern matching. The project
// is here to prove that normal F# code still builds with the namespace of the package open, and
// that a call of a member with an out parameter keeps the null state.
// 3. Change the namespace in the open statements.
module Consumer.Fs

open FSharp.Interop.Extensions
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
