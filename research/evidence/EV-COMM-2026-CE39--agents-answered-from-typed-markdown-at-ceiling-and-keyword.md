---
id: EV-COMM-2026-CE39
title: "Agents answered from typed Markdown at ceiling, and keyword excerpts failed on relational questions"
research_area: writing-engineering
evidence_type: primary
source_title: "Executive report, EKS-RESEARCH-2026-001"
source_author: "Echelon Knowledge Store"
source_uri: https://github.com/kemiller2002/echelon-knowledge-store/blob/8305b8b6f50539f413284f3e97c0298a5b1fcf2a/research/2026-knowledge-representation/strategy/executive-report.md
source_date: "2026-11-16"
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
      at: 2026-12-29T06:53:25.239Z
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

Agents given Echelon Markdown with typed front matter scored near ceiling; removing the metadata cost about 25 points; keyword-retrieved excerpts scored about half.

## Exact claim supported or contradicted

The representation question is mostly settled for agents in this corpus: keep Markdown, type the relations, and derive the rest.

## Source provenance

model-evaluation; Trial 1: 144 scored answers, Claude Sonnet and Haiku tiers. Trial 2: 54 answers, Sonnet, 12 held-out questions.. Read at the source, by section where the source is long.

## Relevant excerpt or data

Trial 1: metadata present 0.98 to 1.00, stripped 0.72 to 0.76. Trial 2: Markdown 0.99, BM25 excerpts 0.47, registries 0.99, compiled 0.92 as run and 1.00 after one fix. Compiled time 15 s vs 31 s. Syntax moved total tokens by at most 13%.

## Limitations

Internal, not peer reviewed. One model family, short question answering, questions worded in terms of the typed fields. No human readers.

## Counterevidence

None of it bears on whether people understand the same files.

## Reproduction or verification notes

Identity check: http-403. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-25. Requirement labels: WE-138, WE-271, WE-272, WE-274.
