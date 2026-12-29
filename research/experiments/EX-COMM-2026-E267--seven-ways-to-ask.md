---
id: EX-COMM-2026-E267
title: Seven ways to ask for the same piece of writing
research_area: writing-evaluation
status: completed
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

Twelve fact packs, frozen before any condition was written. Six (FP-07 to FP-12) are held out. The instructions for D and E were written from the evidence records, before any output of this experiment existed. The author's exposure is disclosed: the lead agent wrote the notes for F from all twelve packs, and so had read them when the last wording change was made to `WRITE.md` (a main-clause rule taken from EV-COMM-2026-6B27). Three research agents also saw some held-out packs while writing pattern files; each reported not using them. "Held out" here therefore means not tuned on, not unseen.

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

One condition clearly improved on an ordinary request, one comparison between guides favored the new one, and one condition broke the fact-problem rule on weak grounds. The rest are inconclusive. Win rates are against A except in the last row.

| Condition | Win rate | 95% interval | Holm p | Held-out packs | By judge (small / middle / large) | Verdict |
|---|---|---|---|---|---|---|
| B, quality advice | 56.8% | 47.9 to 64.1 | 0.314 | 50.0% | 51.0 / 57.8 / 61.5 | Inconclusive |
| C, current context | 56.6% | 48.3 to 64.6 | 0.314 | 47.9% | 50.0 / 59.4 / 60.4 | Inconclusive |
| D, new instructions | 62.2% | 54.5 to 69.4 | 0.088 | 53.5% | 51.0 / 64.6 / 70.8 | Inconclusive |
| E, separate edit | 74.0% | 66.1 to 81.2 | 0.007 | 71.2% | 63.5 / 75.0 / 83.3 | **Improvement** |
| F, supplied point and voice | 39.2% | 30.9 to 47.6 | 0.178 | 41.7% | 47.9 / 34.4 / 35.4 | **Harm**, by the fact-problem rule |
| G, chosen patterns | 58.9% | 50.5 to 67.4 | 0.243 | 56.9% | 52.1 / 65.1 / 59.4 | Inconclusive |
| D against C | 61.8% | 56.2 to 67.4 | 0.023 | 60.4% | 51.0 / 61.5 / 72.9 | **Improvement** |

| Condition | Mean words | Pieces with a fact problem | Cost of the final call |
|---|---|---|---|
| A | 395 | 3 of 48 | 1.9 cents |
| B | 410 | 4 of 48 | 2.4 cents |
| C | 403 | 5 of 48 | 6.2 cents |
| D | 408 | 5 of 48 | 2.7 cents |
| E | 405 | 3 of 48 | 4.6 cents, plus 1.9 for the first draft |
| F | 403 | 9 of 48 | 2.4 cents |
| G | 407 | 1 of 48 | 3.1 cents |

336 pieces, 2,016 judgments, 336 fact checks, $47.88. No reply came from a model other than the one requested.

- **Editing won.** The edited drafts won 74 percent of judgments, on held-out packs too, while changing about 5 percent of the words. That is a large preference for a small change, so a follow-up tested rival explanations. It found that a plain "Improve the draft below" beats this guided edit 64 to 36 (EX-COMM-2026-1C52). The second pass earns the credit, not the guidance.
- **The new instructions did not pass.** D won 62 percent, but its corrected p is above .05, and on the held-out packs it won 53 percent. The gain came mostly from the packs its author had worked with. This is what overfitting looks like, though chance could also produce it.
- **D beat the current context.** The 500-word instructions beat the 4,900-word context, on held-out packs as well, at less than half the cost per call.
- **The supplied point and voice did not help, and may have hurt.** F won 39 percent (corrected p = .18) and had the most pieces with a fact problem, 9 of 48 against 3. Reading the nine flags explains part of this: at least six repeat ideas that were in the author's note and not in the fact sheet, so the checker counted the author's own point as unsupported. Without those six, F would have three, the same as A, and would not break the rule. The preregistered verdict stands as written, but it rests on a flaw in the check. The note was written by an AI standing in for an author.
- **One judge barely judged.** `claude-haiku-5-5` chose the second piece in 636 of 672 judgments. The crossed order cancels the bias but pulls every rate toward 50 percent. The other two judges also leaned toward the second piece (426 and 410 of 672). The planted-fault test had admitted it, so that test is too easy to screen judges for close comparisons.

**Against the predictions.** Wrong on the two that mattered: F was expected to gain most and lost, and E was expected to gain little and gained most. Right on D beating C, and B not clearly differing from A. C did not lose.
