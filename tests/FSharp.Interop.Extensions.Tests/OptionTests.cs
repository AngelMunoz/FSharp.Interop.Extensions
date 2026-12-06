using FSharp.Interop.Extensions;
using InteropLab.Fs;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

public class OptionExtensionsTests
{
    [Fact]
    public void IsSome_and_IsNone_report_both_cases()
    {
        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        Assert.True(some.IsSome());
        Assert.False(some.IsNone());
        Assert.False(none.IsSome());
        Assert.True(none.IsNone());
    }

    [Fact]
    public void TryGetValue_reads_Some_and_None()
    {
        Assert.True(Options.tryParseInt("42").TryGetValue(out var value));
        Assert.Equal(42, value);

        Assert.False(Options.tryParseInt("x").TryGetValue(out var missing));
        Assert.Equal(0, missing);
    }

    [Fact]
    public void TryGetValue_gives_null_for_a_None_of_a_reference_type()
    {
        Assert.False(Options.findPerson("Nobody").TryGetValue(out var nobody));
        Assert.Null(nobody);

        Assert.True(Options.findPerson("Ada").TryGetValue(out var ada));
        Assert.Equal("Ada", ada.Name);
    }

    [Fact]
    public void TryGetValue_preserves_nullability_for_nullable_payloads()
    {
        FSharpOption<string?>? someNull = OptionExtensions.Some<string?>(null);

        Assert.True(someNull.TryGetValue(out var payload));
        Assert.Null(payload);
    }

    [Fact]
    public void GetValueOrDefault_gives_the_value_or_the_fallback()
    {
        Assert.Equal(42, Options.tryParseInt("42").GetValueOrDefault());
        Assert.Equal(0, Options.tryParseInt("x").GetValueOrDefault());
        Assert.Equal(-1, Options.tryParseInt("x").GetValueOrDefault(-1));
        Assert.Equal(42, Options.tryParseInt("42").GetValueOrDefault(-1));
        Assert.Null(Options.findPerson("Nobody").GetValueOrDefault());
        Assert.Equal("Fallback", Options.findPerson("Nobody").GetValueOrDefault(new Person("Fallback", 0)).Name);
    }

    [Fact]
    public void Map_transforms_the_value_and_keeps_None()
    {
        Assert.Equal(84, Options.tryParseInt("42").Map(x => x * 2)?.Value);
        Assert.True(Options.tryParseInt("x").Map(x => x * 2).IsNone());
        Assert.Equal("42", Options.tryParseInt("42").Map(x => x.ToString())?.Value);
    }

    [Fact]
    public void Where_keeps_the_option_only_for_a_matching_value()
    {
        Assert.Equal(42, Options.tryParseInt("42").Where(x => x % 2 == 0)?.Value);
        Assert.True(Options.tryParseInt("7").Where(x => x % 2 == 0).IsNone());
        Assert.True(Options.tryParseInt("x").Where(x => x % 2 == 0).IsNone());
    }

    [Fact]
    public void Bind_uses_the_option_that_the_function_returns()
    {
        // validateAge gives an Error for a negative age, so ToOption gives a None.
        Assert.True(Options.tryParseInt("-1").Bind(x => Options.validateAge(x).ToOption()).IsNone());
        Assert.Equal(36, FSharpOption<int>.Some(72).Bind(x => Options.validateAge(x / 2).ToOption())?.Value);
        Assert.True(Options.tryParseInt("x").Bind(x => Options.validateAge(x).ToOption()).IsNone());
    }

    [Fact]
    public void Match_handles_both_cases()
    {
        Assert.Equal("42", Options.tryParseInt("42").Match(x => x.ToString(), () => "none"));
        Assert.Equal("none", Options.tryParseInt("x").Match(x => x.ToString(), () => "none"));
    }

    [Fact]
    public void Iterate_runs_only_for_Some()
    {
        var seen = new List<int>();
        Options.tryParseInt("42").Iterate(seen.Add);
        Options.tryParseInt("x").Iterate(seen.Add);

        Assert.Equal(new[] { 42 }, seen);
    }

