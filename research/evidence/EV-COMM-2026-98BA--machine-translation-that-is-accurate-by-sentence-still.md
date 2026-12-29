---
id: EV-COMM-2026-98BA
title: "Machine translation that is accurate by sentence still leaves errors in many whole documents"
research_area: writing-engineering
evidence_type: secondary
source_title: "Evaluation of the accuracy and safety of machine translation of patient-specific discharge instructions: a comparative analysis"
source_author: "Marianna Kong, Alicia Fernandez, Jaskaran Bains, et al."
source_uri: https://doi.org/10.1136/bmjqs-2024-018384
source_date: "2025-07-09"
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
      at: 2026-12-29T06:53:02.313Z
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

GPT-4 and Google Translate were mostly accurate per sentence, yet a substantial share of complete instruction sets contained at least one inaccuracy, and Russian did worse than Spanish.

## Exact claim supported or contradicted

Report quality at the unit the reader uses. A sentence score hides document risk and a Spanish result says nothing about another language.

## Source provenance

model-evaluation; 50 sets (316 sentences) of clinician emergency-department instructions translated from English to Spanish, Chinese and Russian. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

GPT-4 sentence accuracy 97% Spanish, 95% Chinese, 89% Russian; sets with at least one inaccuracy 16%, 24%, 56%. Google Translate sets 24%, 56%, 66%. Potential for harm at most 1% of sentences and 6% of sets

## Limitations

Accuracy judged by back-translation and physician coding, not by patients. The tested model has since been superseded. Clinical text only.

## Counterevidence

Harm potential was low; for low-stakes gist the same numbers may be acceptable.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: M-07. Requirement labels: WE-212, WE-214, WE-220.
