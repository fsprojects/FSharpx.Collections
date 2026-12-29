namespace FSharpx.Collections.Tests

open System
open System.Linq
open FSharpx.Collections
open FSharpx.Collections.Tests.Properties
open Expecto
open Expecto.Flip

module SeqTests =
    [<Tests>]
    let testSeq =

        let data = [ 1.; 2.; 3.; 4.; 5.; 6.; 7.; 8.; 9.; 10. ]

        let intersperse elem (list: 'a list) =
            let interpersed = Seq.intersperse elem list

            if Seq.length list = 0 then
                Seq.length interpersed = 0
            else
                Seq.length interpersed = (Seq.length list) * 2 - 1

        testList
            "Seq"
            [

              test "index " {
                  let a = seq { 'a' .. 'z' }
                  Expect.equal "index" [ 0, 'a'; 1, 'b'; 2, 'c'; 3, 'd'; 4, 'e' ] (Seq.index a |> Seq.take 5 |> Seq.toList)
              }

              test "tryFindWithIndex_None" {
                  let a = seq { 1..10 }
                  Expect.isNone "tryFindWithIndex" (Seq.tryFindWithIndex ((<) 10) a)
              }

              test "tryFindWithIndex_Some" {
                  let a = seq { 'a' .. 'z' }
                  Expect.equal "" (Some(4, 'e')) (Seq.tryFindWithIndex ((=) 'e') a)
              }

              test "lift2" { Expect.equal "" [ 0; 2; 1; 3 ] (Seq.lift2 (+) [ 0; 1 ] [ 0; 2 ] |> Seq.toList) }

              test "I should be able to break the iteration of a seq based on a predicate" {
                  let result = ref []

                  Seq.iterBreak
                      (fun a ->
                          result := a :: !result
                          a <= 5.)
                      data

                  Expect.equal "iterBreak" [ 1.; 2.; 3.; 4.; 5.; 6. ] (!result |> List.rev)
              }

              test "If I tryAverage an empty seq I should get none" { Seq.empty<float> |> Seq.tryAverage |> Expect.isNone "tryAverage" }

              test "If I tryAverage a none empty seq I should get the average" { data |> Seq.tryAverage |> Expect.equal "tryAverage" (Some(5.5)) }

              test "If I tryHeadTail and I don't have a head, I should return None" {
                  Seq.empty<float> |> Seq.tryHeadTail |> Expect.isNone "tryHeadTail"
              }

              test "If I tryHeadTail a non-empty seq, I should return both head and tail" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.tryHeadTail
                  Expect.isSome "tryHeadTail" actual

                  match actual with
                  | Some(head, tail) ->
                      Expect.equal "tryHeadTail" 1 head
                      Expect.sequenceEqual "tryHeadTail" [ 2; 3 ] tail
                  | _ -> failwith "Unreachable"
              }

              test "If I trySkip and I don't have a head, I should return None" { Seq.empty<float> |> Seq.trySkip 1 |> Expect.isNone "trySkip1" }

              test "If I trySkip1 a non-empty seq, I should return just tail" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.trySkip 1
                  Expect.isSome "trySkip1" actual

                  match actual with
                  | Some subSeq -> Expect.sequenceEqual "trySkip1" [ 2; 3 ] subSeq
                  | _ -> failwith "Unreachable"
              }

              test "If I trySkip2 a non-empty seq, I should return just last" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.trySkip 2
                  Expect.isSome "trySkip2" actual

                  match actual with
                  | Some subSeq -> Expect.sequenceEqual "trySkip2" [ 3 ] subSeq
                  | _ -> failwith "Unreachable"
              }

              test "If I trySkip2 and seq only contains 1 element, I should return None" {
                  seq { yield 1 } |> Seq.trySkip 2 |> Expect.isNone "trySkip2"
              }

              test "If I trySkip0, I should return same seq" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.trySkip 0
                  Expect.isSome "trySkip0" actual

                  match actual with
                  | Some subSeq -> Expect.sequenceEqual "trySkip0" [ 1; 2; 3 ] subSeq
                  | _ -> failwith "Unreachable"
              }

              test "If I trySkip<0, I should return same seq" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.trySkip -1
                  Expect.isSome "trySkip<0" actual

                  match actual with
                  | Some subSeq -> Expect.sequenceEqual "trySkip<0" [ 1; 2; 3 ] subSeq
                  | _ -> failwith "Unreachable"
              }

              test "If I trySkip3 on a length3 seq, I should return Some seq.empty" {
                  let data = [ 1; 2; 3 ]
                  let actual = data |> Seq.trySkip 3
                  Expect.isSome "trySkip3" actual

                  match actual with
                  | Some subSeq -> Expect.sequenceEqual "trySkip3" [] subSeq
                  | _ -> failwith "Unreachable"
              }

              test "trySkip returns an empty sequence after skipping all stream bytes" {
                  use stream = new IO.MemoryStream([| 1uy; 2uy |])
                  let actual = stream |> Seq.ofStreamByByte |> Seq.trySkip 2 |> Option.map Seq.toList
                  Expect.equal "the two stream bytes can be skipped" (Some []) actual
              }

              test "trySkip reads each skipped element only once" {
                  let mutable reads = 0

                  let source =
                      seq {
                          for i in 1..10 do
                              reads <- reads + 1
                              yield i
                      }

                  let result = Seq.trySkip 4 source
                  Expect.isSome "the source has enough elements" result
                  Expect.equal "only the four skipped elements are read" 4 reads
              }

              test "I should be a to split a seq at an index" {
                  let (a, b) = Seq.splitAt 5 data
                  Expect.sequenceEqual "splitAt" (List.toSeq [ 1.; 2.; 3.; 4.; 5. ]) a
                  Expect.sequenceEqual "splitAt" (List.toSeq [ 6.; 7.; 8.; 9.; 10. ]) b
              }

              test "I should be able to turn a stream reader into a sequence" {
                  use data = new IO.MemoryStream(Text.Encoding.UTF8.GetBytes("1\r\n2\r\n3\r\n"))
                  use reader = new IO.StreamReader(data)
                  let expected = List.toSeq [ "1"; "2"; "3" ]
                  let actual = Seq.ofStreamReader reader
                  Expect.isTrue "ofStreamReader" (expected.SequenceEqual(actual))
              }

              test "I should be able to turn a stream into a sequence of bytes" {
                  let bytes = Text.Encoding.UTF8.GetBytes("1\r\n2\r\n3\r\n")
                  use stream = new IO.MemoryStream(bytes)
                  let expected = Array.toSeq bytes
                  let actual = Seq.ofStreamByByte stream |> Seq.map(fun x -> byte x)
                  Expect.isTrue "ofStreamByByte" (expected.SequenceEqual(actual))
              }

              test "I should be able to turn a stream into a chunked sequence of bytes" {
                  let bytes = Text.Encoding.UTF8.GetBytes("1\r\n2\r\n3\r\n")
                  use stream = new IO.MemoryStream(bytes)

                  Seq.ofStreamByChunk 3 stream
                  |> Expect.sequenceEqual
                      "ofStreamByChunk"
                      ([ Text.Encoding.UTF8.GetBytes("1\r\n")
                         Text.Encoding.UTF8.GetBytes("2\r\n")
                         Text.Encoding.UTF8.GetBytes("3\r\n") ]
                       |> List.toSeq)
              }

              test "I should be able to create a infinite seq of values" {
                  let data = [ 1; 2 ]

                  Seq.asCircular [ 1; 2 ]
                  |> Seq.take 4
                  |> Expect.sequenceEqual "asCircular" (List.toSeq [ 1; 2; 1; 2 ])
              }

              test "I should be able to create a infinite seq of values and have none in between each iteration" {
                  let data = [ 1; 2 ]

                  Seq.asCircularWithBreak [ 1; 2 ]
                  |> Seq.take 5
                  |> Expect.sequenceEqual "asCircularWithBreak" (List.toSeq [ Some 1; Some 2; None; Some 1; Some 2 ])
              }

              test "I should be able to create a infinite seq of values and call function when seq exhusted" {
                  let called = ref false
                  let data = [ 1; 2 ]

                  Seq.asCircularOnLoop (fun () -> called := true) [ 1; 2 ]
                  |> Seq.take 4
                  |> Expect.sequenceEqual "asCircularOnLoop" (List.toSeq [ 1; 2; 1; 2 ])
              }

              test "I should get none if try to get a index outside the seq" { Seq.tryNth 20 data |> Expect.isNone "tryNth" }

              test "I should get some if try to get a index inside the seq" { Seq.tryNth 2 data |> Expect.equal "tryNth" (Some(3.)) }

              test "I should get empty seq when skipNoFail past the end of the seq" {
                  Seq.skipNoFail 20 data |> Expect.sequenceEqual "skipNoFail" Seq.empty
              }

              test "I should get Some when skipNoFail" {
                  Seq.skipNoFail 5 data
                  |> Expect.sequenceEqual "skipNoFail" (List.toSeq [ 6.; 7.; 8.; 9.; 10. ])
              }

              test "I should be able to repeat a single value infinitely" {
                  Seq.repeat 1
                  |> Seq.take 5
                  |> Expect.sequenceEqual "repeat" (List.toSeq [ 1; 1; 1; 1; 1 ])
              }

              test "I should be able to get the tail of a sequence" {
                  Seq.tail [ 1; 2; 3; 4 ]
                  |> Expect.sequenceEqual "tail" (List.toSeq [ 2; 3; 4 ])
              }

              test "I should not be able to get the tail of an empty sequence" {
                  Expect.throwsT<System.ArgumentException> "empty tail" (fun () -> Seq.tail [] |> Seq.toList |> ignore)
              }

              test "I should be able to get the tail of a empty sequence without a fail" {
                  Seq.tailNoFail [] |> Expect.sequenceEqual "tailNoFail" Seq.empty
              }

              test "I should be able to contract a seq taking every nth value" {
                  Seq.contract 5 data
                  |> Expect.sequenceEqual "contract" (List.toSeq [ 5.; 10. ])
              }

              test "I should be able to contract a seq sequence by a given ratio" {
                  let actual = Seq.contract 2 (Seq.init 72 (fun i -> 0)) |> Seq.toList
                  let expected = Seq.init 36 (fun i -> 0) |> Seq.toList
                  Expect.sequenceEqual "contract" expected actual
              }

              test "I should be able to contract an empty sequence" {
                  Expect.sequenceEqual "contract" Seq.empty
                  <| Seq.contract 5 (Seq.empty)
              }

              test "I should be able to contract a infinite sequence" {
                  let actual = Seq.contract 5 (Seq.initInfinite(fun i -> i + 1))
                  Expect.sequenceEqual "contract" (List.toSeq [ 5; 10; 15; 20; 25 ]) (actual |> Seq.take 5)
              }

              test "Should be able to combine two sequences" {
                  let a, b = [ 1; 2; 3; 4; 5 ], [ 6; 7; 8; 9; 10 ]

                  Seq.combine (+) a b
                  |> Expect.sequenceEqual "combine" (List.toSeq [ 7; 9; 11; 13; 15 ])
              }

              test "Should be able to combine two empty sequences" {
                  let a, b = [], []
                  Expect.sequenceEqual "combine" Seq.empty <| Seq.combine (+) a b
              }

              test "Should be able to combine two sequences when one is infinite" {
                  let a, b = [ 1; 2; 3; 4; 5 ], (Seq.initInfinite(fun i -> i + 6))

                  Seq.combine (+) a b
                  |> Seq.take 5
                  |> Expect.sequenceEqual "combine" (List.toSeq [ 7; 9; 11; 13; 15 ])
              }

              test "Should be able to combine two sequences when both are infinite" {
                  let a, b = (Seq.initInfinite(fun i -> i + 1)), (Seq.initInfinite(fun i -> i + 6))

                  Seq.combine (+) a b
                  |> Seq.take 5
                  |> Expect.sequenceEqual "combine" (List.toSeq [ 7; 9; 11; 13; 15 ])
              }

              test "I should be able to expand a seq" {
                  let a = [ 1; 2; 3; 4; 5 ]

                  Seq.grow 2 a
                  |> Expect.sequenceEqual "grow" (List.toSeq [ 1; 1; 2; 2; 3; 3; 4; 4; 5; 5 ])
              }

              test "I should be able to page a seq" {
                  Seq.page 0 2 data
                  |> Expect.sequenceEqual "page" (List.toSeq [ 1.; 2. ])

                  Seq.page 1 2 data
                  |> Expect.sequenceEqual "page" (List.toSeq [ 3.; 4. ])

                  Seq.page 2 2 data
                  |> Expect.sequenceEqual "page" (List.toSeq [ 5.; 6. ])
              }

              test "I should intersperse a seq" {
                  let a = "foobar".ToCharArray()

                  let expected =
                      [ 'f'; ','; 'o'; ','; 'o'; ','; 'b'; ','; 'a'; ','; 'r' ]
                      |> List.toSeq

                  Expect.sequenceEqual "" expected (a |> Seq.intersperse ',')
              }

              test "I shouldn't interperse an empty list" {
                  let a = Seq.empty
                  Expect.sequenceEqual "" a (a |> Seq.intersperse ',')
              }

              testPropertyWithConfig config10k "I should interperse always 2n-1 elements" intersperse

              test "span should split sequence at predicate boundary" {
                  let before, after = Seq.span (fun x -> x < 5.0) data
                  Expect.sequenceEqual "before" [ 1.; 2.; 3.; 4. ] (before |> Seq.toList)
                  Expect.sequenceEqual "after" [ 5.; 6.; 7.; 8.; 9.; 10. ] (after |> Seq.toList)
              }

              test "span on empty sequence yields two empty sequences" {
                  let before, after = Seq.span (fun (x: float) -> x < 5.0) Seq.empty
                  Expect.sequenceEqual "before" [] (before |> Seq.toList)
                  Expect.sequenceEqual "after" [] (after |> Seq.toList)
              }

              test "span where predicate is always true returns whole sequence and empty" {
                  let before, after = Seq.span (fun x -> x < 100.0) data
                  Expect.sequenceEqual "before" data (before |> Seq.toList)
                  Expect.sequenceEqual "after" [] (after |> Seq.toList)
              }

              test "groupNeighboursBy groups consecutive equal elements" {
                  let input = [ 1; 1; 2; 2; 2; 1; 3 ]
                  let groups = Seq.groupNeighboursBy id input |> Seq.toList
                  let keys = groups |> List.map fst
                  let values = groups |> List.map(snd >> Seq.toList)
                  Expect.equal "keys" [ 1; 2; 1; 3 ] keys
                  Expect.equal "groups" [ [ 1; 1 ]; [ 2; 2; 2 ]; [ 1 ]; [ 3 ] ] values
              }

              test "groupNeighboursBy on empty sequence returns empty" {
                  let groups = Seq.groupNeighboursBy id (Seq.empty<int>) |> Seq.toList
                  Expect.equal "empty groups" [] groups
              }

              test "groupNeighboursBy with projection" {
                  let input = [ "a1"; "a2"; "b1"; "b2"; "a3" ]

                  let groups = Seq.groupNeighboursBy (fun (s: string) -> s.[0]) input |> Seq.toList

                  let keys = groups |> List.map fst
                  let values = groups |> List.map(snd >> Seq.toList)
                  Expect.equal "keys" [ 'a'; 'b'; 'a' ] keys
                  Expect.equal "groups" [ [ "a1"; "a2" ]; [ "b1"; "b2" ]; [ "a3" ] ] values
              }

              test "choice1s extracts only Choice1Of2 values" {
                  let input: Choice<int, string> list =
                      [ Choice1Of2 1; Choice2Of2 "a"; Choice1Of2 2; Choice2Of2 "b" ]

                  let result = Seq.choice1s input |> Seq.toList
                  Expect.equal "choice1s" [ 1; 2 ] result
              }

              test "choice2s extracts Choice2Of2 values from sequence" {
                  let input: Choice<int, string> list =
                      [ Choice1Of2 1; Choice2Of2 "a"; Choice1Of2 2; Choice2Of2 "b" ]

                  let result = Seq.choice2s input |> Seq.toList
                  Expect.equal "choice2s" [ "a"; "b" ] result
              }

              test "partitionChoices with empty input returns empty sequences" {
                  let input: Choice<int, string> list = []

                  let lefts, rights = Seq.partitionChoices input
                  Expect.equal "lefts empty" [] (lefts |> Seq.toList)
                  Expect.equal "rights empty" [] (rights |> Seq.toList)
              }

              test "equalsWith returns false for sequences of different lengths" {
                  Expect.isFalse "equalsWith" (Seq.equalsWith (=) [ 1; 2 ] [ 1; 2; 3 ])
              }

              test "cons prepends an element to a seq" {
                  Seq.cons 0 [ 1; 2; 3 ]
                  |> Expect.sequenceEqual "cons" (List.toSeq [ 0; 1; 2; 3 ])
              }

              test "unCons returns None for empty seq" { Seq.unCons Seq.empty<int> |> Expect.isNone "unCons" }

              test "unCons returns Some (head, tail) for non-empty seq" {
                  match Seq.unCons [ 1; 2; 3 ] with
                  | Some(head, tail) ->
                      Expect.equal "unCons head" 1 head
                      Expect.sequenceEqual "unCons tail" [ 2; 3 ] tail
                  | None -> failwith "Expected Some"
              }

              test "findExactlyOne returns the single matching element" {
                  Expect.equal "findExactlyOne" 3 (Seq.findExactlyOne ((=) 3) [ 1; 2; 3; 4; 5 ])
              }

              test "findExactlyOne throws when no element matches" {
                  Expect.throws "findExactlyOne should throw when there are no matching elements" (fun () ->
                      Seq.findExactlyOne ((=) 42) [ 1; 2; 3 ] |> ignore)
              }

              test "findExactlyOne throws when multiple elements match" {
                  Expect.throws "findExactlyOne should throw when there are multiple matching elements" (fun () ->
                      Seq.findExactlyOne (fun x -> x % 2 = 0) [ 1; 2; 3; 4 ] |> ignore)
              }

              test "catOptions extracts Some values from a seq of options" {
                  let opts = [ Some 1; None; Some 2; None; Some 3 ]

                  Seq.catOptions opts
                  |> Expect.sequenceEqual "catOptions" (List.toSeq [ 1; 2; 3 ])
              }

              test "catOptions returns empty seq when all are None" {
                  let opts: int option list = [ None; None ]

                  Seq.catOptions opts
                  |> Expect.sequenceEqual "catOptions empty" Seq.empty
              }

              test "choice1s extracts Choice1Of2 values" {
                  let choices = [ Choice1Of2 1; Choice2Of2 "a"; Choice1Of2 2; Choice2Of2 "b" ]

                  Seq.choice1s choices
                  |> Expect.sequenceEqual "choice1s" (List.toSeq [ 1; 2 ])
              }

              test "choice2s extracts Choice2Of2 values" {
                  let choices = [ Choice1Of2 1; Choice2Of2 "a"; Choice1Of2 2; Choice2Of2 "b" ]

                  Seq.choice2s choices
                  |> Expect.sequenceEqual "choice2s" (List.toSeq [ "a"; "b" ])
              }

              test "partitionChoices splits into two seqs" {
                  let choices = [ Choice1Of2 1; Choice2Of2 "a"; Choice1Of2 2; Choice2Of2 "b" ]
                  let c1s, c2s = Seq.partitionChoices choices
                  Expect.sequenceEqual "partitionChoices c1s" (List.toSeq [ 1; 2 ]) c1s
                  Expect.sequenceEqual "partitionChoices c2s" (List.toSeq [ "a"; "b" ]) c2s
              }

              test "equalsWith returns true for equal seqs" { Expect.isTrue "equalsWith" (Seq.equalsWith (=) [ 1; 2; 3 ] [ 1; 2; 3 ]) }

              test "equalsWith returns false for unequal seqs" { Expect.isFalse "equalsWith" (Seq.equalsWith (=) [ 1; 2; 3 ] [ 1; 2; 4 ]) }

              test "equalsWith returns true for empty seqs" {
                  Expect.isTrue "equalsWith empty" (Seq.equalsWith (=) (Seq.empty<int>) (Seq.empty<int>))
              }

              test "groupNeighboursBy groups consecutive equal-key elements" {
                  let input = [ 1; 1; 2; 2; 1; 1 ]
                  let result = Seq.groupNeighboursBy id input |> Seq.toList
                  let keys = result |> List.map fst
                  Expect.equal "groupNeighboursBy keys" [ 1; 2; 1 ] keys
                  let groups = result |> List.map(snd >> Seq.toList)
                  Expect.equal "groupNeighboursBy groups" [ [ 1; 1 ]; [ 2; 2 ]; [ 1; 1 ] ] groups
              }

              test "groupNeighboursBy on empty seq gives empty result" {
                  Seq.groupNeighboursBy id (Seq.empty<int>)
                  |> Seq.isEmpty
                  |> Expect.isTrue "groupNeighboursBy empty"
              }

              test "groupNeighboursBy on singleton gives one group" {
                  let result = Seq.groupNeighboursBy id [ 42 ] |> Seq.toList
                  Expect.equal "groupNeighboursBy singleton" 1 result.Length
                  Expect.equal "groupNeighboursBy singleton key" 42 (fst result.[0])
              } ]
