# InteropLab

InteropLab is an F# library, two polyfills for it, and three consumers: C#, G#, and F#.
The lab answers four questions:

1. Which F# types cause problems in C# and in G#?
2. How does a polyfill decrease these problems?
3. Is C# or F# the better language for a polyfill?
4. How do nullable annotations move between F#, C#, and G#?

Each result in this document comes from a build or a run of the lab.
A comment that starts with `FAILS with` gives the diagnostic of a line that a compiler rejects.
That line is a comment, so the build stays clean.

## Build and run

```text
cd E:\InteropLab
dotnet build InteropLab.slnx
dotnet run --project InteropLab.Cs --no-build
dotnet run --project InteropLab.Gs --no-build
dotnet run --project InteropLab.FsConsumer --no-build
```

The build gives 0 errors and 0 warnings.
Each consumer exits with code 0.
The G# project uses the SDK `Gsharp.NET.Sdk` version 0.6.46. NuGet must be able to download that SDK.

| Part | Version in the lab |
|---|---|
| .NET SDK | 11.0.100. Target framework `net10.0`. |
| F# | F# 11.0. Compiler 15.2.101.0. `FSharp.Core` 11.0.101. |
| C# | Language version 14.0. Compiler 5.12.0. |
| G# | `Gsharp.NET.Sdk` 0.6.46. G# is a community language. |

## Layout

| Folder | Content |
|---|---|
| `InteropLab.Fs` | The F# library. |
| `InteropLab.Polyfills.Cs` | The polyfill, authored in C#. `NullabilityShapes.cs` has 9 C# methods for question 4. |
| `InteropLab.Polyfills.Fs` | The same polyfill, authored in F#. `ModuleExtensions.fs` has a third form. |
| `InteropLab.Cs` | The C# consumer. |
| `InteropLab.Gs` | The G# consumer. |
| `InteropLab.FsConsumer` | An F# consumer of the 9 C# methods. Warnings are errors in this project. |

Files of the F# library:

| File | Content |
|---|---|
| `Shapes.fs` | Measures, records, a reference union, a struct union, an enum, an anonymous record, a class with events |
| `Collections.fs` | `list`, `array`, `seq`, `Map`, `Set`, `ResizeArray` |
| `Options.fs` | `option`, `voption`, `Result`, `Choice` |
| `Functions.fs` | Curried, tupled, and higher-order functions, and function values |
| `Tuples.fs` | Reference tuple and struct tuple |
| `Asyncs.fs` | `Async<int>` and `Task<int>` |
| `Nullability.fs` | `T | null` in four shapes |
| `Misc.fs` | `ref` cell, `Lazy`, `bigint`, measures, `byref`, `outref`, `IComparer` |
| `SourceFixes.fs` | The fixes that only the F# source can make |

The C# consumer and the G# consumer have the same parts:

- `Raw` uses the library with no polyfill. Each part shows what works and what fails.
- `Eased` does the same tasks with a polyfill. Two files have the same calls, one file for each polyfill.
- Other sections show the fixes in the F# source and the limits of nullability.
- `Audit` is in the C# consumer only. It reads the nullable annotations with reflection.

In the tables, "Section" is the name of an output section of a consumer.

## Question 1. Which F# types cause interop problems

