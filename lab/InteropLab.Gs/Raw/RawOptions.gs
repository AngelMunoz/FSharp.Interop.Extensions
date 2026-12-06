// file: Raw/RawOptions.gs
// option, ValueOption, Result, and Choice, with no polyfill.
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func RawOptions() {
    Section("Options (raw)")

    // option. F# annotates each option position as nullable, because 'None'
    // is a null reference at run time. So the type here is FSharpOption[int32]?.
    let some = Options.tryParseInt("42")
    let none = Options.tryParseInt("x")

    // G# knows that the value can be nil.
    Console.WriteLine("some == nil: ${some == nil}")
    Console.WriteLine("none == nil: ${none == nil}")

    // Member access on a nullable value is an error.
    // FAILS with GS0158: Cannot access member Value because receiver 'some' may be nil.
    // Use '?.' for null-safe access, '!!' to assert non-nil, or narrow it with 'if let' or a nil check.
    // Console.WriteLine(some.Value)

    // The raw ways.
    Console.WriteLine("some?.Value: ${some?.Value}")
    Console.WriteLine("none?.Value == nil: ${none?.Value == nil}")
    Console.WriteLine("some!!.Value: ${some!!.Value}")

    // 'IsSome' and 'IsNone' are static accessors that take the value.
    Console.WriteLine("get_IsSome: ${FSharpOption[int32].get_IsSome(some!!)}")
    Console.WriteLine("OptionModule.IsNone: ${OptionModule.IsNone(none)}")

    // if let removes the null state, but 'Value' is still one step away.
    if let value = some {
        Console.WriteLine("if let: ${value.Value}")
    }

    // Construct: the static 'Some' method, the 'None' property, or the
    // implicit conversion from T.
    Console.WriteLine("Some: ${FSharpOption[int32].Some(5).Value}")
    Console.WriteLine("None == nil: ${FSharpOption[int32].None == nil}")
    Console.WriteLine("FSharpOption[int32](6) == nil: ${FSharpOption[int32](6) == nil}")

    // G# reads 'FSharpOption[int32].None' as a platform type, because FSharp.Core
    // has no nullable annotations. When G# converts that value to a non-null
    // type, or uses it as a receiver, G# checks for nil. The check throws
    // NullReferenceException with a G# message.
    try {
        let nonNullOption FSharpOption[int32] = FSharpOption[int32].None
        Console.WriteLine("None in a non-null variable: no exception, IsNone = ${FSharpOption[int32].get_IsNone(nonNullOption)}")
    } catch (error NullReferenceException) {
        Console.WriteLine("None in a non-null variable: NullReferenceException (G# nil check)")
    }
    try {
        Console.WriteLine("None.Value: ${FSharpOption[int32].None.Value}")
    } catch (error NullReferenceException) {
        Console.WriteLine("None.Value: NullReferenceException (G# nil check)")
    }

    // The way that works: a variable with the nullable type. No '!!' here:
    // '!!' is the nil assertion of G#, and it throws for a None value.
    let typedNone FSharpOption[int32]? = FSharpOption[int32].None
    Console.WriteLine("None with the nullable type, get_IsNone: ${FSharpOption[int32].get_IsNone(typedNone)}")

    // A combinator from the module needs an FSharpFunc value, and the result
    // is nullable too.
    let mapped = OptionModule.Map(FSharpFunc[int32, string].FromConverter(func (x int32) string { return x.ToString() }), some)
    Console.WriteLine("OptionModule.Map: ${mapped?.Value}")

    // ValueOption: a struct. Instance properties exist. It is never nil.
    let valueSome = Options.tryParseIntValue("7")
    let valueNone = Options.tryParseIntValue("x")
    Console.WriteLine("ValueOption some: ${valueSome.IsValueSome ? valueSome.Value : -1}")
    Console.WriteLine("ValueOption none: ${valueNone.IsValueSome ? valueNone.Value : -1}")

    // Result: a struct with IsOk, IsError, ResultValue, ErrorValue.
    let ok = Options.validateAge(36)
    let error = Options.validateAge(-1)
    Console.WriteLine("Result ok: ${ok.IsOk ? ok.ResultValue : -1}")
    Console.WriteLine("Result error: ${error.IsError ? error.ErrorValue : "no error"}")

    // Reading the wrong field gives a nil or a zero value. It does not throw.
    Console.WriteLine("Result ok.ErrorValue (wrong field) == nil: ${ok.ErrorValue == nil}")
    Console.WriteLine("Result error.ResultValue (wrong field): ${error.ResultValue}")

    // Construct.
    Console.WriteLine("NewOk.IsOk: ${FSharpResult[int32, string].NewOk(1).IsOk}")
    Console.WriteLine("NewError.IsError: ${FSharpResult[int32, string].NewError("bad").IsError}")

    // Choice: nested case types, the same shape as a user-defined union.
    let choice = Options.classify("42")
    switch choice {
    case c is FSharpChoice[int32, string, bool].Choice1Of3 { Console.WriteLine("Choice1Of3: ${c.Item}") }
    case c is FSharpChoice[int32, string, bool].Choice2Of3 { Console.WriteLine("Choice2Of3: ${c.Item}") }
    case c is FSharpChoice[int32, string, bool].Choice3Of3 { Console.WriteLine("Choice3Of3: ${c.Item}") }
    }
}
