namespace InteropLab.Fs

module Functions =
    /// <summary>
    /// A curried function stored as a value. The compiler sees the lambda and
    /// emits a static method with two 'int' parameters.
    /// </summary>
    let add: int -> int -> int = fun a b -> a + b

    /// A curried let-bound function. Compiles to a static method with two parameters.
    let addCurried (a: int) (b: int) : int = a + b

    /// A tupled function. Compiles to a static method with one Tuple parameter.
    let addTupled (a: int, b: int) : int = a + b

    /// A function that returns a function.
    let adder (a: int) : int -> int = fun b -> a + b

    /// Higher-order: takes a function.
    let apply (f: int -> int) (x: int) : int = f x

    /// Higher-order: takes a curried two-argument function.
    let apply2 (f: int -> int -> int) (x: int) (y: int) : int = f x y

    /// Takes a function that takes unit.
    let force (thunk: unit -> int) : int = thunk ()

    /// Takes a function that returns unit.
    let runTwice (action: unit -> unit) : unit =
        action ()
        action ()

    /// <summary>
    /// Takes unit only. The compiler emits a static method with no parameters.
    /// </summary>
    let ping: unit -> string = fun () -> "pong"

    /// Takes a predicate.
    let keepIf (predicate: int -> bool) (items: int list) : int list = List.filter predicate items

    /// Returns a function.
    let multiplyBy (factor: int) : int -> int = fun x -> x * factor

    /// Returns a function that captures two function parameters.
    let compose (f: int -> int) (g: int -> int) : int -> int = fun x -> f (g x)

    /// <summary>
    /// A function value that is not a lambda. It is a partial application of a
    /// module function.
    /// </summary>
    let mapOptionValue: (int -> string) -> int option -> string option = Option.map

    /// Returns a curried function value.
    let makeAdder (a: int) : int -> int -> int = fun x y -> x + y + a

    /// Takes a function and returns a function.
    let twice (f: int -> int) : int -> int = fun x -> f (f x)
