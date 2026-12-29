/// Turns the specialists' records into canonical artifacts: evidence files, numbered citations, the pattern library
/// and the requirements matrix. Pure renderers; file effects only in the `run` functions at the end.
module WritingLab.Catalog

open System
open System.IO
open System.Text.Json.Nodes
open System.Text.RegularExpressions

let private f name (n: JsonNode) = Json.stringField name n
let private strings name n = Json.field name n |> Option.map Json.items |> Option.defaultValue [] |> List.choose Json.asString
let readAll (dir: string) =
    Directory.GetFiles(dir, "*.json") |> Array.sort |> Array.toList
    |> List.collect (File.ReadAllText >> Json.tryParse >> Option.map Json.items >> Option.defaultValue [])

// ---- identity -------------------------------------------------------------------------------------------------

let private hex (text: string) =
    text |> Text.Encoding.UTF8.GetBytes |> Security.Cryptography.SHA256.HashData |> Convert.ToHexString

/// The first free four-digit token derived from the key. Deterministic given the same set of taken tokens.
let token (taken: Set<string>) (key: string) =
    Seq.initInfinite (fun i -> (hex $"writing-{key}-{i}").Substring(0, 4)) |> Seq.find (fun t -> not (taken.Contains t))

let assign taken keys =
    keys |> List.fold (fun (ids, used) key -> let t = token used key in Map.add key ("EV-COMM-2026-" + t) ids, Set.add t used) (Map.empty, taken) |> fst

let slug (title: string) =
    Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-')
    |> fun s -> if s.Length <= 60 then s else s.Substring(0, 60) |> fun c -> c.Substring(0, max 20 (c.LastIndexOf '-'))

let private sourceKey n = (match f "doi" n with "" -> f "source_uri" n | d -> d).ToLowerInvariant()

/// Two workstreams that read the same source share one record. Two findings one workstream took from one paper stay apart.
let canonicalKeys (records: JsonNode list) =
    let stream (key: string) = key.Substring(0, 1)
    records
    |> List.fold
        (fun (owners, alias) r ->
            let key, source = f "key" r, sourceKey r
            match Map.tryFind source owners with
            | Some owner when stream owner <> stream key -> owners, Map.add key owner alias
            | Some _ -> owners, Map.add key key alias
            | None -> Map.add source key owners, Map.add key key alias)
        (Map.empty, Map.empty)
    |> snd

// ---- evidence -------------------------------------------------------------------------------------------------

let private quoted (s: string) = "\"" + s.Replace("\\", "\\\\").Replace("\"", "'") + "\""

let private accessNote =
    function
    | "full-text" -> "Read at the source, by section where the source is long."
    | "abstract" -> "Read as an abstract only. Do not reuse an effect size without opening the full text."
    | other -> $"Access recorded as {other}. Treat as a pointer to the source."

let evidenceFile id (extra: JsonNode list) (note: string option) (verdict: string) (r: JsonNode) =
    let kind = match f "study_class" r with "primary-text" | "standard" | "model-evaluation" when (f "source_uri" r).Contains "kemiller2002" || f "study_class" r <> "model-evaluation" -> "primary" | _ -> "secondary"
    let others =
        extra
        |> List.map (fun x -> $"""Another workstream read the same source and recorded: {f "claim" x} {f "data" x}""")
    let confidence = if note.IsSome then "low" else f "confidence" r
    [ "---"
      $"id: {id}"
      "title: " + quoted (f "title" r)
      "research_area: writing-engineering"
      $"evidence_type: {kind}"
      "source_title: " + quoted (f "source_title" r)
      "source_author: " + quoted (f "source_author" r)
      "source_uri: " + (match f "doi" r with "" -> f "source_uri" r | d -> "https://doi.org/" + Regex.Replace(d, @"^https?://(dx\.)?doi\.org/", ""))
      "source_date: " + quoted (f "source_date" r)
      "retrieved: " + f "retrieved" r
      "created_by_agent: anthropic/claude-code"
      $"confidence: {confidence}"
      "supports: []"
      "contradicts: []"
      "related_theories: []"
      "tags: [writing-engineering, " + f "study_class" r + ", " + f "access" r + "]"
      "---"; ""
      "# Evidence Record"; ""
      "## Evidence summary"; ""; f "claim" r; ""
      "## Exact claim supported or contradicted"; ""; f "interpretation" r; ""
      "## Source provenance"; ""
      $"""{f "study_class" r}; {f "population" r}. {accessNote (f "access" r)}"""; ""
      "## Relevant excerpt or data"; ""; f "data" r; "" ]
    @ (others |> List.collect (fun o -> [ o; "" ]))
    @ [ "## Limitations"; ""; f "limitations" r; ""
        "## Counterevidence"; ""; (match f "counterevidence" r with "" -> "None recorded." | c -> c); ""
        "## Reproduction or verification notes"; ""
        $"Identity check: {verdict}. The check confirms that the source exists under this title, not that it was read correctly."
        (note |> Option.map (fun n -> n + "\n") |> Option.defaultValue "")
        "Workstream key: " + f "key" r + ". Requirement labels: " + String.concat ", " (strings "labels" r) + "." ]
    |> String.concat "\n"
    |> fun s -> Regex.Replace(s, "\n{3,}", "\n\n").TrimEnd() + "\n"