    [Fact]
    public void ToEnumerable_has_zero_or_one_element()
    {
        Assert.Equal(new[] { 42 }, Options.tryParseInt("42").ToEnumerable());
        Assert.Empty(Options.tryParseInt("x").ToEnumerable());
        Assert.Equal(43, Options.tryParseInt("42").ToEnumerable().Select(x => x + 1).Sum());
    }

    [Fact]
    public void ToNullable_and_ToObj_convert_to_nullable_types()
    {
        Assert.Equal(42, Options.tryParseInt("42").ToNullable());
        Assert.Null(Options.tryParseInt("x").ToNullable());
        Assert.Equal("Ada", Options.findPerson("Ada").ToObj()?.Name);
        Assert.Null(Options.findPerson("Nobody").ToObj());
    }

    [Fact]
    public void ToValueOption_converts_both_ways()
    {
        var value = Options.tryParseInt("42").ToValueOption();

        Assert.True(value.IsSome());
        Assert.Equal(42, value.GetValueOrDefault());
        Assert.True(value.ToOption().TryGetValue(out var back));
        Assert.Equal(42, back);
        Assert.False(Options.tryParseInt("x").ToValueOption().IsSome());
    }

    [Fact]
    public void The_factories_author_values_that_the_FSharp_api_accepts()
    {
        // defaultOption is an F# function: the fallback, then the option.
        Assert.Equal(42, Options.defaultOption(-1, OptionExtensions.Some(42)));
        Assert.Equal(-1, Options.defaultOption(-1, OptionExtensions.None<int>()));
        Assert.Equal(7, Options.defaultOption(-1, OptionExtensions.OfNullable((int?)7)));
        Assert.Equal(-1, Options.defaultOption(-1, OptionExtensions.OfNullable<int>(null)));
        Assert.Equal(5, Options.defaultOption(-1, OptionExtensions.OfObj("Ada") is null ? 0 : 5));
        Assert.Null(OptionExtensions.OfObj<string>(null));
    }

    [Fact]
    public void ToOption_wraps_nullable_values_and_nullable_references()
    {
        // The receiver must have a nullable type. C# cannot infer T from a non-nullable int.
        Assert.Equal(7, Options.defaultOption(-1, ((int?)7).ToOption()));
        Assert.Equal(-1, Options.defaultOption(-1, ((int?)null).ToOption()));

        Assert.True("Ada".ToOption().TryGetValue(out var name));
        Assert.Equal("Ada", name);
        Assert.True(((string?)null).ToOption() is null);
    }

    [Fact]
    public void A_null_delegate_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("42").Map<int, int>(null!));
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("42").Iterate(null!));
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("x").Match<int, int>(null!, () => 1));
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("x").Match<int, int>(x => x, null!));
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("x").Where(null!));
        Assert.Throws<ArgumentNullException>(() => Options.tryParseInt("x").Bind<int, int>(null!));
    }
}

public class ValueOptionExtensionsTests
{
    [Fact]
    public void IsSome_and_IsNone_report_both_cases()
    {
        var some = Options.tryParseIntValue("7");
        var none = Options.tryParseIntValue("x");

        Assert.True(some.IsSome());
        Assert.False(some.IsNone());
        Assert.False(none.IsSome());
        Assert.True(none.IsNone());
    }

    [Fact]
    public void TryGetValue_reads_both_cases()
    {
        Assert.True(Options.tryParseIntValue("7").TryGetValue(out var value));
        Assert.Equal(7, value);

        Assert.False(Options.tryParseIntValue("x").TryGetValue(out var missing));
        Assert.Equal(0, missing);
    }

    [Fact]
    public void TryGetValue_preserves_nullability_for_nullable_payloads()
    {
        var someNull = ValueOptionExtensions.Some<string?>(null);

        Assert.True(someNull.TryGetValue(out var payload));
        Assert.Null(payload);
    }

    [Fact]
    public void GetValueOrDefault_gives_the_value_or_the_fallback()
    {
        Assert.Equal(7, Options.tryParseIntValue("7").GetValueOrDefault());
        Assert.Equal(0, Options.tryParseIntValue("x").GetValueOrDefault());
        Assert.Equal(-1, Options.tryParseIntValue("x").GetValueOrDefault(-1));
        Assert.Equal(7, Options.tryParseIntValue("7").GetValueOrDefault(-1));
    }

