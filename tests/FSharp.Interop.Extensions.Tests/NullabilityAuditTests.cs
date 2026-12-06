using System.Reflection;
using FSharp.Interop.Extensions;
using Xunit;
using Xunit.Abstractions;

namespace FSharp.Interop.Extensions.Tests;

/// <summary>
/// The nullability audit of the lab (<c>lab/InteropLab.Cs/Audit/Audit.cs</c>), run over the library.
/// A position with no null state gives no warning in C#. The numbers are in the README of the
/// repository. When this test fails, read the output and update the table there.
/// </summary>
public class NullabilityAuditTests(ITestOutputHelper output)
{
    [Fact]
    public void Every_position_has_a_null_state_except_the_two_static_extension_members()
    {
        var audit = NullabilityAudit.Run(typeof(OptionExtensions).Assembly);

        output.WriteLine($"{audit.Positions} reference-type positions: {audit.NotNull} non-null, {audit.Nullable} nullable, {audit.Unknown} unknown");
        foreach (var position in audit.UnknownPositions)
        {
            output.WriteLine($"   no null state: {position}");
        }

        Assert.Equal(256, audit.Positions);
        Assert.Equal(176, audit.NotNull);
        Assert.Equal(78, audit.Nullable);

        // A static extension member of C# 14 is compiled to a static method on the container
        // class. For `Ok(T value)` and `Error(TError error)`, that method has no null state for
        // the parameter. The extension properties of OptionMembers are compiled in the same
        // way, and they do have a null state.
        Assert.Equal(
            ["ResultFactories.Ok parameter 'value'", "ResultFactories.Error parameter 'error'"],
            audit.UnknownPositions);
    }
}

/// <summary>Counts the public positions of a reference type by their null state.</summary>
internal static class NullabilityAudit
{
    public sealed record Result(int Positions, int NotNull, int Nullable, int Unknown, IReadOnlyList<string> UnknownPositions);

    public static Result Run(Assembly assembly)
    {
        var context = new NullabilityInfoContext();
        int nonNull = 0, nullable = 0;
        var unknown = new List<string>();

        void Count(string position, Type type, Func<NullabilityInfo> read)
        {
            // Only reference types and type parameters can have a null state.
            if (type.IsValueType && !type.IsGenericParameter)
            {
                return;
            }

            NullabilityState state;
            try
            {
                state = read().ReadState;
            }
            catch (InvalidOperationException)
            {
                state = NullabilityState.Unknown;
            }

            if (state == NullabilityState.NotNull)
            {
                nonNull++;
            }
            else if (state == NullabilityState.Nullable)
            {
                nullable++;
            }
            else
            {
                unknown.Add(position);
            }
        }

        foreach (var type in assembly.GetExportedTypes())
        {
            // Skip compiler-generated types.
            if (type.Name.StartsWith('<'))
            {
                continue;
            }

            foreach (var ctor in type.GetConstructors(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                foreach (var parameter in ctor.GetParameters())
                {
                    Count($"{type.Name}..ctor parameter '{parameter.Name}'", parameter.ParameterType, () => context.Create(parameter));
                }
            }

            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (method.IsSpecialName)
                {
                    continue;
                }

                foreach (var parameter in method.GetParameters())
                {
                    Count($"{type.Name}.{method.Name} parameter '{parameter.Name}'", parameter.ParameterType, () => context.Create(parameter));
                }

                if (method.ReturnType != typeof(void))
                {
                    Count($"{type.Name}.{method.Name} return", method.ReturnParameter.ParameterType, () => context.Create(method.ReturnParameter));
                }
            }

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Count($"{type.Name}.{property.Name} property", property.PropertyType, () => context.Create(property));
            }

            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Count($"{type.Name}.{field.Name} field", field.FieldType, () => context.Create(field));
            }
        }

        return new Result(nonNull + nullable + unknown.Count, nonNull, nullable, unknown.Count, unknown);
    }
}
