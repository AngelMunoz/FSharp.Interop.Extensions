using InteropLab.Fs;

namespace InteropLab.Cs.Eased;

/// <summary>
/// The fixes that live in the F# source ('InteropLab.Fs.SourceFixes').
/// </summary>
internal static class SourceFixesSection
{
    public static void Run()
    {
        Out.Section("Fixes in the F# source");

        // 1. An overload with a delegate parameter. The lambda goes straight in.
        var result = InteropLab.Fs.SourceFixes.Validator.Validate(age => Options.validateAge(age * 2), 18);
        Out.Line("Validator.Validate with a lambda", result.IsOk ? $"ok {result.ResultValue}" : $"error {result.ErrorValue}");

        // 2. An optional argument that is optional here too.
        var stepper = new InteropLab.Fs.SourceFixes.Stepper(10);
        Out.Line("Step()", stepper.Step());
        Out.Line("Step(5)", stepper.Step(5));

        // 3. A compiled name in the style of the other .NET languages.
        Out.Line("GetAnswer", InteropLab.Fs.SourceFixes.GetAnswer());
    }
}
