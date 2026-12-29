---
id: EV-COMM-2026-EC9E
title: "Detectors misclassified most essays by non-native English writers"
research_area: writing-engineering
evidence_type: secondary
source_title: "GPT detectors are biased against non-native English writers"
source_author: "Weixin Liang; Mert Yuksekgonul; Yining Mao; Eric Wu; James Zou"
source_uri: https://doi.org/10.1016/j.patter.2023.100779
source_date: "2023-07"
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
      at: 2026-12-29T06:53:39.894Z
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

Seven detectors wrongly flagged an average of 61.22% of TOEFL essays as AI-generated.

## Exact claim supported or contradicted

Detector output cannot be proof of authorship or a quality gate.

## Source provenance

model-evaluation; 91 TOEFL essays and US eighth-grade essays; seven 2023 detectors. Read at the source, by section where the source is long.

## Relevant excerpt or data

Average false positive rate 61.22% on TOEFL essays; 97.80% flagged by at least one detector; 5.19% average on US essays.

## Limitations

Small sample and 2023 detectors; current tools may do better. Read by targeted section, not end to end.

## Counterevidence

EV-COMM-2026-AE58 reports a commercial detector near 99% TPR and 2.7% FPR on news-style articles, a different population.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: B-16. Requirement labels: WE-011, WE-020.
