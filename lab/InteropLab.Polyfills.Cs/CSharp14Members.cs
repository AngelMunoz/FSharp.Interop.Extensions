using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

namespace InteropLab.Polyfills.Cs;

/// <summary>
/// Members that only C# 14 can author: extension properties and static
/// extension members. F# cannot author them. The G# consumer cannot call them
/// (verified: GS0158 and GS0159 in the G# consumer). C# 13 and earlier cannot
/// declare them.
/// </summary>
public static class CSharp14Members
{
    extension<T>(FSharpOption<T>? option)
    {
        /// <summary>True for 'Some'.</summary>
        public bool HasValue => option is not null;

        /// <summary>The value, or 'default' for 'None'.</summary>
        public T? ValueOrDefault => option is null ? default : option.Value;
    }

    extension<T>(FSharpList<T> list)
    {
        /// <summary>The first element, or 'default' for an empty list.</summary>
        public T? HeadOrDefault => list.IsEmpty ? default : list.Head;
    }

    extension<T>(FSharpList<T>)
    {
        /// <summary>A new way to build a list: 'FSharpList&lt;int&gt;.From(values)'.</summary>
        public static FSharpList<T> From(IEnumerable<T> source) => ListModule.OfSeq(source);
    }
}
