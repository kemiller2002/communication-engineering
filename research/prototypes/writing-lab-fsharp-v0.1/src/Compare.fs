/// EX-W2 and EX-W3 runs. The unit of inference is the pack or topic, never the single judgment.
module WritingLab.Compare

open System.IO

let private samples = [ 1; 2 ]

let private estimate seed (clusters: float list list) =
    let m, lo, hi = Stats.clusterBootstrap seed 5000 clusters
    let diffs = clusters |> List.filter (List.isEmpty >> not) |> List.map (fun c -> List.average c - 0.5)
    [ "winRate", Json.num m; "ci95", Json.arr [ Json.num lo; Json.num hi ]; "clusters", Json.int' diffs.Length; "signFlipP", Json.num (Stats.signFlipTest diffs) ]

let private texts requests replies =
    List.zip requests replies |> List.choose (fun ((k, _), r) -> Runs.pinnedText r |> Option.map (fun t -> k, t))

/// Judge every comparison with every judge in both orders. Returns judge, comparison key, score for A's side.
let private judgeAll outDir judges allowTie (items: ('k * string * Judging.Comparison) list) =
    let requests =
        [ for j in judges do
            for key, question, c in items do
                for swapped, r in Judging.crossed j question allowTie c -> (j, key, swapped), r ]
    let replies = requests |> List.map snd |> Runs.run outDir "judgments.jsonl"
    let scores =
        List.zip (List.map fst requests) replies
        |> List.choose (fun ((j, key, swapped), r) -> Runs.pinnedText r |> Option.bind Judging.parseChoice |> Option.map (fun c -> j, key, Judging.scoreForA swapped c))
    scores, replies

let private grouped cluster (rows: ('a * float) list) = rows |> List.groupBy (fst >> cluster) |> List.map (snd >> List.map snd)

let private habits (ts: string list) =
    ts |> List.map Text.surfaceHabits
    |> fun ms -> ms.Head |> Map.toList |> List.map (fun (k, _) -> k, Json.num (ms |> List.map (Map.find k) |> Stats.mean))
    |> Json.obj'

/// Mean share of four-word sequences that two pieces on different subjects have in common, within one condition.
let private sameness (ts: (string * string) list) =
    [ for a, x in ts do for b, y in ts do if a < b then Text.containment 4 x y ] |> Stats.mean

// ---- EX-W2 ----------------------------------------------------------------------------------------------------

let conditions judges checker packDir contextDir instructionDir notes patternDir outDir =
    let packs = Packs.load packDir
    let m = Conditions.load contextDir instructionDir notes patternDir
    let cells = [ for p in packs do for w in Runs.writers do for s in samples -> p, w, s ]
    let ask c (p: Packs.Pack, w, s) prompt = ((c, p.Id, w, s), Runs.request $"w2|{Conditions.label c}|{p.Id}|{s}" w Packs.writerSystem prompt)
    let single = [ Conditions.Ordinary; Conditions.QualityAdvice; Conditions.CurrentGuidance; Conditions.ResearchGuidance; Conditions.AuthorMaterial ]
    let first = [ for c in single do for (p, _, _) as cell in cells -> ask c cell (Conditions.direct m c p) ]
    let firstReplies = first |> List.map snd |> Runs.run outDir "pieces.jsonl"
    let firstTexts = texts first firstReplies
    let ordinary = firstTexts |> List.choose (fun ((c, p, w, s), t) -> if c = Conditions.Ordinary then Some((p, w, s), t) else None) |> Map.ofList
    let choosing = [ for (p, w, s) in cells -> (p, w, s), Runs.request $"w2|choose|{p.Id}|{s}" w "You choose writing techniques. You answer with JSON only." (Conditions.choosePrompt m p) ]
    let choiceReplies = choosing |> List.map snd |> Runs.run outDir "choices.jsonl"
    let chosen = texts choosing choiceReplies |> List.map (fun ((p, w, s), t) -> (p, w, s), Conditions.parseChoice t)
    let second =
        (cells |> List.choose (fun (p, w, s) -> Map.tryFind (p.Id, w, s) ordinary |> Option.map (Conditions.editPrompt m p >> ask Conditions.SeparateEdit (p, w, s))))
        @ (chosen |> List.map (fun ((p, w, s), keys) -> ask Conditions.ChosenPatterns (p, w, s) (Conditions.patternPrompt m p keys)))
    let secondReplies = second |> List.map snd |> Runs.run outDir "pieces.jsonl"
    let pieces = firstTexts @ texts second secondReplies |> Map.ofList
    let pairs =
        (List.tail Conditions.all |> List.map (fun c -> c, Conditions.Ordinary)) @ [ Conditions.ResearchGuidance, Conditions.CurrentGuidance ]
    let items =
        [ for a, b in pairs do
            for p, w, s in cells do
                match Map.tryFind (a, p.Id, w, s) pieces, Map.tryFind (b, p.Id, w, s) pieces with
                | Some x, Some y ->
                    let name = Conditions.label a + "-" + Conditions.label b
                    ((name, p, w), Calibration.readerQuestion p, ({ Id = $"{name}|{p.Id}|{w}|{s}"; A = x; B = y }: Judging.Comparison))
                | _ -> () ]
    let scores, judgeReplies = judgeAll outDir judges true items
    let checks = [ for KeyValue((c, p, w, s), t) in pieces -> (c, p, w, s), Runs.request $"w2|check|{Conditions.label c}|{p}|{w}|{s}" checker Calibration.checkSystem (Calibration.checkPrompt (packs |> List.find (fun x -> x.Id = p)) t) ]
    let checkReplies = checks |> List.map snd |> Runs.run outDir "checks.jsonl"
    let issues = texts checks checkReplies |> List.choose (fun (k, t) -> Calibration.parseCheck t |> Option.map (fun x -> k, x))
    let compare' name keep label =
        let rows = scores |> List.filter (fun (j, (n, p, w), _) -> n = name && keep (j, p, w)) |> List.map (fun (_, (_, p: Packs.Pack, _), s) -> p.Id, s)
        Json.obj' ([ "comparison", Json.str name; "slice", Json.str label; "judgments", Json.int' rows.Length ] @ estimate (name + label) (grouped id rows))
    let names = pairs |> List.map (fun (a, b) -> Conditions.label a + "-" + Conditions.label b)
    let describe c =
        let mine = pieces |> Map.toList |> List.filter (fun ((x, _, _, _), _) -> x = c)
        let own = issues |> List.filter (fun ((x, _, _, _), _) -> x = c) |> List.map snd
        let cost = (first @ second) |> List.zip (firstReplies @ secondReplies) |> List.choose (fun ((_, r), ((x, _, _, _), _)) -> if x = c then r |> Option.map (fun (v: Model.Reply) -> v.CostUsd) else None)
        Json.obj'
            [ "condition", Json.str (Conditions.label c); "pieces", Json.int' mine.Length
              "meanWords", Json.num (mine |> List.map (snd >> Text.wordCount >> float) |> Stats.mean)
              "distortedPerPiece", Json.num (own |> List.map (fun x -> float x.Distorted.Length) |> Stats.mean)
              "unsupportedPerPiece", Json.num (own |> List.map (fun x -> float x.Unsupported.Length) |> Stats.mean)
              "omittedLimitsPerPiece", Json.num (own |> List.map (fun x -> float x.OmittedLimits.Length) |> Stats.mean)
              "piecesWithFactProblem", Json.int' (own |> List.filter (fun x -> x.Distorted.Length + x.Unsupported.Length > 0) |> List.length)
              "crossPieceFourGramOverlap", Json.num (sameness (mine |> List.filter (fun ((_, _, w, s), _) -> w = Runs.writers.Head && s = 1) |> List.map (fun ((_, p, _, _), t) -> p, t)))
              "habitsPer1000Words", habits (List.map snd mine)
              "meanFinalCallCostUsd", Json.num (Stats.mean cost) ]
    let all = firstReplies @ choiceReplies @ secondReplies @ judgeReplies @ checkReplies
    Runs.writeSummary outDir "summary.json"
        (Json.obj'
            [ "experiment", Json.str "EX-W2 seven ways to ask"; "packs", Json.int' packs.Length; "pieces", Json.int' pieces.Count; "calls", Json.int' all.Length; "costUsd", Json.num (Model.totalCost all)
              "conditions", Json.arr (Conditions.all |> List.map describe)
              "comparisons",
              Json.arr
                  [ for n in names do
                      compare' n (fun _ -> true) "all packs"
                      compare' n (fun (_, p, _) -> p.HeldOut) "held out"
                      compare' n (fun (_, p, _) -> not p.HeldOut) "development"
                      for w in Runs.writers do compare' n (fun (_, _, x) -> x = w) $"writer {w}"
                      for j in judges do compare' n (fun (x, _, _) -> x = j) $"judge {j}" ]
              "byPack", Json.arr [ for n in names do for p in packs -> compare' n (fun (_, q, _) -> q.Id = p.Id) p.Id ]
              "patternsChosen", Json.obj' (chosen |> List.collect snd |> List.countBy id |> List.sortByDescending snd |> List.map (fun (k, n) -> k, Json.int' n)) ])

// ---- EX-W3 ----------------------------------------------------------------------------------------------------

let ideaStyle judges checker topicFile outDir =
    let topics = IdeaStyle.load topicFile
    let cells = [ for t in topics do for w in Runs.writers do for s in samples -> t, w, s ]
    let ask file system key prompts =
        let requests = prompts |> List.map (fun ((k, (t: IdeaStyle.Topic), w, s), prompt) -> (k, t, w, s), Runs.request $"w3|{key}|{k}|{t.Id}|{s}" w system prompt)
        let replies = requests |> List.map snd |> Runs.run outDir file
        texts requests replies, replies
    let points, r1 =
        ask "pieces.jsonl" "You decide what an article should say." "point"
            [ for t, w, s in cells do
                ("main", t, w, s), IdeaStyle.mainPoint t
                ("found", t, w, s), IdeaStyle.foundPoint t ]
    let drafts, r2 = ask "pieces.jsonl" Packs.writerSystem "draft" [ for (k, t, w, s), point in points -> (k, t, w, s), IdeaStyle.article t point ]
    let finals, r3 =
        ask "pieces.jsonl" "You are an editor." "final"
            [ for (k, t, w, s), draft in drafts do
                (k + "+copyedit", t, w, s), IdeaStyle.copyedit draft
                (k + "+style", t, w, s), IdeaStyle.styleEdit draft ]
    let lookup = finals |> List.map (fun ((k, t, w, s), x) -> (k, t.Id, w, s), x) |> Map.ofList
    let pointOf = points |> List.map (fun ((k, t, w, s), x) -> (k, t.Id, w, s), x) |> Map.ofList
    let contrasts =
        [ "idea, plain finish", "found+copyedit", "main+copyedit"
          "idea, styled finish", "found+style", "main+style"
          "style, main point", "main+style", "main+copyedit"
          "style, found point", "found+style", "found+copyedit"
          "idea against style", "found+copyedit", "main+style" ]
    let pair table name a b question (t: IdeaStyle.Topic, w, s) =
        match Map.tryFind (a, t.Id, w, s) table, Map.tryFind (b, t.Id, w, s) table with
        | Some x, Some y -> Some((name, t.Id, w), question t, ({ Id = $"{name}|{t.Id}|{w}|{s}"; A = x; B = y }: Judging.Comparison))
        | _ -> None
    let items =
        (contrasts |> List.collect (fun (n, a, b) -> cells |> List.choose (pair lookup n a b IdeaStyle.readerQuestion)))
        @ (cells |> List.choose (pair pointOf "points alone" "found" "main" IdeaStyle.pointQuestion))
    let scores, r4 = judgeAll outDir judges true items
    let checks = [ for (k, t, w, s), x in finals -> (k, t, w, s), Runs.request $"w3|check|{k}|{t.Id}|{w}|{s}" checker Calibration.checkSystem (IdeaStyle.checkPrompt t x) ]
    let r5 = checks |> List.map snd |> Runs.run outDir "checks.jsonl"
    let issues = texts checks r5 |> List.choose (fun ((k, _, _, _), x) -> Calibration.parseCheck x |> Option.map (fun c -> k, float c.Unsupported.Length))
    let row name keep label =
        let rows = scores |> List.filter (fun (j, (n, _, w), _) -> n = name && keep (j, w)) |> List.map (fun (_, (_, t, _), s) -> t, s)
        Json.obj' ([ "contrast", Json.str name; "slice", Json.str label; "judgments", Json.int' rows.Length ] @ estimate (name + label) (grouped id rows))
    let all = r1 @ r2 @ r3 @ r4 @ r5
    Runs.writeSummary outDir "summary.json"
        (Json.obj'
            [ "experiment", Json.str "EX-W3 idea against style"; "topics", Json.int' topics.Length; "calls", Json.int' all.Length; "costUsd", Json.num (Model.totalCost all)
              "contrasts",
              Json.arr
                  [ for n in (contrasts |> List.map (fun (n, _, _) -> n)) @ [ "points alone" ] do
                      row n (fun _ -> true) "all"
                      for w in Runs.writers do row n (fun (_, x) -> x = w) $"writer {w}"
                      for j in judges do row n (fun (x, _) -> x = j) $"judge {j}" ]
              "cells",
              Json.arr
                  [ for k in [ "main+copyedit"; "main+style"; "found+copyedit"; "found+style" ] ->
                      let mine = finals |> List.filter (fun ((x, _, _, _), _) -> x = k) |> List.map snd
                      Json.obj' [ "cell", Json.str k; "pieces", Json.int' mine.Length; "meanWords", Json.num (mine |> List.map (Text.wordCount >> float) |> Stats.mean)
                                  "unsupportedPerPiece", Json.num (issues |> List.filter (fun (x, _) -> x = k) |> List.map snd |> Stats.mean); "habitsPer1000Words", habits mine ] ] ])

