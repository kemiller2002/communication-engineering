---
id: EV-COMM-2026-B7A2
title: "Professional edits beat model edits, and finding the flaw was not the bottleneck"
research_area: writing-engineering
evidence_type: secondary
source_title: "Can AI writing be salvaged? Mitigating Idiosyncrasies and Improving Human-AI Alignment in the Writing Process through Edits"
source_author: "Tuhin Chakrabarty; Philippe Laban; Chien-Sheng Wu"
source_uri: https://doi.org/10.1145/3706598.3713559
source_date: "2025"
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
      at: 2026-12-29T06:53:16.188Z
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

Professional writers preferred human-edited paragraphs to model-edited ones and both to unedited model text; telling the model exactly where the flaws were did not improve its rewrites.

## Exact claim supported or contradicted

A model can clean up model prose. Use its marks, but have a person write the replacement where the sentence matters.

## Source provenance

lab-experiment; Professional writers editing 1,057 model-written paragraphs; 600 preference judgments. Read at the source, by section where the source is long.

## Relevant excerpt or data

Writer-edited ranked first 65% of the time (average rank 1.5); model-edited 1.99, both with writer-marked and with model-detected flaws; unedited 2.51. Agreement Kendall's W = 0.505. Span-level agreement among three writers 0.57.

## Limitations

The starting text was written by a model, so this says nothing about editing a person's draft. Judges were writers of the same kind as the editors. Creative and lifestyle paragraphs.

## Counterevidence

Model editing still beat leaving model text alone, which argues against a blanket ban.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-11. Requirement labels: WE-036, WE-198, WE-199, WE-200, WE-239.
