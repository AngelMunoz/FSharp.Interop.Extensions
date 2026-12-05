namespace InteropLab.Fs

module Asyncs =
    open System.Threading.Tasks

    /// F# Async. C# and G# cannot await this type without a conversion.
    let addAsync (a: int, b: int) : Async<int> =
        async {
            do! Async.Sleep 1
            return a + b
        }

    /// Task. All .NET languages can await this type.
    let addTask (a: int, b: int) : Task<int> =
        task {
            do! Task.Delay 1
            return a + b
        }
