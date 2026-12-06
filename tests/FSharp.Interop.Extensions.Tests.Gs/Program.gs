// file: Program.gs
// G# checks of the library FSharp.Interop.Extensions against the F# API of the lab
// (InteropLab.Fs). Each check prints "ok" or "FAIL". The exit code is the number of failed
// checks. Run: dotnet run --project tests/FSharp.Interop.Extensions.Tests.Gs
package FSharp.Interop.Extensions.Tests.Gs

import System
import System.Collections.Generic
import System.Linq
import System.Threading
import System.Threading.Tasks
import InteropLab.Fs
import FSharp.Interop.Extensions
import Microsoft.FSharp.Collections
import Microsoft.FSharp.Control
import Microsoft.FSharp.Core

func Check(ok bool, label string) int32 {
    if ok {
        Console.WriteLine("   ok: ${label}")
        return 0
    }
    Console.WriteLine(" FAIL: ${label}")
    return 1
}

func OptionChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== option ==")
    var failures = 0
    let some = Options.tryParseInt("42")
    let none = Options.tryParseInt("x")

    failures = failures + Check(some.IsSome(), "IsSome on Some")
    failures = failures + Check(none.IsNone(), "IsNone on None")

    var value = 0
    let hasValue = some.TryGetValue(out value)
    failures = failures + Check(hasValue, "TryGetValue on Some returns true")
    failures = failures + Check(value == 42, "TryGetValue on Some gives the value")

    var missing = 5
    failures = failures + Check(none.TryGetValue(out missing) == false, "TryGetValue on None returns false")

    var owner = Person("Kept", 0)
    failures = failures + Check(Options.findPerson("nobody").TryGetValue(out owner) == false, "TryGetValue on a None of a reference type returns false")

    failures = failures + Check(none.GetValueOrDefault(-1) == -1, "GetValueOrDefault")
    failures = failures + Check(none.Match((x int32) -> x.ToString(), () -> "none") == "none", "Match on None")
    failures = failures + Check(some.Map((x int32) -> x * 2)?.Value == 84, "Map")
    failures = failures + Check(some.Bind((x int32) -> Options.validateAge(x).ToOption())?.Value == 42, "Bind")
    failures = failures + Check(String.Join(",", none.ToEnumerable()) == "", "ToEnumerable on None")
    failures = failures + Check(some.ToNullable().HasValue, "ToNullable")
    failures = failures + Check(Options.findPerson("Nobody").ToObj() == nil, "ToObj on None is nil")
    failures = failures + Check(none.ToValueOption().IsNone(), "ToValueOption on None")

    let seven int32? = 7
    failures = failures + Check(seven.ToOption()?.Value == 7, "ToOption from a nullable with a value")
    failures = failures + Check(OptionExtensions.OfNullable(seven)?.Value == 7, "OfNullable")
    failures = failures + Check(OptionExtensions.None[int32]().IsNone(), "None helper")
    failures = failures + Check(OptionExtensions.OfObj[string](nil) == nil, "OfObj on nil is nil")
    failures = failures + Check("Ada".ToOption()?.Value == "Ada", "ToOption from a string")
    failures = failures + Check(Options.defaultOption(-1, seven.ToOption()) == 7, "the F# API accepts an authored option")
    return failures
}

func ValueOptionChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== voption ==")
    var failures = 0
    let some = Options.tryParseIntValue("7")
    let none = Options.tryParseIntValue("x")

    failures = failures + Check(some.IsSome(), "IsSome on ValueSome")
    failures = failures + Check(none.IsNone(), "IsNone on ValueNone")

    var value = 0
    failures = failures + Check(some.TryGetValue(out value), "TryGetValue on ValueSome returns true")
    failures = failures + Check(value == 7, "TryGetValue on ValueSome gives the value")
    failures = failures + Check(none.GetValueOrDefault(-1) == -1, "GetValueOrDefault")
    failures = failures + Check(none.Match((x int32) -> x.ToString(), () -> "none") == "none", "Match on ValueNone")
    failures = failures + Check(none.ToOption() == nil, "ToOption on ValueNone is nil")
    failures = failures + Check(ValueOptionExtensions.OfObj[string](nil).IsNone(), "OfObj on nil is ValueNone")
    return failures
}

func ResultChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== result ==")
    var failures = 0
    let ok = Options.validateAge(36)
    let error = Options.validateAge(-1)

    failures = failures + Check(ok.Match((v int32) -> "ok ${v}", (m string) -> "error ${m}") == "ok 36", "Match on Ok")
    failures = failures + Check(error.Match((v int32) -> "ok ${v}", (m string) -> "error ${m}") == "error age must not be negative", "Match on Error")

    var value = 0
    failures = failures + Check(ok.TryGetOk(out value), "TryGetOk on Ok returns true")
    failures = failures + Check(value == 36, "TryGetOk on Ok gives the value")

    var message = "kept"
    failures = failures + Check(error.TryGetError(out message), "TryGetError on Error returns true")
    failures = failures + Check(message == "age must not be negative", "TryGetError on Error gives the message")

    failures = failures + Check(ok.TryGetError(out message) == false, "TryGetError on Ok returns false")
    failures = failures + Check(error.MapError((m string) -> m.ToUpperInvariant()).ErrorValue == "AGE MUST NOT BE NEGATIVE", "MapError")
    failures = failures + Check(ok.Unwrap() == 36, "Unwrap on Ok")
    failures = failures + Check(Options.classify("42").Match((v int32) -> "int ${v}", (s string) -> "text ${s}", (b bool) -> "bool ${b}") == "int 42", "Choice Match")
    return failures
}

func FunctionChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== functions ==")
    var failures = 0
    let doubleIt Func[int32, int32] = x -> x * 2
    failures = failures + Check(Functions.apply(doubleIt.ToFSharpFunc(), 21) == 42, "apply with a one-argument function")

    let multiply Func[int32, int32, int32] = (x, y) -> x * y
    failures = failures + Check(Functions.apply2(multiply.ToFSharpFunc(), 6, 7) == 42, "apply2 with a curried function")
    failures = failures + Check(multiply.ToFSharpFunc().Invoke(6, 7) == 42, "Invoke with plain arguments")

    let volume Func[int32, int32, int32, int32] = (x, y, z) -> x * y * z
    let volumeBack = volume.ToFSharpFunc().ToFunc3()
    failures = failures + Check(volumeBack(2, 3, 4) == 24, "ToFunc3")

    let thunk Func[int32] = () -> 21
    failures = failures + Check(Functions.force(thunk.ToFSharpFunc()) == 21, "force with a function of unit")
    let thunkBack = thunk.ToFSharpFunc().ToFunc()
    failures = failures + Check(thunkBack() == 21, "ToFunc on a function of unit")

    let lines = List[string]()
    let say Action = () -> lines.Add("side effect")
    Functions.runTwice(say.ToFSharpFunc())
    failures = failures + Check(lines.Count == 2, "runTwice with an action as a function of unit")

    let addPair Action[int32, int32] = (a, b) -> lines.Add("${a}+${b}")
    addPair.ToFSharpFunc().Invoke(2, 3)
    failures = failures + Check(lines.Count == 3, "Action of two arguments via ToFSharpFunc")
    return failures
}

func CollectionChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== collections ==")
    var failures = 0
    let built = []int32{7, 8, 9}.ToFSharpList()
    failures = failures + Check(String.Join(" ", built) == "7 8 9", "ToFSharpList")
    failures = failures + Check(String.Join(" ", built.Cons(6)) == "6 7 8 9", "Cons")
    failures = failures + Check(built.AsReadOnlyCollection().Count == 3, "AsReadOnlyCollection")
    failures = failures + Check(Collections.sum(built) == 24, "the F# API accepts an authored list")

    let table = Dictionary[string, int32]{"a": 1, "b": 2}.ToFSharpMap()
    failures = failures + Check(table["a"] == 1, "ToFSharpMap from a dictionary")
    failures = failures + Check(Collections.lookup("b", table)?.GetValueOrDefault(-1) == 2, "the F# API accepts an authored map")

    let set = []int32{3, 1, 2, 3}.ToFSharpSet()
    failures = failures + Check(String.Join(" ", set) == "1 2 3", "ToFSharpSet")
    return failures
}

func EventChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== events ==")
    var failures = 0
    let counter = Counter(10)
    let seen = List[int32]()
    let subscription = counter.RawChanged.Subscribe((value int32) -> seen.Add(value))
    counter.Increment()
    failures = failures + Check(seen.Count == 1, "Subscribe gets the event")
    subscription.Dispose()
    counter.Increment()
    failures = failures + Check(seen.Count == 1, "Dispose removes the handler")
    return failures
}

