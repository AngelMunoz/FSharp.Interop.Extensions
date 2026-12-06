# From a diagnostic to the fix in the F# source

Each row was compiled in InteropLab, or in a probe for this skill. "C#" is the C# compiler 5.12.0
with language version 14.0. "G#" is `Gsharp.NET.Sdk` 0.6.46. "F#" is F# 11.0.

## In a C# or a G# consumer of the F# library

| Diagnostic | Where | Cause | Fix in the F# source |
|---|---|---|---|
| CS1660, GS0159 with GS0304 | C#, G# | A lambda goes into a parameter of a function type. | A delegate twin, under another name in F# and with the same `[<CompiledName>]`. |
| CS1503 | C# | A method group goes into a parameter of a function type. | Same as above. |
| GS0154 | G# | `FuncConvert.FromFunc`. | Same as above. |
| GS0159 with GS0304 | G# | A lambda with no parameter type goes into overloads that share a name: the `FSharpFunc` form and the `Func` twin. | Nothing to fix. The caller writes `(x int32) -> x * 2`. |
| CS1525, CS1073 | C# | A member has the name of a keyword of C#, such as `double`. The code depends on the context. | The caller writes `@double`. Or `[<CompiledName("Double")>]`. |
| CS7036, GS0159 | C#, G# | A partial application of a method. | A member for the one-argument form. |
| CS7036, GS0159 | C#, G# | A missing argument for `?x: int`. The `?` has no attribute. | `[<Optional>]` on the argument. |
| GS0159 | G# | A call that omits only the trailing optional arguments. | Nothing to fix. The caller uses named arguments. |
| CS1546 | C# | `some.IsSome` on an option. The getter is static. | Nothing to fix. The caller uses `some.IsSome()` from `FSharp.Interop.Extensions`. |
| `NullReferenceException` | C#, G# | `none.Value`. `None` is null. | Nothing to fix. The caller uses `TryGetValue`, or `Match`. |
| `NullReferenceException` (G# nil check) | G# | `FSharpOption[T].None` as a receiver. | Nothing to fix. The caller gives the value the type `FSharpOption[T]?`. |
| CS8625, CS8604, CS8620 | C# | `null` goes into `FSharpOption<T>.Some(...)`: a literal, a value that may be null, or a nullable type argument. | Nothing to fix. The method receives `None` when `null` goes into the parameter itself. |
| GS0155 | G# | `FSharpOption[string].Some(nil)`. | Nothing to fix. Same as above. |
| CS1061 | C# | `await` on `Async<'T>`. | Return `Task<'T>`. The caller can also use `GetAwaiter` or `AsTask` from the package. |
| GS0133 | G# | `await` on `Async<'T>`. | Return `Task<'T>`. The caller uses `AsTask()`. |
| CS1061, GS0159 | C#, G# | `Add` on an `IEvent` with no `[<CLIEvent>]`. | `[<CLIEvent>]`. |
| CS0200, GS0127 | C#, G# | Assignment to a property of a record. | A copy helper: `With`. |
| GS0161 | G# | `with` on a record. | Same as above. |
| CS1620, CS8129 | C# | Deconstruction, and `Deconstruct` has `byref` parameters. | `outref` parameters on `Deconstruct`. |
| CS1503 | C# | `list.Count`. An F# list has no `Count` property, so the name binds to the LINQ method `Count()`, which is a method group where a value is needed. | Nothing to fix. The caller uses `Length`. |
| CS0121, GS0160 | C#, G# | Two extension methods with one signature are in scope. | Nothing to fix in the library. The application keeps one set. |
| CS0452, CS0411 | C# | An `int` goes into a `Nullable<T>` parameter, and C# does not infer `T`. | Nothing to fix. The caller writes `((int?)5).ToOption()`, or `Some(5)`. |
| GS0005 | G# | A member has the name of a reserved word of G#. | A PascalCase `[<CompiledName>]`: `select` becomes `Select`. Or a new name, or an alias member. |
| GS0158, GS0159 | G# | An extension property, or a static extension member of C# 14. | Author the member in F#, as an extension method. |
| GS0159 on each call | G# | An extension type without `Sealed` and `AbstractClass`. | `[<Sealed; AbstractClass; Extension>]` on the type. |
| GS0155, GS0158 | G# | A `T?` result goes into a non-nil variable, or a member access on a `T?` value. | Nothing to fix. The caller uses `if let`, `?.`, or `!!`. |
| GS0574 | G# | `await` inside `Main`. | Nothing to fix in the library. The caller puts the body in an `async func`, and calls it with `.Result`. |
| No diagnostic, `NullReferenceException` at run time | G# | A `nil` argument for a non-null parameter. | Validate the argument in F#. |
| No diagnostic, `InvalidProgramException` at run time | G# | A G# caller omits an argument of a value type that has `[<Optional>]` and no default value: `int`, `Nullable<int>`. | `DefaultParameterValue(new Nullable<int>())`. Or the `?` form, which needs no default. |
| No diagnostic, `""` at run time | G# | A G# caller omits a `string \| null` argument that has `[<Optional>]` and no default value. G# passes `""`, and the method receives `Some ""` after `Option.ofObj`. | `DefaultParameterValue(null: string \| null)`. |
| No diagnostic, a wrong value at run time | C#, G# | A `?` argument has a constant default: `[<Optional; DefaultParameterValue(37)>]`. A caller that omits the argument passes `37` where the method expects an option. | No default value on a `?` argument. |
| No diagnostic | C# | A null goes into a position with no null state, such as a type parameter `'T`. | Keep `'T` positions out of the public API where a null is an error. |
| CS1739 | C# | A named argument for the constructor of a record, in the PascalCase form of the field: `new Person(Name: "Ada", Age: 36)`. The parameter has the lower-case form of the name. | Nothing to fix. The caller writes `name:` and `age:`. |
| CS0104 | C# | A public type has the name of a type that the caller imports, such as `Math` or `Action`. G# reports GS0547. | Another name for the type. |
| CS8509 | C# 15 | A `switch` expression over a closed union does not handle a case. | The caller adds the case. In the F# library, a new case made the caller's `switch` incomplete. |
| CS8846 | C# 15 | A `switch` expression over a closed union with a case that C# cannot name: a case with no field. | The caller uses `Match`. The author gives the case a field, or keeps `Match` for that union. |
| CS8510 | C# 15 | An arm for the union type after all of its cases. | The caller removes the arm. |
| CS9382 | C# | A class in another assembly has a closed union as its base type. | The caller derives from something else. |
| CS9327 | C# 14 | `with(...)` in a collection expression. | The caller sets `<LangVersion>15</LangVersion>`, or passes the argument at the call. |
| CS9359 | C# 15 | No `Create` method of the builder takes the `with(...)` arguments. | A second `Create` method on the builder, with the arguments before the span. |
| CS0433 | C# on `net11.0` | Two types with one name, `IsClosedTypeAttribute`: one in the F# library, one in the framework. | `internal` on the declaration in the F# library. |

`references/csharp-15.md` has the two features of C# 15 that matter here, with the limits.
`references/gsharp.md` has what G# passes for an omitted optional argument, form by form.

## In an F# consumer of the F# library

| Diagnostic | Cause | Fix in the F# source |
|---|---|---|
| FS0041 | Two members with one name: the function form and the delegate form. The argument is a lambda or a named function. | Two names in F#, with the same `[<CompiledName>]` for the other languages. Else the caller writes `Func<_, _>(fun x -> ...)`. |
| FS0002 | A bare lambda goes into a `Func` parameter of a **module function**. A member of a type takes the bare lambda. | `Func<_, _>(fun x -> ...)`, or the twin with the F# function type. |
| FS0001 | A function with tupled arguments is applied to one argument: `Calculator.add 1`. | One tuple with all the arguments: `Calculator.add (1, 2)`. |
| FS0001 | `Some 37` goes into a `?age: int` argument, as a positional argument or with a plain name: `ada.With(Some 37)`, `ada.With(age = Some 37)`. | Nothing to fix. The caller writes `ada.With(37)`, `ada.With(age = 37)`, or `ada.With(?age = Some 37)`. |
| FS0001 | `?times = Some 2` goes into `[<Struct>] ?times: int`. The argument is a voption. | Nothing to fix. The caller writes `ValueSome 2`. |
| FS0193 | A lambda with one tuple of parameters goes into `Func<float, float, 'T>`: `(fun (w, h) -> ...)`. | Nothing to fix. The caller writes `(fun w h -> ...)`, or pattern matching instead of `Match`. |
| FS3261 | `null` goes into a `?name: string` argument: `ada.With(null, 37)`, with `<Nullable>enable</Nullable>` in the caller. | Nothing to fix. The caller leaves the argument out. Without `<Nullable>enable</Nullable>`, the method receives `Some null`. |
| FS3174 | Named construction of a union case with the old field name, after a rename: `Box(width = 2.0)`. | Update the call, or keep the old field name. |

## In an F# consumer of a C# library

Set `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in the
F# consumer first.

| Diagnostic | Cause | Fix in the F# caller |
|---|---|---|
| FS3261 | A dereference of a `T \| null` value. | A pattern match on the value. `if isNull x` does not remove the null state. |
| FS3261 | `null` for a non-null parameter. | A pattern match at the caller, or a nullable parameter in the C# source. |
| FS3265 | A C# member with an unconstrained `T?` is called with a value-type argument. F# has no `int \| null`. | Pattern matching instead of the member, or a result with a reference type. |
| FS3261 | A generic `T?` result is bound with no annotation. F# warns once at the call, then binds the value as non-null. The null state is lost, and a dereference later gives no warning. | An explicit type argument with an annotation (`let x: string \| null = Shapes.Unconstrained<string>("x")`), or a pattern match on the call. |

## In the F# library itself

| Diagnostic | Cause | Fix |
|---|---|---|
| FS3261 | `null` for a type that has no null, such as `null: string` with `<Nullable>enable</Nullable>`. | `null: string \| null`, or a pattern match. |
| FS3261 | `isNull v` where F# knows that `v` is not null: `v` comes out of `Some` for a reference type. | `(v: string \| null)` in the check, or `Object.ReferenceEquals(v, null)`. |
| FS3262 | `Option.bind Option.ofObj` on an option whose value F# knows is not null. | `Option.filter (fun v -> not (isNull (v: string \| null)))`. |
| FS3211 | The default value of `DefaultParameterValue` has another type than the parameter: `null` with no type annotation on a `Nullable<int>` parameter. The attributes are ignored. | A value of the type of the parameter: `0`, `""`, `null: string \| null`, `new Nullable<int>()`. |
| FS0043 | `null: Nullable<int>` in `DefaultParameterValue`. | `new Nullable<int>()`. |
| FS0267 | The default value is not a constant: `Unchecked.defaultof<Nullable<int>>()`. | `new Nullable<int>()`. |
| FS1212 | An optional argument before a required one: `[<Optional>] ?name: string, age: int`. | The optional arguments last. |
| FS0734 | `?name = name |> Option.ofObj` in a call. | Parentheses around the expression, or a `let` first. |
| FS0037 | Two functions with one name in a module, or in an extension module. Also a compiled name that is the F# name of another function there: `[<CompiledName("adjust")>]` on `adjustFunc`, next to `let adjust`. | A type with static members, or two names with one `[<CompiledName>]` that differs from each F# name, such as `Adjust`. |
| FS0439 | A member with curried arguments has the same name as another member. | Tupled arguments for the member. |
| FS0001 | `List.ofSeq` on a `ReadOnlySpan<'T>`. | `List.ofArray (items.ToArray())`. |
| FS0246 | `--langversion:15` reached the F# project, from `-p:LangVersion` on the command line. | `LangVersion` in the project file of the C# project only. |
