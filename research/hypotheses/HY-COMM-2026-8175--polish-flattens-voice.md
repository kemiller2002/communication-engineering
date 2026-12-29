---
id: HY-COMM-2026-8175
title: Unguarded AI polishing makes authors less distinguishable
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
      at: 2026-12-29T06:53:53.581Z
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

Asking a model to improve a passage moves function-word habits toward a common profile, so that the author becomes harder to identify, and most of the loss occurs in the first pass. An instruction that restricts edits to errors and obstacles prevents most of it.

## Rival explanation

The models only modernize spelling and punctuation, and function-word habits survive.

## Evidence that would contradict it

Attribution within 10 points of the unedited level after three polishing passes (EX-COMM-2026-8EF7).

## Current assessment

Not supported by its first test. In EX-COMM-2026-8EF7, three polishing passes left attribution within 10 points of the unedited level, which is the result named above as contradicting. Wording and sentence variation did change. The hypothesis stays open only in a narrower form, that polishing alters stance, pronouns or content, because published studies report that and this test did not measure it. The second statement, that a bounded instruction limits change, held.