// ---- citations ------------------------------------------------------------------------------------------------

let private cite = Regex @"\{\{([A-M]-\d{2})\}\}"

/// Replace {{KEY}} markers with numbered notes and append the list, in order of first use.
let withNotes (note: string -> string) canonical (text: string) =
    let keys = cite.Matches text |> Seq.map (fun m -> canonical m.Groups[1].Value) |> Seq.distinct |> Seq.toList
    if keys.IsEmpty then text
    else
        let number = keys |> List.mapi (fun i k -> k, i + 1) |> Map.ofList
        let body = cite.Replace(text, fun m -> $"[^{number[canonical m.Groups[1].Value]}]")
        // A note mark follows punctuation and closes up to the word before it.
        let tidy = Regex.Replace(body, @" ((?:\[\^\d+\] ?)+)([.,;:])?", fun (m: Match) -> m.Groups[2].Value + m.Groups[1].Value.Replace(" ", "") + (if m.Groups[1].Value.EndsWith " " then " " else ""))
        tidy.TrimEnd() + "\n\n## Sources\n\n" + (keys |> List.map (fun k -> $"[^{number[k]}]: {note k}") |> String.concat "\n") + "\n"

// ---- patterns -------------------------------------------------------------------------------------------------

let patternId (key: string) = "WP-" + key.Replace("-P", "")

let requiredPatternFields =
    [ "key"; "name"; "purpose"; "problem"; "audience"; "genres"; "mechanism"; "structure"; "example"; "counterexample"; "failure_conditions"
      "evidence"; "contradictory_evidence"; "maturity"; "outcome_measures"; "dependencies"; "validation" ]

let private maturities = [ "human-causal"; "human-observational"; "model-judged"; "practitioner"; "house-preference"; "conjecture" ]

let patternProblems (known: Set<string>) (p: JsonNode) =
    let key = f "key" p
    [ for name in requiredPatternFields do if (Json.field name p).IsNone then $"{key}: missing {name}"
      for e in strings "evidence" p @ strings "contradictory_evidence" p do
          if not (known.Contains e) && not (e.StartsWith "EV-") then $"{key}: unknown evidence {e}"
      // The grade comes first and stands alone; any qualification follows a semicolon, so the index cannot show half of it.
      if not (maturities |> List.contains (((f "maturity" p).Split(';')[0]).Trim())) then key + ": unknown maturity " + f "maturity" p ]

// ---- requirements ---------------------------------------------------------------------------------------------

let statuses = [ "researched"; "partially-investigated"; "specified"; "experiment-designed"; "blocked"; "deferred"; "rejected"; "merged" ]

let requirementTexts (sources: string list) =
    sources
    |> List.collect (fun s -> Regex.Matches(s, @"^- (WE-\d{3})\. (.+?)(?: \*\*Acceptance:\*\*|$)", RegexOptions.Multiline) |> Seq.map (fun m -> m.Groups[1].Value, m.Groups[2].Value.Trim()) |> Seq.toList)
    |> List.distinctBy fst
    |> Map.ofList

