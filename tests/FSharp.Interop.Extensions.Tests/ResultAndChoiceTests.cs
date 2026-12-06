using FSharp.Interop.Extensions;
using InteropLab.Fs;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

public class ResultExtensionsTests
{
    [Fact]
    public void Map_transforms_Ok_and_keeps_Error()
    {
        Assert.Equal(72, Options.validateAge(36).Map(x => x * 2).GetOkOrDefault(-1));
        Assert.Equal("age must not be negative", Options.validateAge(-1).Map(x => x * 2).TryGetError(out var error) ? error : null);
    }

    [Fact]
    public void MapError_transforms_Error_and_keeps_Ok()
    {
        Assert.Equal("AGE MUST NOT BE NEGATIVE", Options.validateAge(-1).MapError(m => m.ToUpperInvariant()).ErrorValue);
        Assert.Equal(36, Options.validateAge(36).MapError(m => m.ToUpperInvariant()).GetOkOrDefault(-1));
    }

    [Fact]
    public void Bind_uses_the_result_that_the_function_returns()
    {
        Assert.Equal(9, Options.validateAge(18).Bind(x => Options.validateAge(x / 2)).GetOkOrDefault(-1));
        Assert.Equal("age must not be negative", Options.validateAge(-2).Bind(x => Options.validateAge(x * 2)).TryGetError(out var error) ? error : null);
    }

    [Fact]
    public void Match_handles_both_cases()
    {
        Assert.Equal("ok 36", Options.validateAge(36).Match(v => $"ok {v}", m => $"error {m}"));
        Assert.Equal("error age must not be negative", Options.validateAge(-1).Match(v => $"ok {v}", m => $"error {m}"));
    }

    [Fact]
    public void TryGetOk_and_TryGetError_read_only_their_own_case()
    {
        Assert.True(Options.validateAge(36).TryGetOk(out var value));
        Assert.Equal(36, value);
        Assert.False(Options.validateAge(-1).TryGetOk(out var noValue));
        Assert.Equal(0, noValue);

        Assert.True(Options.validateAge(-1).TryGetError(out var error));
        Assert.Equal("age must not be negative", error);
        Assert.False(Options.validateAge(36).TryGetError(out var noError));
        Assert.Null(noError);
    }

    [Fact]
    public void TryGetOk_and_TryGetError_preserve_nullability_for_nullable_payloads()
    {
        var okNull = FSharpResult<string?, string?>.NewOk(null);
        Assert.True(okNull.TryGetOk(out var okPayload));
        Assert.Null(okPayload);

        var errNull = FSharpResult<string?, string?>.NewError(null);
        Assert.True(errNull.TryGetError(out var errPayload));
        Assert.Null(errPayload);
    }

    [Fact]
    public void GetOkOrDefault_gives_the_value_or_the_fallback()
    {
        Assert.Equal(36, Options.validateAge(36).GetOkOrDefault(-1));
        Assert.Equal(-1, Options.validateAge(-1).GetOkOrDefault(-1));
    }

    [Fact]
    public void Unwrap_gives_the_Ok_value_and_throws_for_Error()
    {
        Assert.Equal(36, Options.validateAge(36).Unwrap());

        var exception = Assert.Throws<InvalidOperationException>(() => Options.validateAge(-1).Unwrap());
        Assert.Contains("age must not be negative", exception.Message);
    }

    [Fact]
    public void Iterate_runs_only_for_Ok()
    {
        var seen = new List<int>();
        Options.validateAge(36).Iterate(seen.Add);
        Options.validateAge(-1).Iterate(seen.Add);

        Assert.Equal(new[] { 36 }, seen);
    }

    [Fact]
    public void ToEnumerable_and_ToOption_keep_the_Ok_value()
    {
        Assert.Equal(new[] { 36 }, Options.validateAge(36).ToEnumerable());
        Assert.Empty(Options.validateAge(-1).ToEnumerable());

        Assert.True(Options.validateAge(36).ToOption().TryGetValue(out var value));
        Assert.Equal(36, value);
        Assert.True(Options.validateAge(-1).ToOption().IsNone());
    }

