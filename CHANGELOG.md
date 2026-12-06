# Changelog

## [Unreleased]

## [1.0.0] - 2026-12-06

### Added

- First stable release of `FSharp.Interop.Extensions` targeting `net10.0` on `FSharp.Core` 10.0.100: extension methods and static helpers for non-F# .NET languages (C#, G#, VB) covering `option`, `voption`, `Result`, `Choice` (2–7 cases), function values, `list`, `Map`, `Set`, `Async`, and events (`Subscribe`, `ActionObserver<T>`), plus C# 14 extension properties and static factories in `FSharp.Interop.Extensions.CSharp`.
- Full `FSharpAsync` starting modes and cancellation support in `AsyncExtensions`: `AsTask` overloads with `TaskCreationOptions` and `CancellationToken`, `StartImmediateAsTask`, `GetAwaiter`, `RunSynchronously` (with `TimeSpan` timeout and `CancellationToken`), `Start`, `StartImmediate`, `StartWithContinuations` (with .NET delegates), `Ignore`, `Catch`, and cold cancellation-preserving `ToAsync` / `FromTask` factories (`Func<CancellationToken, Task<T>>`, `Func<CancellationToken, Task>`, `Func<Task<T>>`, `Func<Task>`, plus `Task` and `Task<T>`).
- Companion `fsharp-clr-agnostic-api` skill for F# library authors, including `CancellationToken` forwarding, `Async.StartImmediateAsTask` vs `Async.StartAsTask`, and `Async<unit>` → `Task` guidance for interop edge layers.