let dispositionProblems exists (expected: string list) (rows: JsonNode list) =
    let seen = rows |> List.map (f "label") |> Set.ofList
    [ for label in expected do if not (seen.Contains label) then $"{label}: no disposition"
      for r in rows do
          if not (List.contains (f "status" r) statuses) then $"""{f "label" r}: status '{f "status" r}'"""
          if f "finding" r = "" then $"""{f "label" r}: no finding"""
          for a in strings "artifacts" r do
              if a.Contains '/' && not (exists a) then $"""{f "label" r}: artifact not found: {a}""" ]

/// Replace bare workstream keys in running text with canonical identifiers.
let resolveKeys (known: string -> string option) (text: string) =
    Regex.Replace(text, @"\b[A-M]-(\d{2}|P\d+)\b", fun (m: Match) -> if m.Value.Contains "-P" then patternId m.Value else known m.Value |> Option.defaultValue m.Value)

// ---- effects --------------------------------------------------------------------------------------------------

let private read (path: string) = File.ReadAllText path

let private takenTokens (root: string) =
    Directory.GetFiles(Path.Combine(root, "research"), "*-COMM-2026-*.md", SearchOption.AllDirectories)
    |> Array.toList
    |> List.append (Directory.GetFiles(Path.Combine(root, "missions"), "*-COMM-2026-*.md", SearchOption.AllDirectories) |> Array.toList)
    |> List.choose (fun p -> let m = Regex.Match(Path.GetFileName p, @"^[A-Z]+-COMM-2026-([0-9A-F]{4})") in if m.Success then Some m.Groups[1].Value else None)
    |> Set.ofList

/// Everything the renderers need to resolve a key. The assignment is stored, so later runs never renumber evidence.
let private context (root: string) =
    let work = Path.Combine(root, "research/analyses/writing-engineering")
    let records = readAll (Path.Combine(work, "evidence"))
    let alias = canonicalKeys records
    let idFile = Path.Combine(work, "evidence-ids.json")
    let stored =
        if File.Exists idFile then (Json.tryParse (read idFile) |> Option.get).AsObject() |> Seq.choose (fun kv -> Json.asString kv.Value |> Option.map (fun v -> kv.Key, v)) |> Map.ofSeq
        else Map.empty
    let owners = records |> List.map (f "key") |> List.filter (fun k -> alias[k] = k)
    let fresh = owners |> List.filter (fun k -> not (stored.ContainsKey k))
    let ids = Map.fold (fun acc k v -> Map.add k v acc) stored (assign (takenTokens root) fresh)
    let byKey = records |> List.map (fun r -> f "key" r, r) |> Map.ofList
    work, records, alias, ids, byKey, idFile

let private fileName (ids: Map<string, string>) (byKey: Map<string, JsonNode>) key = $"""{ids[key]}--{slug (f "title" byKey[key])}.md"""

