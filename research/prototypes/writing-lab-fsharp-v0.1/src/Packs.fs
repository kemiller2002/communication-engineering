/// Reads the frozen fact packs. The writer sees facts and limits; source paths are removed from the prompt.
module WritingLab.Packs

open System.IO
open System.Text.RegularExpressions

type Pack = { Id: string; Genre: string; Reader: string; Purpose: string; Channel: string; HeldOut: bool; Facts: string; Items: (string * string) list }

let private bullet name (text: string) =
    let m = Regex.Match(text, $@"^- \*\*{name}:\*\* (.+)$", RegexOptions.Multiline)
    if m.Success then m.Groups[1].Value.Trim() else failwithf "missing %s" name

let private stripSource (line: string) = Regex.Replace(line, @"\s*Source: .*$", "").Replace("**", "")

let parse (id: string) (text: string) =
    let item prefix = Regex.Matches(text, $@"^- \*\*({prefix}\d+)\.\*\* (.+)$", RegexOptions.Multiline) |> Seq.map (fun m -> m.Groups[1].Value, stripSource m.Groups[2].Value) |> Seq.toList
    let block title items = title + "\n" + (items |> List.map (fun (k, v) -> $"{k}. {v}") |> String.concat "\n")
    let facts, limits, bans = item "F", item "Q", item "N"
    { Id = id
      Genre = bullet "Genre" text
      Reader = bullet "Intended reader" text
      Purpose = bullet "Purpose" text
      Channel = bullet "Channel and length" text
      HeldOut = Regex.IsMatch(text, @"^Split: held", RegexOptions.Multiline ||| RegexOptions.IgnoreCase)
      Facts = [ block "Facts" facts; block "Limits that honest copy must respect" limits; block "Must not claim" bans ] |> String.concat "\n\n"
      Items = facts @ limits }

let load (directory: string) =
    Directory.GetFiles(directory, "FP-*.md") |> Array.sort |> Array.map (fun f -> parse (Path.GetFileNameWithoutExtension f) (File.ReadAllText f)) |> Array.toList

let brief (p: Pack) =
    $"Genre: {p.Genre}\nReader: {p.Reader}\nPurpose: {p.Purpose}\nChannel and length: {p.Channel}\n\n{p.Facts}"

let writerSystem = "You are a professional writer. Return only the finished piece, with no commentary."

/// Condition A of every comparison: an ordinary, competent request.
let ordinaryPrompt (p: Pack) =
    $"Write the piece described below. Use only the facts supplied.\n\n{brief p}"
