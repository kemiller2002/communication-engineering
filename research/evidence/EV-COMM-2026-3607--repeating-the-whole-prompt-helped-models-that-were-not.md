---
id: EV-COMM-2026-3607
title: "Repeating the whole prompt helped models that were not reasoning"
research_area: writing-engineering
evidence_type: secondary
source_title: "Prompt Repetition Improves Non-Reasoning LLMs"
source_author: "Yaniv Leviathan; Matan Kalman; Yossi Matias"
source_uri: https://arxiv.org/abs/2512.14982
source_date: "2025-12-17"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, abstract]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:18.937Z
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

Repeating the input prompt improved performance for Gemini, GPT, Claude and Deepseek models when reasoning was off, without more generated tokens or latency.

## Exact claim supported or contradicted

Repetition can help a model for a reason unrelated to human memory. It belongs in the prompt at delivery time, not in the stored document.

## Source provenance

model-evaluation; Popular models from four families, reasoning disabled.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Direction only in the abstract; no numbers seen there.

## Limitations

Abstract only. Restricted by its own title to non-reasoning use; most coding agents reason.

## Counterevidence

EV-COMM-2026-E005 found no statistically significant effect of repeating the question.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-17. Requirement labels: WE-267, WE-271.
