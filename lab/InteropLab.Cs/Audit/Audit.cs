using System.Reflection;
using InteropLab.Fs;
using Microsoft.FSharp.Core;

namespace InteropLab.Cs.Audit;

/// <summary>
/// Reads the nullable annotations of public APIs with reflection.
/// A position with the state 'Unknown' has no annotation. The compiler does not
/// help a consumer at that position.
/// An F# project needs '&lt;Nullable&gt;enable&lt;/Nullable&gt;' for the annotations.
/// </summary>
internal static class Audit
{
    public static void Run()
    {
        Out.Section("Nullability audit (reflection)");

        Report("InteropLab.Fs (F#, Nullable enable)", typeof(Person).Assembly);
        Report("InteropLab.Polyfills.Cs (C#, Nullable enable)", typeof(Polyfills.Cs.OptionExtensions).Assembly);
        Report("InteropLab.Polyfills.Fs (F#, Nullable enable)", typeof(Polyfills.Fs.OptionExtensions).Assembly);
        Report("FSharp.Core (no annotations)", typeof(FSharpOption<>).Assembly);
        Out.Line("note", "Unknown positions give no warning in C#, and platform types (T!) in G#.");
    }

    private static void Report(string label, Assembly assembly)
    {
        var context = new NullabilityInfoContext();
        var nonNull = 0;
        var nullable = 0;
        var unknown = 0;
        var samples = new List<string>();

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
                unknown++;
                if (samples.Count < 3)
                {
                    samples.Add(position);
                }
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

        var total = nonNull + nullable + unknown;
        Out.Line(label, $"{total} reference-type positions: {nonNull} non-null, {nullable} nullable, {unknown} unknown");

        if (samples.Count > 0)
        {
            Out.Line("   unknown positions (first 3)", string.Join(" | ", samples));
        }
    }
}