| F# type or feature | C# | G# | Section |
|---|---|---|---|
| Module function, direct call | OK. One method with plain parameters. | OK. Same. | Functions 1 |
| Function parameter (`int -> int`) | A lambda is CS1660. A method group is CS1503. Use `FSharpFunc<T,U>.FromConverter`. | A lambda is GS0159 and GS0304. Use `FromConverter`. | Functions 2 |
| Curried function parameter | `FuncConvert.FromFunc` works. | `FuncConvert.FromFunc` is GS0154. Nested `FromConverter` calls work. | Functions 3 |
| `unit` in a function parameter | `FuncConvert.FromFunc` and `FromAction` work. | `FuncConvert` is GS0154. Use `FromConverter` and the type `Unit`. | Functions 4 |
| Function value that is a property | A `FSharpFunc<T,U>` property. Call `Invoke` for each parameter. | Same. | Functions 5 |
| Partial application of a method | CS7036 | GS0159 | Functions 6 |
| `option` | The type is `FSharpOption<T>?`. `some.IsSome` is CS1546. `none.Value` throws `NullReferenceException`. | The type is `FSharpOption[T]?`. `some.Value` is GS0158. `FSharpOption[T].None` throws as a receiver. | Options |
| `voption` | OK. A struct with `IsValueSome` and `Value`. | OK. | Options |
| `Result` | OK. `IsOk`, `IsError`, `ResultValue`, `ErrorValue`. | OK. | Options |
| Wrong field of `Result` or of a struct union | Gives `null` or the default value. No exception. | Same. | Options, Shapes |
| `Choice` | OK. Nested case types and type patterns. | OK. `is` with a smart cast. | Options |
| `list` | `foreach`, indexer, and LINQ are OK. `list.Count` is CS1503. Use `Length`. | `for`, indexer, LINQ, `Count`, and `Length` are OK. | Collections |
| `Map`, `Set` | OK. `IReadOnlyDictionary<K,V>` and `IReadOnlyCollection<T>`. `Add` and `Remove` return a new collection. | OK. | Collections |
| `seq`, `array`, `ResizeArray` | OK. Standard .NET types. | OK. | Collections |
| Record | OK. The properties are read-only. Mutation is CS0200. `==` is reference equality. `Equals` is structural equality. | OK. Mutation is GS0127. `with` is GS0161. | Shapes |
| Reference union | OK. Nested case types and type patterns. | OK. `is` with a smart cast. | Shapes |
| Struct union | OK. No nested case types. Use the `Is*` properties. | Same. | Shapes |
| Anonymous record | The compiled name contains `<` and `>`. Only `var` can hold the value. | Same, with `let` type inference. | Shapes |
| Reference tuple | `System.Tuple`. A tuple parameter becomes separate parameters (CS7036). | `System.Tuple`. No deconstruction. A tuple parameter becomes separate parameters (GS0159). | Tuples |
| Struct tuple | `ValueTuple`. | A G# tuple is a `ValueTuple`. | Tuples |
| `Async<T>` | `await` is CS1061. Use `FSharpAsync.StartAsTask`. | `await` is GS0133. Same fix. | Async |
| Optional argument (`?amount: int`) | CS7036. Pass `null` or a value. | GS0159. Pass `nil` or a value. | Shapes |
| `[<CLIEvent>]` event | OK. `+=` works. | OK. | Shapes |
| `IEvent` with no attribute | `Add` is CS1061. The event is `IObservable<T>`. | `Add` is GS0159. | Shapes |
| Member name that is a G# reserved word (`map`, `select`, `go`) | OK. | GS0005. Reflection works. | Shapes |
| Lower-case name (`tryParseInt`, `radius`) | The name stays lower case. | Same. | Fixes in the F# source |
| Enum, struct record, measures, `bigint`, `Lazy`, `ref`, `byref`, `outref`, object expression | OK. | OK. | Shapes, Misc |

Four results need more words.

**Collections in C#.** A C# 12 collection expression builds an F# list and an F# set: `FSharpList<int> list = [7, 8, 9];`.
FSharp.Core 11 has a `CollectionBuilder` attribute on both types.
`FSharpMap<K,V>` has no such attribute.

**`option` in G#.** `None` is a null reference.
FSharp.Core has no nullable annotations, so `FSharpOption[T].None` has a platform type in G# (`T!`).
G# checks for nil when a platform-typed value becomes a receiver or goes into a non-null variable.
That check throws `NullReferenceException` with a G# message.
A `None` with the type `FSharpOption[T]?` has no such check.
The sections "Options" and "None as an extension receiver in G#" show these cases.

**Tuples.** A function that returns a tuple returns `System.Tuple`.
A function that takes a tuple is different: the F# compiler makes separate parameters.
`Tuples.swap` has the parameters `int` and `string`.

**`Result`.** `Result` and `voption` are structs.
A read of the field of the other case gives `null` or the default value.
The consumer gets no exception and no diagnostic.

## Question 2. How a polyfill decreases the problems

A polyfill is a library of extension methods over the types of FSharp.Core.
The lab has two polyfills with the same 60 members.

