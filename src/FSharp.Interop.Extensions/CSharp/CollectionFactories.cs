using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions.CSharp;

// A static extension member has no receiver parameter in its compiled signature. Members for
// different receiver types therefore need separate static classes, or they collide by name
// and parameter types.

/// <summary>
/// Static factories on <see cref="FSharpList{T}"/>. These members exist only in the C# 14 form.
/// G# cannot call them, and C# 13 and earlier cannot declare or use them.
/// </summary>
/// <remarks>
/// The call reads like a factory of the type itself: <c>FSharpList&lt;int&gt;.From(1, 2, 3)</c>.
/// The extension method <c>ToFSharpList</c> in <see cref="FSharp.Interop.Extensions"/> does the
/// same for every language.
/// </remarks>
public static class ListFactory
{
    /// <summary>Factories for <see cref="FSharpList{T}"/>.</summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    extension<T>(FSharpList<T>)
    {
        /// <summary>Builds a list from a sequence.</summary>
        /// <param name="source">The elements. The order is kept.</param>
        public static FSharpList<T> From(IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            return ListModule.OfSeq(source);
        }

        /// <summary>Builds a list from the arguments, such as <c>From(1, 2, 3)</c>.</summary>
        /// <param name="items">The elements. The order is kept.</param>
        public static FSharpList<T> From(params T[] items)
        {
            ArgumentNullException.ThrowIfNull(items);
            return ListModule.OfSeq(items);
        }
    }
}

/// <summary>
/// Static factories on <see cref="FSharpSet{T}"/>. These members exist only in the C# 14 form.
/// G# cannot call them, and C# 13 and earlier cannot declare or use them.
/// </summary>
/// <remarks>
/// The call reads like a factory of the type itself: <c>FSharpSet&lt;int&gt;.From(3, 1, 2)</c>.
/// The extension method <c>ToFSharpSet</c> in <see cref="FSharp.Interop.Extensions"/> does the
/// same for every language.
/// </remarks>
public static class SetFactory
{
    /// <summary>Factories for <see cref="FSharpSet{T}"/>.</summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    extension<T>(FSharpSet<T>)
    {
        /// <summary>Builds a set from a sequence.</summary>
        /// <param name="source">The elements. Each value is in the set once.</param>
        public static FSharpSet<T> From(IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            return SetModule.OfSeq(source);
        }

        /// <summary>Builds a set from the arguments, such as <c>From(3, 1, 2)</c>.</summary>
        /// <param name="items">The elements. Each value is in the set once.</param>
        public static FSharpSet<T> From(params T[] items)
        {
            ArgumentNullException.ThrowIfNull(items);
            return SetModule.OfSeq(items);
        }
    }
}

/// <summary>
/// Static factories on <see cref="FSharpMap{TKey,TValue}"/>. These members exist only in the
/// C# 14 form. G# cannot call them, and C# 13 and earlier cannot declare or use them.
/// </summary>
/// <remarks>
/// The call reads like a factory of the type itself: <c>FSharpMap&lt;string, int&gt;.From(("a", 1), ("b", 2))</c>.
/// The extension methods <c>ToFSharpMap</c> in <see cref="FSharp.Interop.Extensions"/> do the
/// same for every language.
/// </remarks>
public static class MapFactory
{
    /// <summary>Factories for <see cref="FSharpMap{TKey,TValue}"/>.</summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    extension<TKey, TValue>(FSharpMap<TKey, TValue>)
    {
        /// <summary>
        /// Builds a map from pairs, such as <c>From(("a", 1), ("b", 2))</c>.
        /// </summary>
        /// <param name="items">The key-value pairs.</param>
        /// <remarks>When a key appears more than once, the pair that comes last wins. This is the
        /// behavior of <c>Map.ofSeq</c>.</remarks>
        public static FSharpMap<TKey, TValue> From(params (TKey Key, TValue Value)[] items)
        {
            ArgumentNullException.ThrowIfNull(items);
            return MapModule.OfSeq(items.Select(pair => Tuple.Create(pair.Key, pair.Value)));
        }

        /// <summary>Builds a map from a sequence of tuple pairs.</summary>
        /// <param name="source">The pairs.</param>
        /// <remarks>When a key appears more than once, the pair that comes last wins. This is the
        /// behavior of <c>Map.ofSeq</c>.</remarks>
        public static FSharpMap<TKey, TValue> From(IEnumerable<(TKey Key, TValue Value)> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            return MapModule.OfSeq(source.Select(pair => Tuple.Create(pair.Key, pair.Value)));
        }

        /// <summary>Builds a map from key-value pairs, such as a <c>Dictionary&lt;TKey,TValue&gt;</c>.</summary>
        /// <param name="source">The pairs.</param>
        /// <remarks>When a key appears more than once, the pair that comes last wins. This is the
        /// behavior of <c>Map.ofSeq</c>.</remarks>
        public static FSharpMap<TKey, TValue> From(IEnumerable<KeyValuePair<TKey, TValue>> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            return MapModule.OfSeq(source.Select(pair => Tuple.Create(pair.Key, pair.Value)));
        }
    }
}
