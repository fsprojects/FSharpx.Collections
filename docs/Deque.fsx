(**
---
category: Collections
categoryindex: 1
index: 4
---
*)

(*** hide ***)
#r "../src/FSharpx.Collections/bin/Debug/netstandard2.0/FSharpx.Collections.dll"

(**
# Deque

An immutable double-ended queue: elements can be added, inspected and removed at both the front and the back.
Reversing a `Deque` is O(1).

Use a `Deque` when you need both ends, for example for sliding windows or undo histories.
If you only add at the back and remove from the front, `Queue` is enough.
More details can be found in the [API docs](reference/fsharpx-collections-deque-1.html).
*)

open FSharpx.Collections

let deque = Deque.ofList [ 2; 3; 4 ] |> Deque.cons 1 |> Deque.conj 5
(*** include-value: deque ***)

// Inspect both ends
Deque.head deque
(*** include-it ***)

Deque.last deque
(*** include-it ***)

// Remove from the front
let first, withoutFirst = Deque.uncons deque
(*** include-value: first ***)
(*** include-value: withoutFirst ***)

// Remove from the back
let withoutLast, last = Deque.unconj deque
(*** include-value: withoutLast ***)
(*** include-value: last ***)

// Reverse
Deque.rev deque |> Deque.toList
(*** include-it ***)

// The try functions are safe on an empty deque
Deque.tryLast Deque.empty<int>
(*** include-it ***)
