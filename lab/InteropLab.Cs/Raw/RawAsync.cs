using InteropLab.Fs;
using Microsoft.FSharp.Control;

namespace InteropLab.Cs.Raw;

/// <summary>
/// F# Async and Task, with no polyfill.
/// </summary>
internal static class RawAsync
{
    public static async Task RunAsync()
    {
        Out.Section("Async (raw)");

        // Task: await works.
        var fromTask = await Asyncs.addTask(1, 2);
        Out.Line("await addTask", fromTask);

        // F# Async is FSharpAsync<T>. It has no public instance members.
        var computation = Asyncs.addAsync(3, 4);

        // 'await' needs GetAwaiter.
        // FAILS with CS1061: 'FSharpAsync<int>' does not contain a definition
        // for 'GetAwaiter' and no accessible extension method 'GetAwaiter' accepting
        // a first argument of type 'FSharpAsync<int>' could be found.
        // var direct = await computation;

        // The raw way: a static method on FSharpAsync.
        var started = await FSharpAsync.StartAsTask(computation, null, null);
        Out.Line("await StartAsTask", started);
    }
}
