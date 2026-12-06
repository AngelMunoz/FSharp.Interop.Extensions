// file: Eased/EasedSourceFixes.gs
// The fixes that live in the F# source ('InteropLab.Fs.SourceFixes').
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func EasedSourceFixes() {
    Section("Fixes in the F# source")

    // 1. An overload with a delegate parameter. The lambda goes straight in.
    let result = SourceFixes.Validator.Validate((age int32) -> Options.validateAge(age * 2), 18)
    Console.WriteLine("Validator.Validate with a lambda: ${result.IsOk ? "ok ${result.ResultValue}" : "error ${result.ErrorValue}"}")

    // 2. An optional argument that is optional here too.
    let stepper = SourceFixes.Stepper(10)
    Console.WriteLine("Step(): ${stepper.Step()}")
    Console.WriteLine("Step(5): ${stepper.Step(5)}")

    // 3. A compiled name in the style of the other .NET languages.
    Console.WriteLine("GetAnswer: ${SourceFixes.GetAnswer()}")
}
