(**
---
category: Collections
categoryindex: 1
index: 3
---
*)

(*** hide ***)
#r "../src/FSharpx.Collections/bin/Debug/netstandard2.0/FSharpx.Collections.dll"

(**
# Queue

An immutable first-in, first-out (FIFO) collection, based on Okasaki's batched queue.
Elements are added at the back with `conj` and removed from the front.

Use a `Queue` when items must be processed in arrival order and you want to keep earlier versions
(for example breadth-first search or work lists). Use `Deque` if you need both ends.
More details can be found in the [API docs](reference/fsharpx-collections-queue-1.html).
*)

open FSharpx.Collections

let queue = Queue.empty |> Queue.conj "first" |> Queue.conj "second" |> Queue.conj "third"
(*** include-value: queue ***)

// Peek at the front element
Queue.head queue
(*** include-it ***)

// Remove the front element; returns the element and the remaining queue
let front, rest = Queue.uncons queue
(*** include-value: front ***)
(*** include-value: rest ***)

// The original queue is unchanged
Queue.length queue
(*** include-it ***)

// The try functions are safe on an empty queue
Queue.tryHead Queue.empty<int>
(*** include-it ***)

// Queues can be built from sequences and transformed
Queue.ofSeq [ 1..5 ] |> Queue.map (fun x -> x * x) |> Queue.toList
(*** include-it ***)
