/// <summary>
/// An F# consumer of C# nullable annotations. The C# methods are in
/// 'InteropLab.Polyfills.Cs.NullabilityShapes'.
/// This project treats each warning as an error. A clean build shows that each
/// line is null-safe. The lines that cause a warning are comments, and each
/// comment gives the diagnostic.
/// </summary>
module InteropLab.FsConsumer

open System
open InteropLab.Polyfills.Cs

let line (label: string) (value: obj) = printfn "   %s: %O" label value

/// 'isNull' in an 'if' does not remove the null state. A pattern match removes it.
let show (value: string | null) =
    match value with
    | null -> "(null)"
    | nonNull -> nonNull

[<EntryPoint>]
let main _ =
    printfn "F# consumer of C# nullable annotations"

    printfn "   1. A non-null C# parameter"
    line "NonNull(x)" (NullabilityShapes.NonNull("x"))
    // FAILS with FS3261: The type 'string' does not support 'null'.
    // NullabilityShapes.NonNull(null)

    printfn "   2. A nullable C# parameter"
    line "Nullable(null)" (show (NullabilityShapes.Nullable(null)))
    line "Nullable(x)" (show (NullabilityShapes.Nullable("x")))

    printfn "   3. A nullable C# return value is 'string | null' in F#"
    let trimmed = NullabilityShapes.Nullable(" x ")
    // FAILS with FS3261: Possible dereference of a null value when accessing member
    // 'Trim' on the nullable value 'trimmed' of type 'string | null'.
    // let bad = trimmed.Trim()
    // FAILS with the same FS3261. 'isNull' in an 'if' does not remove the null state.
    // let alsoBad = if isNull trimmed then "(null)" else trimmed.Trim()
    let afterMatch =
        match trimmed with
        | null -> "(null)"
        | nonNull -> nonNull.Trim()

    line "after a pattern match" afterMatch

    printfn "   4. A generic C# 'T?'"
    // An explicit annotation and an explicit type argument keep the null state.
    let fromGeneric: string | null = NullabilityShapes.Unconstrained<string>("x")
    let fromClass: string | null = NullabilityShapes.ClassConstrained<string>("x")
    let fromNotNull: string | null = NullabilityShapes.NotNullConstrained<string>("x")
    line "Unconstrained with an annotation" (show fromGeneric)
    line "ClassConstrained with an annotation" (show fromClass)
    line "NotNullConstrained with an annotation" (show fromNotNull)

    // Without the annotation, F# warns at the call, and then binds the value as
    // a non-null 'string'. A dereference later gives no warning. The null state
    // is lost after that one warning.
    // FAILS with FS3261: The types 'string' and 'string | null' do not have compatible nullability,
    // and FS3261: A non-nullable 'string' was expected but this expression is nullable.
    // let lost = NullabilityShapes.Unconstrained("x")

    // A pattern match on the call is also safe.
    let handled =
        match NullabilityShapes.Unconstrained("x") with
        | null -> "(null)"
        | nonNull -> nonNull.ToUpperInvariant()

    line "Unconstrained in a pattern match" handled
    // 'where T : struct' is System.Nullable<'T>.
    line "StructConstrained" (NullabilityShapes.StructConstrained(Nullable(7)))

    printfn "   5. Attributes"
    // F# does not read 'AllowNull' here. It gives the same warning as for a non-null parameter.
    // FAILS with FS3261: The type 'string' does not support 'null'.
    // NullabilityShapes.AcceptsNull(null)
    line "AcceptsNull with a value" (NullabilityShapes.AcceptsNull("x"))

    // F# does not read 'NotNullWhen' on an out parameter.
    let ok, found = NullabilityShapes.TryGet(true)
    // FAILS with FS3261: Possible dereference of a null value when accessing member
    // 'Length' on the nullable value 'found' of type 'string | null'.
    // let length = if ok then found.Length else 0
    let length =
        match found with
        | null -> 0
        | nonNull -> nonNull.Length

    line "TryGet(true) is ok" ok
    line "found.Length after a pattern match" length

    // F# 11 reads 'NotNullIfNotNull' on the return value. No warning here.
    line "PassThrough(x).Length" (NullabilityShapes.PassThrough("x").Length)

    0
