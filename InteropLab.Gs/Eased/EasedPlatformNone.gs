// file: Eased/EasedPlatformNone.gs
// A 'None' value in G#. The nullability type of the receiver decides.
// Only one polyfill is in scope here, so the extension calls are not ambiguous.
package InteropLab.Gs

import System
import InteropLab.Polyfills.Cs
import Microsoft.FSharp.Core

func EasedPlatformNone() {
    Section("None as an extension receiver in G#")

    // 1. 'FSharpOption[int32].None' is a value of FSharp.Core. FSharp.Core has
    //    no nullable annotations, so the type is a platform type. G# checks for
    //    nil when that value is a receiver. The check throws.
    try {
        let platformNone = FSharpOption[int32].None
        Console.WriteLine("platform None, IsSome(): ${platformNone.IsSome()}")
    } catch (error NullReferenceException) {
        Console.WriteLine("platform None, IsSome(): NullReferenceException at run time")
    }

    // 2. A variable with the nullable type has no such check.
    let typedNone FSharpOption[int32]? = FSharpOption[int32].None
    Console.WriteLine("typed None, IsNone(): ${typedNone.IsNone()}")

    // 3. The helper of the polyfill has the nullable type.
    Console.WriteLine("None helper, IsNone(): ${OptionExtensions.None[int32]().IsNone()}")

    // 4. The null-safe operator skips the method for a None receiver.
    //    The result is nil, not true.
    Console.WriteLine("typed None, ?.IsNone() == nil: ${typedNone?.IsNone() == nil}")
}