| Area | Members |
|---|---|
| `option` | `IsSome`, `IsNone`, `GetValueOrDefault` (2), `Where`, `Map`, `Bind`, `Match`, `Iterate`, `ToEnumerable`, `ToNullable`, `ToObj`, `ToValueOption`. Static: `OfNullable`, `OfObj`, `None`. |
| `voption` | `IsSome`, `IsNone`, `GetValueOrDefault`, `Map`, `Match`, `ToOption`, `ToNullable` |
| `Result` | `Map`, `MapError`, `Bind`, `Match`, `GetOkOrDefault`, `Unwrap`, `Iterate`, `ToOption` |
| `Choice` | `Match` (2 cases and 3 cases) |
| Functions | `ToFSharpFunc` (6 delegate types), `ToFunc`, `ToFunc2`, `Invoke` (3), `Run`, `Apply` |
| Collections | `ToFSharpList`, `ToFSharpMap`, `ToFSharpSet`, `Cons`, `AsReadOnlyCollection` |
| `Async` | `AsTask` (2), `ToAsync` |
| Events | `Subscribe` |
| Types of the library | `WithAge`, `WithName`, `Match` for `Shape` and `SShape`, `GetMap` |

The same call in C#, with no polyfill and with a polyfill:

```csharp
// No polyfill
Out.Line("get_IsSome", FSharpOption<int>.get_IsSome(some));
var evens = ListModule.Filter(FSharpFunc<int, bool>.FromConverter(x => x % 2 == 0), list);
// With a polyfill
Out.Line("IsSome", some.IsSome());
Out.Line("Match", none.Match(x => x.ToString(), () => "none"));
```

The same call in G#, with no polyfill and with a polyfill:

```gs
// No polyfill
let doubleIt = FSharpFunc[int32, int32].FromConverter(func (x int32) int32 { return x * 2 })
Console.WriteLine("apply: ${Functions.apply(doubleIt, 21)}")
// With a polyfill
let doubleIt Func[int32, int32] = x -> x * 2
Console.WriteLine("apply: ${Functions.apply(doubleIt.ToFSharpFunc(), 21)}")
```

**Result.** The eased sections make the same calls with each polyfill.
The two sections print the same 41 lines in the C# consumer.
The two sections print the same 41 lines in the G# consumer.

**What a polyfill cannot do.**

1. A polyfill converts one level only. `ToFunc2` gives a delegate. If a parameter of that delegate is a function, the argument still needs `ToFSharpFunc`.
2. A polyfill cannot give a name to an anonymous record.
3. A polyfill cannot make a G# reserved word readable. Each name needs one alias member, such as `GetMap`.
4. A polyfill cannot add a nil check to an argument of an imported method in G#.
5. A polyfill cannot change a parameter, add an overload, or rename a member of the library.
6. In G#, `?.` does not call an extension method for a `None` receiver. The result is `nil`.

**Fixes that only the F# source can make.** The file `SourceFixes.fs` has the first three fixes, and both consumers call them.

| Problem | Fix in F# | Result in C# and G# | Where |
|---|---|---|---|
| Function parameter | An overload that takes a delegate: `Validate(check: Func<int, Result<int,string>>, age)` | A lambda goes directly into the call. | `SourceFixes.fs` |
| Optional argument | `[<Optional; DefaultParameterValue(1)>]` | The argument is optional. | `SourceFixes.fs` |
| Lower-case name | `[<CompiledName("GetAnswer")>]` | The name is in .NET style. | `SourceFixes.fs` |
| `Async<T>` | Return `Task<T>` from the library. | `await` works with no polyfill. | `Asyncs.fs`: `addTask` |
| Event with no `Add` | `[<CLIEvent>]` | `+=` works. | `Shapes.fs`: `Changed` |
| G# reserved word | Change the member name in F#. | G# reads the member. | Not in the lab. `Widget` shows the problem. |
| Anonymous record in a public API | Use a named record. | C# and G# can write the type name. | Not in the lab. `coordinates` shows the problem. |

## Question 3. C# or F# as the language for a polyfill

Both polyfills have the same 60 members with the same signatures. A reflection diff shows this.
The C# polyfill has 4 more members. The F# polyfill has 3 more members in the module form.

