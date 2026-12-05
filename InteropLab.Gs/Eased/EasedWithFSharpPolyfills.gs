// file: Eased/EasedWithFSharpPolyfills.gs
// The same tasks as the raw sections, with the polyfill authored in F#.
// The calls are the same as in 'EasedWithCSharpPolyfills.gs'. Only the import differs.
package InteropLab.Gs

import System
import System.Collections.Generic
import System.Linq
import InteropLab.Fs
import InteropLab.Polyfills.Fs
import Microsoft.FSharp.Core

async func EasedWithFSharpPolyfills() int32 {
    Section("Eased with the F# polyfill")

    // option: no static accessor. Call the extension methods directly.
    // Do not use '?.' here: it skips the method for a 'None' receiver, and
    // 'none?.IsNone()' is then nil, not true.
    let some = Options.tryParseInt("42")
    let none = Options.tryParseInt("x")
    Console.WriteLine("IsSome: ${some.IsSome()}")
    Console.WriteLine("IsNone: ${none.IsNone()}")
    Console.WriteLine("GetValueOrDefault: ${none.GetValueOrDefault(-1)}")
    Console.WriteLine("Match: ${none.Match((x int32) -> x.ToString(), () -> "none")}")
    Console.WriteLine("Map: ${some.Map((x int32) -> x * 2)?.Value}")
    Console.WriteLine("Bind: ${some.Bind((x int32) -> Options.validateAge(x).ToOption())?.Value}")
    Console.WriteLine("ToEnumerable: ${String.Join(",", none.ToEnumerable())}")
    Console.WriteLine("ToNullable.HasValue: ${some.ToNullable().HasValue}")
    let seven int32? = 7
    Console.WriteLine("OfNullable: ${OptionExtensions.OfNullable(seven)?.Value}")
    Console.WriteLine("OfObj is nil: ${OptionExtensions.OfObj[string](nil) == nil}")
    Console.WriteLine("None helper is nil: ${OptionExtensions.None[int32]() == nil}")
    Console.WriteLine("ToObj is nil: ${Options.findPerson("Nobody").ToObj() == nil}")
    Console.WriteLine("LINQ over an option: ${some.ToEnumerable().Select((x int32) -> x + 1).Sum()}")

    // ValueOption, Result, and Choice.
    Console.WriteLine("ValueOption Match: ${Options.tryParseIntValue("x").Match((x int32) -> x.ToString(), () -> "none")}")
    let ok = Options.validateAge(36)
    let error = Options.validateAge(-1)
    Console.WriteLine("Result Match: ${ok.Match((v int32) -> "ok ${v}", (m string) -> "error ${m}")}")
    Console.WriteLine("Result Match (error): ${error.Match((v int32) -> "ok ${v}", (m string) -> "error ${m}")}")
    Console.WriteLine("Result Map keeps the error: ${error.Map((x int32) -> x * 2).IsError}")
    Console.WriteLine("Result MapError: ${error.MapError((m string) -> m.ToUpperInvariant()).ErrorValue}")
    Console.WriteLine("Result Unwrap: ${ok.Unwrap()}")
    try {
        error.Unwrap()
    } catch (ex InvalidOperationException) {
        Console.WriteLine("Result Unwrap (error): ${ex.Message}")
    }
    Console.WriteLine("Choice Match: ${Options.classify("42").Match((v int32) -> "int ${v}", (s string) -> "text ${s}", (b bool) -> "bool ${b}")}")

    // Functions: a delegate converts with ToFSharpFunc. Invoke calls a curried
    // function with plain arguments. Apply does partial application.
    let doubleIt Func[int32, int32] = x -> x * 2
    Console.WriteLine("apply: ${Functions.apply(doubleIt.ToFSharpFunc(), 21)}")

    let multiply Func[int32, int32, int32] = (x, y) -> x * y
    let multiplyCurried = multiply.ToFSharpFunc()
    Console.WriteLine("apply2: ${Functions.apply2(multiplyCurried, 6, 7)}")
    Console.WriteLine("Invoke with 2 arguments: ${multiplyCurried.Invoke(6, 7)}")

    let add Func[int32, int32, int32] = (x, y) -> x + y
    let add5 = add.ToFSharpFunc().Apply(5)
    Console.WriteLine("partial application add5(3): ${add5.Invoke(3)}")

    let thunk Func[int32] = () -> 21
    Console.WriteLine("force: ${Functions.force(thunk.ToFSharpFunc())}")

    let say Action = () -> Console.WriteLine("runTwice: side effect")
    Functions.runTwice(say.ToFSharpFunc())

    // A function that returns a function: ToFunc2 gives a delegate with two
    // parameters. The first parameter of that delegate is a function. A
    // polyfill converts one level only: that argument still needs ToFSharpFunc.
    let toString Func[int32, string] = x -> x.ToString()
    let mapOption = Functions.mapOptionValue.ToFunc2()
    Console.WriteLine("mapOptionValue as Func: ${mapOption(toString.ToFSharpFunc(), some)?.Value}")

    // Collections: builders from G# slices.
    let built = []int32{7, 8, 9}.ToFSharpList()
    Console.WriteLine("ToFSharpList: ${ShowInts(built)}")
    Console.WriteLine("Cons: ${ShowInts(built.Cons(6))}")
    Console.WriteLine("Count: ${built.AsReadOnlyCollection().Count}")

    let table = Dictionary[string, int32]{"a": 1, "b": 2}.ToFSharpMap()
    Console.WriteLine("ToFSharpMap: ${table["a"]}")
    Console.WriteLine("ToFSharpSet: ${ShowSet([]int32{3, 1, 2}.ToFSharpSet())}")

    // Records, unions, and events.
    let ada = Person("Ada", 36)
    Console.WriteLine("WithAge: ${ada.WithAge(37).Name} (${ada.WithAge(37).Age})")
    Console.WriteLine("Shape Match: ${Shape.NewRectangle(3.0, 4.0).Match((r float64) -> "circle ${r}", (w float64, h float64) -> "rect ${w}x${h}", () -> "point")}")
    Console.WriteLine("SShape Match: ${SShape.NewSCircle(3.0).Match((r float64) -> "circle ${r}", () -> "point")}")
    Console.WriteLine("Widget.map through GetMap: ${Widget(1, "m", true, 2).GetMap()}")

    let counter = Counter(10)
    let subscription = counter.RawChanged.Subscribe((value int32) -> Console.WriteLine("RawChanged: ${value}"))
    counter.Increment()
    subscription.Dispose()

    // Async: await works through AsTask.
    let started = await Asyncs.addAsync(3, 4).AsTask()
    Console.WriteLine("await AsTask: ${started}")
    return 0
}
