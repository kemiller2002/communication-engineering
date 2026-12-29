---
id: EX-COMM-2026-F615
title: Do model judges and checkers notice faults we planted?
research_area: writing-evaluation
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [research/analyses/writing-engineering/source-facts/]
outputs: [experiments/writing-planted-faults-01/]
tags: [judge-validity, planted-faults]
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

Pending. Recorded after the run.
