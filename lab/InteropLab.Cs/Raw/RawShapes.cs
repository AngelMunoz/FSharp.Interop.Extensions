using InteropLab.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Raw;

/// <summary>
/// Records, unions, enums, anonymous records, and a class with events.
/// </summary>
internal static class RawShapes
{
    public static void Run()
    {
        Out.Section("Shapes (raw)");

        // Record: a sealed class with a positional constructor and get-only
        // properties.
        var ada = new Person("Ada", 36);
        Out.Line("record", $"{ada.Name} ({ada.Age})");

        // Structural equality comes through Equals and the == operator is
        // reference equality. The record type has no operator '=='.
        Out.Line("Equals (structural)", new Person("Ada", 36).Equals(ada));
        Out.Line("== (reference equality)", new Person("Ada", 36) == ada);

        // Mutation: 'with' works only on C# records. Setters do not exist.
        // FAILS with CS0200: Property or indexer 'Person.Age' cannot be assigned to -- it is read only.
        // ada.Age = 37;
        // The raw way: call the constructor again.
        var older = new Person(ada.Name, 37);
        Out.Line("copy by constructor", $"{older.Name} ({older.Age})");

        // A record with a nullable field. The annotation is 'Person?' in C#.
        var account = new Account("X1", ada);

        // FAILS with CS8600: Converting null literal or possible null value to non-nullable type.
        // Person owner = account.Owner;
        Out.Line("Account.Owner is nullable", account.Owner is null);

        // Reference union: nested case types work with type patterns.
        Shape circle = Shape.NewCircle(2.0);
        Shape rectangle = Shape.NewRectangle(3.0, 4.0);
        Shape point = Shape.Point;
        Out.Line("circle", Describe(circle));
        Out.Line("rectangle", Describe(rectangle));
        Out.Line("point", Describe(point));

        // The case fields have the F# field names: lower case.
        if (circle is Shape.Circle c)
        {
            Out.Line("circle.radius", c.radius);
        }

        // The Tag and Is* properties are instance members here.
        Out.Line("circle.Tag", circle.Tag);
        Out.Line("circle.IsCircle", circle.IsCircle);
        Out.Line("(int)Shape.Tags.Rectangle", (int)Shape.Tags.Rectangle);

        // Struct union: no nested case types, so no type pattern. Use the Is* properties.
        SShape s = SShape.NewSCircle(3.0);
        Out.Line("struct union", s.IsSCircle ? $"circle r={s.radius}" : "point");

        // Reading the field of a different case gives the default value.
        SShape sPoint = SShape.SPoint;
        Out.Line("SPoint.radius (wrong field)", sPoint.radius);

        // enum: the same in every .NET language.
        Out.Line("Color.Green", $"{Color.Green} = {(int)Color.Green}");

        // Anonymous record: C# cannot write the name of the compiled type.
        // 'var' and type inference are the only way to hold the value.
        var coordinates = Model.coordinates(1.0, 2.0);
        Out.Line("anonymous record", $"{coordinates.X}, {coordinates.Y}");
        Out.Line("anonymous record type name", coordinates.GetType().Name);
        // It cannot be a parameter, a field, or a return type, because the name
        // contains '<' and '>'.

        // Generic record.
        var box = Model.wrap(3);
        Out.Line("Box<int>", Model.unwrap(box));

        // Class: constructor, members, and events.
        var counter = new Counter(10);
        counter.Increment();
        Out.Line("Counter.Value", counter.Value);

        // A curried member is also one method with two parameters.
        Out.Line("AddCurried", counter.AddCurried(5, 2));

        // An optional F# argument is a parameter of type FSharpOption<T>?.
        // The parameter has no default value, so it is required in C#.
        // FAILS with CS7036: There is no argument given that corresponds to the
        // required parameter 'amount' of 'Counter.IncrementBy(FSharpOption<int>?)'.
        // counter.IncrementBy();
        counter.IncrementBy(null);
        counter.IncrementBy(3);
        Out.Line("IncrementBy", counter.Value);

        // A CLIEvent is a standard .NET event. Its delegate type is FSharpHandler<T>.
        counter.Changed += (sender, value) => Out.Line("Changed event", $"{sender} -> {value}");
        counter.Increment();

        // An event without CLIEvent is an IEvent<,> property: IObservable<T>.
        // It has no 'Add' method in C#.
        // FAILS with CS1061: 'IEvent<FSharpHandler<int>, int>' does not contain a definition for 'Add'.
        // counter.RawChanged.Add(v => Out.Line("RawChanged", v));
        // The raw way: an IObserver<T>.
        using var subscription = counter.RawChanged.Subscribe(new ActionObserver<int>(v => Out.Line("RawChanged via IObserver", v)));
        counter.Increment();
    }

    private static string Describe(Shape shape) => shape switch
    {
        Shape.Circle c => $"circle r={c.radius}",
        Shape.Rectangle r => $"rectangle {r.width}x{r.height}",
        _ when shape.IsPoint => "point",
        _ => $"unknown tag {shape.Tag}",
    };

    private sealed class ActionObserver<T>(Action<T> action) : IObserver<T>
    {
        public void OnNext(T value) => action(value);
        public void OnError(Exception error) => throw error;
        public void OnCompleted() { }
    }
}
