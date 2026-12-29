---
id: EV-COMM-2026-91D0
title: "A simpler browser warning changed behavior without achieving understanding"
research_area: writing-engineering
evidence_type: secondary
source_title: "Improving SSL Warnings: Comprehension and Adherence"
source_author: "Adrienne Porter Felt, Alex Ainslie, Robert W. Reeder, et al."
source_uri: https://doi.org/10.1145/2702123.2702442
source_date: "2015-04-18"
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
      at: 2026-12-29T06:52:58.433Z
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

The redesigned SSL warning raised the share of users who stayed safe but did not reach acceptable comprehension; the authors credit visual direction.

## Exact claim supported or contradicted

Compliance and comprehension are different outcomes. A high safe-click rate does not show that the copy informed anyone.

## Source provenance

randomized-experiment; Chrome users in a field experiment plus survey respondents of about 300 per warning. Read at the source, by section where the source is long.

## Relevant excerpt or data

Adherence nearly 30 percentage points higher in the experiment; 37% to 62% in the field after release. Correct on threat source 49.2% versus 35.9% to 39.3% for four existing browser warnings

## Limitations

Bundled redesign of text and visuals; survey question is a thin measure. Authors worked on the product.

## Counterevidence

Text guidance followed by the authors (simple, brief, nontechnical) improved the threat-source item somewhat.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: M-19. Requirement labels: WE-209, WE-218.
