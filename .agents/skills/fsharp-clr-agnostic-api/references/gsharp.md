# G# for the author of an F# library

The facts here come from InteropLab with `Gsharp.NET.Sdk` 0.6.46, and from the G# specification
(<https://davidobando.github.io/gsharp/docs/ref/spec>). The lists of words are from the
specification. The words that follow "verified" were compiled in the lab or in a probe.

## Reserved words

A public member with one of these names stops the G# lexer at the call. The diagnostic is GS0005,
and the caller has no way around it.

```text
as async await break case catch chan class const continue default defer do else enum fallthrough
false finally for func go goto guard if import interface internal is let lock map nil open
operator override package private protected public range rethrow return scope sealed select
sequence struct suspend switch throw true try using var while yield
```

Verified in the lab: `map`, `select`, `go`. Verified in a probe: `range`, `guard`, `sequence`.

What to do in F#:

- Keep the F# name, and give the member a PascalCase compiled name. A reserved word is reserved
  in lower-case only: `[<CompiledName("Select")>] let select ...` gives G# `Names.Select`.
  Verified in a probe with `Select` and `Map`.
- Else rename the member, when the API is new.
- For an API that exists, add a second member with a readable name. The lab has `GetMap` for
  `map`.
- Keep F# property accessors as they are. They compile to `get_Name` and `set_Name`, which are safe.

## Contextual words

These keep their status as identifiers except in specific grammar contexts. They are safe as
names of imported members in the cases that were verified.

```text
add base checked convenience data deinit delegate event explicit fixed get implicit in init
inline make nameof not notnull object or out params partial prop raise ref remove scoped set
shared sizeof stackalloc this type typeof unchecked unmanaged unsafe when with
```

Verified in a probe: `add`, `remove`, `with`, `base`. The specification also says that `record`
gives a migration diagnostic (GS0307). The lab did not test an imported member with that name.

## What G# can call

| F# or C# form                                                | In G#                                                                                                                                                                                                                                                        |
| ------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Module function, static member, constructor                  | A normal call.                                                                                                                                                                                                                                               |
| `?x: 'T` with `[<Optional>]`                                 | `m()`, `m(value)`, `m(nil)`, and `m(x: value)`. See Optional arguments below.                                                                                                                                                                                |
| A plain parameter with `[<Optional; DefaultParameterValue>]` | Good with no arguments, with all arguments, or with named arguments. A call that omits only the trailing arguments is GS0159.                                                                                                                                |
| Overloads                                                    | Good. The probe called `With("Alan")` and `With(37)`. A lambda needs its parameter type when the overloads share a name: `MapPrice((x int32) -> x * 2, 10)`. There, `x -> x * 2` is GS0159 with GS0304. One method of that name takes a lambda with no type. |
| Record                                                       | Read-only. Assignment is GS0127. `with` is GS0161.                                                                                                                                                                                                           |
| Reference union                                              | `if shape is Shape.Circle { ... shape.Radius ... }`. The `is` gives a smart cast.                                                                                                                                                                            |
| Struct union                                                 | The `Is*` properties and the fields.                                                                                                                                                                                                                         |
| Extension method with `[Extension]`                          | Called like an instance method, when the namespace is imported.                                                                                                                                                                                              |
| `IEvent` with `[<CLIEvent>]`                                 | `+=` and `-=`.                                                                                                                                                                                                                                               |
| `Task<'T>`                                                   | `await`.                                                                                                                                                                                                                                                     |
| `option`, `voption`                                          | `FSharpOption[T]?` and `FSharpValueOption[T]`. `None` is `nil`. A plain value goes where an option is expected: `op_Implicit` in FSharp.Core 10 (available since FSharp.Core 9) makes a `Some`. `FSharpOption[string].Some(nil)` is GS0155.                  |

## Optional arguments in G#

Each line was compiled in a probe with `Gsharp.NET.Sdk` 0.6.46. An F# method recorded what it
received.

| In F#                                                                         | `m()`                         | `m(value)`   | `m(nil)` |
| ----------------------------------------------------------------------------- | ----------------------------- | ------------ | -------- |
| `[<Optional>] ?x: 'T`                                                         | `None`                        | `Some value` | `None`   |
| `[<Optional; DefaultParameterValue(null)>] ?x: 'T`                            | `None`                        | `Some value` | `None`   |
| `[<Optional>] x: string \| null`                                              | **`""`**, not `null`          | the value    | `null`   |
| `[<Optional; DefaultParameterValue(null: string \| null)>] x: string \| null` | `null`                        | the value    | `null`   |
| `[<Optional>] x: 'T when 'T: not struct` (a class)                            | `null`                        | the value    | `null`   |
| `[<Optional>] x: int`                                                         | **`InvalidProgramException`** | the value    | GS0159   |
| `[<Optional>] x: Nullable<int>`                                               | **`InvalidProgramException`** | the value    | no value |
| `[<Optional; DefaultParameterValue(new Nullable<int>())>] x: Nullable<int>`   | no value                      | the value    | no value |

- **`InvalidProgramException`** comes when the method with the call is JIT-compiled. The build
  gave no diagnostic.
- **A `?` argument needs no default value in G#.** A plain argument that is a `string` or a value
  type needs one.
- **`nil` goes into a `T?` parameter.** For a `string | null` parameter, `m(nil)` gives `null`.

## What G# cannot call

| Form                                                            | Diagnostic           | The fix in F#                                                                                      |
| --------------------------------------------------------------- | -------------------- | -------------------------------------------------------------------------------------------------- |
| `FuncConvert.FromFunc`                                          | GS0154               | A delegate overload of the function. Else `FSharpFunc[T, U].FromConverter(...)` at the call.       |
| `await` on `Async<'T>` (`FSharpAsync[T]`)                       | GS0133               | Return `Task<'T>`. Else `AsTask()` at the call. An extension `GetAwaiter` does not help: verified. |
| Extension property, static extension member (C# 14)             | GS0158, GS0159       | Author the member in F# as an extension method.                                                    |
| `Add` on an `IEvent` with no attribute                          | GS0159               | `[<CLIEvent>]`.                                                                                    |
| Explicit interface member called on the class (`raw.Dispose()`) | GS0577               | Add a public forwarding member on the class and delegate the interface member to it.               |
| A lambda for a function-typed parameter                         | GS0159, GS0304       | A delegate overload of the function.                                                               |
| A partial application of a method                               | GS0159               | A member for the one-argument form.                                                                |
| An extension class without `Sealed` and `AbstractClass`         | GS0159 for each call | `[<Sealed; AbstractClass; Extension>]` on the type.                                                |
| Two extension methods with one signature in scope               | GS0160               | One set of extension methods per application.                                                      |

## Nil and null

G# has `nil`, and no `null` literal.

- **G# gives no diagnostic for a `nil` argument of an imported method.** The run-time result is a
  `NullReferenceException`, or a null in the data. Validate each argument in F# when G# code
  calls the library.
- **A value with no null state is a platform type (`T!`).** G# checks for nil when a
  platform-typed value becomes a receiver or goes into a non-nil variable. The check throws
  `NullReferenceException` with a message of G#. FSharp.Core writes no null state, so
  `FSharpOption[T].None` throws as a receiver.
- **Give `None` the type `FSharpOption[T]?`.** That type has a null state, so G# uses `if let`,
  `?.`, or `!!` on it, with no run-time check.
- **`?.` does not call an extension method for a `None` receiver.** The result is `nil`.
- **A `T?` value needs a check before use.** `if let x = value { ... }`, `value?.Member`, or
  `value!!.Member`. A `T?` value into a non-nil variable is GS0155. A member access on a `T?`
  value is GS0158.

## Syntax for a consumer

```text
let x Func[int32, int32] = a -> a * 2              // a lambda with one parameter
Calculator.MapPrice((a int32) -> a * 2, 10)      // the type is needed when overloads share a name
let add Func[int32, int32, int32] = (a, b) -> a + b
var value = 0
let ok = option.TryGetValue(out value)
let items = []int32{7, 8, 9}                       // a slice
let table = Dictionary[string, int32]{"a": 1}
let text = "value: ${value}"                       // interpolation
```

`await` is not allowed in `Main`: GS0574. Put the body in an `async func`, and call it with
`.Result`:

```text
async func Run() int32 {
    let total = await Asyncs.addAsync(3, 4).AsTask()
    return total
}

func Main() {
    Environment.Exit(Run().Result)
}
```
