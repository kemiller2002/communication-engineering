---
id: EV-COMM-2026-F881
title: "Missing requirements make model output fragile, and listing every requirement is not a dependable cure"
research_area: writing-engineering
evidence_type: secondary
source_title: "What Prompts Don't Say: Understanding and Managing Underspecification in LLM Prompts"
source_author: "Chenyang Yang; Yike Shi; Qianou Ma; Michael Xieyang Liu; Christian Kästner; Tongshuang Wu"
source_uri: https://doi.org/10.48550/arXiv.2505.13360
source_date: "2025-05-19"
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
      at: 2026-12-29T06:53:46.389Z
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

Underspecified prompts regress more often across model or prompt changes, while specifying everything does not consistently help.

## Exact claim supported or contradicted

Earlier published work already covers the general idea behind Candidate C in the handbook, and warns against turning it into longer prompts.

## Source provenance

model-evaluation; LLM prompts with stated and unstated requirements. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Models inferred unspecified requirements 41.1% of the time; underspecified prompts were twice as likely to regress; requirements-aware optimization improved performance 4.8% on average over baselines.

## Limitations

Abstract only (version 3). Application prompts, not writing briefs; no human readers.

## Counterevidence

Clarifying is not the same as adding every requirement; the study limits the second.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: A-29. Requirement labels: WE-164, WE-168.
