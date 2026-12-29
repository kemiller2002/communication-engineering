/// Checks that each cited source exists and that its registered title matches the one we recorded.
/// This verifies identity, not interpretation: a real paper can still be misread.
module WritingLab.Citations

open System
open System.IO
open System.Net.Http
open System.Text.Json.Nodes
open System.Text.RegularExpressions

type Verdict = { Key: string; Uri: string; Status: string; Registered: string; Overlap: float }

let private client =
    let c = new HttpClient(Timeout = TimeSpan.FromSeconds 40.0)
    c.DefaultRequestHeaders.UserAgent.ParseAdd "citation-checker/0.1"
    c

let private contentWords (title: string) =
    Text.words (Regex.Replace(title, "<[^>]+>", " ")) |> List.filter (fun w -> w.Length > 2) |> Set.ofList

/// Share of the shorter title's words found in the other, so a dropped subtitle is not a mismatch.
let titleOverlap a b =
    let x, y = contentWords a, contentWords b
    let smaller = min x.Count y.Count
    if smaller = 0 then 0.0 else float (Set.intersect x y).Count / float smaller

let private get (uri: string) =
    async {
        try
            use! response = client.GetAsync uri |> Async.AwaitTask
            let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
            return Some(int response.StatusCode, body)
        with _ -> return None
    }

let rec private withRetry n uri =
    async {
        match! get uri with
        | Some(code, _) as reply when code <> 429 && code < 500 -> return reply
        | _ when n > 0 ->
            do! Async.Sleep 3000
            return! withRetry (n - 1) uri
        | other -> return other
    }

let private registeredTitle (doi: string) =
    async {
        match! withRetry 2 ("https://api.crossref.org/works/" + Uri.EscapeDataString doi) with
        | Some(200, body) ->
            return
                Json.tryParse body
                |> Option.bind (Json.field "message")
                |> Option.map (fun m ->
                    let first name = Json.field name m |> Option.map Json.items |> Option.bind List.tryHead |> Option.bind Json.asString |> Option.defaultValue ""
                    first "title" + " " + first "subtitle")
        | _ ->
            match! withRetry 1 ("https://api.datacite.org/dois/" + Uri.EscapeDataString doi) with
            | Some(200, body) ->
                return
                    Json.tryParse body
                    |> Option.bind (Json.field "data") |> Option.bind (Json.field "attributes") |> Option.bind (Json.field "titles")
                    |> Option.map Json.items |> Option.bind List.tryHead |> Option.map (Json.stringField "title")
            | _ -> return None
    }

let private check (record: JsonNode) =
    async {
        let f name = Json.stringField name record
        let doi = Regex.Replace(f "doi", @"^https?://(dx\.)?doi\.org/", "")
        let make status registered overlap = { Key = f "key"; Uri = f "source_uri"; Status = status; Registered = registered; Overlap = overlap }
        let! registered = if doi = "" then async { return None } else registeredTitle doi
        match registered with
        | Some title ->
            let overlap = titleOverlap title (f "source_title")
            return make (if overlap >= 0.6 then "doi-title-match" else "doi-title-differs") title overlap
        | None ->
            match! get (f "source_uri") with
            | Some(code, body) when code < 300 ->
                let title = Regex.Match(body, @"<title[^>]*>([^<]*)</title>", RegexOptions.IgnoreCase).Groups[1].Value.Trim()
                let overlap = titleOverlap title (f "source_title")
                return make (if overlap >= 0.6 then "page-title-match" else "page-reachable") title overlap
            | Some(code, _) -> return make $"http-{code}" "" 0.0
            | None -> return make "unreachable" "" 0.0
    }

let readRecords (dir: string) =
    Directory.GetFiles(dir, "*.json") |> Array.sort |> Array.toList
    |> List.collect (File.ReadAllText >> Json.tryParse >> Option.map Json.items >> Option.defaultValue [])

let run (evidenceDir: string) (outFile: string) =
    let verdicts = readRecords evidenceDir |> List.map check |> fun jobs -> Async.Parallel(jobs, 8) |> Async.RunSynchronously |> Array.toList
    let node =
        Json.obj'
            [ "checked", Json.int' verdicts.Length
              "byStatus", Json.obj' (verdicts |> List.countBy _.Status |> List.sort |> List.map (fun (k, n) -> k, Json.int' n))
              "records", Json.arr (verdicts |> List.map (fun v -> Json.obj' [ "key", Json.str v.Key; "status", Json.str v.Status; "uri", Json.str v.Uri; "registeredTitle", Json.str v.Registered; "titleOverlap", Json.num v.Overlap ])) ]
    File.WriteAllText(outFile, Json.render node + "\n")
    verdicts |> List.countBy _.Status |> List.iter (fun (k, n) -> printfn "%s %d" k n)
