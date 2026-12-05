using InteropLab.Fs;

namespace InteropLab.Cs.Raw;

/// <summary>
/// Reference tuples and value tuples, with no polyfill.
/// </summary>
internal static class RawTuples
{
    public static void Run()
    {
        Out.Section("Tuples (raw)");

        // An F# tuple is System.Tuple<...>. Item1 and Item2 are properties.
        // Deconstruction works: the base class library has TupleExtensions.Deconstruct.
        var reference = Tuples.referenceTuple;
        Out.Line("Tuple<int, string>", $"{reference.Item1} / {reference.Item2}");
        var (n, s) = Tuples.referenceTuple;
        Out.Line("deconstruct Tuple", $"{n} / {s}");

        // A struct tuple is System.ValueTuple<...>. Deconstruction works.
        var value = Tuples.valueTuple;
        Out.Line("ValueTuple<int, string>", $"{value.Item1} / {value.Item2}");
        var (number, text) = Tuples.makeValue(2, "two");
        Out.Line("deconstruct ValueTuple", $"{number} / {text}");

        // A function that RETURNS a tuple returns System.Tuple<...>. A function
        // that TAKES a tuple is different: the compiler unrolls the tuple into
        // separate parameters. 'swap' is 'swap(int pair_1, string pair_2)'.
        // FAILS with CS7036: There is no argument given that corresponds to the
        // required parameter 'pair_1' of 'Tuples.swap(int, string)'.
        // var swapped = Tuples.swap(reference);
        var swapped = Tuples.swap(reference.Item1, reference.Item2);
        Out.Line("swap", $"{swapped.Item1} / {swapped.Item2}");
        Out.Line("makeReference", $"{Tuples.makeReference(3, "three").Item2}");
    }
}
