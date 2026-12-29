---
id: EX-COMM-2026-205A
title: Is a better idea or a better style worth more to the reader?
research_area: writing-evaluation
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-6B87]
related_theories: []
inputs: [research/prototypes/writing-lab-fsharp-v0.1/fixtures/idea-style-topics.json]
outputs: [experiments/writing-idea-style-01/]
tags: [original-thought, eloquence, factorial]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:50.033Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W3)

## Research question

Given the same evidence, does a point found by a deliberate procedure improve an article more than an edit for eloquence does?

## Design

Twelve topics, each a named reader with five evidence records from this campaign. Two factors are crossed:

- **Point.** *Main:* "state the main point". *Found:* the discovery procedure from the Original Thought Handbook, compressed to five private steps.
- **Finish.** *Copyedit:* correct errors only. *Style:* edit for rhythm, exact verbs, emphasis and one memorable image, keeping every fact.

The article is drafted from the point and the same evidence by an identical prompt, so both factors pass through the same number of calls. Two writers, two samples: 192 finished articles.

## Measures

Blind paired judgment by admitted judges, both orders, ties allowed: which article would this reader be more glad to have read? The contrasts are point within each finish, finish within each point, and the direct race (found point, plain finish) against (main point, styled finish). Points are also judged alone. Unsupported statements per article are counted by an admitted checker.

## Analysis fixed before running

The unit is the topic (n = 12); exact sign-flip test, Holm over the six contrasts. The hypothesis is supported only if the direct race is won by the found point at 0.60 or above with corrected p under 0.05. It is contradicted if the styled article wins at 0.60 or above on the same terms.

## Predictions

The found point wins the points-alone judgment and the direct race. Style adds unsupported statements.

## Limits

EX-COMM-2026-93A4 showed that these judges see reader behavior dimly, so this measures model-judged value. Judges may reward contrarian points; the unsupported count is a partial guard. The topics are about writing and AI, subjects on which these models have strong habits.

## Results

Pending. Recorded after the run.
