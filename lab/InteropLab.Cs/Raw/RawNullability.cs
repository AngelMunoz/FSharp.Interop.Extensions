using InteropLab.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Raw;

/// <summary>
/// How C# reads the nullable annotations of the F# library.
/// The lines that cause a warning are comments, so that the build stays clean.
/// Each comment gives the diagnostic that the compiler reports.
/// </summary>
internal static class RawNullability
{
    public static void Run()
    {
        Out.Section("Nullability (raw)");

        // 1. A plain F# reference type is non-null in C#.
        string upper = Nullability.upper("x");
        Out.Line("upper", upper);

        // Passing null is a warning.
        // FAILS with CS8625: Cannot convert null literal to non-nullable reference type.
        // Nullability.upper(null);

        // A C# variable that can be null cannot be passed without a warning.
        string? maybe = Environment.GetEnvironmentVariable("HOME");

        // FAILS with CS8604: Possible null reference argument for parameter 'text'.
        // Nullability.upper(maybe);

        // 2. 'T | null' is 'T?' in C#.
        string? trimmed = Nullability.trimOrNull(" x ");
        Out.Line("trimOrNull", trimmed);

        // The compiler tracks the null state.
        // FAILS with CS8600: Converting null literal or possible null value to non-nullable type.
        // string notNull = trimmed;
        string safe = trimmed ?? "";
        Out.Line("trimOrNull ?? \"\"", safe);

        // 3. A record that can be null.
        Person? owner = Nullability.findPersonByName("Ada");
        Person? nobody = Nullability.findPersonByName("Nobody");
        Out.Line("findPersonByName Ada", owner?.Name ?? "(null)");
        Out.Line("findPersonByName Nobody", nobody?.Name ?? "(null)");

        // 4. Generic nullability. firstOrNull has 'where T : class'.
        var first = Nullability.firstOrNull(new[] { "a", "b" });
        Out.Line("firstOrNull", first?.Length.ToString() ?? "(null)");
        Out.Line("firstOrNull constraint", typeof(Nullability).GetMethod(nameof(Nullability.firstOrNull))!.GetGenericArguments()[0].GenericParameterAttributes);

        // firstOrDefault is unconstrained. With a value type argument, 'T?' is
        // plain 'T' in C#, so this is an 'int' that holds default(int).
        var dflt = Nullability.firstOrDefault(Array.Empty<int>());
        Out.Line("firstOrDefault on empty int[]", dflt);

        // With a reference type argument, 'T?' is a nullable reference.
        string? dfltText = Nullability.firstOrDefault(Array.Empty<string>());
        Out.Line("firstOrDefault on empty string[]", dfltText ?? "(null)");

        // 5. option is annotated nullable. C# asks for a null check before use.
        var opt = Options.tryParseInt("42");

        // FAILS with CS8602: Dereference of a possibly null reference.
        // Console.WriteLine(opt.Value);

        if (opt is not null && FSharpOption<int>.get_IsSome(opt))
        {
            Out.Line("option after null check", opt.Value);
        }

        // 6. A field that is nullable: Account.Owner is 'Person?'.
        var account = new Account("X1", new Person("Ada", 36));
        // FAILS with CS8602: Dereference of a possibly null reference.
        // Console.WriteLine(account.Owner.Name);
        Out.Line("Account.Owner", account.Owner?.Name ?? "(null)");
    }
}
