---
id: EV-COMM-2026-4932
title: "When people learned games from a rulebook alone, play stopped most often because the rulebook was silent"
research_area: writing-engineering
evidence_type: secondary
source_title: "CoBG: Learning from Player Reviews to Design, Critique, and Revise Board Game Rulebooks"
source_author: "Zizhen Li; Jianwen Sun; Yukang Feng; Chuanhao Li; Yibin Wang; Fanrui Zhang; Yifei Huang; Mingzhu Sun; Kaipeng Zhang"
source_uri: https://arxiv.org/abs/2606.01976
source_date: "2026-06-01"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, lab-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:28.228Z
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

Across 24 observed sessions with AI-drafted rulebooks, missing edge cases were the largest cause of breakdowns, ahead of ambiguous wording, missing components and contradictions.

## Exact claim supported or contradicted

The best human evidence we found on what makes rulebook play stall.

## Source provenance

lab-experiment; 12 experienced human players in four groups of three; 12 pairs of rulebooks, blind and counterbalanced. Read at the source, by section where the source is long.

## Relevant excerpt or data

Breakdowns per session 1.2 against 3.0 (p < 0.01). By type, summed over both systems by us: missing edge case 21, ambiguous wording 14, missing component 9, contradiction 6, total 50. Kappa 0.81. Completed games 11 of 12 against 8 of 12 (p = 0.25)

## Limitations

Preprint; the authors tested their own system; rulebooks came from AI systems, so the mix of faults may differ in human-written books. The method counts silences that stop play, and not errors nobody noticed.

## Counterevidence

Completion and willingness to play again did not differ significantly.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: E-25. Requirement labels: WE-063, WE-066, WE-075, WE-078.
