# C# 15 for the author of an F# library

C# 15 is the default language version for `net11.0` in the .NET 11 SDK. A `net10.0` project gets
C# 14, in the .NET 11 SDK too. A caller opts in with `<LangVersion>15</LangVersion>`. The .NET 10
SDK has no C# 15: `-p:LangVersion=15` is CS1617 there.

Each result here was compiled on `net10.0` with the compiler 5.12.0 of the .NET SDK 11.0.100.

C# 15 has seven features. Two of them matter for an F# library.

| Feature of C# 15 | For an F# library |
|---|---|
| Collection expression arguments, `with(...)` | A builder or a constructor can take arguments, such as a comparer or a capacity. |
| Closed hierarchies | A union can get a `switch` that the compiler checks. |
| Union types | Declares a new type in C#. How it interacts with a union that exists in F# was not tested. |
| Extension indexers | No use was found. `FSharpList<T>` and `FSharpMap<K, V>` have indexers. |
| Labeled `break` and `continue` | Syntax for the caller. |
| Non-virtual static interface members on older runtimes | For targets older than `net10.0`. |
| Memory safety (preview) | Pointers. |

## A closed union

A class with the attribute `System.Runtime.CompilerServices.IsClosedTypeAttribute` is a closed
type for the C# compiler. For a union, the nested type of each case is a direct descendant of the
union type, and all of them are in the assembly of the union. A `switch` expression that handles
all of them is then exhaustive.

`net10.0` does not define the attribute, so the F# library declares it. Declare it `internal`.
A public one is a second type with the name that `net11.0` defines: a caller on `net11.0` that
names the type gets CS0433.

```fsharp
namespace System.Runtime.CompilerServices

open System

[<AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)>]
type internal IsClosedTypeAttribute() =
    inherit Attribute()
```

```fsharp
open System.Runtime.CompilerServices

[<IsClosedType>]
type Reply =
    | Accepted of Value: string
    | Rejected of Reason: string
```

```csharp
string Describe(Reply reply) => reply switch
{
    Reply.Accepted a => $"accepted {a.Value}",
    Reply.Rejected r => $"rejected {r.Reason}",
};   // C# 15. No warning.
```

What was measured:

| In C# 15 | Result |
|---|---|
| The `switch` above | 0 warnings, with warnings as errors. |
| One case missing | CS8509. |
| An arm for `Reply` after both cases | CS8510. The arm cannot be reached. |
| A generic union `Tree<'T>` | Good. The cases are `Tree<int>.Leaf` and `Tree<int>.Node`. |
| A class in another assembly with `Reply` as its base type | CS9382. |
| The same class from F# in another assembly | FS0945. |
| The attribute declared public, and a caller on `net11.0` that names the type | CS0433. With `internal`: 0 warnings. |

The limits:

- **A case with no field cannot take part.** F# compiles the nested type of such a case as
  internal: `Point` is `Shape._Point`. C# cannot name it, and the `switch` is CS8846. Keep the
  `Match` for such a union, or give the case a field.
- **Only C# 15 callers get the check.** In C# 14, the same `switch` warns with CS8509.
- **A new case in F# is a build break for C# 15 callers.** That is the point, and a cost.
- **G# and F# callers are not affected.** Both used a closed union as before: `is` with a smart
  cast in G#, and pattern matching in F#.
- **The attribute goes on the type itself.** It cannot be added to a type of FSharp.Core, such
  as `Choice`, from another assembly.

## Collection expression arguments

The first element of a collection expression can be `with(...)`. The arguments go to a
constructor of the collection type, or to a `Create` method of the builder. For the builder, the
arguments come before the `ReadOnlySpan<'T>` of the elements. A second `Create` method takes them:

```fsharp
type BagBuilder =
    static member Create<'T>(items: ReadOnlySpan<'T>) : Bag<'T> = ...

    static member Create<'T>(comparer: IEqualityComparer<'T>, items: ReadOnlySpan<'T>) : Bag<'T> = ...
```

```csharp
Bag<string> a = ["a", "b"];                                            // C# 12 and later
Bag<string> b = [with(StringComparer.OrdinalIgnoreCase), "a", "A"];    // C# 15
```

- A constructor with parameters works in the same way: `[with(16), 1, 2, 3]`. The type then needs
  no constructor without parameters.
- In C# 14, `with(...)` is CS9327.
- The types of FSharp.Core get nothing from this. The builder of `FSharpSet<T>` has one `Create`,
  with no comparer: `with(comparer)` is CS9359.

## How to check from a consumer

Set `<LangVersion>15</LangVersion>` in the project file of the C# consumer. `net10.0` gives C# 14
by default. Do not pass `-p:LangVersion` on the command line: it reaches the F# project too, and
F# rejects it (FS0246).