| Criterion | C# author | F# author |
|---|---|---|
| Consumer output in C# and G# | Same 41 lines | Same 41 lines |
| Type names in the source | Compiled names: `FSharpOption<T>`, `FSharpValueOption<T>`, `FSharpHandler<T>` | F# names: `'T option`, `'T voption`, `Handler<'T>` |
| Body of a member | Casts for nested case types. `NewOk`, `NewError`. | Pattern matching, `Option.map`, `with` |
| Nullness in the source | `!` where a value comes from FSharp.Core. `default!` for `Unit`. | No `!`. `'T | null` needs two constraints. `Unchecked.withNull` for `'T` with no constraint. |
| Attributes | `this` parameter | `[<Extension; Sealed; AbstractClass>]` on the type and `[<Extension>]` on each member |
| C# 14 extension properties and static extension members | Possible. 4 members. | Not possible. F# cannot author them. |
| Positions with no null state (audit) | 0 of 146 | 25 of 131 |
| Lines that are not blank and not comments | 189 | 259, plus 16 in the module form |

Three results need more words.

**Attributes in F#.** The type must be `Sealed` and `AbstractClass`.
Without these two attributes, the type is not a static class.
G# then does not see the extension methods (GS0159 for each call). C# accepts both forms.

**C# 14 members.** G# cannot call extension properties or static extension members (GS0158, GS0159).
These members help a C# consumer only.

**Positions with no null state.** The audit counts each parameter, return value, and property of a reference type as one position.
The 25 positions in the F# polyfill have a type parameter type (`'T`, `'TResult`).
F# 11 writes no null state at these positions.
C# gives no warning at such a position. G# shows a platform type (`T!`) there.
In this lab, the G# consumer gives no diagnostic for them.

**The third form: an F# extension module.** `ModuleExtensions.fs` has `[<Extension>]` on the module and on each function.
This is the shortest form in F#.

- C# and G# call these functions like the methods of the class form.
- Tupled parameters and curried parameters give the same two parameters.
- `[<CompiledName>]` gives the .NET style of names.
- A module cannot have two functions with the same name. An overload is FS0037.

**Recommendation.** The language of the polyfill makes no difference for a G# consumer.
Author the polyfill in F# if the team writes F#: the source has F# type names and pattern matching, and no `!`.
Author the polyfill in C# only if you want C# 14 extension properties.
Do not put two polyfills in scope in G#. Each extension call is then ambiguous (GS0160).

## Question 4. Nullability compatibility

### F# to C# and G#

Rule 1. Set `<Nullable>enable</Nullable>` in the F# project.
Without it, the F# compiler writes no nullable annotation.
This is also true for `T | null`.
C# then gives no warning, and G# sees platform types.

Rule 2. With `<Nullable>enable</Nullable>`, a reference type in F# is non-null in metadata.
`T | null` becomes `T?` in C# and `T?` in G#.

| Position | C# | G# |
|---|---|---|
| `null` for a non-null parameter | CS8625 for a literal. CS8604 for a variable. | No diagnostic. The run-time result is a `NullReferenceException` or a null in the data. |
| `T?` result into a non-null variable | CS8600 | GS0155 |
| Member access on a `T?` value | CS8602 | GS0158 |
| `T?` result with a value type (`firstOrDefault<int[]>`) | Plain `int`. No null state. | Plain `int32`. `== nil` is GS0129. |
| `option` | `FSharpOption<T>?`. A null check is necessary before `Value`. | `FSharpOption[T]?`. A check is necessary before `Value`. |
| `None` from FSharp.Core | No annotation. FSharp.Core has 4409 positions with no null state. | Platform type. Throws as a receiver and in a non-null variable. |

Rules for the F# source:

- `'T | null` in source needs `when 'T: not null and 'T: not struct`. C# sees `where T : class`.
- `'T | null` with no constraint exists only through `Unchecked.withNull`. C# sees `T?`.
- `isNull` in an `if` does not remove the null state (FS3261). A pattern match removes it.
- Each `option` position is nullable in metadata, because `None` is `null`.

### The audit

The audit is in `InteropLab.Cs/Audit/Audit.cs`.
It reads each public parameter, return value, and property of a reference type with `NullabilityInfoContext`.

