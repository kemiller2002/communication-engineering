---
id: EV-COMM-2026-5BA6
title: "Repeated model passes shed facts and hedges"
research_area: writing-engineering
evidence_type: secondary
source_title: "The Broken Telephone Changes Tone: Examining Nuanced Linguistic Cues in LLM Chains-of-Translation"
source_author: "Quang Minh Nguyen; Maida Aizaz; Braahmi Padmakumar"
source_uri: https://doi.org/10.18653/v1/2026.mellm-1.29
source_date: "2026"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:37.401Z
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

After twelve rounds of translation and back-translation, a little over half of the source facts were still supported, and hedges declined in most runs while words of attribution rose in all.

## Exact claim supported or contradicted

Edit from the source or the author's version, not from the last model output. Count hedges before and after.

## Source provenance

model-evaluation; 600 BBC News articles across 17 configurations. Read at the source, by section where the source is long.

## Relevant excerpt or data

57% of source facts supported at round 12; hedges fell in 13 of 17 runs; evidential markers rose in 17 of 17. Outputs were 1 to 57% shorter.

## Limitations

Translation, not editing, so the size of the loss does not transfer. Support was judged by a model.

## Counterevidence

Text length did not shrink in earlier iterated-generation work that the paper cites.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-23. Requirement labels: WE-101, WE-199, WE-235.
