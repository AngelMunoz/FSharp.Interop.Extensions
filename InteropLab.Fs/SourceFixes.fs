namespace InteropLab.Fs

open System
open System.Runtime.InteropServices

/// <summary>
/// Fixes that only the F# source can make. A polyfill in C# or in F# cannot
/// add an overload to a module function, change a parameter, or rename a member.
/// </summary>
module SourceFixes =

    /// <summary>
    /// Fix 1: one member, two overloads. The first takes the F# function, the
    /// second takes a delegate. C# and G# pass a lambda to the second overload.
    /// </summary>
    type Validator =
        /// The form for F# callers.
        static member Validate(check: int -> Result<int, string>, age: int) : Result<int, string> =
            check age

        /// The form for C# and G# callers.
        static member Validate(check: Func<int, Result<int, string>>, age: int) : Result<int, string> =
            check.Invoke age

    /// <summary>Fix 2: an optional argument that is optional in C# and G# too.</summary>
    type Stepper(start: int) =
        let mutable value = start

        member _.Value = value

        /// <summary>
        /// The two attributes make this a .NET optional argument. Without them,
        /// the parameter is required in C# and G# (see 'Counter.IncrementBy').
        /// </summary>
        member _.Step([<Optional; DefaultParameterValue(1)>] amount: int) =
            value <- value + amount
            value

    /// <summary>Fix 3: a compiled name in the style of the other .NET languages.</summary>
    [<CompiledName("GetAnswer")>]
    let getAnswer () = 42
