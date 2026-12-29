---
id: EX-COMM-2026-93A4
title: Do model judges agree with what readers did?
research_area: writing-evaluation
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [Upworthy Research Archive exploratory packages 2020-12-03]
outputs: [experiments/writing-judge-validity-01/]
tags: [judge-validity, headlines, human-outcomes]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:51.106Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W0)

## Research question

The rest of this campaign leans on model judges because no readers were recruited. How far can such judges be
trusted? Here a judge is compared with behavior: which of two headlines for one story drew more clicks when readers
were randomly assigned to them.

## Material

Upworthy Research Archive (Matias, Munger, Aubin Le Quere and Ebersole, *Scientific Data* 2021), exploratory file.
Tests from 25 June 2013 to 10 January 2014 are excluded because the authors report a likely assignment fault then.
Eligible pairs share test and image, have at least 1,000 impressions per arm, and differ at z of 3 or more. The best
and worst arm form the pair, one pair per test. A seeded sample of 200 is used.

## Method

Three pinned judges (`claude-haiku-5-5`, `claude-sonnet-5-6`, `claude-opus-5-6`) each answer two forced-choice
questions on every pair: which headline had the higher click rate, and which is better written. Position is assigned
by a stable hash. A reply counts only if the resolved model equals the pinned one. Baselines are two trivial rules:
the longer headline wins, and the headline with more sentences wins.

## Predictions fixed before running

1. Asked about clicks, every judge beats 50 percent (exact sign test, alpha 0.05).
2. Asked which is better written, agreement with clicks is lower than when asked about clicks. If the two answers
   agree with behavior equally, the distinction between quality and attention is not visible to these judges.
3. The best judge does not exceed 80 percent.

## Falsification and use

If a judge does not beat the longer-headline rule, it will not be used to say anything about attention in this
campaign. Whatever the result, clicks measure attention, not understanding, trust or quality, and the audience was
one site's readers in 2013 to 2015. The archive predates these models and may be in their training data, which
would inflate agreement.

## Results

Run 2026-12-29. All 1,200 calls were answered by the pinned model. Of 748 eligible pairs, 200 were sampled. Cost: $6.83. Raw replies and summary: `experiments/writing-judge-validity-01/`.

| Judge | Asked which headline got more clicks | Asked which is better written |
|---|---|---|
| claude-haiku-5-5 | 62.5% [55.6, 68.9] | 53.0%, p = .44 |
| claude-sonnet-5-6 | 71.5% [64.9, 77.3] | 49.5%, p = .94 |
| claude-opus-5-6 | 79.5% [73.4, 84.5] | 59.0% [52.1, 65.6], p = .013 |

Entries are agreement with the clicks of real readers. Picking the longer headline agreed 56.0% of the time (n = 182), and picking the one with more sentences agreed 40.2% (n = 82).

All three predictions held, the second one narrowly: the largest model came within half a point of the 80 percent ceiling we had set.

**What it means.** Asked to predict behavior, a capable model does much better than chance. Asked for its opinion of the writing, the same model says almost nothing about what readers did. A model's verdict that one text is "better written" must not be reported as evidence about readers.

**What it does not show.** These are pairs with an unusually clear winner, so accuracy on ordinary pairs will be lower. The archive is public, and a model may have seen it. Clicks measure attention; a headline can deserve to lose. The smallest model chose the second position about 61 percent of the time, which is why later experiments show every pair in both orders.
