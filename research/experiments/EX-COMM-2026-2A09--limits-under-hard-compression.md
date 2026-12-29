---
id: EX-COMM-2026-2A09
title: Do limits survive when there is no room for them?
research_area: writing-engineering
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-71BF]
related_theories: [TH-COMM-2026-0001]
inputs: [research/prototypes/writing-lab-fsharp-v0.1/fixtures/qualifiers.json]
outputs: [experiments/writing-qualifier-survival-02/]
tags: [qualification, compression, follow-up]
---

# Experiment (campaign label EX-W5b)

## Why this follow-up exists

EX-COMM-2026-D032 found almost every limit preserved, with or without the rule. Its sources ran to about 100 words and its targets to 90 and 120, so nothing had to be left out. That test could not show a benefit. This one removes the room. It is a new question, not a rescue of the first result, which stands as a null.

## Design

Same fixture, models, placements, rule and scoring. The targets change to a single sentence of at most 25 words and a headline of at most 12 words.

## Rules fixed before running

The hypothesis is supported if the ledger rule raises limit survival by 10 points or more with sign-flip p under 0.05 across the eight documents, and contradicted if the difference is under 5 points. The number of findings kept is reported beside it, since dropping findings is the intended cost. Outputs that keep no finding are excluded from survival and counted.

## Prediction

Plain survival falls well below 90 percent, most of all in headlines, and the ledger rule raises it.

## Results

Pending. Recorded after the run.
