---
id: EV-COMM-2026-1F02
title: "AGENTS.md was associated with faster runs at similar completion"
research_area: writing-engineering
evidence_type: secondary
source_title: "On the Impact of AGENTS.md Files on the Efficiency of AI Coding Agents"
source_author: "Jai Lal Lulla; Seyedmoein Mohsenimofidi; Matthias Galster; Jie M. Zhang; Sebastian Baltes; Christoph Treude"
source_uri: https://arxiv.org/abs/2601.20404
source_date: "2026-01-28"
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
      at: 2026-12-29T06:52:09.314Z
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

Agents run on pull requests with an AGENTS.md file had lower median runtime and output tokens, with comparable task completion behavior.

## Exact claim supported or contradicted

The efficiency case for agent files is contested, not closed.

## Source provenance

model-evaluation; 10 repositories, 124 pull requests, two conditions.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Median runtime 28.64% lower; output tokens 16.58% lower.

## Limitations

Abstract only. Small repository sample.

## Counterevidence

EV-COMM-2026-18DE found higher cost on different benchmarks.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-20. Requirement labels: WE-271, WE-274.
