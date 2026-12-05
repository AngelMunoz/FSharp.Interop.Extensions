// file: Raw/RawNullability.gs
// How G# reads the nullable annotations of the F# library.
// Lines that cause a diagnostic are comments, so that the build stays clean.
// Each comment gives the diagnostic from the compiler.
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func TakeText(text string) string {
    return text
}

func RawNullability() {
    Console.WriteLine()
    Console.WriteLine("== Nullability (raw) ==")

    // 1. G# rejects nil for a non-null parameter of a G# function.
    // FAILS with GS0154: Parameter 'text' requires a value of type 'string'
    // but was given a value of type 'nil'.
    // TakeText(nil)
    Console.WriteLine("TakeText(nil) for a G# function: GS0154 at compile time")

    // For an imported method, G# 0.6.46 gives no diagnostic at compile time.
    // The F# function does not check its argument, so the failure moves to
    // run time.
    try {
        Nullability.upper(nil)
    } catch (error NullReferenceException) {
        Console.WriteLine("upper(nil): no compile-time diagnostic, NullReferenceException at run time")
    }

    // 2. 'T | null' is 'T?' in G#. Return nullness is enforced.
    let trimmed = Nullability.trimOrNull(" x ")
    Console.WriteLine("trimOrNull: ${trimmed ?? ""}")

    // FAILS with GS0155: Cannot convert type 'string?' to 'string'.
    // let notNull string = trimmed

    // A check removes the null state.
    if let text = trimmed {
        Console.WriteLine("trimOrNull in if let: ${text}")
    }

    // 3. A record that can be null.
    // FAILS with GS0155: Cannot convert type 'InteropLab.Fs.Person?' to 'InteropLab.Fs.Person'.
    // let ada Person = Nullability.findPersonByName("Ada")
    if let ada = Nullability.findPersonByName("Ada") {
        Console.WriteLine("findPersonByName Ada: ${ada.Name}")
    }
    Console.WriteLine("findPersonByName Nobody == nil: ${Nullability.findPersonByName("Nobody") == nil}")

    // 4. Generic nullability. firstOrNull has a 'class' constraint.
    let first = Nullability.firstOrNull([]string{"a", "b"})
    Console.WriteLine("firstOrNull: ${first?.Length}")

    // firstOrDefault is unconstrained. With a value type argument, the result
    // is plain 'int32'. The '?' is not there, the same as in C#.
    // FAILS with GS0129: Binary operator '==' is not defined for types 'int32' and 'nil'.
    // Console.WriteLine(fromInts == nil)
    let fromInts = Nullability.firstOrDefault([]int32{7, 8})
    Console.WriteLine("firstOrDefault int32: ${fromInts}")
    Console.WriteLine("firstOrDefault empty int32: ${Nullability.firstOrDefault([]int32{})}")

    // With a reference type argument, the result is 'string?'.
    let emptyText = Nullability.firstOrDefault([]string{})
    Console.WriteLine("firstOrDefault empty string == nil: ${emptyText == nil}")

    // 5. option is annotated nullable. G# asks for a check before use.
    let opt = Options.tryParseInt("42")
    // FAILS with GS0158: Cannot access member Value because receiver 'opt' may be nil.
    // Use '?.' for null-safe access, '!!' to assert non-nil, or narrow it with 'if let' or a nil check.
    // Console.WriteLine(opt.Value)
    Console.WriteLine("option after a nil check: ${opt?.Value}")

    // 6. A field that is nullable: Account.Owner is 'Person?'.
    let account = Account("X1", Person("Ada", 36))
    // FAILS with GS0158: Cannot access member Name because receiver 'account.Owner' may be nil.
    // Use '?.' for null-safe access, '!!' to assert non-nil, or narrow it with 'if let' or a nil check.
    // Console.WriteLine(account.Owner.Name)
    Console.WriteLine("Account.Owner: ${account.Owner?.Name}")
}
