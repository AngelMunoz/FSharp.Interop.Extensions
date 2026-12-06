# FSharp.Interop.Extensions

For **consuming an F# package from outside F#** — from C#, G#, VB, or any other .NET
language. Extension methods that make the types of FSharp.Core easy to consume from the
language you are calling from: `option`, `voption`, `Result`, `Choice`, `list`, `Map`, `Set`,
`Async`, events, and function values.

An F# library can use these types freely in its public API. Callers outside F# add this one
package, instead of writing the same helpers again for each library.

> **Not for F# callers.** F# already consumes F# directly, with pattern matching and the
> `Option`/`Result` modules. Do not add this package to an F# project. If you _author_ F# and
> want your surface to read well from other languages, use the companion skill instead:
> `npx skills add AngelMunoz/FSharp.Interop.Extensions`

## Requirements

- `net10.0`.
- FSharp.Core 10.0.100 or later. The package depends on it.
- C# 14 for the members in the namespace `FSharp.Interop.Extensions.CSharp`. Everything else
  works from C#, G#, and other CLR languages.

## Install

```text
dotnet add package FSharp.Interop.Extensions
```

## Consume

The examples assume an F# library (`MyFSharpLib`) with these shapes:

```fsharp
namespace MyFSharpLib

module Options =
    let tryParseInt (text: string) : int option = ...
    let tryParseIntValue (text: string) : int voption = ...
    let validateAge (age: int) : Result<int, string> = ...
    let classify (text: string) : Choice<int, string, bool> = ...

module Functions =
    let apply (f: int -> int) (x: int) : int = ...

module Asyncs =
    let addAsync (a: int, b: int) : Async<int> = ...

type Counter(start: int) =
    member _.RawChanged : IEvent<Handler<int>, int> = ...
    member _.Increment () : unit = ...
```

### option

```csharp
using FSharp.Interop.Extensions;
using MyFSharpLib;

var some = Options.tryParseInt("42");
var none = Options.tryParseInt("x");

bool hasValue = some.IsSome();                   // true
bool isNone = none.IsNone();                     // true

if (none.TryGetValue(out var missing))           // false
{
    Console.WriteLine(missing);
}

string noneText = none.Match(x => x.ToString(), () => "none");   // "none"
int? mapped = some.Map(x => x * 2)?.Value;                       // 84
int fallback = none.GetValueOrDefault(-1);                       // -1
```

A lambda goes directly into every combinator. No `FSharpFunc`, no static accessor, and no null
check before `Value`.

### voption and Result

```csharp
string valueNone = Options.tryParseIntValue("x").Match(x => x.ToString(), () => "none");   // "none"

var error = Options.validateAge(-1);

string described = error.Match(v => $"ok {v}", m => $"error {m}");   // "error age must not be negative"
bool hasError = error.TryGetError(out var message);                   // true
bool hasOk = Options.validateAge(36).TryGetOk(out var age);          // true, age == 36
string classified = Options.classify("42").Match(v => $"int {v}", s => $"text {s}", b => $"bool {b}");   // "int 42"
```

### Functions

An F# function value is not a delegate, so a lambda does not go into an F# parameter of a
function type by itself. `ToFSharpFunc` wraps it in one call.

```csharp
Func<int, int> doubleIt = x => x * 2;
int applied = Functions.apply(doubleIt.ToFSharpFunc(), 21);          // 42
```

### Async

```csharp
using var cts = new CancellationTokenSource();

int sum = await Asyncs.addAsync(3, 4);                                // 7. In C#, await works directly (no token).
int viaTask = await Asyncs.addAsync(3, 4).AsTask(cts.Token);          // 7. Thread pool start; forwards CancellationToken.
int immediate = await Asyncs.addAsync(3, 4).StartImmediateAsTask(cts.Token); // 7. Starts on calling thread; works in G# too.
int sync = Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5), cts.Token); // 7.

// Cold, cancellation-aware Task -> F# Async: F#'s implicit CancellationToken reaches the lambda.
var cancellable = AsyncExtensions.FromTask(async ct =>
{
    await Task.Delay(1, ct);
    return 42;
});
int fromFactory = await cancellable.StartImmediateAsTask(cts.Token);  // 42
```

Prefer the `CancellationToken` overloads whenever cancellation matters, and prefer
`AsyncExtensions.FromTask(ct => ...)` (or `factory.ToAsync()`) over `task.ToAsync()` so F#'s
implicit cancellation token reaches the underlying .NET task. `Start`, `StartImmediate`,
`StartWithContinuations`, `Ignore`, and `Catch` are also available with `CancellationToken`
overloads.

### Events

```csharp
using var subscription = counter.RawChanged.Subscribe(value => Console.WriteLine(value));
counter.Increment();
```

### Reading a collection needs no help

An F# list is an `IReadOnlyList<T>`, a Map is an `IReadOnlyDictionary<TKey, TValue>`, and a Set
is an `IReadOnlyCollection<T>`. `foreach`, the indexer, LINQ, `TryGetValue`, and `Count` work
directly.

## Create values

### Lists, maps, and sets

```csharp
using FSharp.Interop.Extensions;
using Microsoft.FSharp.Collections;

var list = new[] { 7, 8, 9 }.ToFSharpList();                 // from an array, a List<T>, any sequence
FSharpList<int> literal = [1, 2, 3];                         // a C# 12 collection expression
var consed = list.Cons(6);                                   // prepend

var map = new Dictionary<string, int> { ["a"] = 1 }.ToFSharpMap();
var fromTuples = new[] { ("a", 1), ("b", 2) }.ToFSharpMap();

FSharpSet<int> set = [3, 1, 2];                              // a collection expression
var fromArray = new[] { 3, 1, 2 }.ToFSharpSet();
```

