namespace InteropLab.Fs

module Options =
    open System

    /// Returns 'Some' when the text is a valid integer.
    let tryParseInt (text: string) : int option =
        match Int32.TryParse text with
        | true, value -> Some value
        | false, _ -> None

    /// ValueOption: a struct option.
    let tryParseIntValue (text: string) : int voption =
        match Int32.TryParse text with
        | true, value -> ValueSome value
        | false, _ -> ValueNone

    /// A reference-type option. F# represents 'None' as a null reference here.
    let findPerson (name: string) : Person option =
        Collections.people |> List.tryFind (fun person -> person.Name = name)

    /// Curried combinators. C# and G# must pass FSharpFunc values.
    let mapOption (f: int -> string) (value: int option) : string option = Option.map f value

    let bindOption (f: int -> int option) (value: int option) : int option = Option.bind f value

    let defaultOption (fallback: int) (value: int option) : int = Option.defaultValue fallback value

    let toNullable (value: int option) : Nullable<int> = Option.toNullable value

    let validateAge (age: int) : Result<int, string> =
        if age < 0 then Error "age must not be negative" else Ok age

    let mapResult (f: int -> string) (value: Result<int, string>) : Result<string, string> =
        Result.map f value

    let defaultResult (fallback: int) (value: Result<int, string>) : int =
        match value with
        | Ok v -> v
        | Error _ -> fallback

    /// A three-case choice.
    let classify (text: string) : Choice<int, string, bool> =
        match Int32.TryParse text with
        | true, value -> Choice1Of3 value
        | false, _ when String.IsNullOrEmpty text -> Choice3Of3 true
        | false, _ -> Choice2Of3 text

    let mapVOption (f: int -> string) (value: int voption) : string voption = ValueOption.map f value
