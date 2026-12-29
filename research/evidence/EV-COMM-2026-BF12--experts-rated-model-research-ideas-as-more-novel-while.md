---
id: EV-COMM-2026-BF12
title: "Experts rated model research ideas as more novel, while agreeing little with one another"
research_area: writing-engineering
evidence_type: secondary
source_title: "Can LLMs Generate Novel Research Ideas? A Large-Scale Human Study with 100+ NLP Researchers"
source_author: "Chenglei Si; Diyi Yang; Tatsunori Hashimoto"
source_uri: https://doi.org/10.48550/arXiv.2409.04109
source_date: "2025"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, randomized-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:20.443Z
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

Blind expert reviewers scored LLM ideas higher on novelty than expert-written ideas; model output was highly repetitive.

## Exact claim supported or contradicted

Reviewers reward apparent novelty and barely weigh feasibility, so a rubric must gate on support separately.

## Source provenance

randomized-experiment; 49 ideas per condition; more than 100 NLP researchers wrote or reviewed. Read at the source, by section where the source is long.

## Relevant excerpt or data

Novelty by idea 5.62 (AI) against 4.86 (human), p = .03. Overall score not significantly different. Reviewer agreement 56.1% where chance is 50%. Overall score correlated 0.725 with novelty and 0.097 with feasibility. About 200 of 4,000 generated seed ideas were non-duplicates.

## Limitations

One field, one model generation. Human ideas were written within ten days and self-rated as median work. Selected sections read.

## Counterevidence

EV-COMM-2026-FDEA reverses the ranking on several measures after execution.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: A-22. Requirement labels: WE-040, WE-168, WE-170.
