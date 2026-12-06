namespace InteropLab.Polyfills.Fs

open System
open System.Runtime.CompilerServices

/// <summary>
/// Conversions between .NET delegates and the F# function type, and call
/// helpers for curried functions. The F# author writes the arrow type.
/// The name 'FSharpFunc' is not necessary.
/// </summary>
[<Extension; Sealed; AbstractClass>]
type FunctionExtensions =

    [<Extension>]
    static member ToFSharpFunc(func: Func<'T, 'TResult>) : ('T -> 'TResult) =
        FuncConvert.FromFunc func

    [<Extension>]
    static member ToFSharpFunc(func: Func<'T1, 'T2, 'TResult>) : ('T1 -> 'T2 -> 'TResult) =
        FuncConvert.FromFunc func

    [<Extension>]
    static member ToFSharpFunc(func: Func<'T1, 'T2, 'T3, 'TResult>) : ('T1 -> 'T2 -> 'T3 -> 'TResult) =
        FuncConvert.FromFunc func

    /// <summary>A function with no parameter becomes 'unit -> 'T'.</summary>
    [<Extension>]
    static member ToFSharpFunc(func: Func<'T>) : (unit -> 'T) =
        FuncConvert.FromFunc func

    /// <summary>An action becomes 'unit -> unit'.</summary>
    [<Extension>]
    static member ToFSharpFunc(action: Action) : (unit -> unit) =
        FuncConvert.FromAction action

    [<Extension>]
    static member ToFSharpFunc(action: Action<'T>) : ('T -> unit) =
        FuncConvert.FromAction action

    [<Extension>]
    static member ToFunc(func: ('T -> 'TResult)) : Func<'T, 'TResult> =
        System.Func<'T, 'TResult>(fun arg -> func arg)

    /// <summary>
    /// A curried two-argument function as a delegate with two parameters.
    /// The name has a '2', the same as in the C# polyfill.
    /// </summary>
    [<Extension>]
    static member ToFunc2(func: ('T1 -> 'T2 -> 'TResult)) : Func<'T1, 'T2, 'TResult> =
        System.Func<'T1, 'T2, 'TResult>(fun arg1 arg2 -> func arg1 arg2)

    /// <summary>Calls a curried two-argument function with plain arguments.</summary>
    [<Extension>]
    static member Invoke(func: ('T1 -> 'T2 -> 'TResult), arg1: 'T1, arg2: 'T2) : 'TResult =
        func arg1 arg2

    [<Extension>]
    static member Invoke(func: ('T1 -> 'T2 -> 'T3 -> 'TResult), arg1: 'T1, arg2: 'T2, arg3: 'T3) : 'TResult =
        func arg1 arg2 arg3

    /// <summary>Calls a function that takes unit.</summary>
    [<Extension>]
    static member Invoke(func: (unit -> 'TResult)) : 'TResult =
        func ()

    /// <summary>Calls an F# action that takes unit.</summary>
    [<Extension>]
    static member Run(action: (unit -> unit)) : unit =
        action ()

    /// <summary>Partial application: supplies the first argument.</summary>
    [<Extension>]
    static member Apply(func: ('T1 -> 'T2 -> 'TResult), arg1: 'T1) : ('T2 -> 'TResult) =
        func arg1