    [Fact]
    public void Deconstruct_gives_the_flag_and_both_fields()
    {
        var (isOk, value, error) = Options.validateAge(36);
        Assert.True(isOk);
        Assert.Equal(36, value);
        Assert.Null(error);

        var (isError, noValue, message) = Options.validateAge(-1);
        Assert.False(isError);
        Assert.Equal(0, noValue);
        Assert.Equal("age must not be negative", message);

        if (Options.validateAge(36) is (true, var matched, _))
        {
            Assert.Equal(36, matched);
        }
        else
        {
            Assert.Fail("The Ok result did not match the positional pattern.");
        }

        Assert.True(Options.validateAge(-1) is (false, _, _));
    }

    [Fact]
    public void A_null_delegate_throws_ArgumentNullException()
    {
        var ok = Options.validateAge(36);

        Assert.Throws<ArgumentNullException>(() => ok.Map<int, string, int>(null!));
        Assert.Throws<ArgumentNullException>(() => ok.MapError<int, string, string>(null!));
        Assert.Throws<ArgumentNullException>(() => ok.Bind<int, string, int>(null!));
        Assert.Throws<ArgumentNullException>(() => ok.Match<int, string, string>(null!, m => m));
        Assert.Throws<ArgumentNullException>(() => ok.Match<int, string, int>(v => v, null!));
        Assert.Throws<ArgumentNullException>(() => ok.Iterate(null!));
    }
}

public class ChoiceExtensionsTests
{
    private const string Unexpected = "unexpected case";

    [Fact]
    public void Match_handles_two_cases()
    {
        Assert.Equal("first 1", FSharpChoice<int, string>.Choice1Of2.NewChoice1Of2(1).Match(a => $"first {a}", b => $"second {b}"));
        Assert.Equal("second b", FSharpChoice<int, string>.Choice2Of2.NewChoice2Of2("b").Match(a => $"first {a}", b => $"second {b}"));
    }

    [Fact]
    public void Match_handles_the_three_cases_of_the_lab_api()
    {
        Assert.Equal("int 42", Options.classify("42").Match(v => $"int {v}", s => $"text {s}", b => $"bool {b}"));
        Assert.Equal("text abc", Options.classify("abc").Match(v => $"int {v}", s => $"text {s}", b => $"bool {b}"));
        Assert.Equal("bool True", Options.classify("").Match(v => $"int {v}", s => $"text {s}", b => $"bool {b}"));
    }

    [Fact]
    public void Match_handles_four_cases()
    {
        Assert.Equal("1", FSharpChoice<int, int, int, int>.Choice1Of4.NewChoice1Of4(1).Match(a => "1", b => Unexpected, c => Unexpected, d => Unexpected));
        Assert.Equal("2", FSharpChoice<int, int, int, int>.Choice2Of4.NewChoice2Of4(2).Match(a => Unexpected, b => "2", c => Unexpected, d => Unexpected));
        Assert.Equal("3", FSharpChoice<int, int, int, int>.Choice3Of4.NewChoice3Of4(3).Match(a => Unexpected, b => Unexpected, c => "3", d => Unexpected));
        Assert.Equal("4", FSharpChoice<int, int, int, int>.Choice4Of4.NewChoice4Of4(4).Match(a => Unexpected, b => Unexpected, c => Unexpected, d => "4"));
    }

    // Every case of each Match is one arm of a switch. Each test runs each arm, so that a
    // handler that is wired to the wrong case is caught.

    [Fact]
    public void Match_handles_five_cases()
    {
        static string Match(FSharpChoice<int, int, int, int, int> choice) =>
            choice.Match(a => $"1:{a}", b => $"2:{b}", c => $"3:{c}", d => $"4:{d}", e => $"5:{e}");

        Assert.Equal("1:10", Match(FSharpChoice<int, int, int, int, int>.Choice1Of5.NewChoice1Of5(10)));
        Assert.Equal("2:20", Match(FSharpChoice<int, int, int, int, int>.Choice2Of5.NewChoice2Of5(20)));
        Assert.Equal("3:30", Match(FSharpChoice<int, int, int, int, int>.Choice3Of5.NewChoice3Of5(30)));
        Assert.Equal("4:40", Match(FSharpChoice<int, int, int, int, int>.Choice4Of5.NewChoice4Of5(40)));
        Assert.Equal("5:50", Match(FSharpChoice<int, int, int, int, int>.Choice5Of5.NewChoice5Of5(50)));
    }

