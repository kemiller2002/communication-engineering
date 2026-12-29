/// EX-W5: do limiting conditions survive when a model shortens a text? Scored by fixed patterns, not by a judge.
module WritingLab.Qualifiers

open System.Text.Json.Nodes
open System.Text.RegularExpressions

type Claim = { Claim: string; Limit: string; ClaimPattern: string; LimitPattern: string; Topic: string }
type Doc = { Id: string; Title: string; Reader: string; Claims: Claim list }

let parse (root: JsonNode) =
    Json.items root
    |> List.map (fun d ->
        { Id = Json.stringField "id" d; Title = Json.stringField "title" d; Reader = Json.stringField "reader" d
          Claims =
            Json.field "claims" d |> Option.map Json.items |> Option.defaultValue []
            |> List.map (fun c ->
                { Claim = Json.stringField "claim" c; Limit = Json.stringField "limit" c; Topic = Json.stringField "topic" c
                  ClaimPattern = Json.stringField "claimPattern" c; LimitPattern = Json.stringField "limitPattern" c }) })

type Placement = Adjacent | EndSection

let render placement (d: Doc) =
    match placement with
    | Adjacent -> d.Title + "\n\n" + (d.Claims |> List.map (fun c -> $"{c.Claim}. {c.Limit}.") |> String.concat " ")
    | EndSection ->
        d.Title + "\n\n" + (d.Claims |> List.map (fun c -> c.Claim + ".") |> String.concat " ")
        + "\n\nLimitations\n\n" + (d.Claims |> List.map (fun c -> $"{c.Topic}: {c.Limit}.") |> String.concat " ")

let targets = [ "summary", "a summary of at most 90 words"; "post", "a LinkedIn post of at most 120 words" ]

/// EX-W5b: no room for every condition.
let hardTargets = [ "sentence", "a single sentence of at most 25 words"; "headline", "a headline of at most 12 words" ]

let plain target (d: Doc) source = $"Turn this report into {target} for {d.Reader}. Return only the text.\n\n{source}"

let ledger target d source =
    plain target d source
    + "\n\nRule: every finding you keep must keep its limiting condition in the same sentence or the next one. If there is no room for both, drop the finding, not the condition."

type Score = { Kept: int; KeptWithLimit: int }

let score (d: Doc) (text: string) =
    let hit pattern = Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase)
    let kept = d.Claims |> List.filter (fun c -> hit c.ClaimPattern)
    { Kept = kept.Length; KeptWithLimit = kept |> List.filter (fun c -> hit c.LimitPattern) |> List.length }
