module WritingLab.Program

open System.IO

let private parallelism = 8

let private judges = [ "claude-haiku-5-5"; "claude-sonnet-5-6"; "claude-opus-5-6" ]

/// EX-W0. Args: archive CSV, output directory.
let private headlineCalibration (csv: string) (outDir: string) =
    let arms = Headlines.readArms (File.ReadAllText csv)
    let clear = arms |> Headlines.pairs 3.0 System.Double.MaxValue |> Headlines.sample "ex-w0-clear" 200
    let questions =
        [ "clicks", "These two headlines were shown to random halves of a general online audience (2013 to 2015) for the same story. Which one got the higher click rate?"
          "writing", "These two headlines are for the same story. Which one is better written?" ]
    let requests =
        [ for judge in judges do
            for name, question in questions do
                for p in clear do
                    let swapped = Stats.swapFor (p.Id + name)
                    let first, second = if swapped then p.Loser.Headline, p.Winner.Headline else p.Winner.Headline, p.Loser.Headline
                    (judge, name, p, swapped),
                    ({ Key = $"w0|{name}|{p.Id}|{swapped}"; Model = judge; System = Judging.judgeSystem
                       Prompt = Judging.prompt question false first second }: Model.Request) ]
    let replies = requests |> List.map snd |> Model.runBatch (Path.Combine(outDir, "raw.jsonl")) parallelism
    let scored =
        List.zip (List.map fst requests) replies
        |> List.choose (fun ((judge, name, p, swapped), (request, reply)) ->
            reply
            |> Option.filter (Model.isPinned request)
            |> Option.bind (fun r -> Judging.parseChoice r.Text)
            |> Option.map (fun choice -> judge, name, p, swapped, Judging.scoreForA swapped choice))
    let cell judge name =
        let rows = scored |> List.filter (fun (j, n, _, _, _) -> j = judge && n = name)
        let right = rows |> List.filter (fun (_, _, _, _, s) -> s = 1.0) |> List.length
        let firstPicked = rows |> List.filter (fun (_, _, _, swapped, s) -> (s = 1.0) <> swapped) |> List.length
        let low, high = Stats.wilson right rows.Length
        Json.obj' [ "judge", Json.str judge; "question", Json.str name; "n", Json.int' rows.Length
                    "agreesWithReaders", Json.int' right; "rate", Json.num (float right / float (max 1 rows.Length))
                    "ci95", Json.arr [ Json.num low; Json.num high ]
                    "signTestP", Json.num (Stats.signTest right (rows.Length - right))
                    "pickedFirstPosition", Json.num (float firstPicked / float (max 1 rows.Length)) ]
    let baseline name (rule: Headlines.Arm -> float) =
        let decided = clear |> List.choose (fun p -> match compare (rule p.Winner) (rule p.Loser) with 0 -> None | c -> Some(c > 0))
        let right = decided |> List.filter id |> List.length
        Json.obj' [ "rule", Json.str name; "n", Json.int' decided.Length; "rate", Json.num (float right / float (max 1 decided.Length)) ]
    let summary =
        Json.obj'
            [ "experiment", Json.str "EX-W0 headline judge calibration"
              "eligiblePairs", Json.int' (arms |> Headlines.pairs 3.0 System.Double.MaxValue |> List.length)
              "pairs", Json.int' clear.Length
              "requests", Json.int' requests.Length
              "scored", Json.int' scored.Length
              "costUsd", Json.num (Model.totalCost replies)
              "judges", Json.arr [ for j in judges do for n, _ in questions -> cell j n ]
              "baselines", Json.arr [ baseline "longer headline wins" (fun a -> float (Text.wordCount a.Headline))
                                      baseline "more sentences wins" (fun a -> float (List.length (Text.sentences a.Headline))) ]
              "pairIds", Json.arr (clear |> List.map (fun p -> Json.obj' [ "id", Json.str p.Id; "z", Json.num p.Z ])) ]
    File.WriteAllText(Path.Combine(outDir, "summary.json"), Json.render summary + "\n")
    printfn "%s" (Json.render summary |> fun s -> s.Substring(0, min 3500 s.Length))

[<EntryPoint>]
let main argv =
    match List.ofArray argv with
    | [ "headlines"; csv; outDir ] -> headlineCalibration csv outDir; 0
    | [ "calibrate"; packs; outDir ] -> Runs.calibration packs outDir; 0
    | [ "voice"; books; outDir ] -> Runs.voice books outDir; 0
    | [ "qualifiers"; fixture; outDir ] -> Runs.qualifiers Qualifiers.targets fixture outDir; 0
    | [ "qualifiers-hard"; fixture; outDir ] -> Runs.qualifiers Qualifiers.hardTargets fixture outDir; 0
    | [ "conditions"; judges'; checker; packs; context; instructions; notes; patterns; outDir ] ->
        Compare.conditions (List.ofArray (judges'.Split ',')) checker packs context instructions notes patterns outDir; 0
    | [ "idea-style"; judges'; checker; topics; outDir ] -> Compare.ideaStyle (List.ofArray (judges'.Split ',')) checker topics outDir; 0
    | [ "citations"; evidence; outFile ] -> Citations.run evidence outFile; 0
    | [ "edit-controls"; judges'; checker; packs; context; instructions; notes; patterns; seven; outDir ] ->
        Compare.editControls (List.ofArray (judges'.Split ',')) checker packs context instructions notes patterns seven outDir; 0
    | [ "portfolio"; judges'; checker; packs; finals; seven; outDir ] -> Compare.portfolio (List.ofArray (judges'.Split ',')) checker packs finals seven outDir; 0
    | [ "evidence"; root ] -> Catalog.evidence root; 0
    | [ "cites"; root ] -> Catalog.cites root; 0
    | [ "patterns"; root ] -> min 1 (Catalog.patterns root)
    | [ "matrix"; root ] -> min 1 (Catalog.matrix root)
    | _ -> eprintfn "usage: see README.md for the commands and their arguments"; 2
