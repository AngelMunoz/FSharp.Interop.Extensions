using InteropLab.Fs;

namespace InteropLab.Cs.Raw;

/// <summary>
/// Reference cells, lazy values, bigint, measures, byref, and object expressions.
/// </summary>
internal static class RawMisc
{
    public static void Run()
    {
        Out.Section("Misc (raw)");

        // A reference cell is FSharpRef<T> with a settable Value property.
        Misc.cell.Value = 5;
        Out.Line("cell.Value", Misc.cell.Value);

        // lazy, bigint: standard .NET types.
        Out.Line("lazyValue.Value", Misc.lazyValue.Value);
        Out.Line("bigNumber + 1", Misc.bigNumber + 1);

        // Measures are erased. The function takes and returns double.
        Out.Line("speed (measures erased)", Misc.speed(100.0, 20.0));

        // byref and outref are 'ref' and 'out'.
        int parsed = 0;
        if (Misc.tryParseRef("12", ref parsed))
        {
            Out.Line("tryParseRef", parsed);
        }

        if (Misc.tryParseOut("34", out int parsedOut))
        {
            Out.Line("tryParseOut", parsedOut);
        }

        // An object expression is an implementation of a standard interface.
        Out.Line("descending.Compare(1, 2)", Misc.descending.Compare(1, 2));
    }
}
