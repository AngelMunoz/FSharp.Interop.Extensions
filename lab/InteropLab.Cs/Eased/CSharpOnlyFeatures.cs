using InteropLab.Fs;
using InteropLab.Polyfills.Cs;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Eased;

/// <summary>
/// Features that only C# has. F# cannot author the extension members of the
/// C# polyfill. The G# consumer cannot call them (see the G# consumer).
/// </summary>
internal static class CSharpOnlyFeatures
{
    public static void Run()
    {
        Out.Section("C# 14 extension members");

        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        // An extension property has no parameter list. It reads like a member of the type.
        Out.Line("HasValue (extension property)", some.HasValue);
        Out.Line("HasValue on None", none.HasValue);
        Out.Line("ValueOrDefault (extension property)", none.ValueOrDefault);

        var tail = Collections.sampleList.Tail.Tail.Tail;
        Out.Line("HeadOrDefault on an empty list", tail.HeadOrDefault);

        // A static extension member on a closed generic type.
        Out.Line("FSharpList<int>.From (static extension member)", string.Join(" ", FSharpList<int>.From([4, 5])));

        Out.Section("C# 12 collection expressions");

        // A collection expression builds an F# list and an F# set without a
        // polyfill. FSharp.Core 11 has a CollectionBuilder attribute on both
        // types. FSharpMap has no such attribute.
        FSharpList<int> listFromLiteral = [7, 8, 9];
        FSharpSet<int> setFromLiteral = [3, 1, 2];
        Out.Line("collection expression to FSharpList", string.Join(" ", listFromLiteral));
        Out.Line("collection expression to FSharpSet", string.Join(" ", setFromLiteral));
    }
}
