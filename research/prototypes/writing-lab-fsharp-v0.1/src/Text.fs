/// Deterministic text diagnostics. These describe a text; none of them is a quality score.
module WritingLab.Text

open System
open System.Text.RegularExpressions

let words (text: string) =
    Regex.Matches(text.ToLowerInvariant().Replace('\u2019', '\''), @"[a-z0-9]+(?:'[a-z]+)?") |> Seq.map _.Value |> Seq.toList

let wordCount = words >> List.length

let sentences (text: string) =
    Regex.Split(text.Trim(), @"(?<=[.!?][""\u201D']?)\s+|\n{2,}")
    |> Array.map _.Trim()
    |> Array.filter (fun s -> wordCount s > 0)
    |> Array.toList

let sentenceLengths = sentences >> List.map (wordCount >> float)

let stdev (xs: float list) =
    match xs with
    | [] | [ _ ] -> 0.0
    | _ ->
        let m = List.average xs
        sqrt (xs |> List.averageBy (fun x -> (x - m) * (x - m)))

/// High-frequency function words: the usual basis of stylometric distance because topic affects them little.
let functionWords =
    "the of and to a in that is was it for with as his on be at by i this had not are but from or have an they which one you were her all she there would their we him been has when who will more no if out so said what up its about into than them can only other new some could time these two may then do first any my now such like our over me even most made after also did many before must through where much your well down should because each just those how too own while never upon though very without yet"
        .Split ' '
    |> Array.toList

let functionWordProfile (text: string) =
    let all = words text
    let n = float (max 1 all.Length)
    let counts = all |> List.countBy id |> Map.ofList
    functionWords |> List.map (fun w -> 1000.0 * float (counts |> Map.tryFind w |> Option.defaultValue 0) / n)

/// Burrows-style Delta over a reference set: mean absolute difference of z-scored function-word rates.
let burrowsDelta (reference: float list list) (a: float list) (b: float list) =
    let columns = List.transpose reference
    let sds = columns |> List.map stdev
    List.zip3 a b sds
    |> List.choose (fun (x, y, sd) -> if sd > 0.0 then Some(abs (x - y) / sd) else None)
    |> Stats.mean

let ngrams n (text: string) = words text |> List.windowed n |> List.map (String.concat " ") |> Set.ofList

/// Share of a's n-grams that also occur in b.
let containment n a b =
    let x, y = ngrams n a, ngrams n b
    if Set.isEmpty x then 0.0 else float (Set.count (Set.intersect x y)) / float (Set.count x)

/// Countable surface habits per 1,000 words. A count is a prompt to look, not evidence of authorship or harm.
let surfaceHabits (text: string) =
    let n = float (max 1 (wordCount text))
    let count pattern = Regex.Matches(text, pattern, RegexOptions.IgnoreCase ||| RegexOptions.Multiline).Count
    [ "contrast-formula", @"\b(not|isn't|wasn't|aren't|don't|doesn't|didn't)\b[^.!?\n]{1,60}([.;,\u2014-]\s*)(it's|it is|but|they're|we|that's|this is|it was)\b"
      "em-dash", "\u2014"
      "triad", @"\b[\w'-]+, [\w'-]+,? and [\w'-]+\b"
      "list-marker", @"^\s*([-*\u2022]|\d+\.)\s"
      "heading", @"^#{1,6}\s"
      "rhetorical-question", @"\?"
      "bold", @"\*\*[^*]+\*\*" ]
    |> List.map (fun (name, pattern) -> name, 1000.0 * float (count pattern) / n)
    |> Map.ofList
