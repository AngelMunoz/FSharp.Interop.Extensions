namespace InteropLab.Polyfills.Fs

open System
open System.Threading
open System.Threading.Tasks
open System.Runtime.CompilerServices
open Microsoft.FSharp.Control

/// <summary>Conversions between F# Async and Task.</summary>
[<Extension; Sealed; AbstractClass>]
type AsyncExtensions =

    /// <summary>An F# Async as a Task, so that 'await' works.</summary>
    [<Extension>]
    static member AsTask(computation: Async<'T>) : Task<'T> =
        Async.StartAsTask computation

    [<Extension>]
    static member AsTask(computation: Async<'T>, cancellationToken: CancellationToken) : Task<'T> =
        Async.StartAsTask(computation, cancellationToken = cancellationToken)

    [<Extension>]
    static member ToAsync(task: Task<'T>) : Async<'T> =
        Async.AwaitTask task

/// <summary>Subscriptions for F# events that are not CLI events.</summary>
[<Extension; Sealed; AbstractClass>]
type EventExtensions =

    /// <summary>
    /// Adds a handler to an F# 'IEvent'. The event is also IObservable&lt;'T&gt;.
    /// Dispose the result to remove the handler. 'Handler' is the F# name.
    /// The compiled name is 'FSharpHandler'.
    /// </summary>
    [<Extension>]
    static member Subscribe(source: IEvent<Handler<'T>, 'T>, handler: Action<'T>) : IDisposable =
        source
        :> IObservable<'T>
        |> Observable.subscribe handler.Invoke
