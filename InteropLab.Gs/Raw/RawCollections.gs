// file: Raw/RawCollections.gs
// F# list, Map, Set, seq, and ResizeArray, with no polyfill.
package InteropLab.Gs

import System
import System.Linq
import InteropLab.Fs
import Microsoft.FSharp.Collections
import Microsoft.FSharp.Core

func RawCollections() {
    Section("Collections (raw)")

    // F# list. FSharpList<T> implements IReadOnlyList<T>, so for-in, the
    // indexer, Length, and LINQ all work without help.
    let list = Collections.sampleList
    Console.WriteLine("for-in: ${ShowInts(list)}")
    Console.WriteLine("indexer: ${list[0]}")
    Console.WriteLine("LINQ Where: ${ShowInts(list.Where(x -> x > 1))}")

    // 'Count' is an explicit interface member on FSharpList<T>. G# shows it
    // on the list. C# does not (see the C# consumer).
    Console.WriteLine("Count: ${list.Count}")

    // The other ways: the Length property, or LINQ.
    Console.WriteLine("Length: ${list.Length}")
    Console.WriteLine("LINQ Count: ${list.Count()}")

    // Build a list: Cons + Empty, or a module function.
    Console.WriteLine("Cons: ${ShowInts(FSharpList[int32].Cons(0, list))}")
    Console.WriteLine("ListModule.OfArray: ${ShowInts(ListModule.OfArray([]int32{7, 8, 9}))}")
    Console.WriteLine("ListModule.OfSeq: ${ShowInts(ListModule.OfSeq([]int32{1, 2, 3}))}")
    Console.WriteLine("Collections.ofArray: ${ShowInts(Collections.ofArray([]int32{4, 5}))}")

    // Head and Tail are properties.
    Console.WriteLine("Head / Tail: ${list.Head} / ${ShowInts(list.Tail)}")

    // Out to a G# slice: a copy through LINQ ToArray.
    let array = list.ToArray()
    Console.WriteLine("slice: ${ShowInts(array)}")

    // A module function that takes a function needs an FSharpFunc value.
    let evens = ListModule.Filter(FSharpFunc[int32, bool].FromConverter(func (x int32) bool { return x % 2 == 0 }), list)
    Console.WriteLine("ListModule.Filter: ${ShowInts(evens)}")
    let quoted = Collections.mapList(FSharpFunc[int32, string].FromConverter(func (x int32) string { return "<${x}>" }), list)
    Console.WriteLine("Collections.mapList: ${String.Join(" ", quoted)}")

    // Map. FSharpMap<K,V> implements IReadOnlyDictionary<K,V>.
    let table = Collections.sampleMap
    Console.WriteLine("map indexer: ${table["a"]}")
    var found = 0
    let has = table.TryGetValue("b", out found)
    Console.WriteLine("map TryGetValue: ${has} ${found}")
    Console.WriteLine("map.Count: ${table.Count}")
    Console.WriteLine("map.Add (returns a new map): ${ShowMap(table.Add("c", 3))}")
    Console.WriteLine("map.Remove: ${ShowMap(table.Remove("a"))}")

    // Set. FSharpSet<T> implements IReadOnlyCollection<T>.
    let set = Collections.sampleSet
    Console.WriteLine("set.Contains: ${set.Contains(2)}")
    Console.WriteLine("set.Count: ${set.Count}")
    Console.WriteLine("set + set (operator): ${ShowSet(set + set.Add(9))}")
    Console.WriteLine("set - set (operator): ${ShowSet(set - set.Remove(1))}")

    // seq, array, and ResizeArray are standard .NET types.
    Console.WriteLine("seq: ${ShowInts(Collections.sampleSeq)}")
    Console.WriteLine("array: ${ShowInts(Collections.sampleArray)}")
    Console.WriteLine("ResizeArray: ${ShowInts(Collections.sampleResizeArray)}")

    // A record list.
    Console.WriteLine("people: ${String.Join(", ", Collections.people.Select(p -> "${p.Name} (${p.Age})"))}")
}
