using InteropLab.Fs;
using Microsoft.FSharp.Collections;
using InteropLab.Polyfills.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Eased;

/// <summary>
/// The same tasks as the raw sections, with the polyfill authored in F#.
/// The calls are the same as in 'WithCSharpPolyfills.cs'. Only the namespace differs.
/// </summary>
internal static class WithFSharpPolyfills
{
    public static async Task RunAsync()
    {
        Out.Section("Eased with the F# polyfill");

        // option: no static accessor, no null check before 'Value'.
        var some = Options.tryParseInt("42");
        var none = Options.tryParseInt("x");
        Out.Line("IsSome", some.IsSome());
        Out.Line("IsNone", none.IsNone());
        Out.Line("GetValueOrDefault", none.GetValueOrDefault(-1));
        Out.Line("Match", none.Match(x => x.ToString(), () => "none"));
        Out.Line("Map", some.Map(x => x * 2)?.Value);
        Out.Line("Bind", some.Bind(x => Options.validateAge(x).ToOption())?.Value);
        Out.Line("ToEnumerable", string.Join(",", none.ToEnumerable()));
        Out.Line("ToNullable.HasValue", some.ToNullable().HasValue);
        Out.Line("OfNullable", OptionExtensions.OfNullable((int?)7)?.Value);
        Out.Line("OfObj", OptionExtensions.OfObj<string>(null)?.IsSome() ?? false);
        Out.Line("None helper is null", OptionExtensions.None<int>() is null);
        Out.Line("ToObj is null", Options.findPerson("Nobody").ToObj() is null);
        Out.Line("LINQ over an option", some.ToEnumerable().Select(x => x + 1).Sum());

        // ValueOption and Result.
        Out.Line("ValueOption Match", Options.tryParseIntValue("x").Match(x => x.ToString(), () => "none"));
        var ok = Options.validateAge(36);
        var error = Options.validateAge(-1);
        Out.Line("Result Match", ok.Match(value => $"ok {value}", message => $"error {message}"));
        Out.Line("Result Match (error)", error.Match(value => $"ok {value}", message => $"error {message}"));
        Out.Line("Result Map keeps the error", error.Map(x => x * 2).IsError);
        Out.Line("Result MapError", error.MapError(message => message.ToUpperInvariant()).ErrorValue);
        Out.Line("Result Unwrap", ok.Unwrap());

        try
        {
            error.Unwrap();
        }
        catch (InvalidOperationException ex)
        {
            Out.Line("Result Unwrap (error)", ex.Message);
        }

        Out.Line("Choice Match", Options.classify("42").Match(v => $"int {v}", s => $"text '{s}'", b => $"bool {b}"));

        // Functions: a delegate converts with ToFSharpFunc. Invoke calls a
        // curried function with plain arguments. Apply does partial application.
        Func<int, int> doubleIt = x => x * 2;
        Out.Line("apply", Functions.apply(doubleIt.ToFSharpFunc(), 21));

        Func<int, int, int> multiply = (x, y) => x * y;
        var multiplyCurried = multiply.ToFSharpFunc();
        Out.Line("apply2", Functions.apply2(multiplyCurried, 6, 7));
        Out.Line("Invoke with 2 arguments", multiplyCurried.Invoke(6, 7));

        var add = ((Func<int, int, int>)((x, y) => x + y)).ToFSharpFunc();
        var add5 = add.Apply(5);
        Out.Line("partial application add5(3)", add5.Invoke(3));

        Func<int> thunk = () => 21;
        Out.Line("force", Functions.force(thunk.ToFSharpFunc()));

        Action say = () => Out.Line("runTwice", "side effect");
        Functions.runTwice(say.ToFSharpFunc());

        // A function that returns a function: ToFunc2 gives a delegate with two parameters.
        // The first parameter of that delegate is a function. A polyfill converts
        // one level only: that argument still needs ToFSharpFunc.
        Func<int, string> toString = x => x.ToString();
        var mapOption = Functions.mapOptionValue.ToFunc2();
        Out.Line("mapOptionValue as Func", mapOption(toString.ToFSharpFunc(), some)?.Value);

        // Collections: builders from .NET sequences.
        var built = new[] { 7, 8, 9 }.ToFSharpList();
        Out.Line("ToFSharpList", string.Join(" ", built));
        Out.Line("Cons", string.Join(" ", built.Cons(6)));
        Out.Line("Count", built.AsReadOnlyCollection().Count);

        var table = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }.ToFSharpMap();
        Out.Line("ToFSharpMap", table["a"]);
        var set = new[] { 3, 1, 2 }.ToFSharpSet();
        Out.Line("ToFSharpSet", string.Join(" ", set));

        // Records, unions, and events.
        var ada = new Person("Ada", 36);
        Out.Line("WithAge", $"{ada.WithAge(37).Name} ({ada.WithAge(37).Age})");
        Out.Line("Shape Match", Shape.NewRectangle(3.0, 4.0).Match(r => $"circle {r}", (w, h) => $"rect {w}x{h}", () => "point"));
        Out.Line("SShape Match", SShape.NewSCircle(3.0).Match(r => $"circle {r}", () => "point"));
        Out.Line("Widget.map through GetMap", new Widget(1, "m", true, 2).GetMap());

        var counter = new Counter(10);
        using (counter.RawChanged.Subscribe(value => Out.Line("RawChanged", value)))
        {
            counter.Increment();
        }

        // Async: await works through AsTask.
        Out.Line("await AsTask", await Asyncs.addAsync(3, 4).AsTask());
    }
}
