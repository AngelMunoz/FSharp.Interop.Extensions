using FSharp.Interop.Extensions;
using InteropLab.Fs;
using Microsoft.FSharp.Collections;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

public class CollectionExtensionsTests
{
    [Fact]
    public void ToFSharpList_builds_a_list_from_the_common_sequence_types()
    {
        Assert.Equal(new[] { 7, 8, 9 }, new[] { 7, 8, 9 }.ToFSharpList());
        Assert.Equal(new[] { 1, 2 }, new List<int> { 1, 2 }.ToFSharpList());
        Assert.Equal(new[] { 1, 2, 3 }, Enumerable.Range(1, 3).ToFSharpList());

        // The F# API accepts the authored list.
        Assert.Equal(6, Collections.sum(new[] { 1, 2, 3 }.ToFSharpList()));
    }

    [Fact]
    public void Cons_prepends_and_leaves_the_old_list_unchanged()
    {
        var list = new[] { 2, 3 }.ToFSharpList();
        var extended = list.Cons(1);

        Assert.Equal(new[] { 1, 2, 3 }, extended);
        Assert.Equal(new[] { 2, 3 }, list);
        Assert.Equal(new[] { 0, 1, 2, 3 }, Collections.sampleList.Cons(0));
    }

    [Fact]
    public void Reading_a_list_needs_no_help()
    {
        FSharpList<int> list = [1, 2, 3];

        Assert.Equal(3, list.Length);
        Assert.Equal(1, list[0]);
        Assert.Equal(3, list.AsReadOnlyCollection().Count);
        Assert.Equal(new[] { 2, 3 }, list.Where(x => x > 1));
        Assert.Equal(new[] { 1, 2, 3 }, Collections.toList(new[] { 1, 2, 3 }));
    }

    [Fact]
    public void ToFSharpMap_builds_a_map_from_a_dictionary_from_pairs_and_from_tuples()
    {
        var fromDictionary = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }.ToFSharpMap();
        Assert.Equal(1, fromDictionary["a"]);

        var fromPairs = new[] { new KeyValuePair<string, int>("a", 1) }.ToFSharpMap();
        Assert.Equal(1, fromPairs["a"]);

        var fromTuples = new[] { ("a", 1), ("b", 2) }.ToFSharpMap();
        Assert.Equal(2, fromTuples["b"]);

        // The F# API accepts the authored map.
        Assert.Equal(2, Collections.lookup("b", fromTuples)?.GetValueOrDefault(-1));
        Assert.Null(Collections.lookup("zz", fromTuples));
    }

    [Fact]
    public void ToFSharpMap_keeps_the_last_pair_for_a_duplicate_key()
    {
        // This is the behavior of Map.ofSeq: no exception.
        Assert.Equal(2, new[] { ("a", 1), ("a", 2) }.ToFSharpMap()["a"]);
        Assert.Equal(1, new[] { ("a", 1), ("a", 2), ("a", 1) }.ToFSharpMap()["a"]);
    }

    [Fact]
    public void Reading_a_map_needs_no_help()
    {
        var map = Collections.sampleMap;

        Assert.Equal(1, map["a"]);
        Assert.True(map.TryGetValue("b", out var b));
        Assert.Equal(2, b);
        Assert.Equal(2, map.Count);
        Assert.Equal(new[] { "a", "b", "c" }, map.Add("c", 3).Select(kv => kv.Key));
        Assert.Equal(new[] { "b" }, map.Remove("a").Select(kv => kv.Key));
    }

    [Fact]
    public void ToFSharpSet_builds_a_set_from_a_sequence()
    {
        Assert.Equal(new[] { 1, 2, 3 }, new[] { 3, 1, 2, 3 }.ToFSharpSet());
        Assert.Equal(new[] { 1, 2, 3 }, Collections.sampleSet);
    }

    [Fact]
    public void Reading_a_set_needs_no_help()
    {
        FSharpSet<int> set = [3, 1, 2];

        Assert.Contains(2, set);
        Assert.Equal(3, set.Count);
        Assert.Equal(new[] { 1, 2, 3, 9 }, set + set.Add(9));
    }

    [Fact]
    public void A_null_source_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<int>)null!).ToFSharpList());
        Assert.Throws<ArgumentNullException>(() => ((FSharpList<int>)null!).Cons(1));
        Assert.Throws<ArgumentNullException>(() => ((FSharpList<int>)null!).AsReadOnlyCollection());
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<int>)null!).ToFSharpSet());
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<KeyValuePair<string, int>>)null!).ToFSharpMap());
        Assert.Throws<ArgumentNullException>(() => ((IEnumerable<(string Key, int Value)>)null!).ToFSharpMap());
    }
}
