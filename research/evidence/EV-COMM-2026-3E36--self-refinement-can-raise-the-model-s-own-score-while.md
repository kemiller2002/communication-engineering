---
id: EV-COMM-2026-3E36
title: "Self-refinement can raise the model's own score while quality stands still"
research_area: writing-engineering
evidence_type: secondary
source_title: "Pride and Prejudice: LLM Amplifies Self-Bias in Self-Refinement"
source_author: "Wenda Xu; Guanglei Zhu; Xuandong Zhao; Liangming Pan; Lei Li; William Yang Wang"
source_uri: https://doi.org/10.48550/arXiv.2402.11436
source_date: "2024-06-18"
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
      at: 2026-12-29T06:52:23.494Z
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

Six models rated their own output higher than outside evaluation did, and the gap grew with refinement; accurate outside feedback reduced it.

## Exact claim supported or contradicted

Never use the editing model's own approval as the stopping signal.

## Source provenance

model-evaluation; GPT-4, GPT-3.5, Gemini, LLaMA2, Mixtral and DeepSeek on translation, constrained generation and math. Read at the source, by section where the source is long.

## Relevant excerpt or data

Up to ten refinement rounds. Fluency and understandability improved while bias grew and measured translation quality did not keep pace.

## Limitations

No editorial prose; 2024 models; quality measured partly by automatic metrics.

## Counterevidence

Larger models showed less bias.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-22. Requirement labels: WE-199, WE-240.
