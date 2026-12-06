using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Builders for <see cref="FSharpList{T}"/>, the F# <c>list</c> type.
/// </summary>
/// <remarks>
/// <para>
/// Reading an F# list needs no help: it is an <see cref="IReadOnlyList{T}"/>, so
/// <see langword="foreach"/>, the indexer, LINQ, and <c>Length</c> work directly. These methods
/// are for the other direction, to author a list for an F# API.
/// </para>
/// <para>
/// A C# 12 collection expression builds a list too when the target type is known:
/// <c>FSharpList&lt;int&gt; list = [1, 2, 3];</c>. FSharp.Core 9 and later include the
/// <c>CollectionBuilder</c> attribute on the type, so FSharp.Core 10 satisfies this.
/// </para>
/// </remarks>
public static class ListExtensions
{
    /// <summary>Builds an F# list from any sequence, such as an array or <c>List&lt;T&gt;</c>.</summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="source">The elements. The order is kept.</param>
    public static FSharpList<T> ToFSharpList<T>(this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return ListModule.OfSeq(source);
    }

    /// <summary>
    /// Prepends one element. This is the F# <c>::</c> operator, so the list is the receiver and
    /// the new head is the argument: <c>tail.Cons(head)</c>.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="tail">The list that becomes the tail of the result.</param>
    /// <param name="head">The element that becomes the head of the result.</param>
    public static FSharpList<T> Cons<T>(this FSharpList<T> tail, T head)
    {
        ArgumentNullException.ThrowIfNull(tail);
        return FSharpList<T>.Cons(head, tail);
    }

    /// <summary>
    /// The list as an <see cref="IReadOnlyCollection{T}"/>, for code that needs <c>Count</c>.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="list">The list.</param>
    /// <remarks>
    /// F# implements <c>Count</c> as an explicit interface member. On the list itself, the name
    /// binds to the LINQ method in C#. The interface gives the property.
    /// </remarks>
    public static IReadOnlyCollection<T> AsReadOnlyCollection<T>(this FSharpList<T> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        return list;
    }
}
