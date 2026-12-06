# FSharp.Interop.Extensions

Two deliverables for F# on the CLR. Pick by what you are doing — they are not interchangeable.

| You are… | Use | Why |
|---|---|---|
| **Writing F#** that the wider .NET ecosystem will touch | The **skill** | Add a thin interop edge layer beside your idiomatic F# so other languages can call it without friction. |
| **Consuming an F# package from outside F#** (from C#, G#, VB, …) | The **library** | Extension methods that make FSharp.Core types feel native in the language you are calling from. |

F# calling F# needs neither. F# already consumes F# directly — pattern matching, the `Option`/`Result` modules, and F#-idiomatic APIs. The library is not an F# package, and no part of this repository presents it as one. (The F# projects under `lab/` exist only to probe compiler and nullability behaviour.)

## 1. For F# authors: the skill

`fsharp-clr-agnostic-api` teaches a coding agent how to author F# public APIs that C# and G# call without friction: tupled arguments, delegate twins, `[<CompiledName>]`, `[<Optional>]`, `Match`/copy helpers, CLI events, `Task` returns, and nullability with `<Nullable>enable</Nullable>` and `T | null`.

Install it:

```text
npx skills add AngelMunoz/FSharp.Interop.Extensions
```

At a glance, the skill covers:

- Project settings (`Nullable`, pinned `FSharp.Core`) and naming rules, including G# reserved words
- Functions, optional arguments, `option`/`voption`/`Result`/`Choice`, collections, records, unions, interfaces, events, and async
- Pointing your non-F# callers at the library below instead of re-writing helpers per library
- Verifying the surface with C# and G# consumer projects, plus a nullability audit script

Source: [`.agents/skills/fsharp-clr-agnostic-api/SKILL.md`](.agents/skills/fsharp-clr-agnostic-api/SKILL.md)

## 2. For consuming F# from outside F#: the library

`FSharp.Interop.Extensions` is a NuGet package of extension methods over the types of FSharp.Core. An F# library can expose `option`, `Result`, `list`, `Map`, and friends freely; you add one package instead of writing the same helpers for each F# library you consume.

Install it:

```text
dotnet add package FSharp.Interop.Extensions
```

Requires `net10.0` and `FSharp.Core` 10.0.100+. C# 14 unlocks the extra members in `FSharp.Interop.Extensions.CSharp`; everything else works from any non-F# CLR language.

At a glance, the library covers:

- `option` / `voption` — `IsSome`, `IsNone`, `TryGetValue`, `Map`, `Bind`, `Match`, `ToNullable`, `Some`/`None`/`OfNullable`/`OfObj`
- `Result` / `Choice` — `Map`, `Bind`, `Match` (Choice 2–7 cases), `TryGetOk`/`TryGetError`, `Deconstruct`
- Functions — `ToFSharpFunc`, `ToFunc`/`ToFunc2`/`ToFunc3`, `Invoke`, `Run`, `Apply`
- Collections — `ToFSharpList`, `ToFSharpMap`, `ToFSharpSet`, `Cons` (reading lists/maps/sets needs no help)
- `Async` and events — `AsTask`, `StartImmediateAsTask`, `GetAwaiter` (C# `await`), `RunSynchronously`, `Start`, `StartImmediate`, `StartWithContinuations`, `Ignore`, `Catch`, `ToAsync`/`FromTask` (including `CancellationToken`-aware factories), `Subscribe`, `ActionObserver<T>`

Full member table and examples: [`src/FSharp.Interop.Extensions/README.md`](src/FSharp.Interop.Extensions/README.md) (also the NuGet README).

## Why this exists

The lab behind both deliverables measured which F# types break in C# and G#, what a polyfill can and cannot fix, whether C# or F# should author it, and how nullable annotations cross between F#, C#, and G#. Motivations, cases, diagnostics, and the full audit live in [`docs/lab-findings.md`](docs/lab-findings.md).

## Build and run

```text
dotnet build InteropLab.slnx
dotnet test tests/FSharp.Interop.Extensions.Tests
dotnet run --project tests/FSharp.Interop.Extensions.Tests.Gs
dotnet run --project tests/FSharp.Interop.Extensions.Tests.Fs   # nullability probe only — not an F# consumer
dotnet run --project lab/InteropLab.Cs
dotnet run --project lab/InteropLab.Gs
dotnet run --project lab/InteropLab.FsConsumer                   # probing only: F# reading C# nullable annotations
```

The G# projects use `Gsharp.NET.Sdk` 0.6.46 from NuGet.

## Layout

| Folder | Content |
|---|---|
| `src/FSharp.Interop.Extensions` | The library for NuGet (authored in C#). For consuming F# from outside F#. |
| `.agents/skills/fsharp-clr-agnostic-api` | The skill. For F# authors. |
| `docs/lab-findings.md` | Motivations, cases, and evidence from the lab. |
| `lab/` | The probe projects the findings came from. `InteropLab.FsConsumer` probes F# reading C# nullability; it does not consume the library. |
| `tests/` | C# xUnit tests, G# checks, and an F# nullability probe for the package metadata. |

## License

MIT. See [LICENSE](LICENSE).
