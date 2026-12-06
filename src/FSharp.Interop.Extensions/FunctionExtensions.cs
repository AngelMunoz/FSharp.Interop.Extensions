using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Conversions between .NET delegates and the F# function type
/// <see cref="FSharpFunc{T,TResult}"/>, and call helpers for F# functions.
/// </summary>
/// <remarks>
/// <para>
/// An F# function value is not a delegate. C# and G# cannot pass a lambda or a method group
/// where an F# API expects one. <see cref="ToFSharpFunc{T, TResult}(Func{T, TResult})"/> wraps a delegate
/// in one call, so that the lambda stays a lambda.
/// </para>
/// <para>
/// FSharp.Core has the helpers <c>FuncConvert.FromFunc</c> and <c>FSharpFunc.FromConverter</c>.
/// Their results have no null state in metadata, and G# rejects <c>FuncConvert.FromFunc</c>
/// directly (GS0154). The methods here wrap them with non-null metadata and use optimized closures
/// for multi-argument delegates.
/// </para>
/// <para>
/// A conversion goes one level only. If a delegate parameter is a function itself, that
/// argument still needs <see cref="ToFSharpFunc{T, TResult}(Func{T, TResult})"/>.
/// </para>
/// </remarks>
public static class FunctionExtensions
{
    /// <summary>Converts a delegate of one argument to an F# function of one argument.</summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The delegate.</param>
    public static FSharpFunc<T, TResult> ToFSharpFunc<T, TResult>(this Func<T, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FSharpFunc<T, TResult>.FromConverter(func.Invoke);
    }

    /// <summary>
    /// Converts a delegate of two arguments to a curried F# function of two arguments.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The delegate.</param>
    public static FSharpFunc<T1, FSharpFunc<T2, TResult>> ToFSharpFunc<T1, T2, TResult>(this Func<T1, T2, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FuncConvert.FromFunc(func);
    }

