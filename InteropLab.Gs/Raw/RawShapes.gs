// file: Raw/RawShapes.gs
// Records, unions, enums, anonymous records, and a class with events.
package InteropLab.Gs

import System
import InteropLab.Fs
import Microsoft.FSharp.Core

func RawShapes() {
    Section("Shapes (raw)")

    // Record: a sealed class with a positional constructor and get-only
    // properties.
    let ada = Person("Ada", 36)
    Console.WriteLine("record: ${ada.Name} (${ada.Age})")

    // '==' is reference equality on F# records. Use Equals for structural equality.
    Console.WriteLine("Equals (structural): ${Person("Ada", 36).Equals(ada)}")
    Console.WriteLine("== (reference equality): ${Person("Ada", 36) == ada}")

    // Mutation: setters do not exist.
    // FAILS with GS0127: Variable 'Age' is read-only and cannot be assigned to.
    // ada.Age = 37

    // 'with' needs a G# data class or data struct.
    // FAILS with GS0161: copy/with requires a data class or data struct receiver, but got 'InteropLab.Fs.Person'.
    // let older = ada with { Age = 37 }

    // The raw way: call the constructor again.
    let older = Person(ada.Name, 37)
    Console.WriteLine("copy by constructor: ${older.Name} (${older.Age})")

    // A record with a nullable field. The type is 'Person?'.
    let account = Account("X1", ada)
    Console.WriteLine("Account.Owner is nil: ${account.Owner == nil}")
    if let owner = account.Owner {
        Console.WriteLine("Account.Owner in if let: ${owner.Name}")
    }

    // Reference union: nested case types work with 'is' and smart casts.
    Console.WriteLine("circle: ${Describe(Shape.NewCircle(2.0))}")
    Console.WriteLine("rectangle: ${Describe(Shape.NewRectangle(3.0, 4.0))}")
    Console.WriteLine("point: ${Describe(Shape.Point)}")

    let circle = Shape.NewCircle(2.0)
    if circle is Shape.Circle {
        Console.WriteLine("circle.radius: ${circle.radius}")
    }

    // The Tag and Is* properties are instance members here.
    Console.WriteLine("circle.Tag: ${circle.Tag}")
    Console.WriteLine("circle.IsCircle: ${circle.IsCircle}")

    // Struct union: no nested case types, so no type pattern. Use the Is* properties.
    let s = SShape.NewSCircle(3.0)
    Console.WriteLine("struct union: ${s.IsSCircle ? "circle r=${s.radius}" : "point"}")

    // Reading the field of a different case gives the default value.
    Console.WriteLine("SPoint.radius (wrong field): ${SShape.SPoint.radius}")

    // Struct record.
    let sp = StructPoint(3.0, 4.0)
    Console.WriteLine("StructPoint.Length: ${sp.Length}")

    // enum: the same in every .NET language.
    Console.WriteLine("Color.Green: ${Color.Green} = ${int32(Color.Green)}")

    // Anonymous record: G# cannot write the name of the compiled type.
    // 'let' type inference is the only way to hold the value.
    let coordinates = Model.coordinates(1.0, 2.0)
    Console.WriteLine("anonymous record: ${coordinates.X}, ${coordinates.Y}")
    Console.WriteLine("anonymous record type name: ${coordinates.GetType().Name}")

    // Generic record.
    let box = Model.wrap(3)
    Console.WriteLine("Box[int32]: ${Model.unwrap(box)}")

    // A record whose field names are G# reserved words. The lexer stops at the
    // keyword, so the member is not readable.
    // FAILS with GS0005: Unexpected token <MapKeyword>, expected <IdentifierToken>.
    // (select gives <SelectKeyword>, go gives <GoKeyword>)
    // let w = Widget(1, "m", true, 2)
    // Console.WriteLine(w.map)
    // The raw way: reflection.
    let widget = Widget(1, "m", true, 2)
    Console.WriteLine("Widget.id: ${widget.id}")
    Console.WriteLine("Widget.map through reflection: ${widget.GetType().GetProperty("map")!!.GetValue(widget)}")

    // Class: constructor, members, and events.
    let counter = Counter(10)
    counter.Increment()
    Console.WriteLine("Counter.Value: ${counter.Value}")

    // A curried member is also one method with two parameters.
    Console.WriteLine("AddCurried: ${counter.AddCurried(5, 2)}")

    // An optional F# argument is a parameter of type FSharpOption<T>?.
    // It has no default value, so it is required in G#.
    // FAILS with GS0159: Cannot find function IncrementBy.
    // counter.IncrementBy()
    counter.IncrementBy(nil)
    counter.IncrementBy(3)
    Console.WriteLine("IncrementBy: ${counter.Value}")

    // A CLIEvent is a standard .NET event. Its delegate type is FSharpHandler<T>.
    counter.Changed += func (sender object, value int32) {
        Console.WriteLine("Changed event: ${value}")
    }
    counter.Increment()

    // An event without CLIEvent is an IEvent<,> property. It has no 'Add'.
    // FAILS with GS0159: Cannot find function Add.
    // counter.RawChanged.Add(v -> Console.WriteLine(v))
    // The raw way: IObserver<T>, because IEvent<,> is IObservable<T>.
    let observer = object : IObserver[int32] {
        func OnNext(value int32) {
            Console.WriteLine("RawChanged via IObserver: ${value}")
        }
        func OnError(error Exception) {
            throw error
        }
        func OnCompleted() {
        }
    }
    counter.RawChanged.Subscribe(observer)
    counter.Increment()
}
