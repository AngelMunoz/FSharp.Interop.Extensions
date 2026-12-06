namespace InteropLab.Fs

/// <summary>
/// Nullness. With &lt;Nullable&gt;enable&lt;/Nullable&gt;, F# treats a reference type as
/// non-null and emits that fact into metadata. 'T | null' compiles to a nullable
/// annotation (C#: 'string?').
/// </summary>
module Nullability =
    open System

    /// Takes and returns a non-null string. C# sees 'string'.
    let upper (text: string) : string = text.ToUpperInvariant()

    /// <summary>
    /// Takes and returns a string that can be null. C# sees 'string?'.
    /// Note: 'isNull' in an 'if' does not remove the null state (FS3261).
    /// Only pattern matching removes it.
    /// </summary>
    let trimOrNull (text: string | null) : string | null =
        match text with
        | null -> null
        | nonNull -> nonNull.Trim()

    /// Takes a non-null record. C# gets a warning when it passes null.
    let nameOf (person: Person) : string = person.Name

    /// Returns a record that can be null.
    let findPersonByName (name: string) : Person | null =
        match Collections.people |> List.tryFind (fun person -> person.Name = name) with
        | Some person -> person
        | None -> null

    /// A nullable array of non-null elements.
    let joinParts (parts: string array | null) : string =
        match parts with
        | null -> String.Empty
        | nonNull -> String.Join(",", nonNull)

    /// <summary>
    /// Generic nullable for reference types. In source, 'T | null' needs the
    /// constraints 'not null' and 'not struct'.
    /// </summary>
    let firstOrNull<'T when 'T: not null and 'T: not struct> (items: 'T array) : 'T | null =
        if items.Length = 0 then null else items[0]

    /// <summary>
    /// Unconstrained generic nullable. 'Unchecked.withNull' is the only way to
    /// get 'T | null' on an unconstrained 'T. This is the shape of C# 'T?'.
    /// </summary>
    let firstOrDefault<'T> (items: 'T array) =
        if items.Length = 0 then
            Unchecked.withNull (Unchecked.defaultof<'T>)
        else
            Unchecked.withNull items[0]

    /// Consumes a nullable annotation from the base class library.
    /// Metadata annotates 'Console.ReadLine' as 'string?', so F# reads it as 'string | null'.
    let readLineOrEmpty () : string =
        match Console.ReadLine() with
        | null -> String.Empty
        | line -> line
