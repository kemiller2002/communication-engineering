/// EX-W2: seven ways to ask for the same piece. Every condition sees the same brief and facts.
module WritingLab.Conditions

open System.IO
open System.Text.Json.Nodes
open System.Text.RegularExpressions

type Condition = Ordinary | QualityAdvice | CurrentGuidance | ResearchGuidance | SeparateEdit | AuthorMaterial | ChosenPatterns

let label = function
    | Ordinary -> "A" | QualityAdvice -> "B" | CurrentGuidance -> "C" | ResearchGuidance -> "D"
    | SeparateEdit -> "E" | AuthorMaterial -> "F" | ChosenPatterns -> "G"

let all = [ Ordinary; QualityAdvice; CurrentGuidance; ResearchGuidance; SeparateEdit; AuthorMaterial; ChosenPatterns ]

type Materials =
    { Current: string
      Write: string
      Edit: string
      Voice: string
      Points: Map<string, string>
      Index: string
      Patterns: Map<string, string> }

let private qualityAdvice =
    "Write to a high standard: clear, engaging, concise and well organized. Open strongly. Vary sentence length. Use active voice and vivid, specific language. "
    + "Avoid jargon, cliches, filler and anything that sounds like generic AI writing. Make it something a reader would want to finish."

let private patternText (n: JsonNode) =
    let f name = Json.stringField name n
    let line title name = title + ": " + f name
    let structure =
        match Json.field "structure" n with
        | Some s when (Json.asString s).IsSome -> f "structure"
        | Some s -> Json.items s |> List.choose Json.asString |> String.concat " "
        | None -> ""
    String.concat "\n" [ line (f "key") "name"; line "Purpose" "purpose"; line "Why it works" "mechanism"; "Structure: " + structure; line "Fails when" "failure_conditions" ]

let load contextDir instructionDir (notes: string) patternDir =
    let read dir name = File.ReadAllText(Path.Combine(dir, name))
    let current =
        [ "COMMUNICATION-FOUNDATIONS.md"; "COMMUNICATION-DECISION-CHECKLIST.md"; "PURPOSE-OUTCOME-MATRIX.md"; "COMMUNICATION-ANTI-PATTERNS.md"; "RESEARCH-STATUS.md" ]
        |> List.map (read contextDir) |> String.concat "\n\n---\n\n"
    let notes = File.ReadAllText notes |> Json.tryParse |> Option.get
    let patterns =
        Directory.GetFiles(patternDir, "*.json") |> Array.sort |> Array.toList
        |> List.collect (File.ReadAllText >> Json.tryParse >> Option.map Json.items >> Option.defaultValue [])
    { Current = current
      Write = read instructionDir "WRITE.md"
      Edit = read instructionDir "EDIT.md"
      Voice = Json.stringField "voice" notes
      Points = (Json.field "points" notes |> Option.get).AsObject() |> Seq.choose (fun kv -> Json.asString kv.Value |> Option.map (fun v -> kv.Key, v)) |> Map.ofSeq
      Index =
        patterns
        |> List.map (fun p ->
            let f name = Json.stringField name p
            f "key" + ": " + f "name" + ". " + f "purpose")
        |> String.concat "\n"
      Patterns = patterns |> List.map (fun p -> Json.stringField "key" p, patternText p) |> Map.ofList }

let private withGuide guide (p: Packs.Pack) =
    $"<guidance>\n{guide}\n</guidance>\n\nFollow the guidance where it helps this piece. {Packs.ordinaryPrompt p}"

/// One-step conditions. E and G need an earlier reply and are built below.
let direct (m: Materials) condition (p: Packs.Pack) =
    match condition with
    | QualityAdvice -> $"{Packs.ordinaryPrompt p}\n\n{qualityAdvice}"
    | CurrentGuidance -> withGuide m.Current p
    | ResearchGuidance -> withGuide m.Write p
    | AuthorMaterial -> $"{Packs.ordinaryPrompt p}\n\nThe author's point, in rough notes: {m.Points[p.Id]}\n\nThe author's voice: {m.Voice}"
    | _ -> Packs.ordinaryPrompt p

let editPrompt (m: Materials) (p: Packs.Pack) draft =
    $"<guidance>\n{m.Edit}\n</guidance>\n\nEdit the draft below by following the guidance. The brief it was written for comes first. Return only the finished piece.\n\n{Packs.brief p}\n\n<draft>\n{draft}\n</draft>"

/// Controls for the editing condition (EX-W7): the same second look at the brief, without the guidance.
let genericEditPrompt (p: Packs.Pack) draft =
    $"Improve the draft below. The brief it was written for comes first. Return only the finished piece.\n\n{Packs.brief p}\n\n<draft>\n{draft}\n</draft>"

/// A sham edit: it changes about as many words as the guided edit did and is told not to improve anything.
let shamEditPrompt (p: Packs.Pack) draft =
    $"Reword about one word in twenty in the draft below. Make each change neutral: the same meaning, no better and no worse. Keep the order, structure and format, and fix nothing. The brief it was written for comes first. Return only the finished piece.\n\n{Packs.brief p}\n\n<draft>\n{draft}\n</draft>"

let choosePrompt (m: Materials) (p: Packs.Pack) =
    $"{Packs.brief p}\n\nBelow is an index of writing patterns. Choose one to three that would help most with this piece. Return only JSON: {{\"patterns\": [\"X-P1\"]}}\n\n{m.Index}"

let parseChoice text =
    Regex.Matches(text, @"[A-Z]-P\d+") |> Seq.map _.Value |> Seq.distinct |> Seq.truncate 3 |> Seq.toList

let patternPrompt (m: Materials) (p: Packs.Pack) keys =
    withGuide (keys |> List.choose (fun k -> Map.tryFind k m.Patterns) |> String.concat "\n\n") p
