(**
---
category: Collections
categoryindex: 1
index: 5
---
*)

(*** hide ***)
#r "../src/FSharpx.Collections/bin/Debug/netstandard2.0/FSharpx.Collections.dll"

(**
# Heap

An immutable heap whose head is always the smallest element (ascending) or the largest (descending).
The sort order is chosen when the heap is created, and elements must support F# comparison.

Use a `Heap` as a priority queue, or when you repeatedly need the minimum or maximum while adding elements.
If you need to process items in arrival order, use `Queue` instead.
More details can be found in the [API docs](reference/fsharpx-collections-heap-1.html).
*)

open FSharpx.Collections

// The first argument is isDescending: false gives a min-heap
let minHeap = Heap.ofSeq false [ 5; 1; 4; 2; 3 ]

Heap.head minHeap
(*** include-it ***)

// true gives a max-heap
let maxHeap = Heap.ofSeq true [ 5; 1; 4; 2; 3 ]

Heap.head maxHeap
(*** include-it ***)

// insert and uncons return new heaps
let smallest, remaining = minHeap |> Heap.insert 0 |> Heap.uncons
(*** include-value: smallest ***)

Heap.toList remaining
(*** include-it ***)

// The original heap is unchanged
Heap.toList minHeap
(*** include-it ***)

// Heaps with the same sort order can be merged
Heap.merge minHeap (Heap.ofSeq false [ 10; 0 ]) |> Heap.toList
(*** include-it ***)

(**
## Priorities with tuples

Tuples compare element by element, so a `(priority, value)` pair works as a simple priority queue entry.
*)

let tasks =
    Heap.empty<int * string> false
    |> Heap.insert (2, "write tests")
    |> Heap.insert (1, "fix the build")
    |> Heap.insert (3, "release")

Heap.toList tasks
(*** include-it ***)