A map has no collection expression in C#, because its type has no builder attribute. Use the
extension methods.

### Options and results

```csharp
using FSharp.Interop.Extensions;
using Microsoft.FSharp.Core;

var some = OptionExtensions.Some(42);                        // FSharpOption<int>
FSharpOption<int> implicitSome = 42;                         // the same, by an implicit conversion of FSharp.Core
FSharpOption<int>? none = OptionExtensions.None<int>();      // None, with a nullable type
FSharpOption<int>? fromNullable = ((int?)7).ToOption();      // a nullable with a value
FSharpOption<string>? fromReference = maybeName.ToOption();  // string? : None for null

var ok = FSharpResult<int, string>.NewOk(1);                 // from FSharp.Core
```

### The C# 14 form

The namespace `FSharp.Interop.Extensions.CSharp` has extension properties, static factories on
the types, and enumeration. G# cannot call these members, and C# 13 and earlier cannot use them.

```csharp
using FSharp.Interop.Extensions.CSharp;

bool hasValue = Options.tryParseInt("42").HasValue;
int valueOrDefault = Options.tryParseInt("x").ValueOrDefault;

foreach (var value in Options.tryParseInt("42"))
{
    Console.WriteLine(value);
}

var list = FSharpList<int>.From(1, 2, 3);
var set = FSharpSet<int>.From(3, 1, 2);
var map = FSharpMap<string, int>.From(("a", 1), ("b", 2));
var ok = FSharpResult<int, string>.Ok(1);
var error = FSharpResult<int, string>.Error("bad");
```

## What is in the package

| F# type                 | Read and consume                                                                                                                                           | Create values                                                     |
| ----------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- |
| `option`                | `IsSome`, `IsNone`, `TryGetValue`, `GetValueOrDefault`, `Where`, `Map`, `Bind`, `Match`, `Iterate`, `ToEnumerable`, `ToNullable`, `ToObj`, `ToValueOption` | `Some`, `None`, `OfNullable`, `OfObj`, `ToOption`                 |
| `voption`               | `IsSome`, `IsNone`, `TryGetValue`, `GetValueOrDefault`, `Where`, `Map`, `Bind`, `Match`, `Iterate`, `ToEnumerable`, `ToNullable`, `ToObj`, `ToOption`      | `Some`, `None`, `OfNullable`, `OfObj`, `ToValueOption`            |
| `Result`                | `Map`, `MapError`, `Bind`, `Match`, `TryGetOk`, `TryGetError`, `GetOkOrDefault`, `Unwrap`, `Iterate`, `ToEnumerable`, `ToOption`, `Deconstruct`            | `NewOk`, `NewError` from FSharp.Core                              |
| `Choice` (2 to 7 cases) | `Match`                                                                                                                                                    | the nested case types                                             |
| functions               | `ToFunc`, `ToFunc2`, `ToFunc3`, `ToAction`, `Invoke`, `Run`, `Apply`                                                                                       | `ToFSharpFunc` for each delegate shape (`Func` 0–3, `Action` 0–3) |
| `list`                  | `foreach`, the indexer, and LINQ work directly                                                                                                             | `ToFSharpList`, `Cons`, a collection expression                   |
| `Map`                   | `IReadOnlyDictionary` works directly                                                                                                                       | `ToFSharpMap` from pairs or tuples                                |
| `Set`                   | `IReadOnlyCollection` works directly                                                                                                                       | `ToFSharpSet`, a collection expression                            |
| `Async`                 | `AsTask` (+ `TaskCreationOptions`, `CancellationToken`), `StartImmediateAsTask`, `RunSynchronously` (+ `TimeSpan`, `CancellationToken`), `Start`, `StartImmediate`, `StartWithContinuations`, `Ignore`, `Catch`, and `await` in C# | `ToAsync` (`Task`, `Task<T>`, `Func<...>`) and `FromTask` (cold & cancellation-aware) |
| events                  | `Subscribe` for events that are not CLI events                                                                                                             |                                                                   |
| `IObserver<T>`          | `ActionObserver<T>` makes one from delegates                                                                                                               |                                                                   |

## Notes

- **The combinators have the semantics of the F# module functions.** `Map` is `Option.map`,
  `Bind` is `Option.bind`, and so on. They take a .NET delegate instead of an F# function.
- **FSharp.Core 10 converts a value to `Some` in C#.** `FSharpOption<T>` and `FSharpValueOption<T>`
  have an implicit conversion from `T` (available since FSharp.Core 9). A plain value goes into a
  parameter of an option type, and a value that may be null gives a warning (CS8604). `null` does
  not convert. It is the `None` of the parameter.
- **`None` is a null reference.** The type of an option value is nullable in every other CLR
  language. The methods accept a `None` receiver.
- **A duplicate key in a map is not an error.** The pair that comes last wins, the same as in
  `Map.ofSeq`.
- **`await` starts the computation.** An F# `Async` value is a description of a computation. To
  await the same value twice runs it twice.
- **This package is not for F# projects.** F# callers use the F#-idiomatic API of the library
  directly. `TryGetValue`, `TryGetOk`, and `TryGetError` use `[MaybeNullWhen(false)]`
  in the shape of `Dictionary<TKey, TValue>.TryGetValue` so nullable payloads in your language
  keep their nullability.

## Writing F# instead of consuming it?

Wrong document — this package is only for consuming F# from another language. If you author an
F# library and want its surface to read well from C#, G#, and other CLR languages, install the
companion skill (`npx skills add AngelMunoz/FSharp.Interop.Extensions`). It covers what only
the F# source can do — delegate twins, `[<CompiledName>]`, `[<Optional>]`, per-union `Match`,
and copy helpers — in [FSharp.Interop.Extensions](https://github.com/AngelMunoz/FSharp.Interop.Extensions).
