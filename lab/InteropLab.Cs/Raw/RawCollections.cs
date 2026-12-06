using InteropLab.Fs;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Raw;

/// <summary>
/// F# list, Map, Set, seq, and ResizeArray, with no polyfill.
/// </summary>
internal static class RawCollections
{
    public static void Run()
    {
        Out.Section("Collections (raw)");

        // F# list. FSharpList<T> implements IReadOnlyList<T>, so foreach,
        // the indexer, and LINQ all work without help.
        FSharpList<int> list = Collections.sampleList;
        Out.Line("foreach", string.Join(" ", list));
        Out.Line("indexer", list[0]);
        Out.Line("LINQ Where", string.Join(" ", list.Where(x => x > 1)));

        // 'Count' is an explicit interface member on FSharpList<T>. In C#, the
        // name binds to the LINQ extension method.
        // FAILS with CS1503: Argument 2: cannot convert from 'method group' to 'object?'.
        // Out.Line("Count", list.Count);
        Out.Line("Length (property)", list.Length);
        Out.Line("Count through IReadOnlyCollection<T>", ((IReadOnlyCollection<int>)list).Count);
        Out.Line("LINQ Count()", list.Count());

        // Build a list: Cons + Empty, or a module function.
        var consed = FSharpList<int>.Cons(0, list);
        Out.Line("Cons", string.Join(" ", consed));
        Out.Line("ListModule.OfArray", string.Join(" ", ListModule.OfArray([7, 8, 9])));
        Out.Line("ListModule.OfSeq", string.Join(" ", ListModule.OfSeq(Enumerable.Range(1, 3))));
        Out.Line("Collections.ofArray", string.Join(" ", Collections.ofArray([4, 5])));

        // Head and Tail are properties.
        Out.Line("Head / Tail", $"{list.Head} / {string.Join(" ", list.Tail)}");

        // Out to System.Collections.Generic.List<T>: a copy through LINQ.
        List<int> systemList = list.ToList();
        Out.Line("ToList", string.Join(" ", systemList));

        // A module function that takes a function needs an FSharpFunc value.
        var evens = ListModule.Filter(FSharpFunc<int, bool>.FromConverter(x => x % 2 == 0), list);
        Out.Line("ListModule.Filter", string.Join(" ", evens));
        Out.Line("Collections.mapList", string.Join(" ", Collections.mapList(FSharpFunc<int, string>.FromConverter(x => $"<{x}>"), list)));

        // Map. FSharpMap<K,V> implements IReadOnlyDictionary<K,V>.
        var map = Collections.sampleMap;
        Out.Line("map indexer", map["a"]);
        Out.Line("map TryGetValue", map.TryGetValue("b", out var b) ? b : -1);
        Out.Line("map missing key (TryGetValue)", map.TryGetValue("zz", out var z) ? z : -1);
        Out.Line("map.Count", map.Count);
        Out.Line("map.Add (returns a new map)", string.Join(";", map.Add("c", 3).Select(kv => $"{kv.Key}={kv.Value}")));
        Out.Line("map.Remove", string.Join(";", map.Remove("a").Select(kv => $"{kv.Key}={kv.Value}")));

        // Set. FSharpSet<T> implements IReadOnlyCollection<T>.
        var set = Collections.sampleSet;
        Out.Line("set.Contains", set.Contains(2));
        Out.Line("set.Count", set.Count);
        Out.Line("set + set (operator)", string.Join(" ", set + set.Add(9)));
        Out.Line("set - set (operator)", string.Join(" ", set - set.Remove(1)));

        // seq, array, and ResizeArray are standard .NET types.
        Out.Line("seq", string.Join(" ", Collections.sampleSeq));
        Out.Line("array", string.Join(" ", Collections.sampleArray));
        Out.Line("ResizeArray", string.Join(" ", Collections.sampleResizeArray));

        // A record list.
        var ada = Collections.people.First(p => p.Name == "Ada");
        Out.Line("people.First", $"{ada.Name} ({ada.Age})");
    }
}
