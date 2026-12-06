namespace InteropLab.Cs;

/// <summary>Print helpers for the sections of the consumer.</summary>
internal static class Out
{
    public static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"== {title} ==");
    }

    public static void Line(string label, object? value)
    {
        Console.WriteLine($"   {label}: {value}");
    }
}

internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("C# consumer of InteropLab.Fs");

        Raw.RawFunctions.Run();
        Raw.RawCollections.Run();
        Raw.RawOptions.Run();
        Raw.RawShapes.Run();
        Raw.RawTuples.Run();
        Raw.RawMisc.Run();
        await Raw.RawAsync.RunAsync();
        Raw.RawNullability.Run();

        // The same tasks again, with each polyfill library.
        await Eased.WithCSharpPolyfills.RunAsync();
        await Eased.WithFSharpPolyfills.RunAsync();
        Eased.ModuleFormSection.Run();
        Eased.CSharpOnlyFeatures.Run();
        Eased.SourceFixesSection.Run();
        Audit.Audit.Run();
    }
}
