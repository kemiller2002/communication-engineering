---
id: EV-COMM-2026-A8BE
title: "Structure helps retrieval a little, and the reason is content"
research_area: writing-engineering
evidence_type: secondary
source_title: "Does Document Structure Help Dense Retrieval? A Placebo-Controlled Ablation of Four Mechanisms Across Two Corpora"
source_author: "Andrey Kuehlkamp; Priscila Correa Saboia Moreira; Samuel Rund"
source_uri: https://arxiv.org/abs/2610.10170
source_date: "2026-10-07"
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
      at: 2026-12-29T06:53:08.076Z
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

Chunks aligned to document structure with real heading paths beat fixed windows and a placebo of shuffled heading paths; naive two-stage hierarchical retrieval hurt.

## Exact claim supported or contradicted

Informative headings are the clearest device that serves both readers, though the agent-side gain is small.

## Source provenance

model-evaluation; 200 Wikipedia Featured Articles (951 queries) and 1,585 QASPER papers (4,303 questions); preregistered contrasts.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Real headings vs contextualized fixed windows: +0.022 and +0.012 cov-nDCG@10; vs placebo +0.010 and +0.016. Two-stage retrieval: -0.033 and -0.015. Effect sizes dz 0.06 to 0.11.

## Limitations

Abstract only. Retrieval scores, not answer quality or human use.

## Counterevidence

The authors stress that the effects are small.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-24. Requirement labels: WE-138, WE-271, WE-275.
