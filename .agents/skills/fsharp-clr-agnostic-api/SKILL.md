---
name: fsharp-clr-agnostic-api
description: How to add a CLR interop edge layer on top of idiomatic F# so C# and G# call it without friction, and how to prove it with consumer projects. Use whenever the user writes, reviews, or refactors any F# code that the wider .NET ecosystem will touch — a library, an app, a plugin, a framework integration, not only a published package — including any F# module, record, union, class, or public surface meant for other .NET languages (an edge module or namespace with tupled arguments, delegate parameters instead of F# function types, CompiledName, optional arguments (?x with the Optional attribute, which C# and G# can leave out), Match or copy helpers, CLI events, Task returns, collection builders, explicit interface forwarding, nullability with Nullable enable and T | null). Also use it when a C# or G# caller gets CS1660, CS1546, CS1061, CS7036, GS0005, GS0133, GS0159, or GS0577 on an F# API, when the user asks how to expose option, Result, list, Map, Set, or a union from F#, or whether the FSharp.Interop.Extensions package already has a helper — even if the user only says "make this F# API nicer from C#".
---

# Author F# APIs that C# and G# can call

This skill has exactly one audience: **you write F#** that the wider .NET ecosystem will
touch — a published library, an app, a plugin, a framework integration, any F# code with
callers outside F# — and you want that code to be comfortable to call from the rest of the
CLR. If instead you are *consuming* an F# package from outside F# (from C#, G#, VB, or
another language), you do not need this skill — install the package
`FSharp.Interop.Extensions` (`dotnet add package FSharp.Interop.Extensions`) and read its
README. And F# calling F# needs neither: keep your F#-idiomatic API for F# callers and do
not route them through the package or through the interop layer below.

Install this skill with:

```text
npx skills add AngelMunoz/FSharp.Interop.Extensions
```

Four ideas carry this skill.

1. **Write F# as you normally do. Interop is an extra edge layer on top.** Keep the core
   idiomatic. Add a thin layer beside it (for example `MyApp.Interop`) that translates for
   non-F# callers: tupled PascalCase members, delegates, `Task`, `Nullable`/`T | null`,
   `Match`/copy helpers. Do not reshape the core. The few exceptions are definition-site
   annotations the core type must carry itself (field casing, `[<CLIEvent>]`, builders,
   interface forwarding, `<Nullable>enable</Nullable>`).
2. **The F# source decides what non-F# callers see.** A package of extension methods, such as
   `FSharp.Interop.Extensions`, adds methods around a type. It cannot change a parameter, add an
   overload, or rename a member. Do that in the interop layer. C#, G#, and other non-F# languages
   are the consumers of this CLR surface; F# callers keep using your F#-idiomatic API directly,
   never the package and never the layer.
