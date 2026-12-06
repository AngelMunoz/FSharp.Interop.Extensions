// file: Raw/RawMisc.gs
// Reference cells, lazy values, bigint, measures, byref, and object expressions.
package InteropLab.Gs

import System
import InteropLab.Fs

func RawMisc() {
    Section("Misc (raw)")

    // A reference cell is FSharpRef<T> with a settable Value property.
    Misc.cell.Value = 5
    Console.WriteLine("cell.Value: ${Misc.cell.Value}")

    // lazy, bigint: standard .NET types.
    Console.WriteLine("lazyValue.Value: ${Misc.lazyValue.Value}")
    Console.WriteLine("bigNumber + 1: ${Misc.bigNumber + 1}")

    // Measures are erased. The function takes and returns double.
    Console.WriteLine("speed (measures erased): ${Misc.speed(100.0, 20.0)}")

    // byref and outref are 'ref' and 'out'.
    var parsed = 0
    if Misc.tryParseRef("12", ref parsed) {
        Console.WriteLine("tryParseRef: ${parsed}")
    }

    if Misc.tryParseOut("34", out var parsedOut) {
        Console.WriteLine("tryParseOut: ${parsedOut}")
    }

    // An object expression is an implementation of a standard interface.
    Console.WriteLine("descending.Compare(1, 2): ${Misc.descending.Compare(1, 2)}")
}
