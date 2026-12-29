---
id: EV-COMM-2026-AC5E
title: "Copy editors' slop judgments track relevance, density and tone about equally"
research_area: writing-engineering
evidence_type: secondary
source_title: "Measuring AI 'Slop' in Text"
source_author: "Chantal Shaib; Tuhin Chakrabarty; Diego Garcia-Olano; Byron C. Wallace"
source_uri: https://arxiv.org/abs/2509.19163
source_date: "2026-10-16"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, observational, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:10.329Z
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

Professional copy editors' binary judgments that a text was slop were best predicted by relevance, density and tone problems, and agreement among them was modest.

## Exact claim supported or contradicted

Supports content failure as a leading component of perceived slop and also shows that tone sits beside it.

## Source provenance

observational; Three professional copy editors annotating news articles and question-answer passages. Read at the source, by section where the source is long.

## Relevant excerpt or data

Strongest predictors: relevance (beta 0.06), density (0.05), tone (0.05). Krippendorff alpha 0.37 to 0.44 by theme. 35% of data labeled slop. For question answering, factuality and structure were strongest.

## Limitations

Three annotators; coefficients are close together; correlational. Read by targeted section, not end to end.

## Counterevidence

EV-COMM-2026-5BDB weights sentence-level problems more heavily.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: B-09. Requirement labels: WE-013, WE-014, WE-016, WE-021.
