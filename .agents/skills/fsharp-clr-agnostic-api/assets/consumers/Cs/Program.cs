// A C# consumer of an F# library. Each check prints "ok" or "FAIL". The exit code is the number
// of failed checks.
// 3. Change the namespace of the library.
using FSharp.Interop.Extensions;
using Microsoft.FSharp.Core;
using YourLibrary;

var failures = 0;

void Check(bool ok, string label)
{
    Console.WriteLine(ok ? $"   ok: {label}" : $" FAIL: {label}");
    if (!ok)
    {
        failures++;
    }
}

// 4. One check for each public member. Call the member the way a user would.

var ada = new Person(name: "Ada", age: 36);
Check(ada.Age == 36, "record constructor with named arguments");

if (Options.tryParseInt("42").TryGetValue(out var value))
{
    Check(value == 42, "TryGetValue on an option of the library");
}
else
{
    Check(false, "TryGetValue on an option of the library");
}

Console.WriteLine($"failed checks: {failures}");
Environment.Exit(failures);
