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

The lab has two results of its own: a library for NuGet, `FSharp.Interop.Extensions`, and a skill
for the author of an F# library. Both are at the end of this document: "The library" and "The skill".

## Build and run

```text
cd E:\InteropLab
dotnet build InteropLab.slnx
dotnet run --project lab/InteropLab.Cs --no-build
dotnet run --project lab/InteropLab.Gs --no-build
dotnet run --project lab/InteropLab.FsConsumer --no-build
dotnet test tests/FSharp.Interop.Extensions.Tests --no-build
dotnet run --project tests/FSharp.Interop.Extensions.Tests.Gs --no-build
dotnet run --project tests/FSharp.Interop.Extensions.Tests.Fs --no-build
```

The build gives 0 errors and 0 warnings.
Each consumer exits with code 0.
The 89 tests of the library pass, and each check program of the library exits with code 0.
The G# project uses the SDK `Gsharp.NET.Sdk` version 0.6.46. NuGet must be able to download that SDK.

| Part     | Version in the lab                                                                                                         |
| -------- | -------------------------------------------------------------------------------------------------------------------------- |
| .NET SDK | 11.0.100. Target framework `net10.0`. `FSharp.Interop.Extensions` and a consumer of its package are also verified under .NET SDK 10.0.404. |
| F#       | F# 11.0 (compiler 15.2.101.0) in the lab projects. `FSharp.Interop.Extensions` requires `FSharp.Core` 10.0.100 minimum.    |
| C#       | Language version 14.0. Compiler 5.12.0.                                                                                    |
| G#       | `Gsharp.NET.Sdk` 0.6.46. G# is a community language.                                                                       |

## Layout

| Folder                                   | Content                                                                                                                                                           |
| ---------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `lab/InteropLab.Fs`                      | The F# library.                                                                                                                                                   |
| `lab/InteropLab.Polyfills.Cs`            | The polyfill, authored in C#. `NullabilityShapes.cs` has 9 C# methods for question 4.                                                                             |
| `lab/InteropLab.Polyfills.Fs`            | The same polyfill, authored in F#. `ModuleExtensions.fs` has a third form.                                                                                        |
| `lab/InteropLab.Cs`                      | The C# consumer.                                                                                                                                                  |
| `lab/InteropLab.Gs`                      | The G# consumer.                                                                                                                                                  |
| `lab/InteropLab.FsConsumer`              | An F# consumer of the 9 C# methods. Warnings are errors in this project.                                                                                          |
| `src/FSharp.Interop.Extensions`          | The library for NuGet. Authored in C#.                                                                                                                            |
| `tests/FSharp.Interop.Extensions.Tests`  | 89 xUnit tests from C#. `ReadmeExamplesTests` runs each block of the README of the package. `NullabilityAuditTests` reads the null state of each public position. |
| `tests/FSharp.Interop.Extensions.Tests.Gs` | 57 checks from G#.                                                                                                                                                |
| `tests/FSharp.Interop.Extensions.Tests.Fs` | 14 checks from F#. Warnings are errors in this project.                                                                                                           |
| `.agents/skills/fsharp-clr-agnostic-api` | The skill for the author of an F# library.                                                                                                                        |

Files of the F# library:

| File             | Content                                                                                                 |
| ---------------- | ------------------------------------------------------------------------------------------------------- |
| `Shapes.fs`      | Measures, records, a reference union, a struct union, an enum, an anonymous record, a class with events |
| `Collections.fs` | `list`, `array`, `seq`, `Map`, `Set`, `ResizeArray`                                                     |
| `Options.fs`     | `option`, `voption`, `Result`, `Choice`                                                                 |
| `Functions.fs`   | Curried, tupled, and higher-order functions, and function values                                        |
| `Tuples.fs`      | Reference tuple and struct tuple                                                                        |
| `Asyncs.fs`      | `Async<int>` and `Task<int>`                                                                            |
| `Nullability.fs` | `T                                                                                                      | null` in four shapes |
| `Misc.fs`        | `ref` cell, `Lazy`, `bigint`, measures, `byref`, `outref`, `IComparer`                                  |
| `SourceFixes.fs` | The fixes that only the F# source can make                                                              |

The C# consumer and the G# consumer have the same parts:

- `Raw` uses the library with no polyfill. Each part shows what works and what fails.
- `Eased` does the same tasks with a polyfill. Two files have the same calls, one file for each polyfill.
- Other sections show the fixes in the F# source and the limits of nullability.
- `Audit` is in the C# consumer only. It reads the nullable annotations with reflection.

In the tables, "Section" is the name of an output section of a consumer.

## Question 1. Which F# types cause interop problems

