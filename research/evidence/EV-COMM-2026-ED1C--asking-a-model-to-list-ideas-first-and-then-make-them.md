---
id: EV-COMM-2026-ED1C
title: "Asking a model to list ideas first and then make them different raised variety"
research_area: writing-engineering
evidence_type: secondary
source_title: "Prompting Diverse Ideas: Increasing AI Idea Variance"
source_author: "Lennart Meincke; Ethan Mollick; Christian Terwiesch"
source_uri: https://doi.org/10.2139/ssrn.4708466
source_date: "2024-01-27"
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
      at: 2026-12-29T06:53:40.213Z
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

A staged prompt gave the most varied idea pool of 35 tried; creativity advice pasted into the prompt did not help.

## Exact claim supported or contradicted

Separate the listing step from the differentiating step.

## Source provenance

model-evaluation; GPT-4 generating product ideas for college students; 35 prompts. Read at the source, by section where the source is long.

## Relevant excerpt or data

Mean cosine similarity: student groups 0.243, staged prompt 0.255, base prompt 0.377, Harvard Business Review advice 0.387, Stanford design-thinking article 0.392.

## Limitations

Similarity is not quality. One task, one model family. Selected sections read.

## Counterevidence

EV-PME-L-2026-0020 found prompt changes insufficient for essays.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: A-28. Requirement labels: WE-162, WE-170.
