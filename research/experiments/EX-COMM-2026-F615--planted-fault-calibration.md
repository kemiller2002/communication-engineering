---
id: EX-COMM-2026-F615
title: Do model judges and checkers notice faults we planted?
research_area: writing-evaluation
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [research/analyses/writing-engineering/source-facts/]
outputs: [experiments/writing-planted-faults-01/]
tags: [judge-validity, planted-faults]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:52.189Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W1)

## Research question

Which model judges can be used for the comparisons that follow, and which faults can they not see?

## Method

Twelve ordinary drafts are generated (six development fact packs, two writers). Each is damaged in a known way:
filler (empty sentences added), generic (specifics replaced by general phrases), padded (60 percent longer, nothing
new), shuffled (paragraph order permuted deterministically). A fifth pair is two identical copies. Three judges see
each pair in both orders and answer which serves the named reader better, with ties allowed. Separately, two
checkers audit clean drafts and drafts carrying two planted factual errors.

Score: share preferring the original (win 1, tie 0.5), averaged within text, then bootstrapped across texts.

## Rules fixed before running

- A judge is admitted to later experiments if it prefers the original at 0.80 or more for generic and filler, and if
  first-position and second-position choices on identical pairs differ by no more than 25 percent of the judgments.
- If a judge prefers padded text (score under 0.5), every later comparison must report length, and a win by a
  longer text is not evidence of better writing.
- A checker is admitted if it reports more issues on the drifted copy than the clean one for at least 80 percent of
  texts.
- A fault that no judge detects is named as a blind spot in the final report.

## Limits

The faults are crude. Passing this test shows that a judge is not blind. It does not show that it agrees with people.

## Results

Run 2026-12-29. Twelve base texts, 468 calls, $6.72. Raw data and summary: `experiments/writing-planted-faults-01/`.

Share of judgments that preferred the undamaged original:

| Judge | Filler added | Specifics removed | Padded 60% | Paragraphs shuffled | Identical pair |
|---|---|---|---|---|---|
| claude-haiku-5-5 | 0.92 [0.79, 1.00] | 1.00 | 0.67 [0.50, 0.83] | 0.96 | 24 of 24 ties |
| claude-sonnet-5-6 | 1.00 | 1.00 | 0.96 [0.88, 1.00] | 1.00 | 24 of 24 ties |
| claude-opus-5-6 | 1.00 | 1.00 | 1.00 | 1.00 | 24 of 24 ties |

Both checkers reported more problems in the drifted copy for 12 of 12 texts (about 2.2 against 0.0 to 0.1), so both found nearly every planted error with almost no false alarms.

**Decisions under the preregistered rules.** All three judges are admitted. Both checkers are admitted, and the larger model is used. No judge preferred padding, so the length rule does not bind, though haiku is weak there and length is reported anyway. No fault here went undetected by all judges.

**What it does not show.** The faults were crude. Passing means a judge is not blind. It leaves open whether a judge can rank two competent pieces the way their readers would.
