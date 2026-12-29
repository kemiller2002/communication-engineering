# Writing lab v0.1

A small F# program that ran this campaign's experiments and builds its evidence records, pattern library and requirements matrix. It is a research tool. It gives no writing a score.

## Build and test

Needs the .NET 10 SDK. Tests use no network and no model.

```sh
dotnet run --project tests                       # unit checks
dotnet build src -c Release
alias lab='dotnet src/bin/Release/net10.0/WritingLab.dll'
```

## Commands

Experiments need the `claude` command-line tool, signed in. Each writes every reply to JSON Lines and a `summary.json`. Replies are cached by a hash of model, system text, prompt and key, so a stopped run resumes, and a finished run repeats its analysis without calling a model.

| Command | What it does | Record |
|---|---|---|
| `headlines CSV OUT` | Judges against real headline clicks | EX-COMM-2026-93A4 |
| `calibrate PACKS OUT` | Planted faults for judges and checkers | EX-COMM-2026-F615 |
| `qualifiers FIXTURE OUT`, `qualifiers-hard FIXTURE OUT` | Do limits survive shortening? | EX-COMM-2026-D032, 2A09 |
| `voice BOOKS OUT` | Authorship signal through repeated edits | EX-COMM-2026-8EF7 |
| `conditions JUDGES CHECKER PACKS CONTEXT INSTRUCTIONS NOTES PATTERNS OUT` | Seven ways to ask | EX-COMM-2026-E267 |
| `idea-style JUDGES CHECKER TOPICS OUT` | Idea against style | EX-COMM-2026-205A |
| `portfolio JUDGES CHECKER PACKS FINALS SEVEN OUT` | Finished samples against ordinary drafts | EX-COMM-2026-0F93 |
| `edit-controls JUDGES CHECKER PACKS CONTEXT INSTRUCTIONS NOTES PATTERNS SEVEN OUT` | Guided, plain and sham edits of the same drafts | EX-COMM-2026-1C52 |
| `citations EVIDENCE OUTFILE` | Does each source exist under the recorded title? | `experiments/writing-citation-check/` |
| `evidence ROOT`, `cites ROOT`, `patterns ROOT`, `matrix ROOT` | Generate canonical records; exit code 1 when a check fails | |

`JUDGES` is a comma-separated list of model names. Two inputs are not stored here: the Upworthy archive (`headlines`) and twelve Project Gutenberg books (`voice`). Their identifiers are in the code and the experiment records.

## Design

Pure modules hold the statistics, scoring, text measures, prompts and renderers. `Model.fs` is the only door to a language model, and it rejects a reply unless the model that answered is the one requested. Missing or unreadable replies are dropped and show up as a smaller n. Presentation order is crossed or fixed by hash, and nothing depends on the clock or on ambient randomness except the timestamps in the raw data.

## Limits

One model provider. Temperature is not controllable through this route. The surface-habit counts are descriptions of a text and must not be used to guess who wrote it.
