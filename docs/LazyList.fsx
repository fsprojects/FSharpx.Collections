(**
---
category: Collections
categoryindex: 1
index: 6
---
*)

(*** hide ***)
#r "../src/FSharpx.Collections/bin/Debug/netstandard2.0/FSharpx.Collections.dll"

(**
# LazyList

A linked list whose elements are computed only when first needed, and then cached.
It can represent infinite sequences.

Use a `LazyList` when elements are expensive to produce or unbounded and you want to traverse them
more than once, or pattern match on head and tail. A plain `seq` recomputes its elements on each
traversal (unless cached), and an F# `list` is computed eagerly.
More details can be found in the [API docs](reference/fsharpx-collections-lazylist-1.html).
*)

open FSharpx.Collections

// An infinite list of natural numbers
let naturals = LazyList.unfold (fun n -> Some(n, n + 1)) 0

naturals |> LazyList.take 5 |> LazyList.toList
(*** include-it ***)

// map and filter are lazy too
naturals
|> LazyList.map (fun x -> x * x)
|> LazyList.filter (fun x -> x % 2 = 0)
|> LazyList.take 4
|> LazyList.toList
(*** include-it ***)

// Each element is computed only once
let logged =
    LazyList.ofSeq [ 1; 2; 3 ]
    |> LazyList.map (fun x ->
        printfn "computing %d" x
        x * 10)

LazyList.head logged
LazyList.head logged
(*** include-output ***)

// Pattern matching with the Cons and Nil active patterns
let rec sumFirst n list =
    match list with
    | LazyList.Cons(x, rest) when n > 0 -> x + sumFirst (n - 1) rest
    | _ -> 0

sumFirst 10 naturals
(*** include-it ***)

(**
Functions that need the whole list, such as `length`, `toList` or `fold`, do not terminate on an infinite list.
Use `take` first.
*)
