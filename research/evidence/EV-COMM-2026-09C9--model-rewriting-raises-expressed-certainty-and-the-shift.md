---
id: EV-COMM-2026-09C9
title: "Model rewriting raises expressed certainty, and the shift compounds"
research_area: writing-engineering
evidence_type: secondary
source_title: "From 'May' to 'Is': Certainty Distortion in Language Model Rewriting"
source_author: "Catarina G. Belem; Shang Wu; Hongyu Yao; Mark Steyvers; Sameer Singh; Padhraic Smyth"
source_uri: https://arxiv.org/abs/2606.07951
source_date: "2026-06-06"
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
      at: 2026-12-29T06:52:03.329Z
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

Rewriting intended to preserve meaning changed expressed certainty in up to 75% of outputs, and most models were 1.5 to 2 times more likely to raise certainty than to lower it.

## Exact claim supported or contradicted

Derive every short version from the source, never from another short version.

## Source provenance

model-evaluation; Several model families and sizes on scientific and medical communication tasks; a model-based metric checked against population judgments of certainty.. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

Up to 75% of outputs affected; 1.5 to 2x more likely to increase certainty. In the medical domain claude-haiku-4.5 raised certainty in 20% of examples after one paraphrase and 40% after five. Prompt interventions reduced distortion without eliminating it.

## Limitations

Abstract only. Certainty was scored by a model-based metric. Paraphrase chains are not the same as an edited detail ladder.

## Counterevidence

Prompting did reduce distortion here, while in EV-COMM-2026-CECB a generic accuracy prompt did not help; the interventions differ.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-08. Requirement labels: WE-268, WE-273.
