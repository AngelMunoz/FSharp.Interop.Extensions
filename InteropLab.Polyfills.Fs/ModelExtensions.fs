namespace InteropLab.Polyfills.Fs

open System
open System.Runtime.CompilerServices
open InteropLab.Fs

/// <summary>
/// Helpers for the types of the library that a generic extension cannot cover:
/// copy helpers for records, 'Match' for unions, and a new name for a field
/// that has a G# reserved word.
/// </summary>
[<Extension; Sealed; AbstractClass>]
type ModelExtensions =

    /// <summary>A copy of the record with a new age. F# can use the 'with' syntax here.</summary>
    [<Extension>]
    static member WithAge(person: Person, age: int) : Person =
        { person with Age = age }

    [<Extension>]
    static member WithName(person: Person, name: string) : Person =
        { person with Name = name }

    [<Extension>]
    static member Match(shape: Shape, circle: Func<float, 'TResult>, rectangle: Func<float, float, 'TResult>, point: Func<'TResult>) : 'TResult =
        match shape with
        | Circle r -> circle.Invoke r
        | Rectangle(w, h) -> rectangle.Invoke(w, h)
        | Point -> point.Invoke()

    [<Extension>]
    static member Match(shape: SShape, circle: Func<float, 'TResult>, point: Func<'TResult>) : 'TResult =
        match shape with
        | SCircle r -> circle.Invoke r
        | SPoint -> point.Invoke()

    /// <summary>'Widget.map' has a name that is a reserved word in G#.</summary>
    [<Extension>]
    static member GetMap(widget: Widget) : string =
        widget.map
