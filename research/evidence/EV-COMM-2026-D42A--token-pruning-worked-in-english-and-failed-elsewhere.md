---
id: EV-COMM-2026-D42A
title: "Token pruning worked in English and failed elsewhere without warning"
research_area: writing-engineering
evidence_type: secondary
source_title: "Lost in Compression: A Controlled Cross-Lingual Audit of Extractive Prompt Compressors"
source_author: "Mantas Lukauskas"
source_uri: https://arxiv.org/abs/2608.26175
source_date: "2026-07-27"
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
      at: 2026-12-29T06:53:27.183Z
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

Learned prompt compressors trained with English supervision kept much less usable context in other languages at the same rate, and in a harder long-context setting could do no better than giving no context.

## Exact claim supported or contradicted

Even in the best case, keeping a third of the tokens cost about 40% of the context's value. Token pruning is not a substitute for choosing what to include.

## Source provenance

model-evaluation; Four learned compressors, four deterministic baselines, ten languages, eleven target models, over 250,000 calls.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

At a 0.33 keep rate English retained 57 to 62% of normalized context utilization, Lithuanian 10 to 24%, Chinese essentially none. One retrained compressor emptied 92% of Chinese contexts at its aggressive threshold without warning.

## Limitations

Abstract only; single author preprint.

## Counterevidence

EV-COMM-2026-254D reports up to 20x compression with little performance loss on four datasets.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-15. Requirement labels: WE-268, WE-274.
