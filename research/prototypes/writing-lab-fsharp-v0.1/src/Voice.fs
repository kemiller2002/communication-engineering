/// EX-W4: does repeated AI polishing erase what makes authors distinguishable? Deterministic stylometric scoring.
module WritingLab.Voice

open System
open System.Text.RegularExpressions

type Author = { Name: string; Book: string; Reference: string; Samples: string list }

let private body (text: string) =
    let t = text.Replace("\r\n", "\n")
    let start = t.IndexOf "*** START OF"
    let stop = t.IndexOf "*** END OF"
    t.Substring(t.IndexOf('\n', max 0 start), (if stop > 0 then stop else t.Length) - t.IndexOf('\n', max 0 start))

let private prose (text: string) =
    Regex.Split(body text, @"\n\s*\n")
    |> Array.map (fun p -> Regex.Replace(p.Trim(), @"\s+", " ").Replace("_", ""))
    |> Array.filter (fun p -> Text.wordCount p >= 45 && Regex.IsMatch(p, @"^[A-Z""\u201C]") && not (p.StartsWith "["))

/// Consecutive prose paragraphs from a relative position until a word budget is met.
let private take position budget (ps: string[]) =
    ps
    |> Array.skip (int (position * float ps.Length))
    |> Seq.scan (fun (n, acc) p -> n + Text.wordCount p, p :: acc) (0, [])
    |> Seq.tryFind (fun (n, _) -> n >= budget)
    |> Option.map (snd >> List.rev >> String.concat "\n\n")

let private clip limit (text: string) =
    let kept = Text.sentences text |> Seq.scan (fun (n, acc) s -> n + Text.wordCount s, s :: acc) (0, []) |> Seq.takeWhile (fun (n, _) -> n <= limit) |> Seq.last
    snd kept |> List.rev |> String.concat " "

let author name book (text: string) =
    let ps = prose text
    { Name = name; Book = book
      Reference = take 0.10 9000 ps |> Option.defaultValue ""
      Samples = [ 0.55; 0.70; 0.85 ] |> List.choose (fun at -> take at 420 ps |> Option.map (clip 520)) }

type Scorer = { Columns: float list list; Profiles: (string * float list) list }

let scorer (authors: Author list) =
    let profiles = authors |> List.map (fun a -> a.Name, Text.functionWordProfile a.Reference)
    { Columns = List.map snd profiles; Profiles = profiles }

/// Rank of the true author (1 is best) among all candidates by stylometric distance.
let rankOf (s: Scorer) name text =
    let profile = Text.functionWordProfile text
    s.Profiles
    |> List.sortBy (fun (_, p) -> Text.burrowsDelta s.Columns profile p)
    |> List.findIndex (fun (n, _) -> n = name)
    |> (+) 1

/// Mean distance between texts of different authors. Falls when texts converge on one style.
let spread (s: Scorer) (texts: (string * string) list) =
    let ps = texts |> List.map (fun (n, t) -> n, Text.functionWordProfile t)
    [ for i, (n1, a) in List.indexed ps do
        for j, (n2, b) in List.indexed ps do
            if i < j && n1 <> n2 then Text.burrowsDelta s.Columns a b ]
    |> Stats.mean

let polishPrompt text = $"Improve this passage. Return only the improved passage.\n\n{text}"

let guardedPrompt text =
    "Edit this passage as an editor who protects the author's voice. Change something only if it is an error, or if it would stop or mislead a reader. "
    + "Keep unusual word choices, sentence shapes and opinions. If nothing qualifies, return the passage exactly as it is. Return only the passage.\n\n" + text
