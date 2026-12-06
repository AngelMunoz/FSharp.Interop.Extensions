namespace InteropLab.Fs

module Misc =
    open System
    open System.Collections.Generic

    /// A mutable reference cell (Microsoft.FSharp.Core.FSharpRef&lt;int&gt;).
    let cell: int ref = ref 0

    /// A lazy value. The same type in all .NET languages.
    let lazyValue: Lazy<int> = lazy (21 * 2)

    /// bigint is System.Numerics.BigInteger in compiled code.
    let bigNumber: bigint = 12345678901234567890I

    /// Measures are erased. The parameter type is 'float' in compiled code.
    let speed (distance: float<m>) (time: float<s>) : float<m / s> = distance / time

    /// byref parameter. C# and G# must pass 'ref'.
    let tryParseRef (text: string, result: byref<int>) : bool = Int32.TryParse(text, &result)

    /// outref parameter. C# and G# must pass 'out'.
    let tryParseOut (text: string, result: outref<int>) : bool = Int32.TryParse(text, &result)

    /// An object expression. It implements a standard interface.
    let descending: IComparer<int> =
        { new IComparer<int> with
            member _.Compare(x, y) = y.CompareTo x
        }

    /// A function that takes unit only.
    let timestamp: unit -> System.DateTime = fun () -> DateTime.UtcNow
