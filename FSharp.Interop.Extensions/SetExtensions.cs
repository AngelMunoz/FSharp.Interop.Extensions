using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Builders for <see cref="FSharpSet{T}"/>, the F# <c>Set</c> type.
/// </summary>
/// <remarks>
/// <para>
/// Reading an F# set needs no help: it is an <see cref="IReadOnlyCollection{T}"/>, so
/// <c>Contains</c>, <c>Count</c>, and LINQ work directly. <c>Add</c> and <c>Remove</c> are there
/// too. They return a new set and leave the old one unchanged.
/// </para>
/// <para>
/// A C# 12 collection expression builds a set too when the target type is known:
/// <c>FSharpSet&lt;int&gt; set = [3, 1, 2];</c>. That needs FSharp.Core 11 or later, which has
/// the builder attribute on the type. This package depends on such a version.
/// </para>
/// </remarks>
public static class SetExtensions
{
    /// <summary>Builds an F# set from any sequence, such as an array or <c>List&lt;T&gt;</c>.</summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="source">The elements. Each value is in the set once.</param>
    public static FSharpSet<T> ToFSharpSet<T>(this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return SetModule.OfSeq(source);
    }
}
