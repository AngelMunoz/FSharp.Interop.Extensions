using InteropLab.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Raw;

/// <summary>
/// option, ValueOption, Result, and Choice, with no polyfill.
/// </summary>
internal static class RawOptions
{
    public static void Run()
    {
        Out.Section("Options (raw)");

        // option. F# annotates each option position as nullable, because
        // 'None' is a null reference at run time. So the type here is FSharpOption<int>?.
        FSharpOption<int>? some = Options.tryParseInt("42");
        FSharpOption<int>? none = Options.tryParseInt("x");

        // 'IsSome' and 'IsNone' are static accessors that take the value.
        Out.Line("some is null", some is null);
        Out.Line("none is null", none is null);
        Out.Line("get_IsSome", FSharpOption<int>.get_IsSome(some));
        Out.Line("OptionModule.IsNone", OptionModule.IsNone(none));

        // Instance syntax does not exist for IsSome.
        // FAILS with CS1546: Property, indexer, or event 'FSharpOption<int>.IsSome' is
        // not supported by the language; try directly calling accessor method
        // 'FSharpOption<int>.get_IsSome(FSharpOption<int>)'.
        // Console.WriteLine(some.IsSome);

        // Reading 'Value' on None throws NullReferenceException at run time,
        // because None is a null reference and 'Value' is an instance property.
        try
        {
            Out.Line("none.Value", none!.Value);
        }
        catch (NullReferenceException ex)
        {
            Out.Line("none.Value throws", ex.GetType().Name);
        }

        // Construct: the static 'Some' method, the 'None' property, or the
        // implicit conversion from T.
        var created = FSharpOption<int>.Some(5);
        FSharpOption<int>? empty = FSharpOption<int>.None;
        FSharpOption<int>? implicitConversion = 6;
        Out.Line("created", created?.Value);
        Out.Line("empty == null", empty == null);
        Out.Line("implicit", implicitConversion?.Value);

        // A combinator from the module needs an FSharpFunc value, and the
        // result is nullable too.
        var mapped = OptionModule.Map(FSharpFunc<int, string>.FromConverter(x => x.ToString()), some);
        Out.Line("OptionModule.Map", mapped?.Value);

        // ValueOption: a struct. Instance properties exist.
        var valueSome = Options.tryParseIntValue("7");
        var valueNone = Options.tryParseIntValue("x");
        Out.Line("ValueOption some", valueSome.IsValueSome ? valueSome.Value.ToString() : "none");
        Out.Line("ValueOption none", valueNone.IsValueSome ? valueNone.Value.ToString() : "none");
        Out.Line("ValueOption is a value type", typeof(FSharpValueOption<int>).IsValueType);

        // Result: a struct with IsOk, IsError, ResultValue, ErrorValue.
        var ok = Options.validateAge(36);
        var error = Options.validateAge(-1);
        if (ok.IsOk)
        {
            Out.Line("Result ok", ok.ResultValue);
        }

        if (error.IsError)
        {
            Out.Line("Result error", error.ErrorValue);
        }

        // Reading the wrong field gives the default value. It does not throw.
        // For a reference-type payload this hands out a null that the compiler
        // cannot see.
        Out.Line("Result ok.ErrorValue (wrong field)", ok.ErrorValue is null ? "null" : ok.ErrorValue);
        Out.Line("Result error.ResultValue (wrong field)", error.ResultValue);

        // Construct.
        var made = FSharpResult<int, string>.NewOk(1);
        var failed = FSharpResult<int, string>.NewError("bad");
        Out.Line("NewOk.IsOk", made.IsOk);
        Out.Line("NewError.IsError", failed.IsError);

        // Choice: nested case classes, the same shape as a user-defined union.
        var choice = Options.classify("42");
        switch (choice)
        {
            case FSharpChoice<int, string, bool>.Choice1Of3 c:
                Out.Line("Choice1Of3", c.Item);
                break;
            case FSharpChoice<int, string, bool>.Choice2Of3 c:
                Out.Line("Choice2Of3", c.Item);
                break;
            case FSharpChoice<int, string, bool>.Choice3Of3 c:
                Out.Line("Choice3Of3", c.Item);
                break;
        }
    }
}
