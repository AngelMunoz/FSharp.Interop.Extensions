using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Extension methods for <see cref="FSharpChoice{T1,T2}"/> and the other <c>Choice</c> types,
/// which have two to seven cases.
/// </summary>
/// <remarks>
/// Each method handles every case in one call, so that no case can be forgotten. Without them,
/// C# uses a <see langword="switch"/> on the nested case types and G# uses <c>is</c> with a
/// smart cast. Both work without help. The methods only make the common call shorter.
/// </remarks>
public static class ChoiceExtensions
{
    /// <summary>Handles both cases of a <see cref="FSharpChoice{T1,T2}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    public static TResult Match<T1, T2, TResult>(this FSharpChoice<T1, T2> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        return choice switch
        {
            FSharpChoice<T1, T2>.Choice1Of2 c1 => choice1(c1.Item),
            _ => choice2(((FSharpChoice<T1, T2>.Choice2Of2)choice).Item),
        };
    }

    /// <summary>Handles the three cases of a <see cref="FSharpChoice{T1,T2,T3}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="T3">The type of the third case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    /// <param name="choice3">Handles the third case.</param>
    public static TResult Match<T1, T2, T3, TResult>(this FSharpChoice<T1, T2, T3> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        ArgumentNullException.ThrowIfNull(choice3);
        return choice switch
        {
            FSharpChoice<T1, T2, T3>.Choice1Of3 c1 => choice1(c1.Item),
            FSharpChoice<T1, T2, T3>.Choice2Of3 c2 => choice2(c2.Item),
            _ => choice3(((FSharpChoice<T1, T2, T3>.Choice3Of3)choice).Item),
        };
    }

    /// <summary>Handles the four cases of a <see cref="FSharpChoice{T1,T2,T3,T4}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="T3">The type of the third case.</typeparam>
    /// <typeparam name="T4">The type of the fourth case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    /// <param name="choice3">Handles the third case.</param>
    /// <param name="choice4">Handles the fourth case.</param>
    public static TResult Match<T1, T2, T3, T4, TResult>(this FSharpChoice<T1, T2, T3, T4> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3, Func<T4, TResult> choice4)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        ArgumentNullException.ThrowIfNull(choice3);
        ArgumentNullException.ThrowIfNull(choice4);
        return choice switch
        {
            FSharpChoice<T1, T2, T3, T4>.Choice1Of4 c1 => choice1(c1.Item),
            FSharpChoice<T1, T2, T3, T4>.Choice2Of4 c2 => choice2(c2.Item),
            FSharpChoice<T1, T2, T3, T4>.Choice3Of4 c3 => choice3(c3.Item),
            _ => choice4(((FSharpChoice<T1, T2, T3, T4>.Choice4Of4)choice).Item),
        };
    }

    /// <summary>Handles the five cases of a <see cref="FSharpChoice{T1,T2,T3,T4,T5}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="T3">The type of the third case.</typeparam>
    /// <typeparam name="T4">The type of the fourth case.</typeparam>
    /// <typeparam name="T5">The type of the fifth case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    /// <param name="choice3">Handles the third case.</param>
    /// <param name="choice4">Handles the fourth case.</param>
    /// <param name="choice5">Handles the fifth case.</param>
    public static TResult Match<T1, T2, T3, T4, T5, TResult>(this FSharpChoice<T1, T2, T3, T4, T5> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3, Func<T4, TResult> choice4, Func<T5, TResult> choice5)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        ArgumentNullException.ThrowIfNull(choice3);
        ArgumentNullException.ThrowIfNull(choice4);
        ArgumentNullException.ThrowIfNull(choice5);
        return choice switch
        {
            FSharpChoice<T1, T2, T3, T4, T5>.Choice1Of5 c1 => choice1(c1.Item),
            FSharpChoice<T1, T2, T3, T4, T5>.Choice2Of5 c2 => choice2(c2.Item),
            FSharpChoice<T1, T2, T3, T4, T5>.Choice3Of5 c3 => choice3(c3.Item),
            FSharpChoice<T1, T2, T3, T4, T5>.Choice4Of5 c4 => choice4(c4.Item),
            _ => choice5(((FSharpChoice<T1, T2, T3, T4, T5>.Choice5Of5)choice).Item),
        };
    }

    /// <summary>Handles the six cases of a <see cref="FSharpChoice{T1,T2,T3,T4,T5,T6}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="T3">The type of the third case.</typeparam>
    /// <typeparam name="T4">The type of the fourth case.</typeparam>
    /// <typeparam name="T5">The type of the fifth case.</typeparam>
    /// <typeparam name="T6">The type of the sixth case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    /// <param name="choice3">Handles the third case.</param>
    /// <param name="choice4">Handles the fourth case.</param>
    /// <param name="choice5">Handles the fifth case.</param>
    /// <param name="choice6">Handles the sixth case.</param>
    public static TResult Match<T1, T2, T3, T4, T5, T6, TResult>(this FSharpChoice<T1, T2, T3, T4, T5, T6> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3, Func<T4, TResult> choice4, Func<T5, TResult> choice5, Func<T6, TResult> choice6)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        ArgumentNullException.ThrowIfNull(choice3);
        ArgumentNullException.ThrowIfNull(choice4);
        ArgumentNullException.ThrowIfNull(choice5);
        ArgumentNullException.ThrowIfNull(choice6);
        return choice switch
        {
            FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice1Of6 c1 => choice1(c1.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice2Of6 c2 => choice2(c2.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice3Of6 c3 => choice3(c3.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice4Of6 c4 => choice4(c4.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice5Of6 c5 => choice5(c5.Item),
            _ => choice6(((FSharpChoice<T1, T2, T3, T4, T5, T6>.Choice6Of6)choice).Item),
        };
    }

    /// <summary>Handles the seven cases of a <see cref="FSharpChoice{T1,T2,T3,T4,T5,T6,T7}"/>.</summary>
    /// <typeparam name="T1">The type of the first case.</typeparam>
    /// <typeparam name="T2">The type of the second case.</typeparam>
    /// <typeparam name="T3">The type of the third case.</typeparam>
    /// <typeparam name="T4">The type of the fourth case.</typeparam>
    /// <typeparam name="T5">The type of the fifth case.</typeparam>
    /// <typeparam name="T6">The type of the sixth case.</typeparam>
    /// <typeparam name="T7">The type of the seventh case.</typeparam>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="choice">The choice value.</param>
    /// <param name="choice1">Handles the first case.</param>
    /// <param name="choice2">Handles the second case.</param>
    /// <param name="choice3">Handles the third case.</param>
    /// <param name="choice4">Handles the fourth case.</param>
    /// <param name="choice5">Handles the fifth case.</param>
    /// <param name="choice6">Handles the sixth case.</param>
    /// <param name="choice7">Handles the seventh case.</param>
    public static TResult Match<T1, T2, T3, T4, T5, T6, T7, TResult>(this FSharpChoice<T1, T2, T3, T4, T5, T6, T7> choice, Func<T1, TResult> choice1, Func<T2, TResult> choice2, Func<T3, TResult> choice3, Func<T4, TResult> choice4, Func<T5, TResult> choice5, Func<T6, TResult> choice6, Func<T7, TResult> choice7)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choice1);
        ArgumentNullException.ThrowIfNull(choice2);
        ArgumentNullException.ThrowIfNull(choice3);
        ArgumentNullException.ThrowIfNull(choice4);
        ArgumentNullException.ThrowIfNull(choice5);
        ArgumentNullException.ThrowIfNull(choice6);
        ArgumentNullException.ThrowIfNull(choice7);
        return choice switch
        {
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice1Of7 c1 => choice1(c1.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice2Of7 c2 => choice2(c2.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice3Of7 c3 => choice3(c3.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice4Of7 c4 => choice4(c4.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice5Of7 c5 => choice5(c5.Item),
            FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice6Of7 c6 => choice6(c6.Item),
            _ => choice7(((FSharpChoice<T1, T2, T3, T4, T5, T6, T7>.Choice7Of7)choice).Item),
        };
    }
}
