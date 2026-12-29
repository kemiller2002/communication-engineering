/// Blind pairwise judging. Judges never see a condition name, and order is assigned by hash or fully crossed.
module WritingLab.Judging

type Choice = First | Second | Tie

type Comparison = { Id: string; A: string; B: string }

let judgeSystem = "You compare pieces of writing for a named reader. You answer with JSON only."

let parseChoice (text: string) =
    Json.tryParseLoose text
    |> Option.bind (Json.field "winner")
    |> Option.bind (fun n -> Json.asInt n |> Option.map string |> Option.orElse (Json.asString n))
    |> Option.bind (function "1" -> Some First | "2" -> Some Second | "0" | "tie" -> Some Tie | _ -> None)

let prompt (question: string) allowTie first second =
    let answer = if allowTie then "Return {\"winner\": 1, 2, or 0 for no real difference}." else "Return {\"winner\": 1 or 2}."
    $"{question}\n\n<text_1>\n{first}\n</text_1>\n\n<text_2>\n{second}\n</text_2>\n\n{answer} Return only that JSON."

/// Requests for one comparison in both orders. The boolean marks the order in which B is shown first.
let crossed judge question allowTie (c: Comparison) =
    [ false; true ]
    |> List.map (fun swapped ->
        let first, second = if swapped then c.B, c.A else c.A, c.B
        swapped,
        ({ Key = $"judge|{c.Id}|{swapped}"; Model = judge; System = judgeSystem; Prompt = prompt question allowTie first second }: Model.Request))

/// Score for A: 1 win, 0.5 tie, 0 loss, after undoing the order swap.
let scoreForA swapped choice =
    match choice, swapped with
    | Tie, _ -> 0.5
    | First, false | Second, true -> 1.0
    | _ -> 0.0
