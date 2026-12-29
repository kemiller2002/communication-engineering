---
id: HY-COMM-2026-71BF
title: A drop-the-finding-first rule keeps limiting conditions attached under compression
research_area: writing-engineering
status: proposed
confidence: low
created: 2026-12-29
author_agent: anthropic/claude-code
supporting_evidence: []
contradicting_evidence: []
related_theories: [TH-COMM-2026-0001]
supersedes: []
superseded_by: []
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:53.202Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Hypothesis

## Statement

When a text is shortened, an instruction to drop a finding before dropping its condition preserves more conditions than careful placement in the source does, at the cost of covering fewer findings.

## Rival explanation

Capable models already keep conditions, or placement in the source does the work.

## Evidence that would contradict it

A ledger effect under 5 points, or plain survival above 90 percent (EX-COMM-2026-D032).

## Current assessment

Supported under hard compression and not in ordinary summaries. In EX-COMM-2026-D032 the rule had no effect because plain survival was already about 99 percent. In EX-COMM-2026-2A09, where the target was one sentence or a headline, the rule raised survival by 29 points across eight synthetic documents (p = .008). The gain is large for the smallest model and modest for the largest. Confidence stays low until the result is repeated on real reports and with readers.
