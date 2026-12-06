namespace InteropLab.Fs

/// <summary>A unit of measure. Measures are erased in compiled code.</summary>
[<Measure>]
type kg

[<Measure>]
type m

[<Measure>]
type s

/// <summary>
/// An immutable record. Compiles to a sealed class with a positional constructor
/// and read-only properties. Other languages cannot use the F# copy-and-update
/// syntax ('with') on this type.
/// </summary>
type Person = { Name: string; Age: int }

/// <summary>A generic record.</summary>
type Box<'T> = { Value: 'T }

/// <summary>A record with a nullable field. C# sees 'Person? Owner'.</summary>
type Account =
    { Number: string; Owner: Person | null }

/// <summary>
/// A record whose field names are G# reserved words. The names are legal in
/// F# and in C#. This shows what a G# consumer can do with them.
/// </summary>
type Widget =
    {
        id: int
        map: string
        select: bool
        go: int
    }

/// <summary>A struct record. Compiles to a value type.</summary>
[<Struct>]
type StructPoint =
    {
        X: float
        Y: float
    }

    member this.Length = sqrt (this.X * this.X + this.Y * this.Y)

/// <summary>
/// A reference discriminated union. Compiles to an abstract class with one
/// nested class for each case that has fields.
/// </summary>
type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float
    | Point

    member this.Area =
        match this with
        | Circle r -> System.Math.PI * r * r
        | Rectangle(w, h) -> w * h
        | Point -> 0.0

/// <summary>A struct discriminated union. Compiles to a value type.</summary>
[<Struct>]
type SShape =
    | SCircle of radius: float
    | SPoint

/// <summary>An enum. The same type in all .NET languages.</summary>
type Color =
    | Red = 0
    | Green = 1
    | Blue = 2

/// <summary>An anonymous record.</summary>
type Coordinates = {| X: float; Y: float |}

/// <summary>A class that shows members of different shapes.</summary>
type Counter(start: int) =
    let mutable value = start
    let changed = Event<int>()

    [<CLIEvent>]
    member _.Changed = changed.Publish

    /// The same event without 'CLIEvent'. C# sees an F# 'IEvent' property.
    member _.RawChanged = changed.Publish

    member _.Value = value

    member _.Increment() =
        value <- value + 1
        changed.Trigger value

    /// An optional argument. C# sees a nullable parameter with a default value.
    member _.IncrementBy(?amount: int) =
        value <- value + defaultArg amount 1
        changed.Trigger value

    /// A curried member. The compiler emits a method with two parameters.
    member _.AddCurried (amount: int) (times: int) =
        value <- value + amount * times
        value

/// <summary>Factories for the generic record and the anonymous record.</summary>
module Model =
    let wrap (value: 'T) : Box<'T> = { Value = value }

    let unwrap (box: Box<'T>) : 'T = box.Value

    /// <summary>
    /// Returns an anonymous record. The compiled type name contains characters
    /// that C# and G# cannot write, so consumers must use type inference.
    /// </summary>
    let coordinates (x: float) (y: float) : Coordinates = {| X = x; Y = y |}
