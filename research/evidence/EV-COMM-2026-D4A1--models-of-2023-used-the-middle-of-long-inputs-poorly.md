---
id: EV-COMM-2026-D4A1
title: "Models of 2023 used the middle of long inputs poorly"
research_area: writing-engineering
evidence_type: secondary
source_title: "Lost in the Middle: How Language Models Use Long Contexts"
source_author: "Nelson F. Liu; Kevin Lin; John Hewitt; Ashwin Paranjape; Michele Bevilacqua; Fabio Petroni; Percy Liang"
source_uri: https://arxiv.org/abs/2307.03172
source_date: "2023-07-06"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, abstract]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:27.498Z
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

On multi-document question answering and key-value retrieval, performance was often highest when relevant information was at the beginning or end of the input and degraded in the middle.

## Exact claim supported or contradicted

Do not build a caveat-placement rule for agents on this result alone.

## Source provenance

model-evaluation; Language models available in mid-2023, two tasks.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Qualitative statement in the abstract; no numbers seen.

## Limitations

Abstract only; old models.

## Counterevidence

EV-COMM-2026-EFD9 found no notable variation across 11 positions in 18 later models.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-14. Requirement labels: WE-271, WE-274.
