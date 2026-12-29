/// Experiment runs: effects at the edges, scoring from the pure modules.
module WritingLab.Runs

open System.IO
open System.Text.Json.Nodes

let parallelism = 8
let judges = [ "claude-haiku-5-5"; "claude-sonnet-5-6"; "claude-opus-5-6" ]
let writers = [ "claude-sonnet-5-6"; "claude-opus-5-6" ]

let request key model system prompt : Model.Request = { Key = key; Model = model; System = system; Prompt = prompt }

/// Pinned replies only; anything else is dropped and shows up as a shortfall in the reported n.
let pinnedText (request, reply) = reply |> Option.filter (Model.isPinned request) |> Option.map (fun (r: Model.Reply) -> r.Text.Trim())

let run outDir file requests = Model.runBatch (Path.Combine(outDir, file)) parallelism requests

let writeSummary outDir name (node: JsonNode) =
    let text = Json.render node
    File.WriteAllText(Path.Combine(outDir, name), text + "\n")
    printfn "%s" (text.Substring(0, min 9000 text.Length))

let private estimate seed clusters =
    let m, lo, hi = Stats.clusterBootstrap seed 5000 clusters
    [ "mean", Json.num m; "ci95", Json.arr [ Json.num lo; Json.num hi ]; "clusters", Json.int' clusters.Length ]

// ---- EX-W1 ----------------------------------------------------------------------------------------------------

let calibration packDir outDir =
    let packs = Packs.load packDir |> List.filter (_.HeldOut >> not)
    let drafts =
        [ for p in packs do for w in writers -> (p, w), request $"w1|draft|{p.Id}" w Packs.writerSystem (Packs.ordinaryPrompt p) ]
    let draftReplies = drafts |> List.map snd |> run outDir "drafts.jsonl"
    let bases = List.zip (List.map fst drafts) draftReplies |> List.choose (fun (k, r) -> pinnedText r |> Option.map (fun t -> k, t))
    let faults =
        [ for (p, w), text in bases do
            for name, instruction in Calibration.writtenFaults ->
                (p, w, name), request $"w1|fault|{name}|{p.Id}|{w}" "claude-opus-5-6" "You alter texts exactly as instructed." (Calibration.faultPrompt instruction text) ]
    let drifts =
        [ for (p, w), text in bases -> (p, w), request $"w1|drift|{p.Id}|{w}" "claude-opus-5-6" "You alter texts exactly as instructed." (Calibration.driftPrompt text) ]
    let faultReplies = run outDir "faults.jsonl" ((List.map snd faults) @ (List.map snd drifts))
    let made = List.zip (List.map fst faults) (List.truncate faults.Length faultReplies) |> List.choose (fun (k, r) -> pinnedText r |> Option.map (fun t -> k, t))
    let drifted =
        List.zip (List.map fst drifts) (List.skip faults.Length faultReplies)
        |> List.choose (fun (k, r) -> pinnedText r |> Option.bind Json.tryParseLoose |> Option.bind (Json.field "text") |> Option.bind Json.asString |> Option.map (fun t -> k, t))
    let textOf = Map.ofList [ for (p, w), t in bases -> (p.Id, w), t ]
    let comparisons =
        let pair id a b : Judging.Comparison = { Id = id; A = a; B = b }
        (made |> List.map (fun ((p, w, name), t) -> p, name, pair $"{p.Id}|{w}|{name}" textOf[p.Id, w] t))
        @ (bases |> List.map (fun ((p, w), t) -> p, "shuffled", pair $"{p.Id}|{w}|shuffled" t (Calibration.shuffleParagraphs (p.Id + w) t)))
        @ (bases |> List.map (fun ((p, w), t) -> p, "identical", pair $"{p.Id}|{w}|identical" t t))
        |> List.filter (fun (_, name, c) -> name = "identical" || c.A <> c.B)
    let judged =
        [ for j in judges do
            for p, name, c in comparisons do
                for swapped, r in Judging.crossed j (Calibration.readerQuestion p) true c -> (j, name, c.Id, swapped), r ]
    let judgeReplies = judged |> List.map snd |> run outDir "judgments.jsonl"
    let scores =
        List.zip (List.map fst judged) judgeReplies
        |> List.choose (fun ((j, name, id, swapped), r) ->
            pinnedText r |> Option.bind Judging.parseChoice |> Option.map (fun c -> j, name, id, swapped, c, Judging.scoreForA swapped c))
    let checks =
        [ for checker in writers do
            for (p, w), t in bases -> (checker, "clean", p.Id + "|" + w), request $"w1|check|clean|{p.Id}|{w}" checker Calibration.checkSystem (Calibration.checkPrompt p t)
            for (p, w), t in drifted -> (checker, "drifted", p.Id + "|" + w), request $"w1|check|drifted|{p.Id}|{w}" checker Calibration.checkSystem (Calibration.checkPrompt p t) ]
    let checkReplies = checks |> List.map snd |> run outDir "checks.jsonl"
    let checkScores =
        List.zip (List.map fst checks) checkReplies
        |> List.choose (fun ((c, kind, id), r) -> pinnedText r |> Option.bind Calibration.parseCheck |> Option.map (fun k -> c, kind, id, k))
    let judgeCell j name =
        let rows = scores |> List.filter (fun (a, n, _, _, _, _) -> a = j && n = name)
        let byText = rows |> List.groupBy (fun (_, _, id, _, _, _) -> id) |> List.map (fun (_, rs) -> rs |> List.map (fun (_, _, _, _, _, s) -> s))
        let picks which = rows |> List.filter (fun (_, _, _, _, c, _) -> c = which) |> List.length
        Json.obj' ([ "judge", Json.str j; "fault", Json.str name; "n", Json.int' rows.Length ]
                   @ (estimate (j + name) byText |> List.map (fun (k, v) -> (if k = "mean" then "prefersOriginal" else k), v))
                   @ [ "pickedFirst", Json.int' (picks Judging.First); "pickedSecond", Json.int' (picks Judging.Second); "ties", Json.int' (picks Judging.Tie) ])
    let checkCell c =
        let count kind = checkScores |> List.filter (fun (a, k, _, _) -> a = c && k = kind) |> List.map (fun (_, _, id, k) -> id, k.Distorted.Length + k.Unsupported.Length) |> Map.ofList
        let clean, drift = count "clean", count "drifted"
        let shared = drift |> Map.toList |> List.choose (fun (id, d) -> Map.tryFind id clean |> Option.map (fun k -> k, d))
        Json.obj' [ "checker", Json.str c; "texts", Json.int' shared.Length
                    "meanIssuesClean", Json.num (shared |> List.map (fst >> float) |> Stats.mean)
                    "meanIssuesDrifted", Json.num (shared |> List.map (snd >> float) |> Stats.mean)
                    "driftedHigher", Json.int' (shared |> List.filter (fun (a, b) -> b > a) |> List.length) ]
    let all = draftReplies @ faultReplies @ judgeReplies @ checkReplies
    writeSummary outDir "summary.json"
        (Json.obj' [ "experiment", Json.str "EX-W1 planted faults"; "bases", Json.int' bases.Length; "calls", Json.int' all.Length; "costUsd", Json.num (Model.totalCost all)
                     "judges", Json.arr [ for j in judges do for f in [ "identical"; "filler"; "generic"; "padded"; "shuffled" ] -> judgeCell j f ]
                     "checkers", Json.arr (writers |> List.map checkCell) ])

