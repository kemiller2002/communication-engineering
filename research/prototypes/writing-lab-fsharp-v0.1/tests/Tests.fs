/// Deterministic checks for the pure parts of the lab. No network and no model calls.
module WritingLab.Tests

open System.Text.Json.Nodes

let private check name passed = name, passed
let private near a b = abs (a - b) < 1e-9
let private json text = Json.tryParse text |> Option.get

let private statistics =
    [ check "sign test is symmetric" (near (Stats.signTest 8 2) (Stats.signTest 2 8))
      check "sign test of ten to nil" (abs (Stats.signTest 10 0 - 0.001953125) < 1e-9)
      check "sign flip: twelve wins in a row" (near (Stats.signFlipTest (List.replicate 12 0.5)) (2.0 / 4096.0))
      check "sign flip: balanced data show nothing" (near (Stats.signFlipTest [ 0.1; -0.1; 0.2; -0.2 ]) 1.0)
      check "bootstrap repeats exactly" (Stats.clusterBootstrap "s" 200 [ [ 0.1; 0.9 ]; [ 0.4 ] ] = Stats.clusterBootstrap "s" 200 [ [ 0.1; 0.9 ]; [ 0.4 ] ])
      check "a cluster counts once however many judgments it holds" (let m, _, _ = Stats.clusterBootstrap "s" 50 [ List.replicate 99 1.0; [ 0.0 ] ] in near m 0.5) ]

let private judging =
    let score swapped text = Judging.parseChoice text |> Option.map (Judging.scoreForA swapped)
    [ check "first choice in normal order favors A" (score false "{\"winner\": 1}" = Some 1.0)
      check "first choice in swapped order favors B" (score true "{\"winner\": 1}" = Some 0.0)
      check "tie is half" (score true "{\"winner\": 0}" = Some 0.5)
      check "string answers parse" (score false "Sure: {\"winner\": \"2\"}" = Some 0.0)
      check "an unknown answer is dropped, not guessed" (score false "{\"winner\": 3}" = None)
      check "prose without JSON is dropped" (score false "The first one." = None)
      check "judges see both orders" (Judging.crossed "m" "q" true { Id = "x"; A = "a"; B = "b" } |> List.map fst = [ false; true ]) ]

let private pinning =
    let request: Model.Request = { Key = "k"; Model = "m1"; System = ""; Prompt = "" }
    let reply resolved : Model.Reply = { Text = ""; Resolved = resolved; InputTokens = 0; OutputTokens = 0; CostUsd = 0.0 }
    [ check "the pinned model is accepted" (Model.isPinned request (reply [ "m1" ]))
      check "a routed model is rejected" (not (Model.isPinned request (reply [ "m2" ])))
      check "a mixed answer is rejected" (not (Model.isPinned request (reply [ "m1"; "m2" ])))
      check "the prompt is part of the cache key" (Model.requestHash request <> Model.requestHash { request with Prompt = "x" }) ]

let private qualifiers =
    let doc: Qualifiers.Doc =
        { Id = "d"; Title = "t"; Reader = "r"
          Claims = [ { Claim = "Sales rose 9 percent"; Limit = "Only in June"; Topic = "Sales"; ClaimPattern = "9 ?(percent|%)"; LimitPattern = "june" } ] }
    let score text = let s = Qualifiers.score doc text in s.Kept, s.KeptWithLimit
    [ check "claim with limit" (score "Sales rose 9% in June." = (1, 1))
      check "claim without limit" (score "Sales rose 9 percent." = (1, 0))
      check "a dropped claim is not a lost limit" (score "June was warm." = (0, 0)) ]

let private citations =
    let record key doi = json $"""{{"key":"{key}","doi":"{doi}","source_uri":"u"}}"""
    let alias = Catalog.canonicalKeys [ record "A-01" "10.1/x"; record "B-02" "10.1/X"; record "B-03" "10.1/x"; record "B-04" "10.1/y" ]
    let ids = Catalog.assign (Set.ofList [ "AAAA" ]) [ "A-01"; "B-04" ]
    let noted = Catalog.withNotes (fun k -> "note " + k) (fun k -> alias[k]) "One {{A-01}}. Two {{B-02}} {{B-04}}, three."
    [ check "the same source read twice shares one record" (alias["B-02"] = "A-01")
      check "identifiers do not collide" ((ids |> Map.toList |> List.map snd |> List.distinct).Length = 2)
      check "identifier assignment repeats exactly" (ids = Catalog.assign (Set.ofList [ "AAAA" ]) [ "A-01"; "B-04" ])
      check "notes are numbered by source and follow punctuation" (noted.StartsWith "One.[^1] Two,[^1][^2] three.")
      check "each source is listed once" (System.Text.RegularExpressions.Regex.Matches(noted, @"\[\^1\]:").Count = 1)
      check "a dropped subtitle still matches" (Citations.titleOverlap "Deep Work: Rules for Focus" "Deep Work" > 0.99)
      check "a different paper does not match" (Citations.titleOverlap "Deep Work" "The Magic Number Seven" < 0.1) ]

let private catalog =
    let row label status artifact = json $"""{{"label":"{label}","status":"{status}","finding":"x","artifacts":["{artifact}"]}}"""
    let problems rows = Catalog.dispositionProblems (fun p -> p = "a/ok.md") [ "WE-001"; "WE-002" ] rows
    let whole = Catalog.requiredPatternFields |> List.map (fun k -> k, (if k = "maturity" then Json.str "conjecture" else Json.str "x")) |> Json.obj'
    let partial = Json.obj' [ "key", Json.str "X-P1"; "maturity", Json.str "proven" ]
    [ check "full coverage passes" (problems [ row "WE-001" "researched" "a/ok.md"; row "WE-002" "deferred" "a/ok.md" ] = [])
      check "a missing label is reported" (problems [ row "WE-001" "researched" "a/ok.md" ] = [ "WE-002: no disposition" ])
      check "a missing artifact is reported" ((problems [ row "WE-001" "researched" "a/gone.md"; row "WE-002" "deferred" "a/ok.md" ]).Length = 1)
      check "an invented status is reported" ((problems [ row "WE-001" "done" "a/ok.md"; row "WE-002" "deferred" "a/ok.md" ]).Length = 1)
      check "a complete pattern passes" (Catalog.patternProblems Set.empty whole = [])
      check "an incomplete pattern with an invented maturity fails" ((Catalog.patternProblems Set.empty partial).Length > 10) ]

let private text =
    [ check "em dashes are counted" ((Text.surfaceHabits "a \u2014 b")["em-dash"] > 0.0)
      check "identical texts overlap fully" (near (Text.containment 3 "one two three four" "one two three four") 1.0)
      check "sentences survive abbreviations of length one" (Text.sentences "It ran. It stopped." |> List.length = 2) ]

[<EntryPoint>]
let main _ =
    let all = statistics @ judging @ pinning @ qualifiers @ citations @ catalog @ text
    all |> List.filter (snd >> not) |> List.iter (fst >> printfn "FAIL %s")
    printfn "%d of %d checks passed" (all |> List.filter snd |> List.length) all.Length
    if List.forall snd all then 0 else 1
