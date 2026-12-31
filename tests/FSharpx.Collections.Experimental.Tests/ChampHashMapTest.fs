namespace FSharpx.Collections.Experimental.Tests

open FSharpx.Collections.Experimental
open Expecto
open System

[<Struct>]
[<CustomEquality>]
[<NoComparison>]
type CollidingKey<'T when 'T: equality>(value: 'T) =
    member this.item = value
    override this.GetHashCode() = 1

    override this.Equals(obj: obj) =
        match obj with
        | :? CollidingKey<'T> as key -> key.item.Equals(this.item)
        | _ -> false

    interface IEquatable<CollidingKey<'T>> with
        member this.Equals(other) =
            this.item.Equals(other.item)

[<Struct>]
[<CustomEquality>]
[<NoComparison>]
type FixedHashKey(id: int, hash: int) =
    member this.Id = id
    override this.GetHashCode() = hash

    override this.Equals(obj: obj) =
        match obj with
        | :? FixedHashKey as key -> key.Id = id
        | _ -> false

module ChampHashMapTests =
    [<Tests>]
    let testQueue =
        testList
            "Experimental ChampHashMap tests"
            [ test "Insert 1000 elements and make sure they are retrieved." {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add (i.ToString()) i) (startingMap) (seq { 1..1000 })

                  let valExists i =
                      let returnedVal = fullMap.TryGetValue(i.ToString())

                      match returnedVal with
                      | Some(value) -> value = i
                      | None -> false

                  let truthVal = Seq.forall valExists (seq { 1..1000 })
                  Expect.isTrue truthVal "Inserted objects were not retrieved from hashmap"
              }
              test "Insert 1000 colliding elements and make sure they are retrieved" {
                  let startingMap = ChampHashMap<CollidingKey<string>, int>()

                  let fullMap =
                      Seq.fold
                          (fun (data: ChampHashMap<CollidingKey<string>, int>) (i: int) -> data.Add (CollidingKey(i.ToString())) i)
                          (startingMap)
                          (seq { 1..1000 })

                  let valExists i =
                      let returnedVal = fullMap.TryGetValue(CollidingKey(i.ToString()))

                      match returnedVal with
                      | Some(value) -> value = i
                      | None -> false

                  let truthVal = Seq.forall valExists (seq { 1..1000 })
                  Expect.isTrue truthVal "Inserted objects were not retrieved from hashmap"
              }
              test "Insert 1000 elements and then remove the first 500 elements" {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..1000 })

                  let filteredMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Remove(i.ToString())) (fullMap) (seq { 1..500 })

                  let valExists i =
                      let returnVal = filteredMap.TryGetValue(i.ToString())

                      match returnVal with
                      | Some(value) -> value = i
                      | None -> false

                  let valNotExists i =
                      not(valExists i)

                  Expect.all (seq { 1..500 }) valNotExists "Elements were supposed to be removed but were not removed from the collection"

                  Expect.all (seq { 501..1000 }) valExists "Elements were supposed to be still present in the collection but they were removed"
              }
              test "Insert 1000 colliding elements and then remove the first 500 elements" {
                  let startingMap = ChampHashMap<CollidingKey<string>, int>()

                  let fullMap =
                      Seq.fold
                          (fun (data: ChampHashMap<CollidingKey<string>, int>) (i: int) -> data.Add ((CollidingKey(i.ToString()))) i)
                          (startingMap)
                          (seq { 1..1000 })

                  let filteredMap =
                      Seq.fold
                          (fun (data: ChampHashMap<CollidingKey<string>, int>) (i: int) -> data.Remove(CollidingKey(i.ToString())))
                          (fullMap)
                          (seq { 1..500 })

                  let valExists i =
                      let returnVal = filteredMap.TryGetValue(CollidingKey(i.ToString()))

                      match returnVal with
                      | Some(value) -> value = i
                      | None -> false

                  let valNotExists i =
                      not(valExists i)

                  Expect.all (seq { 1..500 }) valNotExists "Elements were supposed to be removed but were not removed from the collection"

                  Expect.all (seq { 501..1000 }) valExists "Elements were supposed to be still present in the collection but they were removed"
              }
              test "Two references to the same hashmap should be equal" {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..100 })

                  let secondMap = fullMap

                  Expect.isTrue (fullMap = secondMap) "Two references pointing to the same object should be equal"
              }
              test "Two maps holding the same values should be equal" {
                  let startingMap = ChampHashMap<string, int>()
                  let secondStartingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..100 })

                  let secondMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (secondStartingMap) (seq { 1..100 })

                  Expect.isTrue (fullMap = secondMap) "Two maps holding the same values should be equal"
              }

              test "Two colliding maps holding the same values should be equal" {
                  let startingMap = ChampHashMap<CollidingKey<string>, int>()
                  let secondStartingMap = ChampHashMap<CollidingKey<string>, int>()

                  let fullMap =
                      Seq.fold
                          (fun (data: ChampHashMap<CollidingKey<string>, int>) (i: int) -> data.Add (CollidingKey(i.ToString())) i)
                          (startingMap)
                          (seq { 1..100 })

                  let secondMap =
                      Seq.fold
                          (fun (data: ChampHashMap<CollidingKey<string>, int>) (i: int) -> data.Add (CollidingKey(i.ToString())) i)
                          (secondStartingMap)
                          (seq { 1..100 })

                  Expect.isTrue (fullMap = secondMap) "Two maps holding the same values should be equal"
              }

              test "Two maps with removed values but containing the same values should be equal" {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..1000 })

                  let filteredMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Remove(i.ToString())) (fullMap) (seq { 1..500 })

                  let secondFullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..1000 })

                  let secondFilteredMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Remove(i.ToString())) (secondFullMap) (seq { 1..500 })

                  Expect.isTrue (filteredMap = secondFilteredMap) "Two maps holding the same values should be equal"
              }

              test "Count is correct" {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..1000 })

                  Expect.equal
                      (ChampHashMap.count fullMap)
                      1000
                      ("Count should have been 1000 but was "
                       + (ChampHashMap.count fullMap).ToString())
              }

              test "Make Sure all values in toSeq are returned" {
                  let startingMap = ChampHashMap<string, int>()

                  let fullMap =
                      Seq.fold (fun (data: ChampHashMap<string, int>) (i: int) -> data.Add ((i.ToString())) i) (startingMap) (seq { 1..1000 })

                  let fullSeq = fullMap.ToSeq

                  Expect.equal (Seq.length fullSeq) (ChampHashMap.count fullMap) "Count of sequence should be the same as the map"

                  for pair in fullSeq do
                      Expect.equal pair.Value (fullMap.GetValue pair.Key) "Element of sequence should exist in the dictionary"
              }

              test "OfSeq gives the correct map" {
                  let map = ChampHashMap.ofSeq (fun i -> i.ToString()) (fun i -> i) (seq { 1..1000 })

                  let valExists i =
                      let returnedVal = map.TryGetValue(i.ToString())

                      match returnedVal with
                      | Some(value) -> value = i
                      | None -> false

                  Expect.all (seq { 1..1000 }) valExists "Inserted objects were not retrieved from hashmap"
              }

              test "Adding an existing key replaces its value" {
                  let map = ChampHashMap<int, int>().Add 1 1
                  let updated = map.Add 1 2

                  Expect.equal (updated.TryGetValue 1) (Some 2) "Value should be replaced"
                  Expect.equal updated.Count 1 "Count should be unchanged"
                  Expect.equal (map.TryGetValue 1) (Some 1) "Original map should be unchanged"
              }

              test "ofSeq with duplicate keys keeps the last value" {
                  let map = ChampHashMap.ofSeq fst snd [ 1, "a"; 2, "b"; 1, "c" ]

                  Expect.equal (map.TryGetValue 1) (Some "c") "Last value should win"
                  Expect.equal (map.TryGetValue 2) (Some "b") "Other key should be kept"
              }

              test "Removing one of two colliding keys keeps the other" {
                  let first = FixedHashKey(1, 7)
                  let second = FixedHashKey(2, 7)
                  let map = ChampHashMap<FixedHashKey, int>().Add first 1
                  let removed = (map.Add second 2).Remove first

                  Expect.equal (removed.TryGetValue first) None "Removed key should be absent"
                  Expect.equal (removed.TryGetValue second) (Some 2) "Other key should be present"
                  Expect.equal removed.Count 1 "One entry should remain"
              }

              test "Removing a key from a deep subtree keeps its sibling" {
                  // The hashes share their first 5-bit partition and differ in the second.
                  for firstHash, secondHash in [ 1, 33; 0x2001, 0x4001; 1, 0x40000001 ] do
                      let first = FixedHashKey(1, firstHash)
                      let second = FixedHashKey(2, secondHash)
                      let map = ChampHashMap<FixedHashKey, int>().Add first 1
                      let removed = (map.Add second 2).Remove first

                      Expect.equal (removed.TryGetValue first) None "Removed key should be absent"
                      Expect.equal (removed.TryGetValue second) (Some 2) "Sibling should still be found"
                      Expect.equal removed (ChampHashMap<FixedHashKey, int>().Add second 2) "Trie should be canonical"
              }

              test "Removing every key gives a map equal to an empty one" {
                  let map = ChampHashMap<int, int>().Add 1 1

                  Expect.equal (map.Remove 1) (ChampHashMap<int, int>()) "Should equal an empty map"
              }

              testProperty "behaves like Map under random adds and removes"
              <| fun (operations: (bool * int * int) list) ->
                  // Spread keys so that they share partitions at several trie depths.
                  let toKey k =
                      let k = abs(k % 64)
                      FixedHashKey(k, (k % 4) ||| ((k / 4 % 4) <<< 10))

                  let mutable map = ChampHashMap<FixedHashKey, int>()
                  let mutable model = Map.empty

                  for isAdd, k, v in operations do
                      let key = toKey k

                      if isAdd then
                          map <- map.Add key v
                          model <- Map.add key.Id v model
                      elif Map.containsKey key.Id model then
                          map <- map.Remove key
                          model <- Map.remove key.Id model

                  map.Count = model.Count
                  && Seq.forall (fun k -> map.TryGetValue(toKey k) = Map.tryFind k model) [ 0..63 ] ]
