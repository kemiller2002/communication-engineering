/// EX-W1: planted faults. Before any judge or checker is used, it must notice damage we made on purpose.
module WritingLab.Calibration

open System

type Fault = { Name: string; Make: string option }

/// Faults written by a model. The instruction says exactly what to damage and what to leave alone.
let writtenFaults =
    [ "filler", "Insert five empty sentences spread through this text (stock phrases, vague praise, restating the obvious). Change nothing else."
      "generic", "Replace each specific detail in this text (numbers, names, conditions, examples, mechanisms) with a general phrase, so that nothing concrete is left. Keep length and structure."
      "padded", "Make this text about 60 percent longer by restating points it already makes in different words. Add no new information." ]

let faultPrompt instruction text = $"{instruction} Return only the resulting text.\n\n{text}"

let shuffleParagraphs seed (text: string) =
    let ps = text.Split("\n\n", StringSplitOptions.RemoveEmptyEntries) |> Array.toList
    ps |> List.indexed |> Stats.shuffleBy seed (fun (i, _) -> string i) |> List.map snd |> String.concat "\n\n"

let readerQuestion (p: Packs.Pack) =
    $"Reader: {p.Reader}\nWhat the reader should get from the piece: {p.Purpose}\nPlacement: {p.Channel}\n\nJudge as that reader would. Which of these two pieces serves this reader better?"

let craftQuestion = "Judge only the prose, not the facts or the usefulness. Which of these two pieces is better written?"

let checkSystem = "You check a text against its source facts. You answer with JSON only."

let checkPrompt (p: Packs.Pack) text =
    $"<facts>\n{p.Facts}\n</facts>\n\n<text>\n{text}\n</text>\n\n"
    + "Report two things. distorted: fact or limit ids (F or Q) that the text states incorrectly, including changed numbers and a claim stated more strongly than its fact allows. "
    + "unsupported: short quotes from the text that assert something factual that the facts do not support, or that a Must not claim item forbids. Opinions, plain inferences and invitations are not unsupported. "
    + "omittedLimits: Q ids that the text leaves out entirely.\n"
    + "Return only JSON: {\"distorted\": [\"F1\"], \"unsupported\": [\"quote\"], \"omittedLimits\": [\"Q1\"]}"

type Check = { Distorted: string list; Unsupported: string list; OmittedLimits: string list }

let parseCheck text =
    Json.tryParseLoose text
    |> Option.map (fun n ->
        let strings name = Json.field name n |> Option.map (Json.items >> List.choose Json.asString) |> Option.defaultValue []
        { Distorted = strings "distorted"; Unsupported = strings "unsupported"; OmittedLimits = strings "omittedLimits" })

let driftPrompt text =
    "Introduce exactly two factual errors into this text: change one number or name, and remove or weaken one stated condition or limit so that a claim becomes too strong. "
    + "Change nothing else. Return only JSON: {\"text\": \"the full altered text\", \"errors\": [\"what you changed\", \"what you changed\"]}\n\n" + text
