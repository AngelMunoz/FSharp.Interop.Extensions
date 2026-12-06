using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions;

/// <summary>
/// Builders for <see cref="FSharpMap{TKey,TValue}"/>, the F# <c>Map</c> type.
/// </summary>
/// <remarks>
/// <para>
/// Reading an F# map needs no help: it is an <see cref="IReadOnlyDictionary{TKey,TValue}"/>, so
/// the indexer, <c>TryGetValue</c>, <c>Count</c>, and LINQ work directly. <c>Add</c> and
/// <c>Remove</c> are there too. They return a new map and leave the old one unchanged.
/// </para>
/// <para>
/// These methods are for the other direction, to author a map for an F# API. An F# map has no
/// collection expression in C#, because its type has no builder attribute.
/// </para>
/// </remarks>
public static class MapExtensions
{
    /// <summary>
    /// Builds an F# map from key-value pairs, such as a <c>Dictionary&lt;TKey,TValue&gt;</c> or
    /// an array of <see cref="KeyValuePair{TKey,TValue}"/>.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    /// <param name="source">The pairs.</param>
    /// <remarks>When a key appears more than once, the pair that comes last wins. This is the
    /// behavior of <c>Map.ofSeq</c>.</remarks>
    public static FSharpMap<TKey, TValue> ToFSharpMap<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return MapModule.OfSeq(source.Select(pair => Tuple.Create(pair.Key, pair.Value)));
    }

    /// <summary>
    /// Builds an F# map from tuples, such as <c>new[] { ("a", 1), ("b", 2) }</c>.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    /// <param name="source">The pairs.</param>
    /// <remarks>When a key appears more than once, the pair that comes last wins. This is the
    /// behavior of <c>Map.ofSeq</c>.</remarks>
    public static FSharpMap<TKey, TValue> ToFSharpMap<TKey, TValue>(this IEnumerable<(TKey Key, TValue Value)> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return MapModule.OfSeq(source.Select(pair => Tuple.Create(pair.Key, pair.Value)));
    }
}
