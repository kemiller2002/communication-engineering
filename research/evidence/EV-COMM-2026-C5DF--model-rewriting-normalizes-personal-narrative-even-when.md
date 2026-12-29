---
id: EV-COMM-2026-C5DF
title: "Model rewriting normalizes personal narrative even when asked to keep the voice"
research_area: writing-engineering
evidence_type: secondary
source_title: "Voice Under Revision: Large Language Models and the Normalization of Personal Narrative"
source_author: "Tom van Nuenen"
source_uri: https://arxiv.org/abs/2604.22142
source_date: "2026-04-24"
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
      at: 2026-12-29T06:53:21.425Z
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

Rewrites by three models reduced function words, contractions and first-person pronouns and moved from explicit causal reasoning toward compressed abstraction; voice-preserving prompts reduced but did not reverse the change.

## Exact claim supported or contradicted

"Keep my voice" is a weak control. Compare versions and restore.

## Source provenance

model-evaluation; 300 personal narratives, three models, three prompt conditions, 13 linguistic markers. Read at the source, by section where the source is long.

## Relevant excerpt or data

Voice-preserving prompts reduced effect magnitude by 32% while keeping its direction. Rewrites were harder to match to their sources.

## Limitations

Single-author preprint; no readers or authors judged the results. Read by targeted section, not end to end.

## Counterevidence

Some original narratives may read better after normalization; not tested.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: B-19. Requirement labels: WE-015, WE-018, WE-019.
