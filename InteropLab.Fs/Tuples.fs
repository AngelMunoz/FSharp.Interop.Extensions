namespace InteropLab.Fs

module Tuples =
    /// Reference tuple: System.Tuple&lt;int, string&gt;.
    let referenceTuple: int * string = (1, "one")

    /// Value tuple: System.ValueTuple&lt;int, string&gt;.
    let valueTuple: struct (int * string) = struct (1, "one")

    let makeReference (a: int) (b: string) : int * string = a, b

    let makeValue (a: int) (b: string) : struct (int * string) = struct (a, b)

    /// Takes a reference tuple.
    let swap (pair: int * string) : string * int =
        let (a, b) = pair
        b, a