3. **A rule without a build is a guess.** Each rule here was compiled, in InteropLab or in a
   probe for this skill: `net10.0` with `FSharp.Core` 10.0.100 minimum, tested on .NET 11 SDK
   (F# 11.0, C# 14), .NET 10 SDK (F# 10.0), and G# `Gsharp.NET.Sdk` 0.6.46. The evidence is
   `docs/lab-findings.md` in the repository. When the compilers of the user differ, check again
   with the consumers in the last section.
4. **Warnings are the test.** A consumer with `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
   that builds clean proves that a correct use of the API never forces a null warning on a caller.

## Workflow

1. Keep the core idiomatic. Do not tupled-ify, rename, or de-curry it for other languages.
2. List what callers outside F# need to reach. That list, nothing more, is the layer's scope.
3. Add the layer in its own namespace (`MyApp.Interop`): one static type per core module or
   type, tupled PascalCase members delegating to the core. Each section below either builds a
   layer member or marks a definition-site annotation for the core.
4. For FSharp.Core types (`option`, `Result`, `list`, `Map`, `Set`, `Async`, function values),
   write no helpers, not even in the layer. Point non-F# callers at `FSharp.Interop.Extensions`.
5. Verify with the consumers in `assets/consumers/`: C# and G# call the layer; the F# template
   is a probe that the untouched core still works for F# callers. It is not a package consumer.
6. Read `references/gsharp.md` before choosing a name when G# matters; start from
   `references/diagnostics.md` when a caller reports a diagnostic.

## The interop edge layer

The layer is deliberately boring: a separate namespace, static types only, every member a
one-line delegation to the core. The core does not know the layer exists.

```fsharp
// Pricing.fs — the core. Idiomatic F#, written exactly as you normally would.
module MyApp.Pricing

let mapPrice (f: int -> int) (price: int) = f price
let total (prices: int list) : Async<int> = async { return List.sum prices }
```

```fsharp
// Interop/Pricing.fs — the edge. The only surface non-F# callers use.
namespace MyApp.Interop

open System
open System.Runtime.InteropServices
open System.Threading
open System.Threading.Tasks

type Pricing =
    static member MapPrice(f: Func<int, int>, price: int) : int =
        MyApp.Pricing.mapPrice f.Invoke price

    static member Total(prices: seq<int>,
                        [<Optional; DefaultParameterValue(new CancellationToken())>] cancellationToken: CancellationToken) : Task<int> =
        Async.StartImmediateAsTask(
            MyApp.Pricing.total (List.ofSeq prices),
            cancellationToken = cancellationToken)
```

- Mirror core names in PascalCase. Convert at the boundary only; logic stays in the core.
- F# callers never use the layer.
- A separate layer also avoids same-name overload pairs in F# (FS0041, FS0037). The in-place
  twin forms below remain only for members that must live on the core type itself.

## Project settings

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <!-- Without it, the F# compiler writes no null state at all, 'T | null' included. C# then
       gives no warning for a null, and G# sees platform types (T!) with no nil check. -->
  <Nullable>enable</Nullable>
  <!-- Pin the minimum FSharp.Core so building on a newer SDK (such as .NET 11) does not force
       consumers onto a newer FSharp.Core package than the target framework requires. -->
  <DisableImplicitFSharpCoreReference>true</DisableImplicitFSharpCoreReference>
</PropertyGroup>

<ItemGroup>
  <PackageReference Include="FSharp.Core" Version="10.0.100" />
</ItemGroup>
```

Set `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in the F# project too when the code
is new. F# 10 and F# 11 then report each place where a null is possible.

## Names

- **A lower-case name stays lower-case for every caller.** `tryParseInt` and `radius` arrive as
  they are written. Add `[<CompiledName("TryParseInt")>]` to the function, or write the public
  module in PascalCase.
- **The name of a type, and of a member, stays as written too.** For `type cart()` with
  `member _.add`, put `[<CompiledName("Cart")>]` on the type and `[<CompiledName("Add")>]` on the
  member. F# callers keep `cart` and `add`.
- **`[<CompiledName>]` has no effect on a module, on a record field, and on an event.** `module
prices`, the field `amount`, and the member `changed` of `[<CLIEvent>]` keep those names. Write
  them in PascalCase while the API is new. Else add a second member with the readable name, such
  as `member this.Amount = this.amount`.
- **A name that is a reserved word of G# makes each call fail.** The diagnostic is GS0005, and it
  is at the call, so the caller cannot work around it. The lab hit `map`, `select`, and `go`.
  A probe confirmed `range`, `guard`, and `sequence` in the same way. The list is in
  `references/gsharp.md`. A keyword of C# is less serious: C# writes `@double`.
- **A reserved word of G# is reserved in lower-case only.** Keep the F# name, and give the
  member a PascalCase compiled name. G# and C# see `Select`. F# callers keep `select`:

  ```fsharp
  [<CompiledName("Select")>]
  let select (limit: int, items: int list) = List.filter (fun i -> i > limit) items
  ```

  The other ways are a new name for the member, or a second member with a readable name such as
  `GetMap`. The contextual words of G# are safe: a probe called `add`, `remove`, `with`, and
  `base` with no diagnostic.

- **A module that has the name of a type is compiled as `<Name>Module`.** `module Shape` next to
  `type Shape` is `ShapeModule.area` in C#. `[<CompilationRepresentation(CompilationRepresentationFlags.ModuleSuffix)>]`
  forces the `Module` suffix explicitly. `[<AutoOpen>]` is F#-only: C# and G# callers still
  qualify members with the module name (`Helpers.ping()`).
- **Do not give a public type the name of a type that the caller already has.** For `Math` and
  `Action`, C# reports CS0104 and G# reports GS0547 at each use of the name.
- **Write union case fields and record fields in PascalCase.** `Circle of Radius: float` gives the
  property `Radius`. `Circle of radius: float` gives `radius`.

## Functions

**Keep core functions idiomatic; give the edge layer tupled arguments.** In the core, write
functions exactly as F# wants them, curried included. In the edge layer, every member takes all
its arguments in one pair of parentheses, because C# and G# give every argument in one call and
cannot partially apply anything. Never convert a core curried function to please other
languages: `add 1 2` stays `add 1 2` for F# callers, and the edge member
`Add(a: int, b: int)` calls it. (A member on a core type that exists only for non-F# callers is
part of the layer even when it physically sits on the type; write it tupled from the start.)

```fsharp
module Calculator =
    let add (a: int, b: int) = a + b

type Numbers =
    static member Add(a: int, b: int) = a + b
```

```fsharp
Calculator.add (1, 2)     // F#. One tuple. `Calculator.add 1` is FS0001.
Numbers.Add(1, 2)
```

| In F#                                                                             | In C# and in G#                                                                                                                       |
| --------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `let add (a: int, b: int)`                                                        | `add(int a, int b)`. Good.                                                                                                            |
| `let addCurried (a: int) (b: int)`                                                | `addCurried(int a, int b)`. The same shape in metadata. The difference is for F#: this one can be applied to one argument.            |
| `let apply (f: int -> int, x: int)`                                               | `apply(FSharpFunc<int, int> f, int x)`. A lambda is CS1660 in C#, and GS0159 with GS0304 in G#. Give it the delegate twin below.      |
| `let apply2 (f: int -> int -> int, x: int, y: int)`                               | A nested `FSharpFunc`. `FuncConvert.FromFunc` works in C#, and is GS0154 in G#.                                                       |
| `let force (thunk: unit -> int)`                                                  | `force(FSharpFunc<Unit, int> thunk)`. The caller needs the type `Unit`.                                                               |
| `let multiplyBy (factor: int) : int -> int = fun x -> x * factor`                 | `multiplyBy(int factor, int x)`. The compiler makes one method from a function that returns a lambda.                                 |
| `let mapOptionValue: (int -> string) -> int option -> string option = Option.map` | A property of a `FSharpFunc` type. The caller calls `Invoke` for each argument. With type parameters, it is a generic method instead. |

**Give a function-typed parameter a delegate twin.** A lambda in C# and in G# is a delegate.
`int -> int` compiles to the class `FSharpFunc<int, int>`, and no conversion exists between the two.
Write the twin under another name in F#, with the same compiled name. C# and G# see one name, and a
lambda goes into it. The form is the same in a module and in a type:

```fsharp
open System

module Calculator =
    /// The form for F# callers.
    [<CompiledName("MapPrice")>]
    let mapPrice (f: int -> int, price: int) = f price

    /// The form for C# and G# callers. F# sees mapPriceFunc. C# and G# see MapPrice.
    [<CompiledName("MapPrice")>]
    let mapPriceFunc (f: Func<int, int>, price: int) = f.Invoke price

type Numbers =
    /// The form for F# callers.
    static member Validate(check: int -> Result<int, string>, age: int) : Result<int, string> =
        check age

    /// The form for C# and G# callers. F# sees ValidateFunc. C# and G# see Validate.
    [<CompiledName("Validate")>]
    static member ValidateFunc(check: Func<int, Result<int, string>>, age: int) : Result<int, string> =
        check.Invoke age
```

```csharp
Calculator.MapPrice(x => x * 2, 10);                                        // C#
Numbers.Validate(x => FSharpResult<int, string>.NewOk(x), 36);
```

- **F# callers use the twin with the F# function type:** `Calculator.mapPrice ((fun x -> x * 2), 10)`.
- **In G#, give the lambda its parameter type:** `Calculator.MapPrice((x int32) -> x * 2, 10)`.
  The two overloads share the name, so `x -> x * 2` is GS0159 with GS0304. A twin with a name of
  its own takes a lambda with no type.
- **A bare F# lambda goes into the twin of a type:** `Numbers.ValidateFunc((fun age -> Ok age), 36)`.
  For a module function, it is FS0002. There, write `Func<_, _>(fun x -> x * 2)`, or use the twin
  with the F# function type.
- **Two forms with one name in F# do not work for F# callers.** When the function form and the
  delegate form are overloads in F#, an F# caller gets FS0041 for a lambda and for a named function.
  Only a `Func` value goes in: `Validator.Validate(Func<_, _>(fun age -> Ok age), 36)`. C# and G#
  are fine. The lab has that form in `SourceFixes.fs`, and never called it from F#.
- **A module cannot hold two functions with one name.** The second is FS0037. The compiled names
  can be the same, as above. A compiled name cannot be the F# name of the other function:
  `[<CompiledName("adjust")>]` on `adjust` and on `adjustFunc` is FS0037. A lower-case function then
  gets a PascalCase name for the two forms, or keeps its name and the twin gets another one.
- **A member with overloads takes tupled arguments.** A curried member cannot be overloaded (FS0439).
- **A parameter of a function type that returns a function is a nested `FSharpFunc`.** The twin
  takes `Func<T1, T2, TResult>` there, in place of `int -> int -> int`.
- Take `Func<'T, 'TResult>` for `'T -> 'TResult`, `Action<'T>` for `'T -> unit`, `Action` for
  `unit -> unit`, and `Func<'TResult>` for `unit -> 'TResult`.
- Do not return a reference tuple from a public function. `int * string` compiles to
  `System.Tuple<int, string>`, with `Item1` and `Item2`. Return `struct (int * string)`, which is
  a `ValueTuple<int, string>` in C# and a tuple in G#. Better still, return a record.
- A function with a function-typed **return** that is not a lambda, such as a partial application,
  is a `FSharpFunc` for the caller. Keep such values out of the public API, or wrap them.
- Nobody can apply a method to some of its arguments. `add(1)` is CS7036 in C# and GS0159 in G#.
  Give each partial application a name, such as `let addOne (a: int) = Calculator.add (a, 1)`.
- **Keep F#-only constructs off the CLR surface.** `inline` functions with statically resolved type
  parameters (SRTP), active patterns (`|Even|Odd|`), computation expression builders, and custom
  symbolic operators (compiled as `op_...`) cannot be used naturally from C# or G#. Expose plain
  named methods or wrap them for non-F# callers.

## Optional arguments

**Put `[<Optional>]` on each `?` argument, and write no default value.** Without the attribute, C#
and G# report a missing argument (CS7036, GS0159). With it, a caller in each language leaves the
argument out, or passes the plain value. Inside F#, the argument is an `option`, as for any `?`.

```fsharp
open System.Runtime.InteropServices

type Person = { Name: string; Age: int } with
    member this.With([<Optional>] ?name: string, [<Optional>] ?age: int) =
        { this with
            Name = name |> Option.defaultValue this.Name
            Age = age |> Option.defaultValue this.Age }
```

| Caller | Leaves the argument out | Passes a value                                                                                | Passes no value                 |
| ------ | ----------------------- | --------------------------------------------------------------------------------------------- | ------------------------------- |
| F#     | `ada.With()`            | `ada.With("Alan", 37)`, `ada.With(age = 37)`, `ada.With(?age = Some 37)`                      | Leaves it out, or `?age = None` |
| C#     | `ada.With()`            | `ada.With("Alan", 37)`, `ada.With(age: 37)`, or `ada.With(age: FSharpOption<int>.Some(37))`   | `ada.With(age: null)`           |
| G#     | `ada.With()`            | `ada.With("Alan", 37)`, `ada.With(age: 37)`, or `ada.With(age: FSharpOption[int32].Some(37))` | `ada.With(age: nil)`            |

- **The method receives `None` when the argument is left out, and when `null` or `nil` goes in,
  from every language.** It receives `Some value` for a value.
- **A plain value goes in through an implicit conversion of FSharp.Core 10 (available since
  FSharp.Core 9).** `FSharpOption<T>` and `FSharpValueOption<T>` have `op_Implicit` from `T`. C#
  can also write `FSharpOption<int> some = 42;`.
- **`Some null` has one way in: an F# caller that passes `null` with `<Nullable>enable</Nullable>`
  off.** With it on, F# reports FS3261. C# reports CS8625 and CS8604, and G# reports GS0155. To
  make `Some null` into `None`: `name |> Option.filter (fun v -> not (isNull (v: string | null)))`.
- **In F#, only `?age = Some 37` takes an option.** `ada.With(Some 37)` and `ada.With(age = Some 37)`
  are FS0001. For `[<Struct>] ?age: int`, the argument is a voption: write `?age = ValueSome 37`.
- **The compiled parameter stays `FSharpOption<T>`, or `FSharpValueOption<T>` with `[<Struct>]`.**
  It is optional in metadata, with no default value. A tool that shows signatures shows that type.
- **`DefaultParameterValue` is not needed, and can mislead.** With `[<Optional; DefaultParameterValue(37)>]
?age: int`, no compiler reports a diagnostic. C# and G# then pass `37` where the method expects an
  option, and F# reads it as `Some 37`, by an accident of the object layout. F# passes `None` for
  the same call.
- **For `T?` in the signature, take `'T | null` and `Nullable<'T>` instead, and keep the defaults.**
  The member goes into the same type, and needs `open System`:

  ```fsharp
  member this.WithNullable([<Optional; DefaultParameterValue(null: string | null)>] name: string | null,
                           [<Optional; DefaultParameterValue(new Nullable<int>())>] age: Nullable<int>) =
      let name = name |> Option.ofObj
      let age = age |> Option.ofNullable

      this.With(?name = name, ?age = age)
  ```

  C# and G# pass `null` and `nil`. The defaults matter to G#. Without one, G# passes `""` for an
  omitted `string`, and a G# caller that omits a value type gets `InvalidProgramException` at run
  time. `DefaultParameterValue(null)` with no type annotation is FS3211 on a value type.

## option, voption, Result, Choice

Expose these types. Read the compiled form to know what a caller sees, then point the caller at
the package for the calls that are awkward.

| In F#                 | In C# and in G#                                                                                                                                                        |
| --------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `'T option`           | `FSharpOption<T>?`. `None` is `null`. `some.IsSome` is CS1546 in C#. `none.Value` throws `NullReferenceException`. In G#, `FSharpOption[T].None` throws as a receiver. |
| `'T voption`          | `FSharpValueOption<T>`, a struct. `IsValueSome` and `Value`. Good in both.                                                                                             |
| `Result<'T, 'TError>` | A struct. `IsOk`, `IsError`, `ResultValue`, `ErrorValue`. A read of the field of the other case gives `null` or the default value, and no exception.                   |
| `Choice<...>`         | A reference union with a nested type for each case. A type pattern works in C#. `is` with a smart cast works in G#.                                                    |

- Give the caller the package. `some.IsSome()`, `none.TryGetValue(out var value)`, and
  `result.TryGetError(out var error)` are one call each, and the value keeps its nullability.
- Keep `Choice` to three cases or fewer in a public API. More cases are hard to read without
  pattern matching. The package has `Match` for 2 to 7 cases.
- Do not put an F# function in a public type. A record field `f: int -> int` is a property of a
  `FSharpFunc` type for the caller. Take a delegate.

## Collections

| In F#             | In C# and in G#                                                                                                                                                                                                   |
| ----------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `'T list`         | `FSharpList<T>`. `foreach`, the indexer, LINQ, and `Length` are good. There is no `Count` property: `list.Count` binds to the LINQ method, and the lab got CS1503. C# 12 and later: `[1, 2, 3]` (FSharp.Core 9+). |
| `Map<'K, 'V>`     | `FSharpMap<K, V>`, an `IReadOnlyDictionary<K, V>`. `TryGetValue`, the indexer, and `Count` are good. No collection expression in C#.                                                                              |
| `Set<'T>`         | `FSharpSet<T>`, an `IReadOnlyCollection<T>`. `Contains` and `Count` are good. C# 12 and later: `[3, 1, 2]` (FSharp.Core 9+).                                                                                      |
| `seq<'T>`         | `IEnumerable<T>`.                                                                                                                                                                                                 |
| `'T[]`            | `T[]`.                                                                                                                                                                                                            |
| `ResizeArray<'T>` | `List<T>`.                                                                                                                                                                                                        |

- **Take `seq<'T>` in a parameter.** Every collection fits: an array, a `List<T>`, LINQ, an F#
  list. Return `list`, `Map`, or `Set` when the caller only reads. Each is a read-only .NET
  collection for the caller.
- **A duplicate key is no error.** `Map.ofSeq` keeps the pair that comes last. Validate the input
  when a key must be unique.
- **Let C# write `[1, 2, 3]` for your own collection with a builder.** The builder is a type with
  one static method. The attribute goes on the collection. The caller needs C# 12 or later.

  ```fsharp
  open System
  open System.Collections
  open System.Collections.Generic
  open System.Runtime.CompilerServices

  type BagBuilder =
      static member Create<'T>(items: ReadOnlySpan<'T>) : Bag<'T> =
          Bag<'T>(List.ofArray (items.ToArray()))

  and [<Sealed; CollectionBuilder(typeof<BagBuilder>, "Create")>] Bag<'T>(items: 'T list) =
      member _.Items = items

      interface IEnumerable<'T> with
          member _.GetEnumerator() : IEnumerator<'T> =
              (items :> IEnumerable<'T>).GetEnumerator()

      interface IEnumerable with
          member _.GetEnumerator() : IEnumerator =
              (items :> IEnumerable).GetEnumerator()
  ```

  ```csharp
  Bag<int> bag = [1, 2, 3];   // C#
  ```

  The `and` is needed here. The attribute names the builder type, and the builder returns the
  collection type, so each needs the other. This is the one example in this skill that uses `and`.
  Use `and` only when two types need each other in this way.

- **For C# 15 callers (.NET 11 SDK+ only), the builder can take arguments before the elements.** A
  second `Create` method gets them through `with(...)`, the first element of the collection
  expression:

  ```csharp
  Bag<string> bag = [with(StringComparer.OrdinalIgnoreCase), "a", "A"];   // C# 15 (.NET 11 SDK+)
  ```

  The types of FSharp.Core get nothing from this. `references/csharp-15.md` has the builder.

- **Let C# write `new Collector<int> { 1, 2, 3 }` with a collection initializer.** The type needs a
  constructor with no parameters, `IEnumerable<'T>`, and an `Add` method.

  ```fsharp
  open System.Collections
  open System.Collections.Generic

  type Collector<'T>() =
      let items = ResizeArray<'T>()

      member _.Add(item: 'T) = items.Add item
      member _.Items = List.ofSeq items

      interface IEnumerable<'T> with
          member _.GetEnumerator() : IEnumerator<'T> =
              (items :> IEnumerable<'T>).GetEnumerator()

      interface IEnumerable with
          member _.GetEnumerator() : IEnumerator =
              (items :> IEnumerable).GetEnumerator()
  ```

## Records

A record compiles to a class with get-only properties, one constructor with all fields, structural
`Equals`, and a good `ToString`. The parameters of the constructor have the lower-case form of the
field names, even when the fields are in PascalCase. So C# writes `new Person(name: "Ada", age: 36)`,
and `Name:` is CS1739. `==` is reference equality. Tell callers to use `Equals`.

- **A caller can mutate nothing.** Assignment is CS0200 in C# and GS0127 in G#. `with` is GS0161.
  Add a copy helper with optional arguments. The form is under Optional arguments. With many
  fields, give each field its own member, such as `With(age: Nullable<int>)`. In a parameter that
  can be null, remove the null state with a pattern match. `if isNull name` leaves FS3261.
- **For `var (name, age) = person;` in C#, use `outref`:**

  ```fsharp
  member this.Deconstruct(name: outref<string>, age: outref<int>) =
      name <- this.Name
      age <- this.Age
  ```

  `byref` compiles as `ref`. C# deconstruction rejects a `ref` parameter (CS1620, CS8129).

- **A `[<Struct>]` record allows zero-initialized values from C# and G#.** C# `default` and G#
  `StructTag()` leave every reference-type field as `null`/`nil` even with `<Nullable>enable</Nullable>`.
  Use a reference record when non-null invariants must hold, or guard members against `null`.
- **No anonymous record in a public API.** The compiled name is `<>f__AnonymousType...`. No other
  language can write the type. Use a named record.

## Unions

- **A reference union has a nested type for each case.** `Shape.Circle.NewCircle(2.0)` gives the
  base type `Shape`. The caller reads the case with a type pattern. The base type has `IsCircle`
  and `Tag`.

  ```csharp
  if (shape is Shape.Circle c) { var r = c.Radius; }   // C#
  ```

- **A struct union has no nested types.** `[<Struct>]` gives `Is*` properties and fields. A read of
  a field of another case gives the default value, and no exception. Like a struct record, `default`
  in C# or G# zero-initializes tag 0 and its fields to `null`/`default`.
- **A new name for a case field changes the F# calls that name the field.** After `width` became
  `Width`, `Box(width = 2.0)` is FS3174. Positional construction `Box(2.0)` stays the same. Do it
  while the API is new, or keep the old name.
- **Give each public union a `Match` in the F# source.** An extension class takes a delegate per
  case. A lambda goes into each handler from C# and from G#.

  ```fsharp
  open System
  open System.Runtime.CompilerServices

  [<Sealed; AbstractClass; Extension>]
  type ShapeExtensions =
      [<Extension>]
      static member Match<'T>(shape: Shape,
                              circle: Func<float, 'T>,
                              rectangle: Func<float, float, 'T>,
                              point: Func<'T>) : 'T =
          match shape with
          | Circle radius -> circle.Invoke radius
          | Rectangle(width, height) -> rectangle.Invoke(width, height)
          | Point -> point.Invoke()
  ```

  ```csharp
  var text = shape.Match(r => $"circle {r}", (w, h) => $"rectangle {w}x{h}", () => "point");   // C#
  ```

- **For C# 15 callers (.NET 11 SDK+ only), mark the union as a closed type.** The C# compiler then
  checks that a `switch` expression handles every case. A case with no field cannot take part, and
  callers in C# 14 get no check. `Match` stays for them. The attribute, the example, and the limits
  are in `references/csharp-15.md`.
- **`Sealed` and `AbstractClass` are not optional.** Without them, the type is not a static class.
  G# then does not see the extension methods: GS0159 for each call. C# accepts both forms.
- **F# callers keep pattern matching.** A lambda with two parameters in one tuple, `(fun (w, h) -> ...)`,
  does not go into `Func<float, float, 'T>` from F# (FS0193). The `Match` is for C# and for G#.
- **The module form is shorter and has no overloads.** `[<Extension>]` on a module and on each
  function compiles to the same calls for C# and G#. Two functions with one name are FS0037.
- **Only C# can author extension properties and static extension members** (C# 14), and G# cannot
  call them. A `Match` in F# reaches every language.

## Interfaces

**F# implements every interface explicitly.** A C# caller (`CS1061`) or G# caller (`GS0577`) cannot
call `resource.Dispose()` directly on the class without casting to `IDisposable` (C# `using` still
works on `IDisposable`). Add a public forwarding member on the type and delegate the interface
member to it:

```fsharp
open System

type FriendlyResource() =
    member _.Dispose() = ()

    interface IDisposable with
        member this.Dispose() = this.Dispose()
```

C# and G# can then call `resource.Dispose()` directly with no cast.

## Events

Put `[<CLIEvent>]` on each public `IEvent<_, _>`. `counter.Changed += handler` then works in C# and
in G#. The handler is `FSharpHandler<'T>`: `(object sender, 'T args)`. Without the attribute, the event is an `IObservable<T>`: `Add` is CS1061 in C# and GS0159
in G#. The caller must `Subscribe`, or use the extension `Subscribe(source, handler)` of the
package.

## Async

Return `Task<'T>` (or `Task` for `unit`) from a public API. `await` then works in C# and in G#.
`Task<'T>` needs `open System.Threading.Tasks`, and `CancellationToken` needs `open System.Threading`.

- **Never drop `CancellationToken` when bridging `Async<'T>` to `Task<'T>`.** An F# `Async<'T>`
  threads a `CancellationToken` implicitly through every `let!`, `do!`, `Async.Sleep`, and
  `Async.CancellationToken`. Piping `comp |> Async.StartAsTask` with no token silently discards
  cancellation for non-F# callers. Always accept a `CancellationToken` in the interop edge layer
  and forward it:

  ```fsharp
  open System.Runtime.InteropServices
  open System.Threading
  open System.Threading.Tasks

  type Pricing =
      static member Total(prices: seq<int>,
                          [<Optional; DefaultParameterValue(new CancellationToken())>] cancellationToken: CancellationToken) : Task<int> =
          Async.StartImmediateAsTask(
              MyApp.Pricing.total (List.ofSeq prices),
              cancellationToken = cancellationToken)

      // For Async<unit>, upcast to Task so callers do not see Task<Unit>.
      static member Notify(id: int,
                           [<Optional; DefaultParameterValue(new CancellationToken())>] cancellationToken: CancellationToken) : Task =
          Async.StartImmediateAsTask(
              MyApp.Pricing.notify id,
              cancellationToken = cancellationToken) :> Task
  ```

  - `[<Optional; DefaultParameterValue(new CancellationToken())>]` compiles to a plain optional
    `CancellationToken` parameter with no `FSharpOption` wrapper in metadata. Both C# and G# can
    omit it (`Pricing.Total(prices)`) or pass a token (`Pricing.Total(prices, ct)`). Do not omit
    `DefaultParameterValue`: without it, G# throws `InvalidProgramException` at run time for an
    omitted value type.
  - When a method already has other optional parameters, expose an explicit overload pair
    (`Total(prices)` and `Total(prices, cancellationToken)`) instead, because G# rejects calls
    that omit only trailing optional parameters (GS0159).
- **Prefer `Async.StartImmediateAsTask` over `Async.StartAsTask` by default.**
  - `Async.StartImmediateAsTask(comp, cancellationToken = ct)` runs synchronously on the calling
    thread up to the first async suspension, preserving the current `SynchronizationContext` and
    matching C# `async` / F# `task { ... }` behavior without an extra thread-pool hop.
  - `Async.StartAsTask(comp, taskCreationOptions = ..., cancellationToken = ct)` always schedules
    onto the thread pool. Use it when you intentionally want thread-pool offloading or
    `TaskCreationOptions`.
- **When authoring `task { ... }` directly, take `CancellationToken` explicitly.** Unlike
  `async { ... }`, `task { ... }` does not flow a cancellation token implicitly — accept
  `cancellationToken` as a parameter and pass it to every inner async call.
- **When an API returns `Async<'T>` directly:** `Async<'T>` is `FSharpAsync<T>`, so `await` is
  CS1061 in C# and GS0133 in G#. Point non-F# callers at `FSharp.Interop.Extensions`
  (`StartImmediateAsTask`, `AsTask` with `TaskCreationOptions` / `CancellationToken`,
  `RunSynchronously` with `TimeSpan` / `CancellationToken`, `Start`, `StartImmediate`,
  `StartWithContinuations`, `Ignore`, `Catch`, `GetAwaiter` for C#, and cold
  cancellation-preserving `FromTask` / `ToAsync`).

## Nullability

| In F#                                                                                                     | In metadata                  | Effect for a caller                                                                                        |
| --------------------------------------------------------------------------------------------------------- | ---------------------------- | ---------------------------------------------------------------------------------------------------------- |
| `string`                                                                                                  | Non-null.                    | C# warns for a null (CS8625, CS8604). G# gives no diagnostic, so validate at run time.                     |
| `'T \| null` with `when 'T: not null and 'T: not struct`                                                  | `T?` with `where T : class`. | The caller gets a null warning in C#, and a nil check in G#.                                               |
| `'T \| null` with no constraint, through `Unchecked.withNull` (F# 11 / .NET 11 SDK only; FS0039 on F# 10) | `T?` with no constraint.     | Same in C# and G#. In F#, the result is `T \| null` only with an explicit type argument and an annotation. |
| `'T` alone                                                                                                | No null state.               | C# gives no warning at that position. G# shows `T!`.                                                       |

- **Validate each argument at run time when G# calls the library.** G# does not check an argument.
  The lab got `NullReferenceException` at run time for a null that went into a non-null parameter.
  `if isNull (box value) then nullArg (nameof value)` works for `'T` with no constraint.
- **Each `option` position is nullable in metadata**, because `None` is `null`. Write the type of
  a `None` value as `FSharpOption<T>?` in C# and in G#.
- **Write the rules for an F# caller of a C# library the same way**: match on a `T | null` value,
  annotate a generic `T?` result, and do not depend on `[NotNullWhen]` and `[AllowNull]` (and on
  F# 10, `[NotNullIfNotNull]` is not read either: FS3261). A C# member with an unconstrained `T?`
  is FS3265 at a call with a value-type argument; `[MaybeNullWhen(false)] out T` avoids FS3265 and
  matches BCL `Dictionary<TKey, TValue>.TryGetValue`. `references/diagnostics.md` has the list.

## Point your non-F# callers at the package

`FSharp.Interop.Extensions` is for callers in C#, G#, VB, and other non-F# languages only.
F# callers never add it: they use your F# API directly. The package is in
`src/FSharp.Interop.Extensions`, targets `net10.0`, depends on `FSharp.Core` 10.0.100, and has
128 members (plus `ActionObserver<T>`). Non-F# callers install it with
`dotnet add package FSharp.Interop.Extensions`.

| For                  | Non-F# callers get                                                                                                                                                                     |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `option`, `voption`  | `IsSome`, `IsNone`, `TryGetValue`, `GetValueOrDefault`, `Where`, `Map`, `Bind`, `Match`, `Iterate`, `ToEnumerable`, `ToNullable`, `ToObj`, and conversions                             |
| `Result`             | `Map`, `MapError`, `Bind`, `Match`, `TryGetOk`, `TryGetError`, `GetOkOrDefault`, `Unwrap`, `Iterate`, `ToEnumerable`, `ToOption`, `Deconstruct`                                        |
| `Choice`             | `Match` for 2 to 7 cases                                                                                                                                                               |
| function values      | `ToFSharpFunc` for each delegate shape (`Func` 0–3, `Action` 0–3), `ToFunc`, `ToFunc2`, `ToFunc3`, `ToAction`, `Invoke`, `Run`, `Apply`                                                |
| `list`, `Map`, `Set` | `ToFSharpList`, `ToFSharpMap`, `ToFSharpSet`, `Cons`, `AsReadOnlyCollection`                                                                                                           |
| `Async`              | `AsTask` (+ `TaskCreationOptions`, `CancellationToken`), `StartImmediateAsTask`, `GetAwaiter`, `RunSynchronously` (+ `TimeSpan`, `CancellationToken`), `Start`, `StartImmediate`, `StartWithContinuations`, `Ignore`, `Catch`, `ToAsync`, `FromTask` (cold & cancellation-aware) |
| events               | `Subscribe`, and `ActionObserver<T>`                                                                                                                                                   |
| creating values      | `Some`, `None`, `OfNullable`, `OfObj`, plus C# 14 `From` / `Ok` / `Error` static factories                                                                                             |

- Members in the namespace `FSharp.Interop.Extensions.CSharp` need C# 14 at the caller. G# cannot
  call them. Keep the other namespace for every non-F# language.
- **Do not put two sets of extension methods with the same signatures in scope.** Each call is
  then ambiguous: GS0160 in G# and CS0121 in C#. A project that has the package must not also open
  a private copy of the same members.
- The package covers the types of FSharp.Core only. A `Match` or a copy helper for a type of the
  user's library belongs to that library, or to a small interop assembly next to it.

## Verify with consumers

1. Copy `assets/consumers/Cs` and `Gs` into a folder next to the folder of the F# library. Add
   `assets/consumers/Fs` only as a probe that your own F# callers still work (for example after
   adding a delegate twin); it does not consume the package. The project files expect the
   library at `..\..\YourLibrary\YourLibrary.fsproj`. Change that path, and the namespace in each
   program file.
2. Keep `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
   in the C# consumer and in the F# probe. G# needs the SDK `Gsharp.NET.Sdk` from NuGet.
3. Call each public member once. Print `ok` or `FAIL` for each call. The exit code is the number
   of failed checks, so a script can use the result.
4. Build the consumers. A warning in a consumer is a defect in the F# source, or in the call. Fix
   the source when the call is a correct use of the API.
5. When a result matters for the user, keep the evidence. Write the failing line as a comment that
   starts with `FAILS with` and the diagnostic, as the lab does. The build stays clean.
6. In G#, `await` is not allowed in `Main`: GS0574. Put the body in an `async func`, and call it
   with `.Result` from `Main`.
7. For a check that needs C# 15 (a closed union, `with(...)`, requires .NET 11 SDK+), set
   `<LangVersion>15</LangVersion>` in the project file of the C# consumer. `net10.0` gives C# 14
   by default. Do not pass `-p:LangVersion` on the command line: it reaches the F# project too,
   and F# rejects it (FS0246).
8. For the null state of each public constructor, method, property, and field of the library, run
   the audit script:

   ```text
   dotnet run --file <this skill>/scripts/nullability-audit.cs -- <path-to-the-library.dll>
   ```

   `--file` matters in a folder that has a project file. Without it, `dotnet run` builds that
   project instead.

   Pass the DLL from the output folder of an application that references the library, where its
   dependencies are.
