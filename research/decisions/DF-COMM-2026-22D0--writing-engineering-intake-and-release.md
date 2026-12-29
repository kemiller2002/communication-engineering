---
id: DF-COMM-2026-22D0
title: Keep the 300 writing labels as local references and hold new guidance out of agent-context
status: review
version: 1.0.0
research_area: writing-engineering
confidence: high
created: 2026-12-29
updated: 2026-12-29
author_agent: anthropic/claude-code
related_documents: [MS-COMM-2026-6108, RQ-COMM-2026-BE6D, RQ-COMM-2026-2ABD, RQ-COMM-2026-E26A]
supersedes: []
superseded_by: []
tags: [requirements, intake, release, naming]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:51:49.257Z
      last: 2026-12-29T07:11:21.713Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6, INPUT-a0ffdb4f58c05ce9, INPUT-85aa7ee186343e0a]
---

# Decision Record

## Context

Three intake documents bring 300 requirements labeled WE-001 to WE-300. The labels cross-refer to each other, and the handbooks and dispositions already cite them. In this repository `RQ-COMM-0xx` means a research question. Separately, six sibling repositories carry an installed manifest of `agent-context/`, so a change there can reach them.

## Decision

1. **One canonical requirement record per intake document** (`RQ-COMM-2026-BE6D`, `2ABD`, `E26A`). The WE labels stay as they are, as references inside those records. The state of each label is kept in `dispositions/*.json` and shown in the generated traceability matrix.
2. **New writing instructions stay in `research/frameworks/writing/agent-instructions/` as candidates.** Moving them into `agent-context/` is a release and needs the owner.
3. **Handbooks are frameworks, not canon.** They cite evidence records and carry a maturity grade for each main claim.

## Alternatives considered

Creating 300 requirement files would bury the few that matter and copy the source text 300 times. Renumbering would break the cross-references. Adding the instructions to `agent-context/` would publish untested guidance to repositories that did not ask for it.

## Consequences

A reader finds one label's state in one table. The matrix must be regenerated when a disposition changes, and the lab's check fails when a label is missing. The new instructions help nobody by default until the owner releases them.

## What would change this decision

Praxis gaining a sub-requirement type, or a valid human result that justifies a release.
