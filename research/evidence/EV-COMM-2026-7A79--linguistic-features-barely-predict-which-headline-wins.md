---
id: EV-COMM-2026-7A79
title: "Linguistic features barely predict which headline wins"
research_area: writing-engineering
evidence_type: secondary
source_title: "Linguistic effects on news headline success: Evidence from thousands of online field experiments (Registered Report)"
source_author: "Kristina Gligorić; George Lifchits; Robert West; Ashton Anderson"
source_uri: https://doi.org/10.1371/journal.pone.0281682
source_date: "2023-03-24"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, randomized-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:50.730Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Evidence Record

## Evidence summary

In a registered report on Upworthy A/B tests, a model using linguistic features picked the significantly better headline 54.42% of the time, and under 60% even for the pairs with the largest click differences.

## Exact claim supported or contradicted

Surface word choice has real average effects on clicks and almost no value for picking the winner of a specific pair.

## Source provenance

randomized-experiment; Upworthy.com visitors, 2013 to 2015; 24,333 confirmatory headline pairs. Read at the source, by section where the source is long.

## Relevant excerpt or data

Accuracy 54.42% (odds ratio 1.19); peak 58.3%. Pseudo R-squared 0.0097. Negative emotion 0.18, first-person singular 0.24, first-person plural -0.15, length 0.07, indefinite article 0.12. No support for positive emotion, readability, definite article or second person. Seven of eleven linguistic hypotheses supported.

## Limitations

Randomization was over whole headlines, not single features, so feature coefficients are regression estimates. Clicks only. One entertainment and social-issues publisher. Paper opened in full; the relevant sections were read, not every page.

## Counterevidence

A few feature effects were significant and in the predicted direction.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: D-01. Requirement labels: WE-043, WE-044, WE-054.
