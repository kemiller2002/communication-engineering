---
id: EX-COMM-2026-D032
title: Do limiting conditions survive when a report is shortened?
research_area: information-density
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-71BF]
related_theories: []
inputs: [research/prototypes/writing-lab-fsharp-v0.1/fixtures/qualifiers.json]
outputs: [experiments/writing-qualifier-survival-01/]
tags: [compression, qualifiers, fidelity, channel-transformation]
---

# Experiment (campaign label EX-W5)

## Research question

When a report becomes a summary or a post, how often does a finding lose the condition that limits it, and which
helps more: writing the condition next to the finding in the source, or telling the model to drop a finding before
it drops a condition?

## Method

Eight synthetic reports hold six findings each, and each finding has one limiting condition with a distinct word or
number. Source placement is *adjacent* (the condition follows its finding) or *end section* (all conditions sit
under Limitations). The instruction is *plain* or *ledger* (the rule above). Targets are a 90-word summary and a
120-word LinkedIn post. Three pinned models, two repetitions, 384 outputs. Fixed text patterns score two things: is
the finding present, and is its condition anywhere in the output. The unit of analysis is the report, with an exact
sign-flip test over eight reports.

## Predictions fixed before running

1. The ledger rule raises survival by at least 15 points.
2. Adjacent placement raises survival under the plain instruction.
3. The ledger rule costs coverage: fewer findings are kept.

## What would count against

A ledger effect under 5 points, or a gain that disappears in the strongest model, would mean the rule is not worth
its cost there. A plain survival rate above 90 percent would mean there is no problem to solve.

## Limits

Patterns can miss a paraphrase, so rates are lower bounds; a sample is read by hand. The reports are synthetic and
unusually dense in conditions.

## Results

Pending. Recorded after the run.