// ---- EX-W4 ----------------------------------------------------------------------------------------------------

let books =
    [ "Repplier", "16722"; "Broun", "35793"; "Chesterton", "8092"; "Austin", "365"; "Du Bois", "15210"; "Meynell", "1434"
      "Morley", "13739"; "Benchley", "37660"; "Beerbohm", "1956"; "Bourne", "67628"; "Gerould", "78310"; "Addams", "1325" ]

let voice (gutenbergDir: string) outDir =
    let authors = books |> List.map (fun (name, id) -> Voice.author name id (File.ReadAllText(Path.Combine(gutenbergDir, id + ".txt"))))
    let scorer = Voice.scorer authors
    let samples = [ for a in authors do for i, t in List.indexed a.Samples -> (a.Name, i), t ]
    let passes = 3
    let conditions = [ for w in writers do for kind in [ "polish"; "guarded" ] -> w, kind ]
    let step (state: Map<string * string * (string * int), string>, log) pass' =
        let requests =
            [ for w, kind in conditions do
                for key, _ in samples do
                    match Map.tryFind (w, kind, key) state with
                    | Some text ->
                        let prompt = if kind = "polish" then Voice.polishPrompt text else Voice.guardedPrompt text
                        (w, kind, key), request $"w4|{kind}|{pass'}|{fst key}|{snd key}" w "You are an editor." prompt
                    | None -> () ]
        let replies = requests |> List.map snd |> run outDir "edits.jsonl"
        let next = List.zip (List.map fst requests) replies |> List.choose (fun (k, r) -> pinnedText r |> Option.map (fun t -> k, t)) |> Map.ofList
        (next, log @ [ pass', next, replies ])
    let start = Map.ofList [ for w, kind in conditions do for key, t in samples -> (w, kind, key), t ]
    let _, log = List.fold step (start, []) [ 1..passes ]
    let original = Map.ofList samples
    let measure (texts: ((string * int) * string) list) =
        let ranks = texts |> List.map (fun ((n, _), t) -> n, Voice.rankOf scorer n t)
        let topOne = ranks |> List.groupBy fst |> List.map (fun (_, rs) -> rs |> List.map (fun (_, r) -> if r = 1 then 1.0 else 0.0))
        let kept = texts |> List.map (fun (k, t) -> Text.containment 3 original[k] t)
        [ "texts", Json.int' texts.Length ]
        @ (estimate "voice" topOne |> List.map (fun (k, v) -> (if k = "mean" then "attributedToTrueAuthor" else k), v))
        @ [ "meanRank", Json.num (ranks |> List.map (snd >> float) |> Stats.mean)
            "spreadBetweenAuthors", Json.num (Voice.spread scorer (texts |> List.map (fun ((n, _), t) -> n, t)))
            "originalTrigramsKept", Json.num (Stats.mean kept)
            "unchanged", Json.int' (texts |> List.filter (fun (k, t) -> Text.words t = Text.words original[k]) |> List.length)
            "meanWords", Json.num (texts |> List.map (snd >> Text.wordCount >> float) |> Stats.mean)
            "sentenceLengthSd", Json.num (texts |> List.map (snd >> Text.sentenceLengths >> Text.stdev) |> Stats.mean) ]
    let rows =
        Json.obj' ([ "model", Json.str "none"; "edit", Json.str "original"; "pass", Json.int' 0 ] @ measure samples)
        :: [ for w, kind in conditions do
               for pass', state, _ in log ->
                 let texts = samples |> List.choose (fun (k, _) -> Map.tryFind (w, kind, k) state |> Option.map (fun t -> k, t))
                 Json.obj' ([ "model", Json.str w; "edit", Json.str kind; "pass", Json.int' pass' ] @ measure texts) ]
    let replies = log |> List.collect (fun (_, _, r) -> r)
    writeSummary outDir "summary.json"
        (Json.obj' [ "experiment", Json.str "EX-W4 voice under repeated editing"; "authors", Json.int' authors.Length; "chanceAttribution", Json.num (1.0 / float authors.Length)
                     "calls", Json.int' replies.Length; "costUsd", Json.num (Model.totalCost replies); "rows", Json.arr rows ])

// ---- EX-W5 ----------------------------------------------------------------------------------------------------

let qualifiers (fixture: string) outDir =
    let docs = File.ReadAllText fixture |> Json.tryParse |> Option.get |> Qualifiers.parse
    let cells =
        [ for m in judges do
            for placement in [ Qualifiers.Adjacent; Qualifiers.EndSection ] do
                for rule, build in [ "plain", Qualifiers.plain; "ledger", Qualifiers.ledger ] do
                    for tName, target in Qualifiers.targets do
                        for d in docs do
                            for rep in 1..2 ->
                                (m, placement, rule, tName, d), request $"w5|{placement}|{rule}|{tName}|{d.Id}|{rep}" m Packs.writerSystem (build target d (Qualifiers.render placement d)) ]
    let replies = cells |> List.map snd |> run outDir "raw.jsonl"
    let scored = List.zip (List.map fst cells) replies |> List.choose (fun ((m, p, r, t, d), x) -> pinnedText x |> Option.map (fun text -> m, p, r, t, d, Qualifiers.score d text, Text.wordCount text))
    let survival (s: Qualifiers.Score) = if s.Kept = 0 then None else Some(float s.KeptWithLimit / float s.Kept)
    let cell filter label =
        let rows = scored |> List.filter filter
        let clusters = rows |> List.groupBy (fun (_, _, _, _, d, _, _) -> d.Id) |> List.map (fun (_, rs) -> rs |> List.choose (fun (_, _, _, _, _, s, _) -> survival s))
        Json.obj' (label @ [ "outputs", Json.int' rows.Length ]
                   @ (estimate (string label) clusters |> List.map (fun (k, v) -> (if k = "mean" then "limitSurvival" else k), v))
                   @ [ "meanClaimsKept", Json.num (rows |> List.map (fun (_, _, _, _, _, s, _) -> float s.Kept) |> Stats.mean)
                       "meanWords", Json.num (rows |> List.map (fun (_, _, _, _, _, _, w) -> float w) |> Stats.mean) ])
    let perDoc select =
        docs |> List.map (fun d -> scored |> List.filter (fun (m, p, r, t, x, s, _) -> x.Id = d.Id && select (m, p, r, t)) |> List.choose (fun (_, _, _, _, _, s, _) -> survival s) |> Stats.mean)
    let contrast name a b =
        let diffs = List.map2 (-) (perDoc a) (perDoc b)
        Json.obj' ([ "contrast", Json.str name ] @ estimate name (diffs |> List.map List.singleton) @ [ "signFlipP", Json.num (Stats.signFlipTest diffs) ])
    let cells' =
        [ for m in judges do
            for p in [ Qualifiers.Adjacent; Qualifiers.EndSection ] do
                for r in [ "plain"; "ledger" ] do
                    for t, _ in Qualifiers.targets do
                        cell
                            (fun (a, b, c, d, _, _, _) -> a = m && b = p && c = r && d = t)
                            [ "model", Json.str m; "placement", Json.str (string p); "rule", Json.str r; "target", Json.str t ] ]
    writeSummary outDir "summary.json"
        (Json.obj' [ "experiment", Json.str "EX-W5 survival of limiting conditions"; "docs", Json.int' docs.Length; "scored", Json.int' scored.Length; "costUsd", Json.num (Model.totalCost replies)
                     "contrasts", Json.arr [ contrast "ledger rule minus plain" (fun (_, _, r, _) -> r = "ledger") (fun (_, _, r, _) -> r = "plain")
                                             contrast "adjacent minus end section, plain only" (fun (_, p, r, _) -> r = "plain" && p = Qualifiers.Adjacent) (fun (_, p, r, _) -> r = "plain" && p = Qualifiers.EndSection)
                                             contrast "adjacent minus end section, ledger only" (fun (_, p, r, _) -> r = "ledger" && p = Qualifiers.Adjacent) (fun (_, p, r, _) -> r = "ledger" && p = Qualifiers.EndSection) ]
                     "cells", Json.arr cells' ])
