using Microsoft.FSharp.Core;

namespace FSharp.Interop.Extensions.CSharp;

/// <summary>
/// Static factories on <see cref="FSharpResult{T,TError}"/>. These members exist only in the
/// C# 14 form. G# cannot call them, and C# 13 and earlier cannot declare or use them.
/// </summary>
/// <remarks>
/// The call reads like a factory of the type itself: <c>FSharpResult&lt;int, string&gt;.Ok(1)</c>.
/// FSharp.Core has the same two factories with the names <c>NewOk</c> and <c>NewError</c>.
/// </remarks>
public static class ResultFactories
{
    /// <summary>Factories for <see cref="FSharpResult{T,TError}"/>.</summary>
    /// <typeparam name="T">The type of the <c>Ok</c> value.</typeparam>
    /// <typeparam name="TError">The type of the <c>Error</c> value.</typeparam>
    extension<T, TError>(FSharpResult<T, TError>)
    {
        /// <summary>Creates an <c>Ok</c> result.</summary>
        /// <param name="value">The <c>Ok</c> value.</param>
        public static FSharpResult<T, TError> Ok(T value) => FSharpResult<T, TError>.NewOk(value);

        /// <summary>Creates an <c>Error</c> result.</summary>
        /// <param name="error">The <c>Error</c> value.</param>
        public static FSharpResult<T, TError> Error(TError error) => FSharpResult<T, TError>.NewError(error);
    }
}
