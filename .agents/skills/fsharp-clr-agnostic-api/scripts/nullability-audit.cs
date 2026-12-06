#:property IsAotCompatible=false
#:property NoWarn=IL2026;IL2075;IL2072;IL2067
#:property nullable=enable
// The nullability audit of InteropLab (lab/InteropLab.Cs/Audit/Audit.cs), for any assembly.
// It reads each public parameter, return value, property, constructor parameter, and field of a
// reference type with NullabilityInfoContext, and counts the positions by their null state. A
// position with no null state gives no warning in C#.
//
// Run: dotnet run --file nullability-audit.cs -- <path-to-library.dll> [--dir <folder-of-its-dependencies>] [...]
// The exit code is 0. The --file matters in a folder that has a project file. Without it,
// dotnet run builds that project instead.
//
// Pass the DLL from the output folder of an application that references the library, such as a
// consumer project. Its dependencies are next to it there. For a DLL elsewhere, give the folder
// of a dependency with --dir.

using System.Reflection;
using System.Runtime.Loader;

var paths = new List<string>();
var directories = new List<string>();

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--dir" && i + 1 < args.Length)
    {
        directories.Add(Path.GetFullPath(args[++i]));
    }
    else
    {
        paths.Add(Path.GetFullPath(args[i]));
    }
}

if (paths.Count == 0)
{
    Console.Error.WriteLine("Usage: dotnet run --file nullability-audit.cs -- <assembly.dll> [--dir <folder>] [...]");
    return 1;
}

// The dependencies: the folders given with --dir, and the folder of each assembly.
foreach (var path in paths)
{
    directories.Add(Path.GetDirectoryName(path)!);
}

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    foreach (var directory in directories)
    {
        var candidate = Path.Combine(directory, name.Name + ".dll");
        if (File.Exists(candidate))
        {
            return context.LoadFromAssemblyPath(candidate);
        }
    }

    return null;
};

foreach (var path in paths)
{
    var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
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

    var total = nonNull + nullable + unknown.Count;
    Console.WriteLine($"{assembly.GetName().Name}: {total} reference-type positions: {nonNull} non-null, {nullable} nullable, {unknown.Count} unknown");

    foreach (var position in unknown.Take(20))
    {
        Console.WriteLine($"   no null state: {position}");
    }

    if (unknown.Count > 20)
    {
        Console.WriteLine($"   ... and {unknown.Count - 20} more");
    }
}

return 0;
