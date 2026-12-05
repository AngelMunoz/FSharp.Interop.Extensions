// file: Raw/RawTuples.gs
// Reference tuples and value tuples, with no polyfill.
package InteropLab.Gs

import System
import InteropLab.Fs

func RawTuples() {
    Section("Tuples (raw)")

    // An F# tuple is System.Tuple<...>. G# has no deconstruction for it.
    // Item1 and Item2 are properties.
    let reference = Tuples.referenceTuple
    Console.WriteLine("Tuple<int, string>: ${reference.Item1} / ${reference.Item2}")

    // A struct tuple is System.ValueTuple<...>.
    let value = Tuples.valueTuple
    Console.WriteLine("ValueTuple<int, string>: ${value.Item1} / ${value.Item2}")

    // A function that RETURNS a tuple returns System.Tuple<...>.
    Console.WriteLine("makeReference: ${Tuples.makeReference(3, "three").Item2}")

    // A function that TAKES a tuple is different: the F# compiler unrolls the
    // tuple into separate parameters.
    // FAILS with GS0159: Cannot find function swap.
    // Tuples.swap(reference)
    Console.WriteLine("swap: ${Tuples.swap(1, "one").Item1}")

    // A G# tuple is a ValueTuple. It matches a struct tuple, not an F# tuple.
    let pair (int32, string) = Tuples.makeValue(2, "two")
    Console.WriteLine("G# tuple from ValueTuple: ${pair.Item1} / ${pair.Item2}")
}
