---
id: EV-COMM-2026-5705
title: "Wikipedia articles need different edits at different stages"
research_area: writing-engineering
evidence_type: secondary
source_title: "Identifying Semantic Edit Intentions from Revisions in Wikipedia"
source_author: "Diyi Yang; Aaron Halfaker; Robert Kraut; Eduard Hovy"
source_uri: https://doi.org/10.18653/v1/D17-1213
source_date: "2017"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, observational, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:35.941Z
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

Copyediting, elaboration, refactoring and verification went with quality gains; simplification went with declines overall but mattered more as articles matured.

## Exact claim supported or contradicted

Choose the edit by the state of the draft: develop and verify early, simplify and reorganize late.

## Source provenance

observational; 151,452 articles and 1,623,446 revisions, January to June 2015. Read at the source, by section where the source is long.

## Relevant excerpt or data

Regression R2 = 0.225. Classifier for 13 edit intentions had micro-F1 of 0.621.

## Limitations

Correlational; intentions were labeled by an imperfect classifier; encyclopedia articles with many hands.

## Counterevidence

The overall negative sign on simplification warns against cutting thin drafts.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-28. Requirement labels: WE-036, WE-103, WE-200, WE-239.