| Assembly | Positions | Non-null | Nullable | No null state |
|---|---|---|---|---|
| `InteropLab.Fs` | 176 | 128 | 45 | 3 |
| `InteropLab.Polyfills.Cs` | 146 | 87 | 59 | 0 |
| `InteropLab.Polyfills.Fs` | 131 | 81 | 25 | 25 |
| `FSharp.Core` | 4443 | 34 | 0 | 4409 |

A position with no null state gives no warning in C#.
G# shows a platform type (`T!`) at that position.
All positions with no null state in the two F# projects have a type parameter type.

### C# to F#

The F# consumer reads the 9 C# methods in `NullabilityShapes.cs`.
That project has `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.
A clean build shows that each line is null-safe.

| C# shape | In F# |
|---|---|
| Non-null parameter `string` | `string`. `null` is FS3261. |
| `string?` parameter | `string | null` |
| `string?` return value | `string | null`. A dereference is FS3261. A pattern match removes the null state. |
| `T?` with no constraint | `string | null`, but only with an explicit type argument and an explicit annotation. |
| `T?` with `where T : class` | Same as the row above. |
| `T?` with `where T : notnull` | Same as the row above. |
| `T?` with `where T : struct` | `Nullable<T>` |
| `[AllowNull]` on a parameter | Not read. F# treats the parameter as non-null. |
| `[NotNullWhen(true)]` on an `out` parameter | Not read. The value stays `string | null`. |
| `[NotNullIfNotNull]` on a return value | Read. No warning. |

The safe form for a generic `T?` result:

```fsharp
let fromGeneric: string | null = NullabilityShapes.Unconstrained<string>("x")
let handled =
    match NullabilityShapes.Unconstrained("x") with
    | null -> "(null)"
    | nonNull -> nonNull.ToUpperInvariant()
```

Without the annotation, F# gives one warning at the call.
F# then binds the value as a non-null `string`.
A dereference later gives no warning. The null state is lost.

### Rules for compatibility

For the F# library:

1. Set `<Nullable>enable</Nullable>`.
2. Write `T | null` for each value that can be null. Add the two constraints on `'T`.
3. Remove a null state with a pattern match, not with `isNull` in an `if`.
4. Validate each argument at run time if G# code calls the library. G# does not check arguments.

For C# code that uses the library:

1. Set `<Nullable>enable</Nullable>`.
2. Keep the warnings on. Each warning marks a possible null.

For G# code that uses the library:

1. Do not depend on the compiler for an argument. Check the value before the call.
2. Use `if let`, `?.`, or `!!` for a value of type `T?`.
3. Give `None` the type `FSharpOption[T]?`. `OptionExtensions.None<T>()` returns that type.

For F# code that uses a C# library:

1. Set `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.
2. For a generic `T?` result, write an explicit type argument and an annotation, or match on the result.
3. Do not depend on `[AllowNull]` and `[NotNullWhen]`.

## Results that depend on the compiler version

The G# results are the behavior of `Gsharp.NET.Sdk` 0.6.46:

- G# gives no diagnostic for a `nil` argument of an imported method.
- G# throws `NullReferenceException` when a platform-typed nil value becomes a receiver or goes into a non-null variable.
- A member name that is a G# reserved word stops the lexer (GS0005).
- G# cannot call C# 14 extension properties or static extension members.
- Two extension methods with the same signature in scope make a call ambiguous (GS0160).

The F# results are the behavior of F# 11.0:

- Without `<Nullable>enable</Nullable>`, the F# compiler writes no nullable annotation.
- `isNull` in an `if` does not remove a null state.
- A generic `T?` result from C# loses its null state without an annotation.
- F# writes no null state at a position that has a type parameter type.
- `[<Extension>]` on an F# type needs `Sealed` and `AbstractClass` for G#.

## Sources

- G# language specification: <https://davidobando.github.io/gsharp/docs/ref/spec>
- G# CLR interop: <https://davidobando.github.io/gsharp/docs/ref/clr-interop>
- G# .NET interop tour: <https://davidobando.github.io/gsharp/docs/tour/dotnet-interop>
- G# repository: <https://github.com/DavidObando/gsharp>
- F# null values: <https://learn.microsoft.com/en-us/dotnet/fsharp/language-reference/values/null-values>
