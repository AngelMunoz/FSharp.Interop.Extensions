// file: Raw/Helpers.gs
// Print helpers. F# collections implement IEnumerable<T>, so String.Join works.
package InteropLab.Gs

import System
import System.Collections.Generic
import System.Linq
import InteropLab.Fs
import Microsoft.FSharp.Collections

func Section(title string) {
    Console.WriteLine()
    Console.WriteLine("== ${title} ==")
}

func ShowInts(items IEnumerable[int32]) string {
    return String.Join(" ", items)
}

func ShowMap(table FSharpMap[string, int32]) string {
    return String.Join(";", table.Select(kv -> "${kv.Key}=${kv.Value}"))
}

func ShowSet(items FSharpSet[int32]) string {
    return String.Join(" ", items)
}

func Describe(shape Shape) string {
    return switch shape {
    case c is Shape.Circle: "circle r=${c.radius}"
    case r is Shape.Rectangle: "rectangle ${r.width}x${r.height}"
    default: "point"
    }
}