    /// <summary>
    /// Converts a delegate of three arguments to a curried F# function of three arguments.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="T3">The type of the third argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The delegate.</param>
    public static FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>> ToFSharpFunc<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FuncConvert.FromFunc(func);
    }

    /// <summary>
    /// Converts a delegate without arguments to an F# function of <see cref="Unit"/>.
    /// </summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The delegate.</param>
    public static FSharpFunc<Unit, TResult> ToFSharpFunc<TResult>(this Func<TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FSharpFunc<Unit, TResult>.FromConverter(_ => func());
    }

    /// <summary>
    /// Converts an action without arguments to an F# function of <see cref="Unit"/> that returns
    /// <see cref="Unit"/>.
    /// </summary>
    /// <param name="action">The delegate.</param>
    /// <remarks>
    /// The delegate must return a <see cref="Unit"/> value. F# represents the value as a null
    /// reference, so <see langword="default"/> is correct here.
    /// </remarks>
    public static FSharpFunc<Unit, Unit> ToFSharpFunc(this Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return FSharpFunc<Unit, Unit>.FromConverter(_ =>
        {
            action();
            return default!;
        });
    }

    /// <summary>
    /// Converts an action of one argument to an F# function that returns <see cref="Unit"/>.
    /// </summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    /// <param name="action">The delegate.</param>
    public static FSharpFunc<T, Unit> ToFSharpFunc<T>(this Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return FSharpFunc<T, Unit>.FromConverter(value =>
        {
            action(value);
            return default!;
        });
    }

    /// <summary>
    /// Converts an action of two arguments to a curried F# function that returns <see cref="Unit"/>.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <param name="action">The delegate.</param>
    public static FSharpFunc<T1, FSharpFunc<T2, Unit>> ToFSharpFunc<T1, T2>(this Action<T1, T2> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return FuncConvert.FromAction(action);
    }

    /// <summary>
    /// Converts an action of three arguments to a curried F# function that returns <see cref="Unit"/>.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="T3">The type of the third argument.</typeparam>
    /// <param name="action">The delegate.</param>
    public static FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, Unit>>> ToFSharpFunc<T1, T2, T3>(this Action<T1, T2, T3> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return FuncConvert.FromAction(action);
    }

    /// <summary>Converts an F# function of one argument to a delegate of one argument.</summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    public static Func<T, TResult> ToFunc<T, TResult>(this FSharpFunc<T, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return func.Invoke!;
    }

    /// <summary>
    /// Converts an F# function of <see cref="Unit"/> to a delegate without arguments.
    /// </summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    public static Func<TResult> ToFunc<TResult>(this FSharpFunc<Unit, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return () => func.Invoke(null!)!;
    }

    /// <summary>
    /// Converts a curried F# function of two arguments to a delegate of two arguments. The name
    /// has a "2", because a second <c>ToFunc</c> overload is difficult to tell apart from the
    /// first one in C#.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    public static Func<T1, T2, TResult> ToFunc2<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return (arg1, arg2) => FSharpFunc<T1, T2>.InvokeFast(func, arg1, arg2)!;
    }

    /// <summary>
    /// Converts a curried F# function of three arguments to a delegate of three arguments.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="T3">The type of the third argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    public static Func<T1, T2, T3, TResult> ToFunc3<T1, T2, T3, TResult>(this FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return (arg1, arg2, arg3) => FSharpFunc<T1, T2>.InvokeFast(func, arg1, arg2, arg3)!;
    }

    /// <summary>
    /// Converts an F# function that returns <see cref="Unit"/> to an action of one argument.
    /// </summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    /// <param name="action">The F# function.</param>
    public static Action<T> ToAction<T>(this FSharpFunc<T, Unit> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return arg => action.Invoke(arg);
    }

    /// <summary>
    /// Converts an F# function of <see cref="Unit"/> that returns <see cref="Unit"/> to an action
    /// without arguments.
    /// </summary>
    /// <param name="action">The F# function.</param>
    public static Action ToAction(this FSharpFunc<Unit, Unit> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return () => action.Invoke(null!);
    }

    /// <summary>Calls a curried F# function of two arguments with plain arguments.</summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    /// <param name="arg1">The first argument.</param>
    /// <param name="arg2">The second argument.</param>
    public static TResult Invoke<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func, T1 arg1, T2 arg2)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FSharpFunc<T1, T2>.InvokeFast(func, arg1, arg2)!;
    }

    /// <summary>Calls a curried F# function of three arguments with plain arguments.</summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="T3">The type of the third argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    /// <param name="arg1">The first argument.</param>
    /// <param name="arg2">The second argument.</param>
    /// <param name="arg3">The third argument.</param>
    public static TResult Invoke<T1, T2, T3, TResult>(this FSharpFunc<T1, FSharpFunc<T2, FSharpFunc<T3, TResult>>> func, T1 arg1, T2 arg2, T3 arg3)
    {
        ArgumentNullException.ThrowIfNull(func);
        return FSharpFunc<T1, T2>.InvokeFast(func, arg1, arg2, arg3)!;
    }

    /// <summary>
    /// Calls an F# function of <see cref="Unit"/>. The <see cref="Unit"/> argument, which no
    /// other CLR language can name, is supplied here.
    /// </summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    public static TResult Invoke<TResult>(this FSharpFunc<Unit, TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        return func.Invoke(null!)!;
    }

    /// <summary>
    /// Calls an F# function of <see cref="Unit"/> that returns <see cref="Unit"/>. The
    /// <see cref="Unit"/> argument, which no other CLR language can name, is supplied here.
    /// </summary>
    /// <param name="action">The F# function.</param>
    public static void Run(this FSharpFunc<Unit, Unit> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        action.Invoke(null!);
    }

    /// <summary>
    /// Partial application: supplies the first argument and returns the rest of the function.
    /// </summary>
    /// <typeparam name="T1">The type of the first argument.</typeparam>
    /// <typeparam name="T2">The type of the second argument.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="func">The F# function.</param>
    /// <param name="arg1">The first argument.</param>
    public static FSharpFunc<T2, TResult> Apply<T1, T2, TResult>(this FSharpFunc<T1, FSharpFunc<T2, TResult>> func, T1 arg1)
    {
        ArgumentNullException.ThrowIfNull(func);
        return func.Invoke(arg1);
    }
}
