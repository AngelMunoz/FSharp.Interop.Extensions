using FSharp.Interop.Extensions;
using FSharp.Interop.Extensions.CSharp;
using InteropLab.Fs;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

/// <summary>
/// The members that exist only in the C# 14 form. They need C# 14 at the call site. G# cannot
/// call them. The other test files use the extension methods, which work for every non-F# language.
/// </summary>
public class CSharpMembersTests
{
    [Fact]
    public void Extension_properties_read_the_option_types()
    {
        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        Assert.True(some.HasValue);
        Assert.False(none.HasValue);
        Assert.Equal(42, some.ValueOrDefault);
        Assert.Equal(0, none.ValueOrDefault);

        var valueSome = Options.tryParseIntValue("7");
        var valueNone = Options.tryParseIntValue("x");

        Assert.True(valueSome.HasValue);
        Assert.False(valueNone.HasValue);
        Assert.Equal(7, valueSome.ValueOrDefault);
        Assert.Equal(0, valueNone.ValueOrDefault);
    }

    [Fact]
    public void foreach_goes_once_over_Some_and_zero_times_over_None()
    {
        var values = new List<int>();

        foreach (var value in Options.tryParseInt("42"))
        {
            values.Add(value);
        }

        foreach (var value in Options.tryParseInt("x"))
        {
            values.Add(value);
        }

        foreach (var value in Options.tryParseIntValue("7"))
        {
            values.Add(value);
        }

        foreach (var value in Options.tryParseIntValue("x"))
        {
            values.Add(value);
        }

        Assert.Equal(new[] { 42, 7 }, values);
    }

    [Fact]
    public void The_list_and_set_factories_author_values_for_the_FSharp_api()
    {
        Assert.Equal(6, Collections.sum(FSharpList<int>.From(1, 2, 3)));
        // An array goes into the params overload. Another sequence goes into the overload
        // for IEnumerable<T>.
        Assert.Equal(new[] { 1, 2, 3 }, FSharpList<int>.From(new[] { 1, 2, 3 }));
        Assert.Equal(new[] { 1, 2, 3 }, FSharpList<int>.From(new List<int> { 1, 2, 3 }));

        Assert.Equal(new[] { 1, 2, 3 }, FSharpSet<int>.From(3, 1, 2));
        Assert.Equal(new[] { 1, 2, 3 }, FSharpSet<int>.From(new[] { 3, 1, 2 }));
        Assert.Equal(new[] { 1, 2, 3 }, FSharpSet<int>.From(new List<int> { 3, 1, 2 }));
    }

    [Fact]
    public void The_map_factories_author_values_for_the_FSharp_api()
    {
        var fromPairs = FSharpMap<string, int>.From(("a", 1), ("b", 2));
        Assert.Equal(2, Collections.lookup("b", fromPairs)?.GetValueOrDefault(-1));

        var fromTupleSequence = FSharpMap<string, int>.From(new List<(string, int)> { ("a", 1), ("b", 2) });
        Assert.Equal(2, fromTupleSequence["b"]);

        var fromDictionary = FSharpMap<string, int>.From(new Dictionary<string, int> { ["a"] = 1 });
        Assert.Equal(1, fromDictionary["a"]);

        // This is the behavior of Map.ofSeq: no exception for a duplicate key.
        Assert.Equal(2, FSharpMap<string, int>.From(("a", 1), ("a", 2))["a"]);
        Assert.Equal(2, FSharpMap<string, int>.From(new[] { new KeyValuePair<string, int>("a", 1), new("a", 2) })["a"]);
    }

    [Fact]
    public void The_collection_factories_reject_null_inputs()
    {
        Assert.Throws<ArgumentNullException>(() => FSharpList<int>.From((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => FSharpList<int>.From((int[])null!));
        Assert.Throws<ArgumentNullException>(() => FSharpSet<int>.From((IEnumerable<int>)null!));
        Assert.Throws<ArgumentNullException>(() => FSharpSet<int>.From((int[])null!));
        Assert.Throws<ArgumentNullException>(() => FSharpMap<string, int>.From(((string, int)[])null!));
        Assert.Throws<ArgumentNullException>(() => FSharpMap<string, int>.From((IEnumerable<(string, int)>)null!));
        Assert.Throws<ArgumentNullException>(() => FSharpMap<string, int>.From((IEnumerable<KeyValuePair<string, int>>)null!));
    }

    [Fact]
    public void The_result_factories_author_both_cases()
    {
        Assert.Equal(1, FSharpResult<int, string>.Ok(1).GetOkOrDefault(-1));
        Assert.Equal("bad", FSharpResult<int, string>.Error("bad").TryGetError(out var error) ? error : null);
    }

    [Fact]
    public void The_properties_and_the_methods_agree()
    {
        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        Assert.Equal(some.IsSome(), some.HasValue);
        Assert.Equal(none.IsSome(), none.HasValue);
        Assert.Equal(some.GetValueOrDefault(), some.ValueOrDefault);
        Assert.Equal(none.GetValueOrDefault(), none.ValueOrDefault);
    }
}
