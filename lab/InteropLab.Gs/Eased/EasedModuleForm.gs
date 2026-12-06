// file: Eased/EasedModuleForm.gs
// The third form of a polyfill: an F# extension module with functions.
package InteropLab.Gs

import System
import InteropLab.Fs
import InteropLab.Polyfills.Fs
import Microsoft.FSharp.Collections
import Microsoft.FSharp.Core

func EasedModuleForm() {
    Section("F# extension module")

    let some = Options.tryParseInt("42")
    let none = Options.tryParseInt("x")

    // The functions are lower case in F#. 'CompiledName' gives these names.
    Console.WriteLine("HasValue: ${some.HasValue()}")
    Console.WriteLine("HasValue on None: ${none.HasValue()}")

    // Tupled and curried parameters: both are two plain parameters here.
    Console.WriteLine("Prepend: ${ShowInts(FSharpList[int32].Empty.Prepend(2).Prepend(1))}")
    Console.WriteLine("PrependCurried: ${ShowInts(FSharpList[int32].Empty.PrependCurried(2).PrependCurried(1))}")
}
