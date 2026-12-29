---
id: EV-COMM-2026-AE58
title: "Frequent AI users detect AI articles very accurately; other readers guess"
research_area: writing-engineering
evidence_type: secondary
source_title: "People who frequently use ChatGPT for writing tasks are accurate and robust detectors of AI-generated text"
source_author: "Jenna Russell; Marzena Karpinska; Mohit Iyyer"
source_uri: https://arxiv.org/abs/2501.15654
source_date: "2025-05-19"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, lab-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:10.964Z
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

A majority vote of five people who often use models for writing misclassified 1 of 300 articles, while non-users were near chance.

## Exact claim supported or contradicted

Readers who know the pattern see it, and that audience is growing. Word choice is both their commonest clue and a source of false accusations.

## Source provenance

lab-experiment; Hired annotators; 300 nonfiction English articles from GPT-4o, Claude and o1, some paraphrased or humanized. Read at the source, by section where the source is long.

## Relevant excerpt or data

Expert majority vote wrong on 1 of 300. Four nonexperts averaged TPR 56.7%, FPR 52.5%. Vocabulary was mentioned in 53.1% of explanations, sentence structure 35.9%, originality 23.7%. 31% of false-positive explanations cited vocabulary.

## Limitations

Five selected experts; whole unedited AI articles, not mixed drafts; detection is not preference. Read by targeted section, not end to end.

## Counterevidence

EV-COMM-2026-F920, EV-COMM-2026-02E7 and EV-COMM-2026-8417 found chance performance among general readers.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: B-15. Requirement labels: WE-011, WE-020, WE-021.
