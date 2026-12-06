// file: Eased/EasedNullability.gs
// G# 0.6.46 does not check the null state of an ARGUMENT for an imported
// method. The three parameters below are non-null in metadata. The 'RawNullability'
// section shows that a G# function rejects nil (GS0154).
// 'EasedPlatformNone' shows the one nil check that G# does: a platform-typed
// nil value that becomes a receiver or a non-null variable.
package InteropLab.Gs

import System
import System.IO
import InteropLab.Fs
import InteropLab.Polyfills.Cs
import FsPoly = InteropLab.Polyfills.Fs

func EasedNullability() {
    Section("Nullability of imported calls")

    let ada = Person("Ada", 36)

    // 1. The C# polyfill: 'WithName' takes a non-null string.
    //    The compiler gives no diagnostic. The call creates a Person with a
    //    null Name.
    let renamed = ModelExtensions.WithName(ada, nil)
    Console.WriteLine("C# polyfill, WithName(ada, nil): Name is nil = ${renamed.Name == nil}")

    // 2. The F# polyfill: the same method, the same result.
    let renamedToo = FsPoly.ModelExtensions.WithName(ada, nil)
    Console.WriteLine("F# polyfill, WithName(ada, nil): Name is nil = ${renamedToo.Name == nil}")

    // 3. The F# library: 'upper' takes a non-null string and dereferences it.
    try {
        Nullability.upper(nil)
    } catch (error NullReferenceException) {
        Console.WriteLine("F# library, upper(nil): NullReferenceException at run time")
    }

    // 4. The base class library. The compiler gives no diagnostic. The method
    //    checks its own argument at run time.
    try {
        Path.Combine(nil, "b")
    } catch (error ArgumentNullException) {
        Console.WriteLine("BCL, Path.Combine(nil, b): ArgumentNullException at run time")
    }
}
