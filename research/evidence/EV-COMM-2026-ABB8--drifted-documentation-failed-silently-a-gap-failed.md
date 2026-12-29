---
id: EV-COMM-2026-ABB8
title: "Drifted documentation failed silently; a gap failed expensively"
research_area: writing-engineering
evidence_type: secondary
source_title: "Docs defect experiment"
source_author: "GitBook"
source_uri: https://www.gitbook.com/research/docs-defect-experiment
source_date: "2026-10"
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
      at: 2026-12-29T06:53:09.343Z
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

When documentation disagreed with the API, both agents followed the documentation and reported success; when a step was missing, both failed after costly probing.

## Exact claim supported or contradicted

For an agent, a stale statement is worse than an absent one, and an absent one should be declared. Every restated fact is a place to drift.

## Source provenance

model-evaluation; 84 runs: two agents, seven documentation versions of one fictional API, six runs per cell.. Read at the source, by section where the source is long.

## Relevant excerpt or data

Drift: 15/16 in all 12 runs, all reporting success. Content gap: all 12 runs failed, median cost 4.8x and 1.8x control. Terminology mismatch and broken link: 16/16 in every run. The vendor's documentation assistant told all 24 gap and combined runs that nothing was missing.

## Limitations

Read through a page-extraction tool. Vendor study, one deliberately unhelpful fictional API, no human arm, not peer reviewed.

## Counterevidence

Naming inconsistencies that writers worry about cost these agents little.

## Reproduction or verification notes

Identity check: page-reachable. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-23. Requirement labels: WE-267, WE-271, WE-275.
