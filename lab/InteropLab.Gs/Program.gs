// file: Program.gs
// G# consumer of InteropLab.Fs.
// Each Raw* function uses the library without a polyfill.
// Lines that start with "FAILS with" are code that the G# compiler rejects.
// Each comment gives the diagnostic from the compiler.
package InteropLab.Gs

import System

func Main() {
    Console.WriteLine("G# consumer of InteropLab.Fs")

    RawFunctions()
    RawCollections()
    RawOptions()
    RawShapes()
    RawTuples()
    RawMisc()
    RawAsync().Wait()
    RawNullability()

    EasedWithCSharpPolyfills().Wait()
    EasedWithFSharpPolyfills().Wait()
    EasedModuleForm()
    EasedSourceFixes()
    EasedCSharp14Members()
    EasedNullability()
    EasedPlatformNone()
}
