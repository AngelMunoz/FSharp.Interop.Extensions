using FSharp.Interop.Extensions;
using InteropLab.Fs;
using Microsoft.FSharp.Core;
using Xunit;

namespace FSharp.Interop.Extensions.Tests;

public class FunctionExtensionsTests
{
    [Fact]
    public void ToFSharpFunc_wraps_each_delegate_shape_for_the_FSharp_api()
    {
        Func<int, int> doubleIt = x => x * 2;
        Assert.Equal(42, Functions.apply(doubleIt.ToFSharpFunc(), 21));

        Func<int, int, int> multiply = (x, y) => x * y;
        var multiplyCurried = multiply.ToFSharpFunc();
        Assert.Equal(42, Functions.apply2(multiplyCurried, 6, 7));

        Func<int, int, int, int> volume = (x, y, z) => x * y * z;
        Assert.Equal(24, volume.ToFSharpFunc().Invoke(2, 3, 4));

        Func<int> thunk = () => 21;
        Assert.Equal(21, Functions.force(thunk.ToFSharpFunc()));
    }

    [Fact]
    public void ToFSharpFunc_wraps_actions_as_functions_that_return_unit()
    {
        var lines = new List<string>();

        Action say = () => lines.Add("side effect");
        Functions.runTwice(say.ToFSharpFunc());

        Action<int> print = x => lines.Add(x.ToString());
        print.ToFSharpFunc().Invoke(5);

        Action<int, int> addPair = (x, y) => lines.Add($"{x}+{y}");
        addPair.ToFSharpFunc().Invoke(2, 3);

        Action<int, int, int> addTriple = (x, y, z) => lines.Add($"{x}+{y}+{z}");
        addTriple.ToFSharpFunc().Invoke(1, 2, 3);

        Assert.Equal(new[] { "side effect", "side effect", "5", "2+3", "1+2+3" }, lines);
    }

    [Fact]
    public void ToFunc_turns_an_FSharp_function_into_a_delegate()
    {
        // The lab API has no function value of one argument as a property or a field. Make one
        // through the library: the delegate goes in as an F# function and comes back out.
        Func<int, int> times3 = ((Func<int, int>)(x => x * 3)).ToFSharpFunc().ToFunc();
        Assert.Equal(21, times3(7));

        Func<string> pong = ((Func<string>)(() => "pong")).ToFSharpFunc().ToFunc();
        Assert.Equal("pong", pong());
    }

    [Fact]
    public void ToFunc2_turns_a_function_that_takes_a_function_into_a_delegate()
    {
        // mapOptionValue is a function value of the lab API. It takes two functions: a converter
        // of the value, and the option. The conversion goes one level only, so the first
        // argument still needs ToFSharpFunc.
        var mapOption = Functions.mapOptionValue.ToFunc2();
        var toString = (Func<int, string>)(x => $"<{x}>");

        Assert.Equal("<4>", mapOption(toString.ToFSharpFunc(), FSharpOption<int>.Some(4))?.Value);
        Assert.Null(mapOption(toString.ToFSharpFunc(), OptionExtensions.None<int>()));
    }

    [Fact]
    public void ToFunc3_turns_a_three_argument_FSharp_function_into_a_delegate()
    {
        Func<int, int, int, int> volume = ((Func<int, int, int, int>)((x, y, z) => x * y * z)).ToFSharpFunc().ToFunc3();
        Assert.Equal(24, volume(2, 3, 4));
    }

    [Fact]
    public void ToAction_turns_an_FSharp_action_into_a_delegate()
    {
        var lines = new List<int>();

        Action<int> back = ((Action<int>)(x => lines.Add(x))).ToFSharpFunc().ToAction();
        back(7);

        Action backWithoutArgument = ((Action)(() => lines.Add(0))).ToFSharpFunc().ToAction();
        backWithoutArgument();

        Assert.Equal(new[] { 7, 0 }, lines);
    }

    [Fact]
    public void Invoke_and_Apply_call_curried_functions_with_plain_arguments()
    {
        var add = ((Func<int, int, int>)((x, y) => x + y)).ToFSharpFunc();
        Assert.Equal(3, add.Invoke(1, 2));
        Assert.Equal(8, add.Apply(5).Invoke(3));

        var pong = ((Func<string>)(() => "pong")).ToFSharpFunc();
        Assert.Equal("pong", pong.Invoke());
    }

    [Fact]
    public void Run_calls_an_FSharp_action_of_unit()
    {
        var lines = new List<string>();
        var action = ((Action)(() => lines.Add("ran"))).ToFSharpFunc();

        action.Run();
        action.Run();

        Assert.Equal(new[] { "ran", "ran" }, lines);
    }

    [Fact]
    public void A_null_delegate_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((Func<int, int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Func<int, int, int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Func<int, int, int, int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Func<int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Action)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Action<int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Action<int, int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((Action<int, int, int>)null!).ToFSharpFunc());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, int>)null!).ToFunc());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<Unit, int>)null!).ToFunc());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, FSharpFunc<int, int>>)null!).ToFunc2());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, FSharpFunc<int, FSharpFunc<int, int>>>)null!).ToFunc3());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, Unit>)null!).ToAction());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<Unit, Unit>)null!).ToAction());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, FSharpFunc<int, int>>)null!).Invoke(1, 2));
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, FSharpFunc<int, FSharpFunc<int, int>>>)null!).Invoke(1, 2, 3));
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<Unit, int>)null!).Invoke());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<Unit, Unit>)null!).Run());
        Assert.Throws<ArgumentNullException>(() => ((FSharpFunc<int, FSharpFunc<int, int>>)null!).Apply(1));
    }
}
