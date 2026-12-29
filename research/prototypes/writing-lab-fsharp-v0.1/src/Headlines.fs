/// EX-W0: does a model judge agree with what real readers did? Uses the Upworthy Research Archive
/// (Matias, Munger, Aubin Le Quere and Ebersole, Scientific Data 2021), a set of randomized headline tests.
module WritingLab.Headlines

open System
open System.Globalization

type Arm = { Test: string; Headline: string; Image: string; Created: DateTime; Impressions: int; Clicks: int }
type Pair = { Id: string; Winner: Arm; Loser: Arm; Z: float }

let private inv = CultureInfo.InvariantCulture

let readArms (text: string) =
    match Csv.parse text with
    | [] -> []
    | header :: rows ->
        let column name = header |> List.findIndex ((=) name)
        let t, h, i, c, n, k = column "clickability_test_id", column "headline", column "eyecatcher_id", column "created_at", column "impressions", column "clicks"
        rows
        |> List.filter (fun r -> r.Length = header.Length)
        |> List.map List.toArray
        |> List.map (fun r ->
            { Test = r[t]; Headline = r[h].Trim(); Image = r[i]; Created = DateTime.Parse(r[c], inv)
              Impressions = int (float r[n]); Clicks = int (float r[k]) })

/// The archive's authors advise against causal use of tests in this window (cache fault, 22% of tests at risk).
let isUnreliableWindow (d: DateTime) = d >= DateTime(2013, 6, 25) && d < DateTime(2014, 1, 11)

let zScore a b =
    let p x = float x.Clicks / float x.Impressions
    let pool = float (a.Clicks + b.Clicks) / float (a.Impressions + b.Impressions)
    let se = sqrt (pool * (1.0 - pool) * (1.0 / float a.Impressions + 1.0 / float b.Impressions))
    if se = 0.0 then 0.0 else (p a - p b) / se

/// One pair per test: same image, different headline, best against worst arm, at a declared |z| band.
let pairs (minZ: float) (maxZ: float) (arms: Arm list) =
    arms
    |> List.filter (fun a -> a.Impressions >= 1000 && a.Headline <> "" && not (isUnreliableWindow a.Created))
    |> List.groupBy (fun a -> a.Test, a.Image)
    |> List.choose (fun ((test, image), group) ->
        let distinct = group |> List.distinctBy _.Headline
        if distinct.Length < 2 then None
        else
            let rate a = float a.Clicks / float a.Impressions
            let best, worst = List.maxBy rate distinct, List.minBy rate distinct
            let z = zScore best worst
            if z >= minZ && z < maxZ then Some { Id = test + ":" + image; Winner = best; Loser = worst; Z = z } else None)
    |> List.distinctBy (fun p -> p.Id.Split(':')[0])

let sample seed n (ps: Pair list) = ps |> Stats.shuffleBy seed _.Id |> List.truncate n
