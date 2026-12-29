---
id: EV-COMM-2026-D576
title: "Models asked only to fix grammar still changed meaning"
research_area: writing-engineering
evidence_type: secondary
source_title: "How LLMs Distort Our Written Language"
source_author: "Marwa Abdulhai; Isadora White; Yanming Wan; Ibrahim Qureshi; Joel Z. Leibo; Max Kleiman-Weiner; Natasha Jaques"
source_uri: https://arxiv.org/pdf/2603.18161
source_date: "2026-03"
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
      at: 2026-12-29T06:53:28.133Z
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

Given essays written before chat models existed, three production models shifted meaning more than human revisers did and in a common direction, even under minimal-edit and grammar-only instructions.

## Exact claim supported or contradicted

A grammar request is not a safe scope limit. Compare the output against the original every time.

## Source provenance

model-evaluation; 86 argumentative essays by university students, 2021, with human feedback and human revisions; gpt-5-mini, gemini-2.5-flash, claude-haiku. Read at the source, by section where the source is long.

## Relevant excerpt or data

Under minimal-edit prompts, pronouns fell 31 to 56% and adjectives rose 40 to 87%; humans typically moved each part of speech by under 5%. In general revision with human feedback, lexical divergence for claude-haiku, the least disruptive model on meaning, averaged 0.476 against a human band of about 0.2 to 0.3.

## Limitations

Preprint. Meaning shift is measured by embeddings and lexical statistics, not by asking authors whether their meaning changed. One essay topic. Smaller model tiers, single-pass prompts.

## Counterevidence

Shift size varied by model, smallest for claude-haiku, so the problem depends on the model and may fall.

## Reproduction or verification notes

Identity check: page-reachable. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-12. Requirement labels: WE-036, WE-100, WE-101, WE-199.