let evidence (root: string) =
    let work, records, alias, ids, byKey, idFile = context root
    let notes = Path.Combine(work, "evidence-notes.json") |> read |> Json.tryParse |> Option.get
    let verdicts =
        Path.Combine(root, "experiments/writing-citation-check/verdicts.json") |> read |> Json.tryParse |> Option.bind (Json.field "records") |> Option.map Json.items |> Option.defaultValue []
        |> List.map (fun v -> f "key" v, f "status" v) |> Map.ofList
    let target = Path.Combine(root, "research/evidence")
    let owners = ids |> Map.toList |> List.map fst
    let resolveBody (text: string) =
        let cut = text.LastIndexOf "Workstream key:"
        resolveKeys (fun k -> Map.tryFind k alias |> Option.bind (fun o -> Map.tryFind o ids)) (text.Substring(0, cut)) + text.Substring cut
    owners
    |> List.iter (fun key ->
        let extra = records |> List.filter (fun r -> alias[f "key" r] = key && f "key" r <> key)
        let note = Json.field key notes |> Option.bind Json.asString
        File.WriteAllText(Path.Combine(target, fileName ids byKey key), evidenceFile ids[key] extra note (Map.tryFind key verdicts |> Option.defaultValue "not run") byKey[key] |> resolveBody))
    File.WriteAllText(idFile, Json.render (Json.obj' (ids |> Map.toList |> List.map (fun (k, v) -> k, Json.str v))) + "\n")
    printfn "%d evidence records written, %d duplicate readings merged" owners.Length (records.Length - owners.Length)

let private noteFor ids (byKey: Map<string, JsonNode>) (up: string) key =
    let r = byKey[key]
    let access = match f "access" r with "full-text" -> "" | "abstract" -> " Abstract only." | a -> $" {a}."
    let year = Regex.Match(f "source_date" r, @"\d{4}").Value
    $"""{(f "source_author" r).TrimEnd '.'}, "{(f "source_title" r).TrimEnd '.'}" ({year}).{access} [{Map.find key ids}]({up}evidence/{fileName ids byKey key})"""

let cites (root: string) =
    let _, _, alias, ids, byKey, _ = context root
    let known = byKey |> Map.keys |> Set.ofSeq
    let convert (up: string) (path: string) =
        let text = read path
        let unknown = cite.Matches text |> Seq.map (fun m -> m.Groups[1].Value) |> Seq.filter (known.Contains >> not) |> Seq.distinct |> Seq.toList
        unknown |> List.iter (printfn "%s: unknown citation %s" path)
        if unknown.IsEmpty && cite.IsMatch text then File.WriteAllText(path, withNotes (noteFor ids byKey up) (fun k -> alias[k]) text)
    Directory.GetFiles(Path.Combine(root, "research/frameworks/writing"), "*.md") |> Array.iter (convert "../../")

let patterns (root: string) =
    let work, _, alias, ids, byKey, _ = context root
    let all = readAll (Path.Combine(work, "patterns"))
    let problems = all |> List.collect (patternProblems (byKey |> Map.keys |> Set.ofSeq))
    problems |> List.iter (printfn "%s")
    let link e = if byKey.ContainsKey e then $"[{ids[alias[e]]}](../../evidence/{fileName ids byKey alias[e]})" else e
    let list name p = strings name p |> List.map link |> function [] -> "none recorded" | xs -> String.concat ", " xs
    let plain name p =
        match Json.field name p with
        | Some n when (Json.asString n).IsSome -> f name p
        | Some n -> Json.items n |> List.choose Json.asString |> String.concat "; "
        | None -> ""
    let card p =
        [ $"""### {patternId (f "key" p)}: {f "name" p}"""; ""
          f "purpose" p; ""
          "- **Problem:** " + f "problem" p
          "- **Reader:** " + f "audience" p + ". **Genres:** " + plain "genres" p + "."
          "- **Why it should work:** " + f "mechanism" p
          "- **Structure:** " + plain "structure" p
          "- **Fails when:** " + plain "failure_conditions" p
          "- **Maturity:** `" + f "maturity" p + "`. **Evidence:** " + list "evidence" p + ". **Against:** " + list "contradictory_evidence" p + (match f "contradictory_note" p with "" -> "." | n -> ". " + n)
          "- **Measure:** " + plain "outcome_measures" p + ". **Needs:** " + plain "dependencies" p + "."
          "- **Test:** " + plain "validation" p; ""
          "> **Example.** " + (plain "example" p).Replace("\n", "\n> "); ">"
          "> **Counterexample.** " + (plain "counterexample" p).Replace("\n", "\n> "); "" ]
        |> String.concat "\n"
    let preface = Path.Combine(work, "pattern-library-preface.txt") |> read
    let groups =
        [ "Finding something to say", "A"; "Voice and substance", "B"; "Sentences and rhetoric", "C"; "Marketing", "D"; "Manuals and rulebooks", "E"
          "Social posts", "F"; "Reader psychology", "G"; "Editing", "H"; "Learning from experts", "I"; "Density and structure", "J"; "Commercial documents", "L"; "Difficult and cross-cultural messages", "M" ]
    let index =
        "| ID | Pattern | Use it to | Maturity |\n|---|---|---|---|\n"
        + (all |> List.map (fun p -> $"""| {patternId (f "key" p)} | {f "name" p} | {f "purpose" p} | {(f "maturity" p).Split([| ' '; ';' |])[0]} |""") |> String.concat "\n")
    let body = groups |> List.map (fun (title, s) -> $"## {title}\n\n" + (all |> List.filter (fun p -> (f "key" p).StartsWith s) |> List.map card |> String.concat "\n"))
    let resolve = resolveKeys (fun k -> Map.tryFind k alias |> Option.bind (fun o -> Map.tryFind o ids))
    File.WriteAllText(Path.Combine(root, "research/frameworks/writing/WRITING-PATTERN-LIBRARY.md"), preface.TrimEnd() + "\n\n## Index\n\n" + index + "\n\n" + resolve ((String.concat "\n" body).TrimEnd()) + "\n")
    printfn "%d patterns, %d problems" all.Length problems.Length
    problems.Length

let matrix (root: string) =
    let work, _, alias, ids, byKey, _ = context root
    let sources = Directory.GetFiles(Path.Combine(root, ".praxis"), "writing-engineering-*requirements-2026-12-28.md", EnumerationOptions(RecurseSubdirectories = true, AttributesToSkip = FileAttributes.None)) |> Array.sort |> Array.map read |> Array.toList
    let texts = requirementTexts sources
    let rows = readAll (Path.Combine(work, "dispositions"))
    let expected = [ for i in 1..300 -> $"WE-{i:D3}" ]
    let exists (p: string) = let path = Path.Combine(root, Regex.Replace(p, "#.*$", "")) in File.Exists path || Directory.Exists path
    let problems = dispositionProblems exists expected rows @ (expected |> List.filter (texts.ContainsKey >> not) |> List.map (fun l -> $"{l}: no source text"))
    problems |> List.iter (printfn "%s")
    let artifact (a: string) = if byKey.ContainsKey a then ids[alias[a]] elif Regex.IsMatch(a, @"^[A-M]-P\d+$") then patternId a else (if a.Contains '/' then "`" + Path.GetFileName(a.TrimEnd '/') + "`" else a)
    let cell (s: string) = s.Replace("|", "\\|").Replace("\n", " ")
    let line label =
        let mine = rows |> List.filter (fun r -> f "label" r = label)
        let join name = mine |> List.map (f name) |> List.filter ((<>) "") |> List.distinct |> String.concat " "
        let status = mine |> List.map (f "status") |> List.sortBy (fun s -> List.tryFindIndex ((=) s) [ "partially-investigated"; "specified"; "experiment-designed"; "researched" ] |> Option.defaultValue 9) |> List.tryHead |> Option.defaultValue "MISSING"
        let short = texts |> Map.tryFind label |> Option.defaultValue "" |> fun t -> if t.Length > 150 then t.Substring(0, t.LastIndexOf(' ', 150)) + " ..." else t
        let arts = mine |> List.collect (strings "artifacts") |> List.map artifact |> List.distinct |> List.truncate 6 |> String.concat ", "
        status, $"""| {label} | {cell short} | {status} | {cell (join "finding")} | {cell (join "gap")} | {cell (join "next")} | {arts} |"""
    let lines = expected |> List.map line
    let counts = lines |> List.countBy fst |> List.sortByDescending snd |> List.map (fun (s, n) -> $"| {s} | {n} |") |> String.concat "\n"
    let preface = Path.Combine(work, "traceability-preface.txt") |> read
    File.WriteAllText(Path.Combine(work, "REQUIREMENTS-TRACEABILITY-MATRIX.md"),
                      preface.TrimEnd() + "\n\n## Counts\n\n| Status | Labels |\n|---|---|\n" + counts
                      + "\n\n## Matrix\n\n| Label | Requirement (shortened) | Status | What we found or built | Gap | Next | Artifacts |\n|---|---|---|---|---|---|---|\n" + resolveKeys (fun k -> Map.tryFind k alias |> Option.bind (fun o -> Map.tryFind o ids)) (lines |> List.map snd |> String.concat "\n") + "\n")
    printfn "%d labels, %d problems" expected.Length problems.Length
    problems.Length
