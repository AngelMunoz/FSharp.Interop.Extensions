using System.Runtime.CompilerServices;
using Microsoft.FSharp.Core;

namespace InteropLab.Polyfills.Cs;

/// <summary>
/// Conversions between .NET delegates and the F# function type, and call
/// helpers for curried functions.
/// </summary>
public static class FunctionExtensions
{
    public static FSharpFunc<T, TResult> ToFSharpFunc<T, TResult>(this Func<T, TResult> func) =>
        FSharpFunc<T, TResult>.FromConverter(func.Invoke);

    public static FSharpFunc<T1, FSharpFunc<T2, TResult>> ToFSharpFunc<T1, T2, TResult>(this Func<T1, T2, TResult> func) =>
        FSharpFunc<T1, FSharpFunc<T2, TResult>>.FromConverter(arg1 =>
            FSharpFunc<T2, TResult>.FromConverter(arg2 => func(arg1, arg2)));

    public static FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>> ToFSharpFunc<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func) =>
        FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>>.FromConverter(arg1 =>
            FSharpFunc<T2, FSharpFunc<T3, TResult>>.FromConverter(arg2 =>
                FSharpFunc<T3, TResult>.FromConverter(arg3 => func(arg1, arg2, arg3))));

    /// <summary>A function with no parameter becomes FSharpFunc&lt;Unit, T&gt;.</summary>
    public static FSharpFunc<Unit, T> ToFSharpFunc<T>(this Func<T> func) =>
        FSharpFunc<Unit, T>.FromConverter(_ => func());

    /// <summary>
    /// An action becomes FSharpFunc&lt;Unit, Unit&gt;. The delegate must return a
    /// 'Unit' value. 'Unit' is a reference type that has no public value C# can
    /// name, and the F# function ignores the result. So 'default!' is correct here.
    /// </summary>
    public static FSharpFunc<Unit, Unit> ToFSharpFunc(this Action action) =>
        FSharpFunc<Unit, Unit>.FromConverter(_ =>
        {
            action();
            return default!;
        });

    public static FSharpFunc<T, Unit> ToFSharpFunc<T>(this Action<T> action) =>
        FSharpFunc<T, Unit>.FromConverter(value =>
        {
            action(value);
            return default!;
        });

    // FSharp.Core has no nullable annotations. Its results are 'oblivious' to
    // C#, and a generic result is then 'possibly null' (CS8603). The '!' tells
    // the compiler that the value is non-null, the same assumption that F# makes.
    public static Func<T, TResult> ToFunc<T, TResult>(this FSharpFunc<T, TResult> func) => func.Invoke!;

    /// <summary>
    /// A curried two-argument function as a delegate with two parameters.
    /// The name has a '2', because a second 'ToFunc' overload is difficult to
    /// tell apart from the first one in C#.
    /// </summary>
    public static Func<T1, T2, TResult> ToFunc2<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func) =>
        (arg1, arg2) => func.Invoke(arg1).Invoke(arg2)!;

    /// <summary>Calls a curried two-argument function with plain arguments.</summary>
    public static TResult Invoke<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func, T1 arg1, T2 arg2) =>
        func.Invoke(arg1).Invoke(arg2);

    public static TResult Invoke<T1, T2, T3, TResult>(this FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>> func, T1 arg1, T2 arg2, T3 arg3) =>
        func.Invoke(arg1).Invoke(arg2).Invoke(arg3);

    /// <summary>Calls a function that takes unit.</summary>
    public static TResult Invoke<TResult>(this FSharpFunc<Unit, TResult> func) => func.Invoke(null!)!;

    /// <summary>Calls an F# action that takes unit.</summary>
    public static void Run(this FSharpFunc<Unit, Unit> action) => action.Invoke(null!);

    /// <summary>Partial application: supplies the first argument.</summary>
    public static FSharpFunc<T2, TResult> Apply<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func, T1 arg1) =>
        func.Invoke(arg1);
}
