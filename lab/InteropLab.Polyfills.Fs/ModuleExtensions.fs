namespace InteropLab.Polyfills.Fs

open System.Runtime.CompilerServices

/// <summary>
/// The third form of an F# polyfill: an extension MODULE with 'let' functions.
/// This is the shortest form in F#. The module needs the 'Extension' attribute,
/// and each function needs it too. 'CompiledName' gives the .NET style of names.
/// Limits: a module cannot have two functions with the same name, so there are
/// no overloads. The class form ('OptionExtensions' and the other files) is
/// necessary for overloads.
/// C# and G# call these functions like the methods of the class form.
/// </summary>
[<Extension>]
module ModuleExtensions =

    // An overload for ValueOption with the same name is not possible here.
    // FAILS with FS0037: Duplicate definition of value 'hasValue'.
    // [<Extension>]
    // let hasValue (option: 'T voption) : bool =
    //     match option with
    //     | ValueSome _ -> true
    //     | ValueNone -> false

    /// <summary>True for 'Some'.</summary>
    [<CompiledName("HasValue")>]
    [<Extension>]
    let hasValue (option: 'T option) : bool =
        match option with
        | Some _ -> true
        | None -> false

    /// <summary>Prepends one element to a list. The two parameters are tupled.</summary>
    [<CompiledName("Prepend")>]
    [<Extension>]
    let prepend (tail: 'T list, head: 'T) : 'T list = head :: tail

    /// <summary>
    /// The same with curried parameters. The F# compiler makes two plain
    /// parameters of them, the same as for a module function.
    /// </summary>
    [<CompiledName("PrependCurried")>]
    [<Extension>]
    let prependCurried (tail: 'T list) (head: 'T) : 'T list = head :: tail
