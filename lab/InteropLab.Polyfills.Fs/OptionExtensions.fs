namespace InteropLab.Polyfills.Fs

open System
open System.Collections.Generic
open System.Runtime.CompilerServices

/// <summary>
/// Extension methods for the F# option type, for C# and G# consumers.
/// F# needs the attributes 'Extension', 'Sealed', and 'AbstractClass' on the type,
/// and 'Extension' on each member. Without 'Sealed' and 'AbstractClass', the type is
/// not a static class, and G# does not see the extension methods. C# accepts both forms.
/// The type is 'option' here. The compiled name 'FSharpOption' does not exist
/// in F# source.
/// </summary>
[<Extension; Sealed; AbstractClass>]
type OptionExtensions =

    [<Extension>]
    static member IsSome(option: 'T option) : bool =
        Option.isSome option

    [<Extension>]
    static member IsNone(option: 'T option) : bool =
        Option.isNone option

    /// <summary>The value, or 'default' for 'None'.</summary>
    [<Extension>]
    static member GetValueOrDefault(option: 'T option) =
        Unchecked.withNull (Option.defaultValue Unchecked.defaultof<'T> option)

    /// <summary>The value, or the given fallback for 'None'.</summary>
    [<Extension>]
    static member GetValueOrDefault(option: 'T option, fallback: 'T) : 'T =
        Option.defaultValue fallback option

    [<Extension>]
    static member Where(option: 'T option, predicate: Func<'T, bool>) : 'T option =
        Option.filter predicate.Invoke option

    [<Extension>]
    static member Map(option: 'T option, map: Func<'T, 'TResult>) : 'TResult option =
        Option.map map.Invoke option

    [<Extension>]
    static member Bind(option: 'T option, bind: Func<'T, 'TResult option>) : 'TResult option =
        Option.bind bind.Invoke option

    /// <summary>Removes the option in one call. No null check and no 'Value' are necessary.</summary>
    [<Extension>]
    static member Match(option: 'T option, some: Func<'T, 'TResult>, none: Func<'TResult>) : 'TResult =
        match option with
        | Some value -> some.Invoke value
        | None -> none.Invoke()

    [<Extension>]
    static member Iterate(option: 'T option, action: Action<'T>) : unit =
        Option.iter action.Invoke option

    /// <summary>Zero or one elements. This lets LINQ and 'foreach' handle 'None'.</summary>
    [<Extension>]
    static member ToEnumerable(option: 'T option) : IEnumerable<'T> =
        Option.toArray option :> IEnumerable<'T>

    [<Extension>]
    static member ToNullable(option: 'T option) : Nullable<'T> =
        Option.toNullable option

    // These two are plain static methods. They have no 'Extension' attribute,
    // the same as in the C# version.
    static member OfNullable(value: Nullable<'T>) : 'T option =
        Option.ofNullable value

    static member OfObj<'T when 'T: not null and 'T: not struct>(value: 'T | null) : 'T option =
        match value with
        | null -> None
        | nonNull -> Some nonNull

    /// <summary>
    /// A 'None' with the nullable type. 'FSharpOption&lt;'T&gt;.None' is a value of
    /// FSharp.Core, which has no nullable annotations. In G# that value has a
    /// platform type. G# checks for nil when the value is a receiver or goes
    /// into a non-null variable (see 'RawOptions' in the G# consumer).
    /// </summary>
    static member None<'T>() : 'T option = Option<'T>.None

    [<Extension>]
    static member ToObj<'T when 'T: not null and 'T: not struct>(option: 'T option) : 'T | null =
        match option with
        | Some value -> value
        | None -> null

    [<Extension>]
    static member ToValueOption(option: 'T option) : 'T voption =
        Option.toValueOption option

/// <summary>Extension methods for the F# ValueOption type. In F# source the type is 'voption'.</summary>
[<Extension; Sealed; AbstractClass>]
type ValueOptionExtensions =

    [<Extension>]
    static member IsSome(option: 'T voption) : bool =
        match option with
        | ValueSome _ -> true
        | ValueNone -> false

    [<Extension>]
    static member IsNone(option: 'T voption) : bool =
        match option with
        | ValueSome _ -> false
        | ValueNone -> true

    [<Extension>]
    static member GetValueOrDefault(option: 'T voption) : 'T =
        match option with
        | ValueSome value -> value
        | ValueNone -> Unchecked.defaultof<'T>

    [<Extension>]
    static member Map(option: 'T voption, map: Func<'T, 'TResult>) : 'TResult voption =
        ValueOption.map map.Invoke option

    [<Extension>]
    static member Match(option: 'T voption, some: Func<'T, 'TResult>, none: Func<'TResult>) : 'TResult =
        match option with
        | ValueSome value -> some.Invoke value
        | ValueNone -> none.Invoke()

    [<Extension>]
    static member ToOption(option: 'T voption) : 'T option =
        match option with
        | ValueSome value -> Some value
        | ValueNone -> None

    [<Extension>]
    static member ToNullable(option: 'T voption) : Nullable<'T> =
        ValueOption.toNullable option
