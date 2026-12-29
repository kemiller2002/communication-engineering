---
id: EV-COMM-2026-1D1F
title: "Without outside information, model self-correction made answers worse"
research_area: writing-engineering
evidence_type: secondary
source_title: "Large Language Models Cannot Self-Correct Reasoning Yet"
source_author: "Jie Huang; Xinyun Chen; Swaroop Mishra; Huaixiu Steven Zheng; Adams Wei Yu; Xinying Song; Denny Zhou"
source_uri: https://doi.org/10.48550/arXiv.2310.01798
source_date: "2024"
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
      at: 2026-12-29T06:52:08.689Z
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

When not told which answers were wrong, models lost accuracy after reviewing their own reasoning.

## Exact claim supported or contradicted

Do not ask the drafting model whether its claims are right. Check them against the source.

## Source provenance

model-evaluation; GPT-3.5, GPT-4, GPT-4-Turbo and Llama-2 on three reasoning benchmarks. Read at the source, by section where the source is long.

## Relevant excerpt or data

GPT-4 on GSM8K fell from 95.5 to 91.5 and 89.0 over two rounds. GPT-3.5 on CommonSenseQA fell from 75.8 to 38.1 after one round.

## Limitations

Reasoning benchmarks and 2023 models; writing was not tested. Newer models may differ.

## Counterevidence

EV-COMM-2026-EC8B reports gains on preference tasks.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-21. Requirement labels: WE-036, WE-101, WE-199, WE-240.
