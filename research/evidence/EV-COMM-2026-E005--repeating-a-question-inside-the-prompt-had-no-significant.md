---
id: EV-COMM-2026-E005
title: "Repeating a question inside the prompt had no significant effect overall"
research_area: writing-engineering
evidence_type: secondary
source_title: "Asking Again and Again: Exploring LLM Robustness to Repeated Questions"
source_author: "Sagi Shaier; Mario Sanz-Guerrero; Katharina von der Wense"
source_uri: https://arxiv.org/abs/2412.07923
source_date: "2024-12-10"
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
      at: 2026-12-29T06:53:32.723Z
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

Repeating the question one, three or five times raised accuracy by up to 6% in places but was not statistically significant across models, settings and datasets.

## Exact claim supported or contradicted

There is no settled case for repeating content to an agent.

## Source provenance

model-evaluation; Five models on three reading comprehension datasets.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Up to 6% increase in some cells; not significant overall.

## Limitations

Abstract only; repeats the question, not the document.

## Counterevidence

EV-COMM-2026-3607 reports gains from repeating the full prompt.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-18. Requirement labels: WE-267, WE-271.
