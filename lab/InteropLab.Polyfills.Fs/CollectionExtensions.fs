namespace InteropLab.Polyfills.Fs

open System
open System.Collections.Generic
open System.Runtime.CompilerServices

/// <summary>Builders for the F# immutable collections from .NET sequences.</summary>
[<Extension; Sealed; AbstractClass>]
type CollectionExtensions =

    [<Extension>]
    static member ToFSharpList(source: IEnumerable<'T>) : 'T list =
        List.ofSeq source

    [<Extension>]
    static member ToFSharpMap(source: IEnumerable<KeyValuePair<'TKey, 'TValue>>) : Map<'TKey, 'TValue> =
        source
        |> Seq.map (fun pair -> pair.Key, pair.Value)
        |> Map.ofSeq

    [<Extension>]
    static member ToFSharpSet(source: IEnumerable<'T>) : Set<'T> =
        Set.ofSeq source

    /// <summary>Prepends one element. 'tail.Cons(head)'.</summary>
    [<Extension>]
    static member Cons(tail: 'T list, head: 'T) : 'T list =
        head :: tail

    /// <summary>The list as a read-only collection, for code that needs 'Count'.</summary>
    [<Extension>]
    static member AsReadOnlyCollection(list: 'T list) : IReadOnlyCollection<'T> =
        list :> IReadOnlyCollection<'T>
