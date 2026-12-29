---
id: EV-COMM-2026-6F1E
title: "Instruction tuning pushes models toward a dense noun-heavy grammar"
research_area: writing-engineering
evidence_type: secondary
source_title: "Do LLMs write like humans? Variation in grammatical and rhetorical styles"
source_author: "Alex Reinhart; Ben Markey; Michael Laudenbach; and others"
source_uri: https://doi.org/10.1073/pnas.2422455122
source_date: "2025-02-18"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:46.455Z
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

Instruction-tuned models use present participial clauses, nominalizations and phrasal coordination far more than matched human text, while base models stay closer to human rates.

## Exact claim supported or contradicted

The drift is grammatical as well as lexical, so deleting listed words leaves most of it in place.

## Source provenance

model-evaluation; Parallel human and model corpora across genres; GPT-4o and Llama 3 variants. Read at the source, by section where the source is long.

## Relevant excerpt or data

GPT-4o present participial clauses 5.3 times the human rate, "that" clauses as subject 2.6, nominalizations 2.1, phrasal coordination 1.9. "Tapestry" appeared in 23% of GPT-4o outputs.

## Limitations

Prevalence only; no reader outcome; models from 2024. Read by targeted section, not end to end.

## Counterevidence

None on prevalence; harm is untested here.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: B-13. Requirement labels: WE-013, WE-014, WE-015, WE-020.
