namespace FSharpx.Collections.Tests

open System
open FSharpx.Collections
open Properties
open Expecto
open Expecto.Flip
open FsCheck
open FsCheck.FSharp

module DListTests =

    [<Tests>]
    let testDList =

        let emptyDList = DList.empty

        testList
            "DList"
            [ test "allow to DList.tail to work" { Expect.isTrue "DList.conj DList.tail" (emptyDList |> DList.conj 1 |> DList.tail |> DList.isEmpty) }

              test "DList.conj to work" { Expect.isFalse "DList.conj length" (emptyDList |> DList.conj 1 |> DList.conj 2 |> DList.isEmpty) }

              test "DList.cons to work" { Expect.equal "DList.cons length" 2 (emptyDList |> DList.cons 1 |> DList.cons 2 |> DList.length) }

              test "allow to DList.cons and DList.conj to work" {
                  Expect.equal
                      "DList.cons DList.conj length"
                      3
                      (emptyDList
                       |> DList.cons 1
                       |> DList.cons 2
                       |> DList.conj 3
                       |> DList.length)
              }

              test "DList.cons pattern discriminator - DList" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]

                  let h1, t1 =
                      match q with
                      | DList.Cons(h, t) -> h, t
                      | _ -> "x", q

                  Expect.isTrue "DList.cons pattern discriminator" ((h1 = "f") && (t1.Length = 5))
              }

              test "empty DList should be empty" { Expect.isTrue "empty" (emptyDList |> DList.isEmpty) }

              test "fail if there is no DList.head in the DList" {
                  Expect.throwsT<System.Exception> "empty DList.head" (fun () -> emptyDList |> DList.head |> ignore)
              }

              test "fail if there is no DList.tail in the DList" {
                  Expect.throwsT<System.Exception> "no DList.tail" (fun () -> emptyDList |> DList.tail |> ignore)
              }

              test "foldBack matches build list 2" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  let lq = DList.foldBack (fun (elem: string) (l': string list) -> elem :: l') q []
                  Expect.equal "foldBack" (DList.toList q) lq
              }

              test "fold matches build list rev 2" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  let lq = DList.fold (fun (l': string list) (elem: string) -> elem :: l') [] q
                  Expect.equal "fold rev" (List.rev <| DList.toList q) lq
              }

              test "give None if there is no DList.head in the DList" { Expect.isNone "DList.tryHead" (emptyDList |> DList.tryHead) }

              test "give None if there is no DList.tail in the DList" { Expect.isNone "tryTail" (emptyDList |> DList.tryTail) }

              test "TryUncons wind-down to None" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]

                  let rec loop(q': DList<string>) =
                      match (q'.TryUncons) with
                      | Some(hd, tl) -> loop tl
                      | None -> None

                  Expect.isNone "TryUncons" <| loop q
              }

              test "Uncons wind-down to None" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]

                  let rec loop(q': DList<string>) =
                      match (q'.Uncons) with
                      | hd, tl when tl.IsEmpty -> true
                      | hd, tl -> loop tl

                  Expect.isTrue "Uncons" <| loop q
              }

              test "test length should return 6" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  Expect.equal "length" 6 <| DList.length q
              }

              test "singleton length 1" { Expect.equal "singleton length" 1 (DList.singleton 1 |> DList.length) }

              test "empty length 0" { Expect.equal "empty length" 0 (DList.empty |> DList.length) }

              test "test ofSeq should create a DList from a list" {
                  let test = [ for i in 0..4 -> i ]
                  Expect.sequenceEqual "ofSeq" (List.toSeq test) (DList.ofSeq test |> DList.toSeq)
              }

              test "test ofSeq should create a DList from an array" {
                  let test = [| for i in 0..4 -> i |]
                  Expect.sequenceEqual "ofSeq from Array" (Array.toSeq test) (DList.ofSeq test |> DList.toSeq)
              }

              test "test singleton should return a Unit containing the solo value" { Expect.equal "singleton" 1 (DList.singleton 1 |> DList.head) }

              test "test append should join two DLists together" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  let q2 = DList.ofSeq [ "1"; "2"; "3"; "4"; "5"; "6" ]
                  let q3 = DList.append q q2
                  Expect.equal "append" 12 (q3 |> DList.length)
                  Expect.equal "append" "f" (q3 |> DList.head)
              }

              test "test toSeq" {
                  let q = DList.ofSeq [ "f"; "e"; "d"; "c"; "b"; "a" ]

                  Expect.equal "toSeq" [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  <| List.ofSeq(DList.toSeq q)
              }

              test "test toList" {
                  let l = [ "f"; "e"; "d"; "c"; "b"; "a" ]
                  let q = DList.ofSeq l
                  Expect.equal "toList" l <| DList.toList q
              }

              test "structural equality" {
                  let l1 = DList.ofSeq [ 1..100 ]
                  let l2 = DList.ofSeq [ 1..100 ]

                  Expect.sequenceEqual "structural equality" l1 l2

                  let l3 = DList.ofSeq [ 1..99 ] |> DList.conj 7

                  Expect.isFalse "structural equality" (l1 = l3)
              }

              test "test DList pairwise on 0 1 2 3 lengths" {
                  for lengthTest in 0..3 do
                      let testList = [ for i in 0..lengthTest -> i ]
                      let expectedPairs = testList |> List.pairwise |> DList.ofSeq
                      let testDList = DList.ofSeq testList
                      let paired = DList.pairwise testDList

                      let message =
                          sprintf "pairwise does not match List.pairwise for length %d" lengthTest

                      Expect.sequenceEqual message expectedPairs paired
              }

              test "test DList pairwise 10k" {
                  let testList = [ for i in 0..10000 -> i ]
                  let expectedPairs = testList |> List.pairwise |> DList.ofSeq
                  let testDList = DList.ofSeq testList
                  let paired = DList.pairwise testDList
                  Expect.sequenceEqual "pairwise does not match List.pairwise" expectedPairs paired
              }

              test "DList.map transforms elements" {
                  let q = DList.ofSeq [ 1; 2; 3; 4; 5 ]
                  let mapped = DList.map (fun x -> x * 2) q
                  Expect.equal "map values" [ 2; 4; 6; 8; 10 ] (DList.toList mapped)
                  Expect.equal "map length" 5 (DList.length mapped)
              }

              test "DList.map on empty returns empty" {
                  let mapped = DList.map (fun x -> x * 2) DList.empty<int>
                  Expect.isTrue "map empty" (DList.isEmpty mapped)
              }

              test "DList.filter keeps matching elements" {
                  let q = DList.ofSeq [ 1; 2; 3; 4; 5; 6 ]
                  let evens = DList.filter (fun x -> x % 2 = 0) q
                  Expect.equal "filter values" [ 2; 4; 6 ] (DList.toList evens)
                  Expect.equal "filter length" 3 (DList.length evens)
              }

              test "DList.filter with all matching returns same elements" {
                  let q = DList.ofSeq [ 1; 2; 3 ]
                  let result = DList.filter (fun _ -> true) q
                  Expect.equal "filter all" [ 1; 2; 3 ] (DList.toList result)
              }

              test "DList.filter with none matching returns empty" {
                  let q = DList.ofSeq [ 1; 2; 3 ]
                  let result = DList.filter (fun _ -> false) q
                  Expect.isTrue "filter none" (DList.isEmpty result)
              }

              test "DList.iter visits all elements in order" {
                  let q = DList.ofSeq [ 1; 2; 3 ]
                  let visited = System.Collections.Generic.List<int>()
                  DList.iter visited.Add q
                  Expect.equal "iter order" [ 1; 2; 3 ] (List.ofSeq visited)
              }

              test "DList.exists returns true when element matches" {
                  let q = DList.ofSeq [ 1; 2; 3 ]
                  Expect.isTrue "exists found" (DList.exists (fun x -> x = 2) q)
              }

              test "DList.exists returns false when no element matches" {
                  let q = DList.ofSeq [ 1; 2; 3 ]
                  Expect.isFalse "exists not found" (DList.exists (fun x -> x = 99) q)
              }

              test "DList.exists on empty returns false" { Expect.isFalse "exists empty" (DList.exists (fun _ -> true) DList.empty<int>) }

              test "DList.forall returns true when all elements match" {
                  let q = DList.ofSeq [ 2; 4; 6 ]
                  Expect.isTrue "forall true" (DList.forall (fun x -> x % 2 = 0) q)
              }

              test "DList.forall returns false when any element does not match" {
                  let q = DList.ofSeq [ 2; 3; 6 ]
                  Expect.isFalse "forall false" (DList.forall (fun x -> x % 2 = 0) q)
              }

              test "DList.forall on empty returns true" { Expect.isTrue "forall empty" (DList.forall (fun _ -> false) DList.empty<int>) }

              test "DList.toArray returns elements in order" {
                  let q = DList.ofSeq [ 1; 2; 3; 4; 5 ]
                  Expect.equal "toArray" [| 1; 2; 3; 4; 5 |] (DList.toArray q)
              }

              test "DList.toArray on empty returns empty array" { Expect.equal "toArray empty" [||] (DList.toArray DList.empty<int>) } ]

    [<Tests>]
    let propertyTestDList =

        let enDListThruList l q =
            let rec loop (q': 'a DList) (l': 'a list) =
                match l' with
                | hd :: [] -> q'.Conj hd
                | hd :: tl -> loop (q'.Conj hd) tl
                | [] -> q'

            loop q l

        //DList
        (*
        non-IDList generators from random ofList
        *)
        let DListOfListGen =
            gen {
                let! n = Gen.length2thru12
                let! x = Gen.listInt n
                return ((DList.ofSeq x), x)
            }

        (*
        IDList generators from random ofSeq and/or DList.conj elements from random list 
        *)
        let DListIntGen =
            gen {
                let! n = Gen.length1thru12
                let! n2 = Gen.length2thru12
                let! x = Gen.listInt n
                let! y = Gen.listInt n2
                return ((DList.ofSeq x |> enDListThruList y), (x @ y))
            }

        let DListIntOfSeqGen =
            gen {
                let! n = Gen.length1thru12
                let! x = Gen.listInt n
                return ((DList.ofSeq x), x)
            }

        let DListIntConjGen =
            gen {
                let! n = Gen.length1thru12
                let! x = Gen.listInt n
                return ((DList.empty |> enDListThruList x), x)
            }

        let DListObjGen =
            gen {
                let! n = Gen.length2thru12
                let! n2 = Gen.length1thru12
                let! x = Gen.listObj n
                let! y = Gen.listObj n2
                return ((DList.ofSeq x |> enDListThruList y), (x @ y))
            }

        let DListStringGen =
            gen {
                let! n = Gen.length1thru12
                let! n2 = Gen.length2thru12
                let! x = Gen.listString n
                let! y = Gen.listString n2
                return ((DList.ofSeq x |> enDListThruList y), (x @ y))
            }

        let intGens start =
            let v = Array.create 3 DListIntGen
            v.[1] <- DListIntOfSeqGen |> Gen.filter(fun (q, l) -> l.Length >= start)
            v.[2] <- DListIntConjGen |> Gen.filter(fun (q, l) -> l.Length >= start)
            v

        let intGensStart1 = intGens 1 //this will accept all

        let intGensStart2 = intGens 2 // this will accept 11 out of 12

        testList
            "DList property tests"
            [

              testPropertyWithConfig
                  config10k
                  "DList fold matches build list rev"
                  (Prop.forAll(Arb.fromGen DListIntGen)
                   <| fun (q, l) -> q |> DList.fold (fun l' elem -> elem :: l') [] = List.rev l)

              testPropertyWithConfig
                  config10k
                  "DList OfSeq fold matches build list rev"
                  (Prop.forAll(Arb.fromGen DListIntOfSeqGen)
                   <| fun (q, l) -> q |> DList.fold (fun l' elem -> elem :: l') [] = List.rev l)

              testPropertyWithConfig
                  config10k
                  "DList Conj fold matches build list rev"
                  (Prop.forAll(Arb.fromGen DListIntConjGen)
                   <| fun (q, l) -> q |> DList.fold (fun l' elem -> elem :: l') [] = List.rev l)

              testPropertyWithConfig
                  config10k
                  "DList foldBack matches build list"
                  (Prop.forAll(Arb.fromGen DListIntGen)
                   <| fun (q, l) -> DList.foldBack (fun elem l' -> elem :: l') q [] = l)

              testPropertyWithConfig
                  config10k
                  "DList OfSeq foldBack matches build list"
                  (Prop.forAll(Arb.fromGen DListIntOfSeqGen)
                   <| fun (q, l) -> DList.foldBack (fun elem l' -> elem :: l') q [] = l)

              testPropertyWithConfig
                  config10k
                  "DList Conj foldBack matches build list"
                  (Prop.forAll(Arb.fromGen DListIntConjGen)
                   <| fun (q, l) -> DList.foldBack (fun elem l' -> elem :: l') q [] = l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.head q = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList 1"
                  (Prop.forAll(Arb.fromGen intGensStart1.[1])
                   <| fun (q, l) -> DList.head q = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList 2"
                  (Prop.forAll(Arb.fromGen intGensStart1.[2])
                   <| fun (q, l) -> DList.head q = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList safely 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> (DList.tryHead q).Value = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList safely 1"
                  (Prop.forAll(Arb.fromGen intGensStart1.[1])
                   <| fun (q, l) -> (DList.tryHead q).Value = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.head from DList safely 2"
                  (Prop.forAll(Arb.fromGen intGensStart1.[2])
                   <| fun (q, l) -> (DList.tryHead q).Value = List.item 0 l)

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList 0"
                  (Prop.forAll(Arb.fromGen intGensStart2.[0])
                   <| fun ((q: DList<int>), l) -> q.Tail.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList 1"
                  (Prop.forAll(Arb.fromGen intGensStart2.[1])
                   <| fun ((q: DList<int>), l) -> q.Tail.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList 2"
                  (Prop.forAll(Arb.fromGen intGensStart2.[2])
                   <| fun ((q: DList<int>), l) -> q.Tail.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList safely 0"
                  (Prop.forAll(Arb.fromGen intGensStart2.[0])
                   <| fun (q, l) -> q.TryTail.Value.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList safely 1"
                  (Prop.forAll(Arb.fromGen intGensStart2.[1])
                   <| fun (q, l) -> q.TryTail.Value.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "get DList.tail from DList safely 2"
                  (Prop.forAll(Arb.fromGen intGensStart2.[2])
                   <| fun (q, l) -> q.TryTail.Value.Head = (List.item 1 l))

              testPropertyWithConfig
                  config10k
                  "int DList builds and serializes 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> q |> Seq.toList = l)

              testPropertyWithConfig
                  config10k
                  "int DList builds and serializes 1"
                  (Prop.forAll(Arb.fromGen intGensStart1.[1])
                   <| fun (q, l) -> q |> Seq.toList = l)

              testPropertyWithConfig
                  config10k
                  "int DList builds and serializes 2"
                  (Prop.forAll(Arb.fromGen intGensStart1.[2])
                   <| fun (q, l) -> q |> Seq.toList = l)

              testPropertyWithConfig
                  config10k
                  "obj DList builds and serializes"
                  (Prop.forAll(Arb.fromGen DListObjGen)
                   <| fun (q, l) -> q |> Seq.toList = l)

              testPropertyWithConfig
                  config10k
                  "string DList builds and serializes"
                  (Prop.forAll(Arb.fromGen DListStringGen)
                   <| fun (q, l) -> q |> Seq.toList = l)

              testPropertyWithConfig
                  config10k
                  "DList.map matches List.map 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.map (fun x -> x * 2) q |> DList.toList = List.map (fun x -> x * 2) l)

              testPropertyWithConfig
                  config10k
                  "DList.map matches List.map 1"
                  (Prop.forAll(Arb.fromGen intGensStart1.[1])
                   <| fun (q, l) -> DList.map (fun x -> x * 2) q |> DList.toList = List.map (fun x -> x * 2) l)

              testPropertyWithConfig
                  config10k
                  "DList.filter matches List.filter 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.filter (fun x -> x % 2 = 0) q |> DList.toList = List.filter (fun x -> x % 2 = 0) l)

              testPropertyWithConfig
                  config10k
                  "DList.filter matches List.filter 1"
                  (Prop.forAll(Arb.fromGen intGensStart1.[1])
                   <| fun (q, l) -> DList.filter (fun x -> x % 2 = 0) q |> DList.toList = List.filter (fun x -> x % 2 = 0) l)

              testPropertyWithConfig
                  config10k
                  "DList.exists matches List.exists 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.exists (fun x -> x % 3 = 0) q = List.exists (fun x -> x % 3 = 0) l)

              testPropertyWithConfig
                  config10k
                  "DList.forall matches List.forall 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.forall (fun x -> x >= 0) q = List.forall (fun x -> x >= 0) l)

              testPropertyWithConfig
                  config10k
                  "DList.toArray matches Seq.toArray 0"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.toArray q = Array.ofList l)

              testPropertyWithConfig
                  config10k
                  "DList.ofList round-trips with toList"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (_, l) -> DList.ofList l |> DList.toList = l)

              testPropertyWithConfig
                  config10k
                  "DList.ofArray round-trips with toArray"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (_, l) -> DList.ofArray(Array.ofList l) |> DList.toArray = Array.ofList l)

              testPropertyWithConfig
                  config10k
                  "DList.tryFind matches List.tryFind"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.tryFind (fun x -> x % 3 = 0) q = List.tryFind (fun x -> x % 3 = 0) l)

              testPropertyWithConfig
                  config10k
                  "DList.find matches List.find when element exists"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) ->
                       match List.tryFind (fun x -> x % 2 = 0) l with
                       | Some expected -> DList.find (fun x -> x % 2 = 0) q = expected
                       | None -> true)

              testPropertyWithConfig
                  config10k
                  "DList.choose matches List.choose"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) ->
                       let mapping x =
                           if x % 2 = 0 then Some(x * 2) else None

                       DList.choose mapping q |> DList.toList = List.choose mapping l)

              testPropertyWithConfig
                  config10k
                  "DList.collect matches List.collect"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) ->
                       let mapping x =
                           DList.ofList [ x; x * 2 ]

                       DList.collect mapping q |> DList.toList = List.collect (fun x -> [ x; x * 2 ]) l)

              testPropertyWithConfig
                  config10k
                  "DList.partition splits correctly"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) ->
                       let trueD, falseD = DList.partition (fun x -> x % 2 = 0) q
                       let trueL, falseL = List.partition (fun x -> x % 2 = 0) l
                       DList.toList trueD = trueL && DList.toList falseD = falseL)

              testPropertyWithConfig
                  config10k
                  "DList.sort matches List.sort"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.sort q |> DList.toList = List.sort l)

              testPropertyWithConfig
                  config10k
                  "DList.sortWith compare matches List.sort"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.sortWith compare q |> DList.toList = List.sort l)

              testPropertyWithConfig
                  config10k
                  "DList.sortBy id matches List.sort"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.sortBy id q |> DList.toList = List.sort l)

              testPropertyWithConfig
                  config10k
                  "DList.rev reverses the list"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, l) -> DList.rev q |> DList.toList = List.rev l)

              testPropertyWithConfig
                  config10k
                  "DList.rev . DList.rev = id"
                  (Prop.forAll(Arb.fromGen intGensStart1.[0])
                   <| fun (q, _) -> DList.rev(DList.rev q) |> DList.toList = DList.toList q) ]