| F# type or feature                                                                           | C#                                                                                                                 | G#                                                                                                   | Section                |
| -------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------- | ---------------------- |
| Module function, direct call                                                                 | OK. One method with plain parameters.                                                                              | OK. Same.                                                                                            | Functions 1            |
| Function parameter (`int -> int`)                                                            | A lambda is CS1660. A method group is CS1503. Use `FSharpFunc<T,U>.FromConverter`.                                 | A lambda is GS0159 and GS0304. Use `FromConverter`.                                                  | Functions 2            |
| Curried function parameter                                                                   | `FuncConvert.FromFunc` works.                                                                                      | `FuncConvert.FromFunc` is GS0154. Nested `FromConverter` calls work.                                 | Functions 3            |
| `unit` in a function parameter                                                               | `FuncConvert.FromFunc` and `FromAction` work.                                                                      | `FuncConvert` is GS0154. Use `FromConverter` and the type `Unit`.                                    | Functions 4            |
| Function value that is a property                                                            | A `FSharpFunc<T,U>` property. Call `Invoke` for each parameter.                                                    | Same.                                                                                                | Functions 5            |
| Partial application of a method                                                              | CS7036                                                                                                             | GS0159                                                                                               | Functions 6            |
| `option`                                                                                     | The type is `FSharpOption<T>?`. `some.IsSome` is CS1546. `none.Value` throws `NullReferenceException`.             | The type is `FSharpOption[T]?`. `some.Value` is GS0158. `FSharpOption[T].None` throws as a receiver. | Options                |
| `voption`                                                                                    | OK. A struct with `IsValueSome` and `Value`.                                                                       | OK.                                                                                                  | Options                |
| `Result`                                                                                     | OK. `IsOk`, `IsError`, `ResultValue`, `ErrorValue`.                                                                | OK.                                                                                                  | Options                |
| Wrong field of `Result` or of a struct union                                                 | Gives `null` or the default value. No exception.                                                                   | Same.                                                                                                | Options, Shapes        |
| `Choice`                                                                                     | OK. Nested case types and type patterns.                                                                           | OK. `is` with a smart cast.                                                                          | Options                |
| `list`                                                                                       | `foreach`, indexer, and LINQ are OK. `list.Count` is CS1503. Use `Length`.                                         | `for`, indexer, LINQ, `Count`, and `Length` are OK.                                                  | Collections            |
| `Map`, `Set`                                                                                 | OK. `IReadOnlyDictionary<K,V>` and `IReadOnlyCollection<T>`. `Add` and `Remove` return a new collection.           | OK.                                                                                                  | Collections            |
| `seq`, `array`, `ResizeArray`                                                                | OK. Standard .NET types.                                                                                           | OK.                                                                                                  | Collections            |
| Record                                                                                       | OK. The properties are read-only. Mutation is CS0200. `==` is reference equality. `Equals` is structural equality. | OK. Mutation is GS0127. `with` is GS0161.                                                            | Shapes                 |
| Reference union                                                                              | OK. Nested case types and type patterns.                                                                           | OK. `is` with a smart cast.                                                                          | Shapes                 |
| Struct union                                                                                 | OK. No nested case types. Use the `Is*` properties.                                                                | Same.                                                                                                | Shapes                 |
| Anonymous record                                                                             | The compiled name contains `<` and `>`. Only `var` can hold the value.                                             | Same, with `let` type inference.                                                                     | Shapes                 |
| Reference tuple                                                                              | `System.Tuple`. A tuple parameter becomes separate parameters (CS7036).                                            | `System.Tuple`. No deconstruction. A tuple parameter becomes separate parameters (GS0159).           | Tuples                 |
| Struct tuple                                                                                 | `ValueTuple`.                                                                                                      | A G# tuple is a `ValueTuple`.                                                                        | Tuples                 |
| `Async<T>`                                                                                   | `await` is CS1061. Use `FSharpAsync.StartAsTask`.                                                                  | `await` is GS0133. Same fix.                                                                         | Async                  |
| Optional argument (`?amount: int`)                                                           | CS7036. Pass `null` or a value.                                                                                    | GS0159. Pass `nil` or a value.                                                                       | Shapes                 |
| `[<CLIEvent>]` event                                                                         | OK. `+=` works.                                                                                                    | OK.                                                                                                  | Shapes                 |
| `IEvent` with no attribute                                                                   | `Add` is CS1061. The event is `IObservable<T>`.                                                                    | `Add` is GS0159.                                                                                     | Shapes                 |
| Member name that is a G# reserved word (`map`, `select`, `go`)                               | OK.                                                                                                                | GS0005. Reflection works.                                                                            | Shapes                 |
| Lower-case name (`tryParseInt`, `radius`)                                                    | The name stays lower case.                                                                                         | Same.                                                                                                | Fixes in the F# source |
| Enum, struct record, measures, `bigint`, `Lazy`, `ref`, `byref`, `outref`, object expression | OK.                                                                                                                | OK.                                                                                                  | Shapes, Misc           |

Four results need more words.

**Collections in C#.** A C# 12 collection expression builds an F# list and an F# set: `FSharpList<int> list = [7, 8, 9];`.
FSharp.Core 10 has a `CollectionBuilder` attribute on both types (available since FSharp.Core 9).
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

