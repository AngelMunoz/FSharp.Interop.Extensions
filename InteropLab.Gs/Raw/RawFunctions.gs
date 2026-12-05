// file: Raw/RawFunctions.gs
// Module functions and F# function values, with no polyfill.
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func RawFunctions() {
    Section("Functions (raw)")

    // 1. Direct calls are fine. The F# compiler turns each curried or tupled
    //    signature into one method with plain parameters.
    Console.WriteLine("add: ${Functions.add(1, 2)}")
    Console.WriteLine("addCurried: ${Functions.addCurried(1, 2)}")
    Console.WriteLine("addTupled: ${Functions.addTupled(1, 2)}")
    Console.WriteLine("adder: ${Functions.adder(1, 2)}")
    Console.WriteLine("ping: ${Functions.ping()}")

    // 2. A function PARAMETER has the type FSharpFunc. A lambda does not convert.
    // FAILS with GS0159: Cannot find function apply, and GS0304: Cannot infer the
    // type of lambda parameter 'x'.
    // Functions.apply(x -> x * 2, 21)
    // A lambda with a parameter type gives the same GS0159.
    // Functions.apply((x int32) -> x * 2, 21)

    // The raw way: wrap the function in a Converter by hand.
    let doubleIt = FSharpFunc[int32, int32].FromConverter(func (x int32) int32 { return x * 2 })
    Console.WriteLine("apply: ${Functions.apply(doubleIt, 21)}")

    // 3. A curried two-argument function parameter. The helper in FSharp.Core
    //    does not work here, because FSharp.Core has no nullable annotations.
    // FAILS with GS0154: Parameter 'f' requires a value of type
    // 'Microsoft.FSharp.Core.FSharpFunc[int32, Microsoft.FSharp.Core.FSharpFunc[int32, int32]]'
    // but was given a value of type
    // 'Microsoft.FSharp.Core.FSharpFunc[int32, Microsoft.FSharp.Core.FSharpFunc[int32, int32]!]'.
    // let multiplyHelper = FuncConvert.FromFunc(func (x int32, y int32) int32 { return x * y })
    // Console.WriteLine(Functions.apply2(multiplyHelper, 6, 7))

    // The raw way: nested FromConverter calls.
    let multiply = FSharpFunc[int32, FSharpFunc[int32, int32]].FromConverter(func (x int32) FSharpFunc[int32, int32] {
        return FSharpFunc[int32, int32].FromConverter(func (y int32) int32 { return x * y })
    })
    Console.WriteLine("apply2: ${Functions.apply2(multiply, 6, 7)}")

    // 4. unit-taking and unit-returning function parameters. The helpers in
    //    FSharp.Core give a type with a nested platform mark ('Unit!').
    // FAILS with GS0154: Parameter 'thunk' requires a value of type
    // 'Microsoft.FSharp.Core.FSharpFunc[Microsoft.FSharp.Core.Unit, int32]' but was
    // given a value of type 'Microsoft.FSharp.Core.FSharpFunc[Microsoft.FSharp.Core.Unit!, int32]!'.
    // let thunkHelper = FuncConvert.FromFunc(func () int32 { return 21 })
    // Console.WriteLine(Functions.force(thunkHelper))

    // The raw way: FromConverter with a non-null 'Unit' in the G# type.
    let thunk = FSharpFunc[Unit, int32].FromConverter(func (_ Unit) int32 { return 21 })
    Console.WriteLine("force: ${Functions.force(thunk)}")

    let action = FSharpFunc[Unit, Unit].FromConverter(func (_ Unit) Unit { return default(Unit) })
    Functions.runTwice(action)

    // 5. A function value that is not a lambda: a static FSharpFunc property.
    //    Call it with Invoke. Each call to Invoke returns the next function.
    let mapValue = Functions.mapOptionValue
    let toString = FSharpFunc[int32, string].FromConverter(func (x int32) string { return "<${x}>" })
    Console.WriteLine("mapOptionValue: ${mapValue.Invoke(toString).Invoke(FSharpOption[int32].Some(4))?.Value}")

    // 6. Partial application is not available for the method forms.
    // FAILS with GS0159: Cannot find function add.
    // let add5 = Functions.add(5)

    // 7. Method group to FSharpFunc: no conversion exists.
    // FAILS with GS0159: Cannot find function apply.
    // Functions.apply(Functions.addCurried, 21)
}
