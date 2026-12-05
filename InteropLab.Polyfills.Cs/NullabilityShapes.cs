using System.Diagnostics.CodeAnalysis;

namespace InteropLab.Polyfills.Cs;

/// <summary>
/// The shapes of C# nullable annotations. The F# consumer
/// ('InteropLab.FsConsumer') reads them, to show how each shape arrives in F#.
/// </summary>
public static class NullabilityShapes
{
    /// <summary>Shape 1: a non-null reference parameter and a non-null return value.</summary>
    public static string NonNull(string value) => value;

    /// <summary>Shape 2: 'string?' for the parameter and for the return value.</summary>
    public static string? Nullable(string? value) => value;

    /// <summary>
    /// Shape 3: an unconstrained 'T?'. It is nullable for a reference type,
    /// and plain 'T' for a value type.
    /// </summary>
    public static T? Unconstrained<T>(T value) => value;

    /// <summary>Shape 4: 'T?' with 'where T : class'.</summary>
    public static T? ClassConstrained<T>(T value) where T : class => value;

    /// <summary>Shape 5: 'T?' with 'where T : struct'. This is System.Nullable&lt;T&gt;.</summary>
    public static T? StructConstrained<T>(T? value) where T : struct => value;

    /// <summary>Shape 6: a 'notnull' constraint. The parameter is 'T' and the result is 'T?'.</summary>
    public static T? NotNullConstrained<T>(T value) where T : notnull => value;

    /// <summary>Shape 7: a postcondition. When the result is true, 'value' is not null.</summary>
    public static bool TryGet(bool hasValue, [NotNullWhen(true)] out string? value)
    {
        value = hasValue ? "found" : null;
        return hasValue;
    }

    /// <summary>Shape 8: the result is not null when the argument is not null.</summary>
    [return: NotNullIfNotNull(nameof(value))]
    public static string? PassThrough(string? value) => value;

    /// <summary>Shape 9: a parameter that accepts null, but is not null inside the method.</summary>
    public static string AcceptsNull([AllowNull] string value) => value ?? "";
}
