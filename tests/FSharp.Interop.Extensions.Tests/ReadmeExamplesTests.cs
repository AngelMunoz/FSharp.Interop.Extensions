using FSharp.Interop.Extensions;
using FSharp.Interop.Extensions.CSharp;
using InteropLab.Fs;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

/// <summary>
/// The code of the package README (src/FSharp.Interop.Extensions/README.md). Each test has the
/// statements of one README block, with the same result. When a README block changes, change
/// the test with it. The README uses top-level statements and omitted types in places. The
/// types here are explicit, so that the result type of each statement is checked too.
/// </summary>
public class ReadmeExamplesTests
{
    [Fact]
    public void Consume_option()
    {
        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        bool hasValue = some.IsSome();
        bool isNone = none.IsNone();
        Assert.True(hasValue);
        Assert.True(isNone);

        if (none.TryGetValue(out var missing))
        {
            Assert.Fail("None has no value.");
        }

        string noneText = none.Match(x => x.ToString(), () => "none");
        int? mapped = some.Map(x => x * 2)?.Value;
        int fallback = none.GetValueOrDefault(-1);
        Assert.Equal("none", noneText);
        Assert.Equal(84, mapped);
        Assert.Equal(-1, fallback);
    }

    [Fact]
    public void Consume_voption_and_Result()
    {
        string valueNone = Options.tryParseIntValue("x").Match(x => x.ToString(), () => "none");
        Assert.Equal("none", valueNone);

        var error = Options.validateAge(-1);

        string described = error.Match(v => $"ok {v}", m => $"error {m}");
        bool hasError = error.TryGetError(out var message);
        bool hasOk = Options.validateAge(36).TryGetOk(out var age);
        string classified = Options.classify("42").Match(v => $"int {v}", s => $"text {s}", b => $"bool {b}");
        Assert.Equal("error age must not be negative", described);
        Assert.True(hasError);
        Assert.Equal("age must not be negative", message);
        Assert.True(hasOk);
        Assert.Equal(36, age);
        Assert.Equal("int 42", classified);
    }

    [Fact]
    public void Consume_functions()
    {
        Func<int, int> doubleIt = x => x * 2;
        int applied = Functions.apply(doubleIt.ToFSharpFunc(), 21);
        Assert.Equal(42, applied);
    }

    [Fact]
    public async Task Consume_Async()
    {
        using var cts = new CancellationTokenSource();

        int sum = await Asyncs.addAsync(3, 4);
        int viaTask = await Asyncs.addAsync(3, 4).AsTask(cts.Token);
        int immediate = await Asyncs.addAsync(3, 4).StartImmediateAsTask(cts.Token);
        int sync = Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5), cts.Token);

        var cancellable = AsyncExtensions.FromTask(async ct =>
        {
            await Task.Delay(1, ct);
            return 42;
        });
        int fromFactory = await cancellable.StartImmediateAsTask(cts.Token);

        Assert.Equal(7, sum);
        Assert.Equal(7, viaTask);
        Assert.Equal(7, immediate);
        Assert.Equal(7, sync);
        Assert.Equal(42, fromFactory);
    }

    [Fact]
    public void Consume_events()
    {
        var counter = new Counter(10);
        var seen = new List<int>();
        using var subscription = counter.RawChanged.Subscribe(seen.Add);
        counter.Increment();
        Assert.Equal(new[] { 11 }, seen);
    }

    [Fact]
    public void Reading_a_collection_needs_no_help()
    {
        FSharpList<int> list = [1, 2, 3];
        FSharpMap<string, int> map = new Dictionary<string, int> { ["a"] = 1 }.ToFSharpMap();
        FSharpSet<int> set = [3, 1, 2];

        var total = 0;
        foreach (var item in list)
        {
            total += item;
        }

        Assert.Equal(6, total);
        Assert.Equal(1, list[0]);
        Assert.Equal(new[] { 2, 3 }, list.Where(x => x > 1));
        Assert.True(map.TryGetValue("a", out var a));
        Assert.Equal(1, a);
        Assert.Equal(1, map.Count);
        Assert.Contains(2, set);
        Assert.Equal(3, set.Count);
    }

    [Fact]
    public void Author_lists_maps_and_sets()
    {
        var list = new[] { 7, 8, 9 }.ToFSharpList();
        FSharpList<int> literal = [1, 2, 3];
        var consed = list.Cons(6);

        var map = new Dictionary<string, int> { ["a"] = 1 }.ToFSharpMap();
        var fromTuples = new[] { ("a", 1), ("b", 2) }.ToFSharpMap();

        FSharpSet<int> set = [3, 1, 2];
        var fromArray = new[] { 3, 1, 2 }.ToFSharpSet();

        Assert.Equal(new[] { 7, 8, 9 }, list);
        Assert.Equal(new[] { 1, 2, 3 }, literal);
        Assert.Equal(new[] { 6, 7, 8, 9 }, consed);
        Assert.Equal(1, map["a"]);
        Assert.Equal(2, fromTuples["b"]);
        Assert.Equal(new[] { 1, 2, 3 }, set);
        Assert.Equal(new[] { 1, 2, 3 }, fromArray);
    }

    [Fact]
    public void Author_options_and_results()
    {
        string? maybeName = "Ada";

        var some = OptionExtensions.Some(42);
        FSharpOption<int> implicitSome = 42;
        FSharpOption<int>? none = OptionExtensions.None<int>();
        FSharpOption<int>? fromNullable = ((int?)7).ToOption();
        FSharpOption<string>? fromReference = maybeName.ToOption();

        var ok = FSharpResult<int, string>.NewOk(1);

        Assert.True(some.TryGetValue(out var value));
        Assert.Equal(42, value);
        Assert.Equal(42, implicitSome.Value);
        Assert.True(none.IsNone());
        Assert.True(fromNullable.TryGetValue(out var seven));
        Assert.Equal(7, seven);
        Assert.True(fromReference.TryGetValue(out var name));
        Assert.Equal("Ada", name);
        Assert.True(ok.TryGetOk(out var one));
        Assert.Equal(1, one);
    }

    [Fact]
    public void The_CSharp_14_form()
    {
        bool hasValue = Options.tryParseInt("42").HasValue;
        int valueOrDefault = Options.tryParseInt("x").ValueOrDefault;
        Assert.True(hasValue);
        Assert.Equal(0, valueOrDefault);

        var values = new List<int>();
        foreach (var value in Options.tryParseInt("42"))
        {
            values.Add(value);
        }

        Assert.Equal(new[] { 42 }, values);

        var list = FSharpList<int>.From(1, 2, 3);
        var set = FSharpSet<int>.From(3, 1, 2);
        var map = FSharpMap<string, int>.From(("a", 1), ("b", 2));
        var ok = FSharpResult<int, string>.Ok(1);
        var error = FSharpResult<int, string>.Error("bad");

        Assert.Equal(new[] { 1, 2, 3 }, list);
        Assert.Equal(new[] { 1, 2, 3 }, set);
        Assert.Equal(2, map["b"]);
        Assert.True(ok.TryGetOk(out var one));
        Assert.Equal(1, one);
        Assert.True(error.TryGetError(out var message));
        Assert.Equal("bad", message);
    }
}