async func AsyncChecks() int32 {
    Console.WriteLine()
    Console.WriteLine("== async ==")
    var failures = 0
    let started = await Asyncs.addAsync(3, 4).AsTask()
    failures = failures + Check(started == 7, "await AsTask")
    let withToken = await Asyncs.addAsync(3, 4).AsTask(CancellationToken.None)
    failures = failures + Check(withToken == 7, "await AsTask with CancellationToken")
    let withOptions = await Asyncs.addAsync(3, 4).AsTask(TaskCreationOptions.None)
    failures = failures + Check(withOptions == 7, "await AsTask with TaskCreationOptions")
    let withBoth = await Asyncs.addAsync(3, 4).AsTask(TaskCreationOptions.None, CancellationToken.None)
    failures = failures + Check(withBoth == 7, "await AsTask with TaskCreationOptions and CancellationToken")

    let immediate = await Asyncs.addAsync(3, 4).StartImmediateAsTask()
    failures = failures + Check(immediate == 7, "await StartImmediateAsTask")
    let immediateToken = await Asyncs.addAsync(3, 4).StartImmediateAsTask(CancellationToken.None)
    failures = failures + Check(immediateToken == 7, "await StartImmediateAsTask with CancellationToken")

    failures = failures + Check(Asyncs.addAsync(3, 4).RunSynchronously() == 7, "RunSynchronously")
    failures = failures + Check(Asyncs.addAsync(3, 4).RunSynchronously(CancellationToken.None) == 7, "RunSynchronously with CancellationToken")
    failures = failures + Check(Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5.0)) == 7, "RunSynchronously with TimeSpan")
    failures = failures + Check(Asyncs.addAsync(3, 4).RunSynchronously(TimeSpan.FromSeconds(5.0), CancellationToken.None) == 7, "RunSynchronously with TimeSpan and CancellationToken")

    let unitAsync = Task.CompletedTask.ToAsync()
    let _ = await unitAsync.AsTask()
    failures = failures + Check(true, "non-generic Task ToAsync")

    let cts = CancellationTokenSource()
    let cancellable Func[CancellationToken, Task[int32]] = (ct CancellationToken) -> Task.FromResult(if ct == cts.Token { 42 } else { 0 })
    let forwarded = await cancellable.ToAsync().StartImmediateAsTask(cts.Token)
    failures = failures + Check(forwarded == 42, "cancellable Func ToAsync forwards CancellationToken")
    cts.Dispose()

    let _ = await Asyncs.addAsync(3, 4).Ignore().AsTask()
    failures = failures + Check(true, "Ignore returns Async[Unit]")

    let caught = await Asyncs.addAsync(3, 4).Catch().AsTask()
    failures = failures + Check(caught.Match((v int32) -> v, (ex Exception) -> -1) == 7, "Catch returns Choice with value")

    let contTcs = TaskCompletionSource[int32]()
    Asyncs.addAsync(3, 4).StartWithContinuations(
        (v int32) -> contTcs.SetResult(v),
        (ex Exception) -> contTcs.SetException(ex),
        (oc OperationCanceledException) -> contTcs.SetException(oc),
        CancellationToken.None)
    let contValue = await contTcs.Task
    failures = failures + Check(contValue == 7, "StartWithContinuations with CancellationToken")

    let startTcs = TaskCompletionSource[int32]()
    let startWork Func[Task] = () -> {
        startTcs.SetResult(1)
        return Task.CompletedTask
    }
    startWork.ToAsync().Start(CancellationToken.None)
    let startedVal = await startTcs.Task
    failures = failures + Check(startedVal == 1, "Start with CancellationToken")

    var immediateRan = false
    let immediateWork Func[Task] = () -> {
        immediateRan = true
        return Task.CompletedTask
    }
    immediateWork.ToAsync().StartImmediate(CancellationToken.None)
    failures = failures + Check(immediateRan, "StartImmediate with CancellationToken")
    return failures
}

func Main() {
    Console.WriteLine("G# checks of FSharp.Interop.Extensions")
    let failures = OptionChecks() + ValueOptionChecks() + ResultChecks() + FunctionChecks() + CollectionChecks() + EventChecks()
    let asyncFailures = AsyncChecks().Result
    Console.WriteLine()
    Console.WriteLine("failed checks: ${failures + asyncFailures}")
    Environment.Exit(failures + asyncFailures)
}
