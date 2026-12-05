using InteropLab.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Raw;

/// <summary>
/// Module functions and F# function values, with no polyfill.
/// </summary>
internal static class RawFunctions
{
    public static void Run()
    {
        Out.Section("Functions (raw)");

        // 1. Direct calls are fine. The compiler turns each curried or tupled
        //    signature into one method with plain parameters.
        Out.Line("add", Functions.add(1, 2));
        Out.Line("addCurried", Functions.addCurried(1, 2));
        Out.Line("addTupled", Functions.addTupled(1, 2));
        Out.Line("adder", Functions.adder(1, 2));
        Out.Line("ping", Functions.ping());

        // 2. A function PARAMETER has the type FSharpFunc. A lambda does not convert.
        // FAILS with CS1660: Cannot convert lambda expression to type
        // 'Microsoft.FSharp.Core.FSharpFunc<int, int>' because it is not a delegate type.
        // Functions.apply(x => x * 2, 21);

        // The raw way: wrap the lambda by hand.
        var doubleIt = FSharpFunc<int, int>.FromConverter(x => x * 2);
        Out.Line("apply", Functions.apply(doubleIt, 21));

        // 3. A curried two-argument function parameter. The parameter type is
        //    FSharpFunc<T1, FSharpFunc<T2, TResult>>.
        var multiply = FuncConvert.FromFunc((int x, int y) => x * y);
        Out.Line("apply2", Functions.apply2(multiply, 6, 7));

        // 4. unit-taking and unit-returning function parameters.
        var thunk = FuncConvert.FromFunc(() => 21);
        Out.Line("force", Functions.force(thunk));

        var action = FuncConvert.FromAction(() => Out.Line("runTwice", "side effect"));
        Functions.runTwice(action);

        // 5. A function value that is not a lambda: a static FSharpFunc property.
        //    Call it with Invoke. Each call to Invoke returns the next function.
        //    'option' is nullable in every generic position. If you write the
        //    type by hand without '?', you get CS8619.
        var mapValue = Functions.mapOptionValue;
        var toString = FSharpFunc<int, string>.FromConverter(x => x.ToString());
        Out.Line("mapOptionValue", mapValue.Invoke(toString).Invoke(FSharpOption<int>.Some(4))?.Value);

        // 6. Partial application is not available for the method forms.
        // FAILS with CS7036: There is no argument given that corresponds to the
        // required parameter 'b' of 'Functions.add(int, int)'.
        // var add5 = Functions.add(5);

        // 7. Method group to FSharpFunc: no conversion exists.
        // FAILS with CS1503: Argument 1: cannot convert from 'method group' to
        // 'Microsoft.FSharp.Core.FSharpFunc<int, int>'.
        // Functions.apply(Functions.addCurried, 21);
    }
}
