---
id: EX-COMM-2026-2A09
title: Do limits survive when there is no room for them?
research_area: writing-engineering
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-71BF]
related_theories: [TH-COMM-2026-0001]
inputs: [research/prototypes/writing-lab-fsharp-v0.1/fixtures/qualifiers.json]
outputs: [experiments/writing-qualifier-survival-02/]
tags: [qualification, compression, follow-up]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:50.348Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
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

Run 2026-12-29. 384 outputs, $1.44. Raw data and summary: `experiments/writing-qualifier-survival-02/`.

| | Plain request | With the rule |
|---|---|---|
| haiku, sentence | 65% adjacent, 32% end section | 97%, 97% |
| haiku, headline | 25%, 6% | 100%, 100% |
| sonnet, sentence | 96%, 94% | 100%, 100% |
| sonnet, headline | 71%, 78% | 100%, 100% |
| opus, sentence | 92%, 90% | 100%, 100% |
| opus, headline | 94%, 94% | 100%, 100% |

Entries are the share of retained findings whose limit was also retained. Across the eight documents the rule raised survival by 29 points [22, 36], sign-flip p = .008. That meets the preregistered threshold, so **the hypothesis is supported under hard compression**.

The cost was small. Outputs with the rule kept fewer findings, about 2.0 against 2.6 in sentences and 1.0 against 1.3 in headlines, and were slightly shorter. The smallest model also tended to break the 25-word limit under the plain request (about 30 words on average) and to obey it with the rule.

Placing the limit beside its claim in the source helped by 9 points [1, 16] under the plain request, p = .078, which misses the threshold. It helped the smallest model most. With the rule, placement made no difference.

**Limits.** The documents are synthetic, with one short limit per finding. Scoring uses fixed patterns, so a limit kept in unusual words counts as lost. Two samples were taken per cell. No reader was asked whether a kept limit was noticed. Most of the average effect comes from the smallest model; for the largest, which already kept about 92 percent, the gain is 6 to 10 points.
