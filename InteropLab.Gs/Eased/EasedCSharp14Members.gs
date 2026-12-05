// file: Eased/EasedCSharp14Members.gs
// Can G# call the members of a C# 14 'extension' block?
// Result: no. G# does not support extension properties or static extension members.
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func EasedCSharp14Members() {
    Section("C# 14 extension members from G#")

    let some = Options.tryParseInt("42")

    // An extension property from the C# polyfill.
    // FAILS with GS0158: Cannot find member HasValue.
    // Console.WriteLine("HasValue: ${some.HasValue}")

    // A static extension member from the C# polyfill.
    // FAILS with GS0159: Cannot find function From.
    // Console.WriteLine("FSharpList<int>.From: ${FSharpList[int32].From([]int32{4, 5}).Length}")

    Console.WriteLine("G# cannot call extension properties or static extension members.")
}
