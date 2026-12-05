// file: Raw/RawAsync.gs
// F# Async and Task, with no polyfill.
package InteropLab.Gs

import System
import System.Threading.Tasks
import InteropLab.Fs
import Microsoft.FSharp.Control

async func RawAsync() int32 {
    Console.WriteLine()
    Console.WriteLine("== Async (raw) ==")

    // Task: await works.
    let fromTask = await Asyncs.addTask(1, 2)
    Console.WriteLine("await addTask: ${fromTask}")

    // F# Async is FSharpAsync<T>. It has no public instance members.
    let computation = Asyncs.addAsync(3, 4)

    // 'await' needs a Task.
    // FAILS with GS0133: Expression of type 'Microsoft.FSharp.Control.FSharpAsync[int32]'
    // cannot be awaited; expected a 'Task' or 'Task[T]'.
    // let direct = await computation

    // The raw way: a static method on FSharpAsync.
    let started = await FSharpAsync.StartAsTask(computation, nil, nil)
    Console.WriteLine("await StartAsTask: ${started}")
    return 0
}