| Area                 | Members                                                                                                                                                                                 |
| -------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `option`             | `IsSome`, `IsNone`, `GetValueOrDefault` (2), `Where`, `Map`, `Bind`, `Match`, `Iterate`, `ToEnumerable`, `ToNullable`, `ToObj`, `ToValueOption`. Static: `OfNullable`, `OfObj`, `None`. |
| `voption`            | `IsSome`, `IsNone`, `GetValueOrDefault`, `Map`, `Match`, `ToOption`, `ToNullable`                                                                                                       |
| `Result`             | `Map`, `MapError`, `Bind`, `Match`, `GetOkOrDefault`, `Unwrap`, `Iterate`, `ToOption`                                                                                                   |
| `Choice`             | `Match` (2 cases and 3 cases)                                                                                                                                                           |
| Functions            | `ToFSharpFunc` (6 delegate types), `ToFunc`, `ToFunc2`, `Invoke` (3), `Run`, `Apply`                                                                                                    |
| Collections          | `ToFSharpList`, `ToFSharpMap`, `ToFSharpSet`, `Cons`, `AsReadOnlyCollection`                                                                                                            |
| `Async`              | `AsTask` (2), `ToAsync`                                                                                                                                                                 |
| Events               | `Subscribe`                                                                                                                                                                             |
| Types of the library | `WithAge`, `WithName`, `Match` for `Shape` and `SShape`, `GetMap`                                                                                                                       |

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

| Problem                          | Fix in F#                                                                                | Result in C# and G#                   | Where                                            |
| -------------------------------- | ---------------------------------------------------------------------------------------- | ------------------------------------- | ------------------------------------------------ |
| Function parameter               | An overload that takes a delegate: `Validate(check: Func<int, Result<int,string>>, age)` | A lambda goes directly into the call. | `SourceFixes.fs`                                 |
| Optional argument                | `[<Optional; DefaultParameterValue(1)>]`                                                 | The argument is optional.             | `SourceFixes.fs`                                 |
| Lower-case name                  | `[<CompiledName("GetAnswer")>]`                                                          | The name is in .NET style.            | `SourceFixes.fs`                                 |
| `Async<T>`                       | Return `Task<T>` from the library.                                                       | `await` works with no polyfill.       | `Asyncs.fs`: `addTask`                           |
| Event with no `Add`              | `[<CLIEvent>]`                                                                           | `+=` works.                           | `Shapes.fs`: `Changed`                           |
| G# reserved word                 | Change the member name in F#.                                                            | G# reads the member.                  | Not in the lab. `Widget` shows the problem.      |
| Anonymous record in a public API | Use a named record.                                                                      | C# and G# can write the type name.    | Not in the lab. `coordinates` shows the problem. |

The first fix has a cost that the lab did not see, because only the C# and G# consumers call `Validator`.
The two overloads have one name in F#. From F#, a call with a lambda or with a named function is FS0041.
Two names in F#, with one `[<CompiledName>]`, give F# callers a bare lambda again. See "The skill".

The second fix has a shorter form, which the lab does not use. `[<Optional>]` on a `?` argument
makes the argument optional in C# and in G# too, with no default value. F# callers then leave it out
as well. See "The skill".

## Question 3. C# or F# as the language for a polyfill

Both polyfills have the same 60 members with the same signatures. A reflection diff shows this.
The C# polyfill has 4 more members. The F# polyfill has 3 more members in the module form.

