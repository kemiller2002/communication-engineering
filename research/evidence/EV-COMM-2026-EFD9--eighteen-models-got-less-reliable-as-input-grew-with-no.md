---
id: EV-COMM-2026-EFD9
title: "Eighteen models got less reliable as input grew, with no notable effect of position"
research_area: writing-engineering
evidence_type: secondary
source_title: "Context Rot: How Increasing Input Tokens Impacts LLM Performance"
source_author: "Chroma Research"
source_uri: https://www.trychroma.com/research/context-rot
source_date: "2025-07"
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
      at: 2026-12-29T06:53:41.187Z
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

Performance fell with input length across 18 models, distractors made it worse, and short focused prompts beat full ones, while needle position made no notable difference.

## Exact claim supported or contradicted

Irrelevant text costs an agent accuracy, not only money. Selection matters more than sentence-level terseness.

## Source provenance

model-evaluation; 18 models from four providers; 194,480 calls; 8 input lengths and 11 needle positions.. Read at the source, by section where the source is long.

## Relevant excerpt or data

LongMemEval: 306 prompts averaging about 113k tokens (full) against about 300 tokens (focused); all models scored higher on focused prompts. Shuffled haystacks beat coherent ones across all 18 models.

## Limitations

Vendor technical report read through a page-extraction tool, not peer reviewed. Simple tasks; authors do not separate length from difficulty and do not explain mechanisms.

## Counterevidence

EV-COMM-2026-D4A1 found a strong position effect in 2023 models.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-13. Requirement labels: WE-138, WE-271, WE-274.
