using InteropLab.Fs;
using InteropLab.Polyfills.Fs;
using Microsoft.FSharp.Collections;

namespace InteropLab.Cs.Eased;

/// <summary>
/// The third form of a polyfill: an F# extension module with functions
/// ('InteropLab.Polyfills.Fs.ModuleExtensions').
/// </summary>
internal static class ModuleFormSection
{
    public static void Run()
    {
        Out.Section("F# extension module");

        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");

        // The functions are lower case in F#. 'CompiledName' gives these names.
        Out.Line("HasValue", some.HasValue());
        Out.Line("HasValue on None", none.HasValue());

        // Tupled and curried parameters: both are two plain parameters here.
        Out.Line("Prepend", string.Join(" ", FSharpList<int>.Empty.Prepend(2).Prepend(1)));
        Out.Line("PrependCurried", string.Join(" ", FSharpList<int>.Empty.PrependCurried(2).PrependCurried(1)));
    }
}
