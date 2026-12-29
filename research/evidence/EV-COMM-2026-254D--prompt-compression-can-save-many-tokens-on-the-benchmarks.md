---
id: EV-COMM-2026-254D
title: "Prompt compression can save many tokens on the benchmarks it was built for"
research_area: writing-engineering
evidence_type: secondary
source_title: "LLMLingua: Compressing Prompts for Accelerated Inference of Large Language Models"
source_author: "Huiqiang Jiang; Qianhui Wu; Chin-Yew Lin; Yuqing Yang; Lili Qiu"
source_uri: https://arxiv.org/abs/2310.05736
source_date: "2023-10-09"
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
      at: 2026-12-29T06:52:11.581Z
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

A coarse-to-fine token-pruning method was reported to allow up to 20x compression with little performance loss on four datasets.

## Exact claim supported or contradicted

Much prompt text is redundant for some tasks. That says nothing about whether scope conditions survive, because the outcome was task accuracy.

## Source provenance

model-evaluation; GSM8K, BBH, ShareGPT and Arxiv-March23 datasets.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Up to 20x compression with little performance loss, as reported by the authors.

## Limitations

Abstract only; authors evaluate their own method; 2023 models.

## Counterevidence

EV-COMM-2026-D42A shows steep losses at a 0.33 keep rate outside English.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-16. Requirement labels: WE-268, WE-274.