| Criterion                                               | C# author                                                                     | F# author                                                                             |
| ------------------------------------------------------- | ----------------------------------------------------------------------------- | ------------------------------------------------------------------------------------- |
| Consumer output in C# and G#                            | Same 41 lines                                                                 | Same 41 lines                                                                         |
| Type names in the source                                | Compiled names: `FSharpOption<T>`, `FSharpValueOption<T>`, `FSharpHandler<T>` | F# names: `'T option`, `'T voption`, `Handler<'T>`                                    |
| Body of a member                                        | Casts for nested case types. `NewOk`, `NewError`.                             | Pattern matching, `Option.map`, `with`                                                |
| Nullness in the source                                  | `!` where a value comes from FSharp.Core. `default!` for `Unit`.              | No `!`. `'T                                                                           | null`needs two constraints.`Unchecked.withNull`(F# 11) for`'T` with no constraint. |
| Attributes                                              | `this` parameter                                                              | `[<Extension; Sealed; AbstractClass>]` on the type and `[<Extension>]` on each member |
| C# 14 extension properties and static extension members | Possible. 4 members.                                                          | Not possible. F# cannot author them.                                                  |
| Positions with no null state (audit)                    | 0 of 146                                                                      | 25 of 131                                                                             |
| Lines that are not blank and not comments               | 189                                                                           | 259, plus 16 in the module form                                                       |

Three results need more words.

**Attributes in F#.** The type must be `Sealed` and `AbstractClass`.
Without these two attributes, the type is not a static class.
G# then does not see the extension methods (GS0159 for each call). C# accepts both forms.

**C# 14 members.** G# cannot call extension properties or static extension members (GS0158, GS0159).
These members help a C# consumer only.

**Positions with no null state.** The audit counts each public constructor parameter, method parameter, return value, property, and field of a reference type as one position.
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

| Position                                                | C#                                                                | G#                                                                                      |
| ------------------------------------------------------- | ----------------------------------------------------------------- | --------------------------------------------------------------------------------------- |
| `null` for a non-null parameter                         | CS8625 for a literal. CS8604 for a variable.                      | No diagnostic. The run-time result is a `NullReferenceException` or a null in the data. |
| `T?` result into a non-null variable                    | CS8600                                                            | GS0155                                                                                  |
| Member access on a `T?` value                           | CS8602                                                            | GS0158                                                                                  |
| `T?` result with a value type (`firstOrDefault<int[]>`) | Plain `int`. No null state.                                       | Plain `int32`. `== nil` is GS0129.                                                      |
| `option`                                                | `FSharpOption<T>?`. A null check is necessary before `Value`.     | `FSharpOption[T]?`. A check is necessary before `Value`.                                |
| `None` from FSharp.Core                                 | No annotation. FSharp.Core has 4497 positions with no null state. | Platform type. Throws as a receiver and in a non-null variable.                         |

Rules for the F# source:

- `'T | null` in source needs `when 'T: not null and 'T: not struct`. C# sees `where T : class`.
- `'T | null` with no constraint exists only through `Unchecked.withNull` (F# 11 / `FSharp.Core` 11 only; FS0039 on F# 10). C# sees `T?`.
- `isNull` in an `if` does not remove the null state (FS3261). A pattern match removes it.
- Each `option` position is nullable in metadata, because `None` is `null`.

### The audit

The audit is in `lab/InteropLab.Cs/Audit/Audit.cs`.
It reads each public constructor parameter, method parameter, return value, property, and field of a reference type with `NullabilityInfoContext`.

| Assembly                    | Positions | Non-null | Nullable | No null state |
| --------------------------- | --------- | -------- | -------- | ------------- |
| `InteropLab.Fs`             | 181       | 131      | 46       | 4             |
| `InteropLab.Polyfills.Cs`   | 146       | 87       | 59       | 0             |
| `InteropLab.Polyfills.Fs`   | 131       | 81       | 25       | 25            |
| `FSharp.Interop.Extensions` | 208       | 132      | 74       | 2             |
| `FSharp.Core`               | 4531      | 34       | 0        | 4497          |

A position with no null state gives no warning in C#.
G# shows a platform type (`T!`) at that position.
All positions with no null state in the two F# projects have a type parameter type.
The row of the library comes from the test `NullabilityAuditTests`, which runs the same audit.
Its 2 positions are on the compiled form of two static extension members of C# 14. See "The library".

### C# to F#

The F# consumer reads the 9 C# methods in `NullabilityShapes.cs`.
That project has `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.
A clean build shows that each line is null-safe.

| C# shape                                                      | In F#                                                                                                                                                 |
| ------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------- |
| Non-null parameter `string`                                   | `string`. `null` is FS3261.                                                                                                                           |
| `string?` parameter                                           | `string                                                                                                                                               | null`                                                                      |
| `string?` return value                                        | `string                                                                                                                                               | null`. A dereference is FS3261. A pattern match removes the null state.    |
| `T?` with no constraint                                       | `string                                                                                                                                               | null`, but only with an explicit type argument and an explicit annotation. |
| `T?` with `where T : class`                                   | Same as the row above.                                                                                                                                |
| `T?` with `where T : notnull`                                 | Same as the row above.                                                                                                                                |
| `T?` with `where T : struct`                                  | `Nullable<T>`                                                                                                                                         |
| `T?` with no constraint, at a call with a value-type argument | FS3265 at the call. F# has no `int \| null`, so the null state of that value is not reported correctly. (`[MaybeNullWhen(false)] out T` avoids this.) |
| `[AllowNull]` on a parameter                                  | Not read. F# treats the parameter as non-null.                                                                                                        |
| `[NotNullWhen(true)]` on an `out` parameter                   | Not read. The value stays `string                                                                                                                     | null`.                                                                     |
| `[NotNullIfNotNull]` on a return value                        | Read in F# 11 (no warning). Not read in F# 10 (FS3261).                                                                                               |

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
3. Do not depend on `[AllowNull]` and `[NotNullWhen]` (or `[NotNullIfNotNull]` on F# 10).
4. Do not call a member that has an unconstrained `T?` with a value-type argument. The call is FS3265. Use pattern matching instead.

## The library: FSharp.Interop.Extensions

The two polyfills answer question 3. They stay as they are, with their 60 members for the types of
the lab. The library is the version for NuGet. It has only the types of FSharp.Core, so that each F#
library can use it. Its callers add one package, instead of a polyfill for each library.

| Property               | Value                                                                                                  |
| ---------------------- | ------------------------------------------------------------------------------------------------------ |
| Package id             | `FSharp.Interop.Extensions`                                                                            |
| Version                | 0.1.0                                                                                                  |
| Target framework       | `net10.0`                                                                                              |
| Dependency             | `FSharp.Core` 10.0.100                                                                                 |
| Language of the source | C# 14, with `<Nullable>enable</Nullable>` and warnings as errors                                       |
| Namespaces             | `FSharp.Interop.Extensions` for every language. `FSharp.Interop.Extensions.CSharp` for the C# 14 form. |
| In the package         | The assembly, its XML documentation, and a README for NuGet                                            |

The language is C#, because only C# can author the members of the C# 14 form (question 3).
Nothing in C# 15 changes the package. Its attribute for a checked `switch` goes on the type
itself, which is in FSharp.Core, and its `with(...)` reaches the builder of a type, not an
extension method. The two features matter for the F# source. See "The skill".

### Members

| Kind                                                                                                        | Count | Languages  |
| ----------------------------------------------------------------------------------------------------------- | ----- | ---------- |
| Extension methods, such as `TryGetValue` and `ToFSharpList`                                                 | 81    | C#, G#, F# |
| Static helpers: `Some`, `None`, `OfNullable`, `OfObj`                                                       | 8     | C#, G#, F# |
| Extension properties `HasValue` and `ValueOrDefault`                                                        | 4     | C# 14      |
| `GetEnumerator` on `option` and `voption`, for `foreach`                                                    | 2     | C# 14      |
| Static factories: `From` on `FSharpList`, `FSharpSet`, and `FSharpMap`. `Ok` and `Error` on `FSharpResult`. | 9     | C# 14      |

The type `ActionObserver<T>` is public too. It makes an `IObserver<T>` from delegates.
The README of the package has a table with each member: `src/FSharp.Interop.Extensions/README.md`.

The library has these members, and the polyfills of the lab do not:

- `TryGetValue` for `option` and `voption`. `TryGetOk` and `TryGetError` for `Result`. Each uses `[MaybeNullWhen(false)]` in the shape of `Dictionary<TKey, TValue>.TryGetValue` so nullable C# payloads keep their nullability.
- `GetAwaiter` for `Async<T>`, so that `await` works in C#. G# still needs `AsTask` (GS0133). `ToAsync` for non-generic `Task` (`FSharpAsync<Unit>`).
- `Match` for `Choice` with 4 to 7 cases. The lab has 2 and 3.
- `Deconstruct` and `ToEnumerable` for `Result`.
- For `voption`: `Where`, `Bind`, `Iterate`, `ToEnumerable`, and `ToObj`.
- For functions: `ToFSharpFunc` for `Action<T1, T2>` and `Action<T1, T2, T3>`, `ToFunc` for `FSharpFunc<Unit, TResult>`, and `ToFunc3`. Multi-arg `ToFSharpFunc` uses `FuncConvert.FromFunc` and multi-arg `Invoke` / `ToFunc2` use `InvokeFast`.
- `Some` for both option types. `ToOption` and `ToValueOption` from a `Nullable<T>`, or from a reference that can be null.
- The type `ActionObserver<T>` (rethrows `OnError` via `ExceptionDispatchInfo.Throw` to preserve the original stack trace).
- In the C# 14 form: `HasValue` and `ValueOrDefault` for `voption`, `GetEnumerator` for both option types, `From` for `FSharpSet` and `FSharpMap` (including `IEnumerable<(TKey, TValue)>`), and `Ok` and `Error` for `FSharpResult`.

The lab polyfills also have members for the types of the lab, such as `WithAge` and `Match` for
`Shape`. The library has none of these. A member for a type of one library does not belong in a
package for every library. The skill shows how the F# source makes them.

### Checks

| Check                                      | Command                                                                         | Result                                                                                                                    |
| ------------------------------------------ | ------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Build of the solution                      | `dotnet build InteropLab.slnx`                                                  | 0 errors, 0 warnings                                                                                                      |
| Tests from C#                              | `dotnet test tests/FSharp.Interop.Extensions.Tests`                                   | 89 tests pass                                                                                                             |
| Each line of the library runs in the tests | `dotnet test tests/FSharp.Interop.Extensions.Tests --collect "XPlat Code Coverage"`   | 100% of the lines                                                                                                         |
| Checks from G#                             | `dotnet run --project tests/FSharp.Interop.Extensions.Tests.Gs`                       | 57 checks pass. Exit code 0.                                                                                              |
| Checks from F#                             | `dotnet run --project tests/FSharp.Interop.Extensions.Tests.Fs`                       | 14 checks pass. Exit code 0.                                                                                              |
| Package                                    | `dotnet pack src/FSharp.Interop.Extensions -c Release`                              | `bin/Release/FSharp.Interop.Extensions.0.1.0.nupkg` (dependency `FSharp.Core` 10.0.100), and a `.snupkg` with the symbols |
| The package in a new app                   | A local NuGet feed. One new C# app with warnings as errors, and one new G# app. | Both build and run. The DLL in each app is the DLL of the package.                                                        |

The three test projects call the members through the F# API of the lab, `InteropLab.Fs`.
Each failed check adds 1 to the exit code of a check program. One injected failure in each program
gave the exit code 1.

### Results from the work on the library

| Result                                                                                                                                                                                                                                    | Where                                                                                         |
| ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| C# does not infer `T` of a `Nullable<T>` parameter from an `int`. `5.ToOption()` is CS0452, and `OfNullable(5)` is CS0411. Write `((int?)5).ToOption()` or `Some(5)`.                                                                     | `OptionTests.cs`                                                                              |
| A map from a sequence with a duplicate key is no error. The pair that comes last wins, the same as in `Map.ofSeq`.                                                                                                                        | `CollectionTests.cs`                                                                          |
| An instance method wins over an extension method with the same name, when the argument fits. `IObservable<T>.Subscribe` wins over the extension `Subscribe`.                                                                              | `AsyncAndEventTests.cs`                                                                       |
| Two static extension members for two receiver types in one class collide (CS0111). One class for each receiver type.                                                                                                                      | `src/FSharp.Interop.Extensions/CSharp/CollectionFactories.cs`                                     |
| `TryGetValue`, `TryGetOk`, and `TryGetError` use `[MaybeNullWhen(false)] out T` instead of `[NotNullWhen(true)] out T?`. That preserves nullable C# payloads (`FSharpOption<string?>`) and avoids `FS3265` on value-type arguments in F#. | `OptionExtensions.cs`, `ResultExtensions.cs`, `tests/FSharp.Interop.Extensions.Tests.Fs/Program.fs` |
| The compiled form of a static extension member has no null state for a parameter of a type parameter type. `ResultFactories.Ok` and `ResultFactories.Error` are the 2 positions of the library.                                           | `NullabilityAuditTests.cs`                                                                    |

### Before the first publish

- The package has no license.
- The project has no `Authors`. NuGet writes the package id as the author.
- The package id was free on nuget.org on 2026-12-05.

## The skill: fsharp-clr-agnostic-api

The skill is for the author of an F# library targeting C# and G# consumers, in any repository. It
has the rules that only the F# source can apply, the package for the rest, and a way to check both.
A coding agent loads it when a user writes, reviews, or fixes a public F# API for other languages.

| File in `.agents/skills/fsharp-clr-agnostic-api/` | Content                                                                                                                                                                                                                                       |
| ------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `SKILL.md`                                        | The workflow and the rules: project settings, names, functions, optional arguments, `option` and `Result`, collections, records, unions, interfaces, events, async, nullability, the package.                                                 |
| `references/diagnostics.md`                       | A diagnostic in C#, in G#, or in F#, with the fix in the F# source.                                                                                                                                                                           |
| `references/gsharp.md`                            | The reserved words of G#, what G# can call, what G# passes for an omitted optional argument, nil and null, and the syntax of a consumer.                                                                                                      |
| `references/csharp-15.md`                         | The two features of C# 15 (.NET 11 SDK+) that matter for an F# library: a union that C# checks in a `switch`, and `with(...)` for a collection.                                                                                               |
| `assets/consumers/`                               | A C#, a G#, and an optional F# consumer project to copy. Each check prints `ok` or `FAIL`. The exit code is the number of failed checks.                                                                                                      |
| `scripts/nullability-audit.cs`                    | The audit of question 4, for any assembly: `dotnet run --file nullability-audit.cs -- <assembly.dll>`. Audits public constructors, methods, properties, and fields. On `InteropLab.Fs` it prints the row of the audit table: 181, 131, 46, 4. |

Each rule of the skill was compiled. Every block of F# in `SKILL.md` was copied into one library,
which builds with `<Nullable>enable</Nullable>` and with warnings as errors. Each call in the tables
below was made from C#, from G#, and from F#. The rules that are not in the tables above are these.

| In F#                                                                                                                                                                                      | In C# and in G#                                                                                                                                                                                                                                                     |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `<DisableImplicitFSharpCoreReference>true</DisableImplicitFSharpCoreReference>` with `FSharp.Core` `10.0.100`                                                                              | Pins the compiled assembly to `FSharp.Core 10.0.0.0` even when building on the .NET 11 SDK.                                                                                                                                                                         |
| `[<Optional>] ?name: string, [<Optional>] ?age: int`                                                                                                                                       | Optional in C# and in G#: `ada.With()`, `ada.With("Alan", 37)`, `ada.With(age: 37)`, and `ada.With(age: null)`. The parameter stays `FSharpOption<T>`, or `FSharpValueOption<T>` with `[<Struct>]`. With no attribute, the argument is required: CS7036 and GS0159. |
| A plain value where an `option` or a `voption` is expected                                                                                                                                 | C# and G# convert it to `Some`. The two types in FSharp.Core 10 have `op_Implicit` (available since FSharp.Core 9). `FSharpOption<string>.Some(null)` is CS8625 in C#, and GS0155 in G#.                                                                            |
| `[<Optional; DefaultParameterValue(null: string \| null)>]` on a `string \| null` parameter, and `[<Optional; DefaultParameterValue(new Nullable<int>())>]` on a `Nullable<int>` parameter | `string? name = null` and `int? age = null`. In G#, the defaults are needed. Without one, G# passes `""` for the string, and a G# caller that omits the value type gets `InvalidProgramException` at run time.                                                      |
| `[<Optional; DefaultParameterValue(37)>] ?age: int`                                                                                                                                        | No diagnostic. C# and G# pass `37` where the method expects an option. F# passes `None`.                                                                                                                                                                            |
| The method body of an `[<Optional>] ?x` argument, left out by the caller, or given `null` or `nil`                                                                                         | `None`, from C#, from G#, and from F#. `Some null` has one way in: an F# caller with `<Nullable>enable</Nullable>` off.                                                                                                                                             |
| `member this.Deconstruct(name: outref<string>, age: outref<int>)` on a record                                                                                                              | `var (name, age) = person;` With `byref`, C# gives CS1620 and CS8129.                                                                                                                                                                                               |
| The fields of a record in PascalCase                                                                                                                                                       | The properties are `Name` and `Age`. The parameters of the constructor are `name` and `age`: `new Person(name: "Ada", age: 36)`. `Name:` is CS1739.                                                                                                                 |
| `[<Struct>]` record with a non-null `string` field                                                                                                                                         | `default` in C# and `StructTag()` in G# leave the field as `null`/`nil` despite `<Nullable>enable</Nullable>`.                                                                                                                                                      |
| `Circle of Radius: float`                                                                                                                                                                  | The property `Radius` on the nested type `Shape.Circle`. `NewCircle` gives the base type `Shape`. In F#, a named construction with the old name is FS3174.                                                                                                          |
| `[<CollectionBuilder>]` on a type, and a builder type with `Create(ReadOnlySpan<'T>)`                                                                                                      | `Bag<int> bag = [1, 2, 3];`                                                                                                                                                                                                                                         |
| A constructor with no parameters, `IEnumerable<'T>`, and an `Add` method                                                                                                                   | `new Collector<int> { 1, 2, 3 };`                                                                                                                                                                                                                                   |
| `[<Sealed; AbstractClass; Extension>]` with a `Match` that takes a delegate for each case                                                                                                  | `shape.Match(r => ..., (w, h) => ..., () => ...)` in C# and in G#.                                                                                                                                                                                                  |
| Explicit interface implementation (`interface IDisposable`) without a forwarding member                                                                                                    | `raw.Dispose()` is CS1061 in C# and GS0577 in G#. Adding `member _.Dispose() = ...` makes `Dispose()` callable directly.                                                                                                                                            |
| A member named `range`, `guard`, or `sequence`                                                                                                                                             | GS0005, the same as `map`, `select`, and `go`.                                                                                                                                                                                                                      |
| A lower-case name that is a reserved word of G#, with a PascalCase `[<CompiledName>]`                                                                                                      | G# and C# see `Select`. F# callers keep `select`.                                                                                                                                                                                                                   |
| A member named `add`, `remove`, `with`, or `base`                                                                                                                                          | No diagnostic in G#. These are contextual words of G#.                                                                                                                                                                                                              |
| `[<AutoOpen>]` module and `[<CompilationRepresentation(CompilationRepresentationFlags.ModuleSuffix)>]`                                                                                     | `[<AutoOpen>]` is F#-only (C# and G# qualify with the module name). `ModuleSuffix` compiles as `<Name>Module`.                                                                                                                                                      |
| `[<IsClosedType>]` on a union. The F# library declares the attribute `internal`, because `net10.0` does not have it.                                                                       | In C# 15 (.NET 11 SDK+), a `switch` expression over the case types is checked. A missing case is CS8509. A case with no field cannot take part (CS8846). In C# 14, nothing changes.                                                                                 |
| A builder with a second `Create` method, with arguments before the span                                                                                                                    | In C# 15 (.NET 11 SDK+), `[with(comparer), "a"]`. In C# 14, `with(...)` is CS9327.                                                                                                                                                                                  |
| `let add (a: int, b: int)` in a module, and `static member Add(a: int, b: int)` in a type                                                                                                  | `add(int a, int b)`. Curried arguments give the same shape. In F#, the call is `add (1, 2)`.                                                                                                                                                                        |
| A public type named `Math` or `Action`                                                                                                                                                     | CS0104 in C#, and GS0547 in G#, at each use of the name.                                                                                                                                                                                                            |
| `[<CompiledName("Cart")>]` on `type cart()`, and `[<CompiledName("Add")>]` on `member _.add`                                                                                               | The type `Cart` and the member `Add`. F# callers keep `cart` and `add`.                                                                                                                                                                                             |
| `[<CompiledName>]` on a module, on a record field, and on an event member                                                                                                                  | No effect, and no diagnostic. `module prices`, the field `amount`, and `changed` of `[<CLIEvent>]` keep those names.                                                                                                                                                |
| `[<CLIEvent>]` on an `IEvent<'T>` member                                                                                                                                                   | `+=` in C# and in G#. The handler has the type `FSharpHandler<'T>`: `(object sender, 'T args)`.                                                                                                                                                                     |
| Two functions in a module with one `[<CompiledName>]` that differs from each F# name                                                                                                       | One name in C# and in G#, with two overloads. In G#, a lambda needs its parameter type: `MapPrice((x int32) -> x * 2, 10)`. `x -> x * 2` is GS0159 with GS0304.                                                                                                     |
| A member named `double`, a keyword of C#                                                                                                                                                   | A parse error in C#: CS1525 or CS1073. The caller writes `@double`.                                                                                                                                                                                                 |
| `if isNull (box value) then nullArg (nameof value)` for a `'T` with no constraint                                                                                                          | Compiles with `<Nullable>enable</Nullable>`. C# gets `ArgumentNullException` for `null!`.                                                                                                                                                                           |

These results are about the F# caller, and about the F# source.

| In F#                                                                                   | Result                                                                                                                                                             |
| --------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Two members with one name: the function form and the delegate form                      | C# and G# pass a lambda. F# gets FS0041 for a lambda and for a named function. Only a `Func` value goes in.                                                        |
| Two names in F#, and `[<CompiledName>]` with the same name on the delegate form         | C# and G# see one name. F# sees two names. A bare lambda goes into the twin of a type. For a module function, it is FS0002: the caller writes `Func<_, _>(...)`.   |
| A member with curried arguments, and another member with the same name                  | FS0439. A member with overloads takes tupled arguments.                                                                                                            |
| A function with tupled arguments, applied to one argument: `add 1`                      | FS0001. The call is `add (1, 2)`.                                                                                                                                  |
| `Some 37` for a `?age: int` argument: `ada.With(Some 37)`, or `ada.With(age = Some 37)` | FS0001. The caller writes `ada.With(37)`, `ada.With(age = 37)`, or `ada.With(?age = Some 37)`. For `[<Struct>] ?age: int`, the last form is `?age = ValueSome 37`. |
| `null` for a `?name: string` argument: `ada.With(null, 37)`                             | FS3261 with `<Nullable>enable</Nullable>`. Without it, the method receives `Some null`.                                                                            |
| `?name = name                                                                           | > Option.ofObj` in a call                                                                                                                                          | FS0734. The expression needs parentheses, or a `let` first. |
| `[<CompiledName("adjust")>]` on `adjust` and on `adjustFunc`, in a module               | FS0037. A compiled name cannot be the F# name of the other function. In a type, the same form compiles.                                                            |
| An optional argument before a required one                                              | FS1212. The optional arguments come last.                                                                                                                          |
| `isNull v` where F# knows that `v` is not null, such as `v` out of `Some`               | FS3261. Write `isNull (v: string \| null)` or `Object.ReferenceEquals(v, null)`.                                                                                   |

In G#, `await` in `Main` is GS0574. The body goes into an `async func`, and `Main` calls it with `.Result`.

**Test of the skill.** The skill was tested three times, with three prompts each time. Each prompt
ran in a new context, on a scratch project outside the repository. The prompts were:

1. Make a small F# library comfortable from C#, and from G# when that is cheap.
2. Explain and fix two errors of a C# caller: CS1660 and CS1061.
3. Review a file that a G# developer cannot use, and fix it.

Each of the nine runs loaded the skill, and ended with clean builds of the consumers that it built.
The first round gave the four results for the F# caller, the names of the constructor parameters,
GS0574, and the note that the package is not on nuget.org. The second round used the consumer
templates and the audit script of the skill.

The third round ran after the rules for functions and for optional arguments changed. All of its
checks pass: 20 in C#, 18 in G#, and 16 in F# for the first prompt; a clean C# build and 5 checks
in F# for the second; 11 in G#, 7 in F#, and 1 in C# for the third. That round gave the limits of
`[<CompiledName>]`, the parameter type of a G# lambda where overloads share a name, FS0037 on a
shared compiled name, and `dotnet run --file` for the audit script. Each was compiled again before
it went into the skill.

## Results that depend on the compiler version

The G# results are the behavior of `Gsharp.NET.Sdk` 0.6.46:

- G# gives no diagnostic for a `nil` argument of an imported method.
- G# throws `NullReferenceException` when a platform-typed nil value becomes a receiver or goes into a non-null variable.
- A member name that is a G# reserved word stops the lexer (GS0005).
- G# cannot call C# 14 extension properties or static extension members.
- Two extension methods with the same signature in scope make a call ambiguous (GS0160).
- G# cannot call `GetAwaiter` as an extension method. `await` on an F# `Async<T>` is still GS0133. Use `AsTask`.

The C# results are the behavior of the C# compiler 5.12.0, unless a result names another version:

- A `net10.0` project gets C# 14 by default, in the .NET 11 SDK too. C# 15 is the default for `net11.0`. The .NET 10 SDK has no C# 15: `-p:LangVersion=15` is CS1617 there.
- With language version 15, the compiler reads `IsClosedTypeAttribute` on a type from another assembly, with the attribute type declared in that assembly. With language version 14, it gives no check of a `switch`, and it refuses a subclass of the type in the same way (CS9382).
- A collection expression for an F# type needs a `CollectionBuilder` attribute on the type. `FSharpList<T>` and `FSharpSet<T>` have one in FSharp.Core 10 (available since FSharp.Core 9). `FSharpMap<K,V>` has none.
- C# does not infer `T` of a `Nullable<T>` parameter from a value that is not nullable (CS0452, CS0411).
- A static extension member is compiled to a static method on the container class. That method has no null state for a parameter of a type parameter type.

The F# results are the behavior of F# 11.0 (with F# 10.0 differences noted):

- `Unchecked.withNull` and `[NotNullIfNotNull]` support were added in F# 11. On F# 10 (.NET 10 SDK), `Unchecked.withNull` is FS0039 and `[NotNullIfNotNull]` is ignored (FS3261).
- Without `<Nullable>enable</Nullable>`, the F# compiler writes no nullable annotation.
- `isNull` in an `if` does not remove a null state.
- A generic `T?` result from C# loses its null state without an annotation.
- A C# member with an unconstrained `T?`, called with a value-type argument, is FS3265.
- F# writes no null state at a position that has a type parameter type.
- `[<Extension>]` on an F# type needs `Sealed` and `AbstractClass` for G#.
- A function that returns a lambda is compiled to one static method with all the parameters. `multiplyBy` has the parameters `factor` and `x`, and `makeAdder` has three. Only a parameter of a function type is a `FSharpFunc`: `apply(f, x)`. A caller needs `ToFSharpFunc` only for an argument of a function type.
- Two members with one name in F#, the function form and the delegate form, make a call from F# with a lambda or with a named function FS0041.
- A member with curried arguments cannot have an overload. The diagnostic is FS0439.

## Sources

- G# language specification: <https://davidobando.github.io/gsharp/docs/ref/spec>
- G# CLR interop: <https://davidobando.github.io/gsharp/docs/ref/clr-interop>
- G# .NET interop tour: <https://davidobando.github.io/gsharp/docs/tour/dotnet-interop>
- G# repository: <https://github.com/DavidObando/gsharp>
- F# null values: <https://learn.microsoft.com/en-us/dotnet/fsharp/language-reference/values/null-values>
