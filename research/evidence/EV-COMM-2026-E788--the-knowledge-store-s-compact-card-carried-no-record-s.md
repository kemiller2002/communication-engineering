---
id: EV-COMM-2026-E788
title: "The knowledge store's compact card carried no record's stated limitations"
research_area: writing-engineering
evidence_type: secondary
source_title: "Context.fs, function summary, run over research/evidence"
source_author: "Echelon Knowledge Store; probe run by workstream J"
source_uri: https://github.com/kemiller2002/echelon-knowledge-store/blob/8305b8b6f50539f413284f3e97c0298a5b1fcf2a/src/Echelon.KnowledgeStore.Core/Context.fs
source_date: "2026-12-29"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, observational, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:37.891Z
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

The knowledge-store card shows the first body paragraph cut at 280 characters; run over this repository's evidence records, no card summary contained the opening of the record's Limitations section.

## Exact claim supported or contradicted

The compact view drops the qualifier because of where the template puts it. The card does show confidence, typed links and the source path.

## Source provenance

observational; 28 evidence records in this repository; 18 have a Limitations section.. Read at the source, by section where the source is long.

## Relevant excerpt or data

0 of 18 cards contained the first 40 characters of the Limitations text; 5 of 28 summaries were cut at 280 characters.

## Limitations

Deterministic string probe: a limit paraphrased in the first paragraph would be missed. Says nothing about whether agents act wrongly as a result.

## Counterevidence

An agent can open the full record, and EV-COMM-2026-CE39 found no accuracy loss from compiled delivery on its questions, which did not ask about limitations.

## Reproduction or verification notes

Identity check: http-403. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-27. Requirement labels: WE-268, WE-272, WE-273.
