---
id: EV-COMM-2026-EC8B
title: "Self-critique loops help most in the first rounds, on tasks with clear targets"
research_area: writing-engineering
evidence_type: secondary
source_title: "Self-Refine: Iterative Refinement with Self-Feedback"
source_author: "Aman Madaan and 15 co-authors"
source_uri: https://doi.org/10.48550/arXiv.2303.17651
source_date: "2023-03-30"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:39.573Z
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

A model that critiqued and refined its own output was preferred over one-shot output across seven tasks, with shrinking gains per round.

## Exact claim supported or contradicted

One or two model critique rounds against a named target are reasonable. Unlimited rounds are not supported.

## Source provenance

model-evaluation; Seven tasks including dialogue, sentiment reversal and acronym generation; GPT-3.5, ChatGPT and GPT-4. Read at the source, by section where the source is long.

## Relevant excerpt or data

About 20% absolute average improvement; at most four rounds. Constrained generation rose from 29.0 to 49.7 and sentiment reversal from 33.9 to 36.8 over three rounds. Quality could vary from round to round when feedback had several aspects.

## Limitations

Short outputs and older models; no essay or report editing. Specific feedback did much of the work.

## Counterevidence

EV-COMM-2026-1D1F and EV-COMM-2026-3E36 show the loop failing without outside information.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-20. Requirement labels: WE-036, WE-098, WE-199.