// ---- EX-W6 ----------------------------------------------------------------------------------------------------

/// The finished portfolio samples against the ordinary drafts already produced by EX-W2.
let portfolio judges checker packDir finalsDir (seven: string) outDir =
    let packs = Packs.load packDir
    let finals = packs |> List.map (fun p -> p, (File.ReadAllText(Path.Combine(finalsDir, p.Id + ".md"))).Trim())
    let ordinary = [ for p in packs do for w in Runs.writers do for s in samples -> (p, w, s), Runs.request $"w2|A|{p.Id}|{s}" w Packs.writerSystem (Packs.ordinaryPrompt p) ]
    let drafts = texts ordinary (ordinary |> List.map snd |> Runs.run seven "pieces.jsonl")
    let final' = finals |> List.map (fun (p, t) -> p.Id, t) |> Map.ofList
    let items = drafts |> List.map (fun ((p, w, s), t) -> (p.Id, w), Calibration.readerQuestion p, ({ Id = $"final|{p.Id}|{w}|{s}"; A = final'[p.Id]; B = t }: Judging.Comparison))
    let scores, judgeReplies = judgeAll outDir judges true items
    let checks = finals |> List.map (fun (p, t) -> p.Id, Runs.request $"w6|check|{p.Id}" checker Calibration.checkSystem (Calibration.checkPrompt p t))
    let checkReplies = checks |> List.map snd |> Runs.run outDir "checks.jsonl"
    let row label keep =
        let rows = scores |> List.filter (fun (j, (p, w), _) -> keep (j, p, w)) |> List.map (fun (_, (p, _), s) -> p, s)
        Json.obj' ([ "slice", Json.str label; "judgments", Json.int' rows.Length ] @ estimate ("w6" + label) (grouped id rows))
    let found =
        texts checks checkReplies
        |> List.choose (fun (id, t) -> Calibration.parseCheck t |> Option.map (fun c -> id, c))
        |> List.map (fun (id, c) -> Json.obj' [ "pack", Json.str id; "distorted", Json.arr (c.Distorted |> List.map Json.str); "unsupported", Json.arr (c.Unsupported |> List.map Json.str); "omittedLimits", Json.arr (c.OmittedLimits |> List.map Json.str); "words", Json.int' (Text.wordCount final'[id]) ])
    Runs.writeSummary outDir "summary.json"
        (Json.obj' [ "experiment", Json.str "EX-W6 portfolio samples against ordinary drafts"; "costUsd", Json.num (Model.totalCost (judgeReplies @ checkReplies))
                     "comparisons", Json.arr ([ row "all" (fun _ -> true) ] @ (judges |> List.map (fun j -> row $"judge {j}" (fun (x, _, _) -> x = j))) @ (Runs.writers |> List.map (fun w -> row $"writer {w}" (fun (_, _, x) -> x = w))) @ (packs |> List.map (fun p -> row p.Id (fun (_, q, _) -> q = p.Id))))
                     "checks", Json.arr found ])

// ---- EX-W7 ----------------------------------------------------------------------------------------------------

/// Was it the editing guidance, or any second pass? Reuses the drafts and guided edits of EX-W2.
let editControls judges checker packDir contextDir instructionDir notes patternDir (seven: string) outDir =
    let packs = Packs.load packDir
    let m = Conditions.load contextDir instructionDir notes patternDir
    let cells = [ for p in packs do for w in Runs.writers do for s in samples -> p, w, s ]
    let earlier = [ for (p, w, s) in cells -> ("ordinary", p, w, s), Runs.request $"w2|A|{p.Id}|{s}" w Packs.writerSystem (Packs.ordinaryPrompt p) ]
    let drafts = texts earlier (earlier |> List.map snd |> Runs.run seven "pieces.jsonl")
    let guided = drafts |> List.map (fun ((_, p, w, s), d) -> ("guided", p, w, s), Runs.request $"w2|E|{p.Id}|{s}" w Packs.writerSystem (Conditions.editPrompt m p d))
    let guidedTexts = texts guided (guided |> List.map snd |> Runs.run seven "pieces.jsonl")
    let fresh =
        [ for (_, p, w, s), d in drafts do
            ("generic", p, w, s), Runs.request $"w7|generic|{p.Id}|{s}" w Packs.writerSystem (Conditions.genericEditPrompt p d)
            ("sham", p, w, s), Runs.request $"w7|sham|{p.Id}|{s}" w Packs.writerSystem (Conditions.shamEditPrompt p d) ]
    let freshReplies = fresh |> List.map snd |> Runs.run outDir "pieces.jsonl"
    let freshTexts = texts fresh freshReplies
    let table = drafts @ guidedTexts @ freshTexts |> List.map (fun ((k, p, w, s), t) -> (k, p.Id, w, s), t) |> Map.ofList
    let pairs = [ "generic", "ordinary"; "guided", "generic"; "sham", "ordinary" ]
    let items =
        [ for a, b in pairs do
            for p, w, s in cells do
                match Map.tryFind (a, p.Id, w, s) table, Map.tryFind (b, p.Id, w, s) table with
                | Some x, Some y -> ((a + " against " + b, p, w), Calibration.readerQuestion p, ({ Id = $"{a}-{b}|{p.Id}|{w}|{s}"; A = x; B = y }: Judging.Comparison))
                | _ -> () ]
    let scores, judgeReplies = judgeAll outDir judges true items
    let checks = freshTexts |> List.map (fun ((k, p, w, s), t) -> k, Runs.request $"w7|check|{k}|{p.Id}|{w}|{s}" checker Calibration.checkSystem (Calibration.checkPrompt p t))
    let checkReplies = checks |> List.map snd |> Runs.run outDir "checks.jsonl"
    let issues = texts checks checkReplies |> List.choose (fun (k, t) -> Calibration.parseCheck t |> Option.map (fun x -> k, x))
    let row name keep label =
        let rows = scores |> List.filter (fun (j, (n, p, w), _) -> n = name && keep (j, p, w)) |> List.map (fun (_, (_, p: Packs.Pack, _), s) -> p.Id, s)
        Json.obj' ([ "comparison", Json.str name; "slice", Json.str label; "judgments", Json.int' rows.Length ] @ estimate (name + label) (grouped id rows))
    let kept k =
        [ for p, w, s in cells do
            match Map.tryFind (k, p.Id, w, s) table, Map.tryFind ("ordinary", p.Id, w, s) table with
            | Some x, Some y -> Text.containment 3 y x
            | _ -> () ] |> Stats.mean
    Runs.writeSummary outDir "summary.json"
        (Json.obj'
            [ "experiment", Json.str "EX-W7 editing controls"; "costUsd", Json.num (Model.totalCost (freshReplies @ judgeReplies @ checkReplies))
              "comparisons",
              Json.arr
                  [ for a, b in pairs do
                      let n = a + " against " + b
                      row n (fun _ -> true) "all packs"
                      row n (fun (_, p, _) -> p.HeldOut) "held out"
                      for w in Runs.writers do row n (fun (_, _, x) -> x = w) $"writer {w}"
                      for j in judges do row n (fun (x, _, _) -> x = j) $"judge {j}" ]
              "edits",
              Json.arr
                  [ for k in [ "guided"; "generic"; "sham" ] ->
                      let own = issues |> List.filter (fst >> (=) k) |> List.map snd
                      Json.obj' [ "edit", Json.str k; "threeWordSequencesKept", Json.num (kept k)
                                  "meanWords", Json.num (table |> Map.toList |> List.filter (fun ((x, _, _, _), _) -> x = k) |> List.map (snd >> Text.wordCount >> float) |> Stats.mean)
                                  "piecesWithFactProblem", (if k = "guided" then Json.str "see EX-W2" else Json.int' (own |> List.filter (fun x -> x.Distorted.Length + x.Unsupported.Length > 0) |> List.length)) ] ] ])
