---
id: EV-COMM-2026-F792
title: "X publishes its For You ranking code: a personalized prediction of each viewer's actions, not a count of engagement"
research_area: writing-engineering
evidence_type: primary
source_title: "X For You Feed Algorithm (README and home-mixer/params/param.rs)"
source_author: "xAI / X"
source_uri: https://github.com/xai-org/x-algorithm
source_date: "2026-10-26"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, primary-text, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:46.077Z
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

X's repository describes ranking as a weighted sum of predicted actions by the individual viewer, drawn mostly from that viewer's history, with later discounts for repeated authors and for accounts the viewer does not follow.

## Exact claim supported or contradicted

The code supports no recipe for wording. It shows that the same text scores differently for each viewer, which is why raw reach is a poor measure of prose.

## Source provenance

primary-text; X For You feed. Read at the source, by section where the source is long.

## Relevant excerpt or data

Score is the sum of weight times predicted probability. Code comments warn that weights do not multiply raw counts and that reading them as count ratios is incorrect. Posts older than 48 hours are filtered before scoring. An October 13, 2026 note says retrieval is also trained on posts people read all the way through. Some prompts and rules are withheld.

## Limitations

A company's description of its own system. Trained parameters and production overrides cannot be checked from the repository. Changes often: six notable updates between August and October 2026.

## Counterevidence

None found.

## Reproduction or verification notes

Identity check: http-403. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: F-09. Requirement labels: WE-079, WE-083, WE-085, WE-090.
