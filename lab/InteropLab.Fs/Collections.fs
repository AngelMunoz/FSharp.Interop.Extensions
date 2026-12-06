namespace InteropLab.Fs

module Collections =
    /// An F# list value (Microsoft.FSharp.Collections.FSharpList&lt;T&gt;).
    let sampleList: int list = [ 1; 2; 3 ]

    let ofArray (items: int array) : int list = List.ofArray items

    let toList (items: int seq) : int list = Seq.toList items

    let sum (items: int list) : int = List.sum items

    let cons (head: int) (tail: int list) : int list = head :: tail

    /// Takes a function. C# and G# must pass an FSharpFunc value.
    let mapList (f: int -> string) (items: int list) : string list = List.map f items

    let sampleArray: int array = [| 1; 2; 3 |]

    let sampleSeq: seq<int> = seq { 1 .. 3 }

    let sampleMap: Map<string, int> = Map.ofList [ "a", 1; "b", 2 ]

    let lookup (key: string) (table: Map<string, int>) : int option = Map.tryFind key table

    let sampleSet: Set<int> = Set.ofList [ 1; 2; 3 ]

    let sampleResizeArray: ResizeArray<int> = ResizeArray [ 1; 2; 3 ]

    let people: Person list =
        [ { Name = "Ada"; Age = 36 }
          { Name = "Alan"; Age = 41 } ]
