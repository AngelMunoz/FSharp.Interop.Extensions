using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions.CSharp;

/// <summary>
/// Extension properties and enumeration for the F# option types. These members exist only in
/// the C# 14 form. G# cannot call them, and C# 13 and earlier cannot declare or use them.
/// </summary>
/// <remarks>
/// <para>
/// The extension methods in <see cref="FSharp.Interop.Extensions"/> do the same work for every
/// language. These members are here for the C# code that wants the shorter form:
/// <c>option.HasValue</c> instead of <c>option.IsSome()</c>, and
/// <c>foreach (var value in option)</c>.
/// </para>
/// </remarks>
public static class OptionMembers
{
    /// <summary>Properties of <see cref="FSharpOption{T}"/>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option. It can be <c>None</c>.</param>
    extension<T>(FSharpOption<T>? option)
    {
        /// <summary><see langword="true"/> when the option holds a value.</summary>
        public bool HasValue => option is not null;

        /// <summary>The value, or <see langword="default"/> for <c>None</c>.</summary>
        public T? ValueOrDefault => option is null ? default : option.Value;

        /// <summary>
        /// The value as a sequence of zero or one elements. With it,
        /// <c>foreach (var value in option)</c> goes once over <c>Some</c> and zero times over
        /// <c>None</c>.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            if (option is not null)
            {
                yield return option.Value;
            }
        }
    }

    /// <summary>Properties of <see cref="FSharpValueOption{T}"/>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="option">The option.</param>
    extension<T>(FSharpValueOption<T> option)
    {
        /// <summary><see langword="true"/> when the option holds a value.</summary>
        public bool HasValue => option.IsValueSome;

        /// <summary>The value, or <see langword="default"/> for <c>ValueNone</c>.</summary>
        public T? ValueOrDefault => option.IsValueSome ? option.Value : default;

        /// <summary>
        /// The value as a sequence of zero or one elements. With it,
        /// <c>foreach (var value in option)</c> goes once over <c>ValueSome</c> and zero times
        /// over <c>ValueNone</c>.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            if (option.IsValueSome)
            {
                yield return option.Value;
            }
        }
    }
}
