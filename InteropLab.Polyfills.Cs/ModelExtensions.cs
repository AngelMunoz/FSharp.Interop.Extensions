using System.Runtime.CompilerServices;
using InteropLab.Fs;

namespace InteropLab.Polyfills.Cs;

/// <summary>
/// Helpers for the types of the library that a generic extension cannot cover:
/// copy helpers for records, 'Match' for unions, and a new name for a field
/// that has a G# reserved word.
/// </summary>
public static class ModelExtensions
{
    /// <summary>A copy of the record with a new age. C# cannot use the F# 'with' syntax.</summary>
    public static Person WithAge(this Person person, int age) => new(person.Name, age);

    public static Person WithName(this Person person, string name) => new(name, person.Age);

    public static TResult Match<TResult>(this Shape shape, Func<double, TResult> circle, Func<double, double, TResult> rectangle, Func<TResult> point) =>
        shape switch
        {
            Shape.Circle c => circle(c.radius),
            Shape.Rectangle r => rectangle(r.width, r.height),
            _ => point(),
        };

    public static TResult Match<TResult>(this SShape shape, Func<double, TResult> circle, Func<TResult> point) =>
        shape.IsSCircle ? circle(shape.radius) : point();

    /// <summary>'Widget.map' has a name that is a reserved word in G#.</summary>
    public static string GetMap(this Widget widget) => widget.map;
}
