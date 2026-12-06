// A G# consumer of an F# library. Each check prints "ok" or "FAIL". The exit code is the number
// of failed checks. G# needs the SDK Gsharp.NET.Sdk from NuGet.
// 3. Change the package name and the namespace in the import.
package Consumer.Gs

import System
import Microsoft.FSharp.Core
import FSharp.Interop.Extensions
import YourLibrary

func Check(ok bool, label string) int32 {
    if ok {
        Console.WriteLine("   ok: ${label}")
        return 0
    }
    Console.WriteLine(" FAIL: ${label}")
    return 1
}

func Main() {
    var failures = 0

    // 4. One check for each public member. Call the member the way a user would.
    let ada = Person("Ada", 36)
    failures = failures + Check(ada.Age == 36, "record constructor")

    var value = 0
    failures = failures + Check(Options.tryParseInt("42").TryGetValue(out value), "TryGetValue on an option of the library")
    failures = failures + Check(value == 42, "TryGetValue gives the value")

    Console.WriteLine("failed checks: ${failures}")
    Environment.Exit(failures)
}
