---
id: EX-COMM-2026-E267
title: Seven ways to ask for the same piece of writing
research_area: writing-evaluation
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-0700]
related_theories: [TH-COMM-2026-0001]
inputs: [research/analyses/writing-engineering/source-facts/, agent-context/, research/frameworks/writing/agent-instructions/, research/prototypes/writing-lab-fsharp-v0.1/fixtures/author-notes.json, research/analyses/writing-engineering/patterns/]
outputs: [experiments/writing-seven-conditions-01/]
tags: [comparison, held-out, guidance]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:51.807Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W2)

## Research question

Does Communication Engineering guidance, or any of five alternatives, produce writing that serves the intended reader better than an ordinary, competent request with the same facts?

## Conditions

Every condition receives the same brief, reader, facts, limits and prohibitions.

| Label | What is added |
|---|---|
| A | Nothing: an ordinary request |
| B | A paragraph asking for high quality in the usual words |
| C | The repository's current Communication Engineering context (five files, about 4,900 words) |
| D | The new instructions distilled from this campaign (`agent-instructions/WRITE.md`, about 500 words) |
| E | The draft from A, then a separate editing pass (`agent-instructions/EDIT.md`) by the same model |
| F | A supplied point and voice note, with no writing guidance |
| G | One to three patterns that the writing agent chooses from the pattern index |

## Materials

Twelve fact packs, frozen before any condition was written. Six (FP-07 to FP-12) are held out. The instructions for D and E were written from the evidence records, before any output of this experiment existed. The author's exposure is disclosed: the lead agent wrote the notes for F from all twelve packs, and so had read them when the last wording change was made to `WRITE.md` (a main-clause rule taken from C-08). Three research agents also saw some held-out packs while writing pattern files; each reported not using them. "Held out" here therefore means not tuned on, not unseen.

Two writers (`claude-sonnet-5-6`, `claude-opus-5-6`), two samples per cell: 336 pieces. Every call pins its model, and a reply from any other model is discarded.

## Measures

1. **Primary.** Blind judgment of which piece serves the named reader better, in both orders, ties allowed, by every judge admitted under EX-COMM-2026-F615. Compared with A; also D against C.
2. **Faithfulness.** Distorted facts, unsupported assertions and omitted limits per piece, from an admitted checker.
3. **Description.** Length, cost of the final call, countable surface habits, and four-word overlap between pieces on different subjects.

## Analysis fixed before running

The unit is the pack (n = 12). Scores are averaged within a pack, then bootstrapped and tested by exact sign flip. Seven comparisons are corrected by Holm. Held-out and development packs, writers and judges are reported separately whatever they show.

- **Improvement:** win rate at 0.60 or above, corrected p under 0.05, and no more pieces with a fact problem than A by over 10 percentage points.
- **No useful difference:** the interval lies inside 0.40 to 0.60.
- **Harm:** win rate at 0.40 or below with corrected p under 0.05, or the fact-problem rule broken.
- **Inconclusive:** anything else.

If the winner is longer on average by more than 15 percent and the judges failed the padding test, the result is marked "confounded with length".

## Predictions

F will gain most, because a point is what a model lacks. D will beat C. B will not differ from A. E will gain little. C will lose or tie, because five files on analysis crowd a writing task.

## Limits

All writers and judges come from one provider and may share taste. The judges' preferences are not human outcomes. F's notes were written by an AI standing in for an author.

## Results

Pending. Recorded after the run.