    [Fact]
    public void Map_Where_Bind_follow_the_FSharp_semantics()
    {
        Assert.Equal(14, Options.tryParseIntValue("7").Map(x => x * 2).GetValueOrDefault());
        Assert.True(Options.tryParseIntValue("x").Map(x => x * 2).IsNone());

        Assert.True(Options.tryParseIntValue("8").Where(x => x % 2 == 0).IsSome());
        Assert.True(Options.tryParseIntValue("7").Where(x => x % 2 == 0).IsNone());

        Assert.Equal(4, Options.tryParseIntValue("8").Bind(x => Options.tryParseIntValue((x / 2).ToString())).GetValueOrDefault());
        Assert.True(Options.tryParseIntValue("x").Bind(x => Options.tryParseIntValue("1")).IsNone());
    }

    [Fact]
    public void Match_and_Iterate_handle_both_cases()
    {
        Assert.Equal("7", Options.tryParseIntValue("7").Match(x => x.ToString(), () => "none"));
        Assert.Equal("none", Options.tryParseIntValue("x").Match(x => x.ToString(), () => "none"));

        var seen = new List<int>();
        Options.tryParseIntValue("7").Iterate(seen.Add);
        Options.tryParseIntValue("x").Iterate(seen.Add);
        Assert.Equal(new[] { 7 }, seen);
    }

    [Fact]
    public void Conversions_go_to_the_nullable_and_the_option_types()
    {
        Assert.Equal(7, Options.tryParseIntValue("7").ToNullable());
        Assert.Null(Options.tryParseIntValue("x").ToNullable());
        Assert.Equal(new[] { 7 }, Options.tryParseIntValue("7").ToEnumerable());
        Assert.Empty(Options.tryParseIntValue("x").ToEnumerable());

        Assert.True(Options.tryParseIntValue("7").ToOption().TryGetValue(out var asOption));
        Assert.Equal(7, asOption);
        Assert.True(Options.tryParseIntValue("x").ToOption().IsNone());

        var person = ValueOptionExtensions.Some(new Person("Ada", 36));
        Assert.Equal("Ada", person.ToObj()?.Name);
        Assert.Null(ValueOptionExtensions.None<Person>().ToObj());
    }

    [Fact]
    public void The_factories_author_values_that_the_FSharp_api_accepts()
    {
        var convert = ((Func<int, string>)(x => $"<{x}>")).ToFSharpFunc();
        Assert.Equal("<7>", Options.mapVOption(convert, ValueOptionExtensions.Some(7)).GetValueOrDefault());
        Assert.True(Options.mapVOption(convert, ValueOptionExtensions.None<int>()).IsNone());
        Assert.Equal(7, ValueOptionExtensions.OfNullable((int?)7).GetValueOrDefault());
        Assert.True(ValueOptionExtensions.OfNullable<int>(null).IsNone());
        Assert.True(ValueOptionExtensions.OfObj<string>(null).IsNone());
    }

    [Fact]
    public void ToValueOption_wraps_nullable_values_and_nullable_references()
    {
        // The receiver must have a nullable type. C# cannot infer T from a non-nullable int.
        Assert.Equal(7, ((int?)7).ToValueOption().GetValueOrDefault());
        Assert.True(((int?)null).ToValueOption().IsNone());
        Assert.True("Ada".ToValueOption().TryGetValue(out var name));
        Assert.Equal("Ada", name);
        Assert.True(((string?)null).ToValueOption().IsNone());
    }

    [Fact]
    public void A_null_delegate_throws_ArgumentNullException()
    {
        var some = Options.tryParseIntValue("7");

        Assert.Throws<ArgumentNullException>(() => some.Map<int, int>(null!));
        Assert.Throws<ArgumentNullException>(() => some.Where(null!));
        Assert.Throws<ArgumentNullException>(() => some.Bind<int, int>(null!));
        Assert.Throws<ArgumentNullException>(() => some.Match<int, int>(null!, () => 1));
        Assert.Throws<ArgumentNullException>(() => some.Match<int, int>(x => x, null!));
        Assert.Throws<ArgumentNullException>(() => some.Iterate(null!));
    }
}