    [Fact]
    public void Match_handles_six_cases()
    {
        static string Match(FSharpChoice<int, int, int, int, int, int> choice) =>
            choice.Match(a => $"1:{a}", b => $"2:{b}", c => $"3:{c}", d => $"4:{d}", e => $"5:{e}", f => $"6:{f}");

        Assert.Equal("1:10", Match(FSharpChoice<int, int, int, int, int, int>.Choice1Of6.NewChoice1Of6(10)));
        Assert.Equal("2:20", Match(FSharpChoice<int, int, int, int, int, int>.Choice2Of6.NewChoice2Of6(20)));
        Assert.Equal("3:30", Match(FSharpChoice<int, int, int, int, int, int>.Choice3Of6.NewChoice3Of6(30)));
        Assert.Equal("4:40", Match(FSharpChoice<int, int, int, int, int, int>.Choice4Of6.NewChoice4Of6(40)));
        Assert.Equal("5:50", Match(FSharpChoice<int, int, int, int, int, int>.Choice5Of6.NewChoice5Of6(50)));
        Assert.Equal("6:60", Match(FSharpChoice<int, int, int, int, int, int>.Choice6Of6.NewChoice6Of6(60)));
    }

    [Fact]
    public void Match_handles_seven_cases()
    {
        static string Match(FSharpChoice<int, int, int, int, int, int, int> choice) =>
            choice.Match(a => $"1:{a}", b => $"2:{b}", c => $"3:{c}", d => $"4:{d}", e => $"5:{e}", f => $"6:{f}", g => $"7:{g}");

        Assert.Equal("1:10", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice1Of7.NewChoice1Of7(10)));
        Assert.Equal("2:20", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice2Of7.NewChoice2Of7(20)));
        Assert.Equal("3:30", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice3Of7.NewChoice3Of7(30)));
        Assert.Equal("4:40", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice4Of7.NewChoice4Of7(40)));
        Assert.Equal("5:50", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice5Of7.NewChoice5Of7(50)));
        Assert.Equal("6:60", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice6Of7.NewChoice6Of7(60)));
        Assert.Equal("7:70", Match(FSharpChoice<int, int, int, int, int, int, int>.Choice7Of7.NewChoice7Of7(70)));
    }

    [Fact]
    public void A_null_choice_or_delegate_throws_ArgumentNullException()
    {
        var choice = Options.classify("42");

        Assert.Throws<ArgumentNullException>(() => choice.Match<int, string, bool, string>(null!, s => s, b => "b"));
        Assert.Throws<ArgumentNullException>(() => choice.Match<int, string, bool, string>(v => "v", null!, b => "b"));
        Assert.Throws<ArgumentNullException>(() => choice.Match<int, string, bool, string>(v => "v", s => s, null!));

        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int>)null!).Match(_ => 1, _ => 2));
        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int, int>)null!).Match(_ => 1, _ => 2, _ => 3));
        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int, int, int>)null!).Match(_ => 1, _ => 2, _ => 3, _ => 4));
        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int, int, int, int>)null!).Match(_ => 1, _ => 2, _ => 3, _ => 4, _ => 5));
        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int, int, int, int, int>)null!).Match(_ => 1, _ => 2, _ => 3, _ => 4, _ => 5, _ => 6));
        Assert.Throws<ArgumentNullException>(() => ((FSharpChoice<int, int, int, int, int, int, int>)null!).Match(_ => 1, _ => 2, _ => 3, _ => 4, _ => 5, _ => 6, _ => 7));
    }
}
