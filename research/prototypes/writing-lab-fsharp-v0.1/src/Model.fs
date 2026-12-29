/// The only effectful boundary to a language model. Every call pins a model, records what actually served it,
/// and is cached by request content, so a run can be resumed and its raw data audited.
module WritingLab.Model

open System
open System.Collections.Concurrent
open System.Diagnostics
open System.IO
open System.Threading

type Request =
    { Key: string
      Model: string
      System: string
      Prompt: string }

type Reply =
    { Text: string
      Resolved: string list
      InputTokens: int
      OutputTokens: int
      CostUsd: float }

let requestHash (r: Request) =
    [ r.Model; r.System; r.Prompt; r.Key ]
    |> String.concat "\u001f"
    |> Text.Encoding.UTF8.GetBytes
    |> Security.Cryptography.SHA256.HashData
    |> Convert.ToHexString
    |> fun s -> s.Substring(0, 24).ToLowerInvariant()

/// A reply counts only if every model that produced it is the pinned one.
let isPinned (request: Request) (reply: Reply) = reply.Resolved = [ request.Model ]

let private parseReply (raw: string) =
    Json.tryParse raw
    |> Option.bind (fun root ->
        let failed = Json.field "is_error" root |> Option.bind Json.asBool |> Option.defaultValue true
        let usage = Json.field "modelUsage" root |> Option.map (fun n -> n.AsObject() |> Seq.toList) |> Option.defaultValue []
        let total name = usage |> List.sumBy (fun kv -> Json.field name kv.Value |> Option.bind Json.asInt |> Option.defaultValue 0)
        match failed, Json.field "result" root |> Option.bind Json.asString with
        | false, Some text ->
            Some
                { Text = text
                  Resolved = usage |> List.map _.Key
                  InputTokens = total "inputTokens" + total "cacheCreationInputTokens" + total "cacheReadInputTokens"
                  OutputTokens = total "outputTokens"
                  CostUsd = Json.field "total_cost_usd" root |> Option.bind Json.asFloat |> Option.defaultValue 0.0 }
        | _ -> None)

let private workDirectory =
    let path = Path.Combine(Path.GetTempPath(), "writing-lab-empty")
    Directory.CreateDirectory path |> ignore
    path

let private invoke (r: Request) =
    let info =
        ProcessStartInfo("claude", RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = workDirectory)
    [ "-p"; "--model"; r.Model; "--system-prompt"; r.System; "--tools"; ""; "--setting-sources"; ""
      "--strict-mcp-config"; "--no-session-persistence"; "--effort"; "medium"; "--output-format"; "json" ]
    |> List.iter info.ArgumentList.Add
    use p = Process.Start info
    let output = p.StandardOutput.ReadToEndAsync()
    let error = p.StandardError.ReadToEndAsync()
    p.StandardInput.Write r.Prompt
    p.StandardInput.Close()
    if p.WaitForExit 300000 then
        error.Result |> ignore
        parseReply output.Result
    else
        p.Kill true
        None

let private encode hash (r: Request) (reply: Reply) =
    Json.obj'
        [ "hash", Json.str hash
          "key", Json.str r.Key
          "modelRequested", Json.str r.Model
          "modelsResolved", Json.arr (reply.Resolved |> List.map Json.str)
          "effort", Json.str "medium"
          "inputTokens", Json.int' reply.InputTokens
          "outputTokens", Json.int' reply.OutputTokens
          "costUsd", Json.num reply.CostUsd
          "at", Json.str (DateTime.UtcNow.ToString "yyyy-MM-ddTHH:mm:ssZ")
          "system", Json.str r.System
          "prompt", Json.str r.Prompt
          "text", Json.str reply.Text ]
    |> Json.line

let private decode (line: string) =
    Json.tryParse line
    |> Option.map (fun n ->
        Json.stringField "hash" n,
        { Text = Json.stringField "text" n
          Resolved = Json.field "modelsResolved" n |> Option.map (Json.items >> List.choose Json.asString) |> Option.defaultValue []
          InputTokens = Json.field "inputTokens" n |> Option.bind Json.asInt |> Option.defaultValue 0
          OutputTokens = Json.field "outputTokens" n |> Option.bind Json.asInt |> Option.defaultValue 0
          CostUsd = Json.field "costUsd" n |> Option.bind Json.asFloat |> Option.defaultValue 0.0 })

/// Run a batch with bounded concurrency. Returns replies in request order; a failed call is None, never a guess.
let runBatch (cachePath: string) (parallelism: int) (requests: Request list) : (Request * Reply option) list =
    Directory.CreateDirectory(Path.GetDirectoryName cachePath) |> ignore
    let cached =
        if File.Exists cachePath then File.ReadLines cachePath |> Seq.choose decode |> Map.ofSeq else Map.empty
    let gate = obj ()
    let results = ConcurrentDictionary<string, Reply>()
    let pending = requests |> List.distinctBy requestHash |> List.filter (fun r -> not (cached.ContainsKey(requestHash r)))
    let done' = ref 0
    let rec attempt n (r: Request) =
        match invoke r with
        | Some reply -> Some reply
        | None when n < 3 ->
            Thread.Sleep(2000 * n)
            attempt (n + 1) r
        | None -> None
    let work (r: Request) =
        attempt 1 r
        |> Option.iter (fun reply ->
            let hash = requestHash r
            results[hash] <- reply
            lock gate (fun () -> File.AppendAllText(cachePath, encode hash r reply + "\n")))
        let n = Interlocked.Increment done'
        if n % 50 = 0 then eprintfn "%d/%d" n pending.Length
    Tasks.Parallel.ForEach(pending, Tasks.ParallelOptions(MaxDegreeOfParallelism = parallelism), work) |> ignore
    requests
    |> List.map (fun r ->
        let hash = requestHash r
        r,
        (Map.tryFind hash cached
         |> Option.orElseWith (fun () -> match results.TryGetValue hash with | true, v -> Some v | _ -> None)))

let totalCost (replies: (Request * Reply option) list) =
    replies |> List.choose snd |> List.sumBy _.CostUsd
