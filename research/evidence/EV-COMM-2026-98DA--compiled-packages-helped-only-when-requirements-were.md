---
id: EV-COMM-2026-98DA
title: "Compiled packages helped only when requirements were amended out of sight"
research_area: writing-engineering
evidence_type: primary
source_title: "Executive report and coding trial results, EKS-RESEARCH-2026-002"
source_author: "Echelon Knowledge Store"
source_uri: https://github.com/kemiller2002/echelon-knowledge-store/blob/8305b8b6f50539f413284f3e97c0298a5b1fcf2a/research/2026-compiler-integration/experiments/compiler-results.md
source_date: "2026-11"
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
      at: 2026-12-29T06:53:02.634Z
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

Coding agents given compiled work-item packages solved every task on a synthetic fixture with hidden amendments, more than the existing workflow; on an easy fixture every condition solved everything.

## Exact claim supported or contradicted

The benefit comes from delivering the qualifying record the agent did not know to look for.

## Source provenance

model-evaluation; Hard fixture: 32 tasks per condition, two models from one provider, two seeds. Easy fixture: 16 tasks per condition, one model.. Read at the source, by section where the source is long.

## Relevant excerpt or data

Hard: packages 32/32, retrieval 28/32, existing workflow 24/32; false completion claims 0, 4 and 8. Four amended tasks: 16/16, 12/16, 8/16; packages vs workflow p about .002, vs retrieval p about .10. Tokens per run flat; tokens per solved task 24% lower. Easy: 16/16 everywhere. Solve counts and p-values recomputed from the raw scores in this session and matched.

## Limitations

Internal. The compiler's author built the fixture; tasks within a run are not independent; no real repository or long task.

## Counterevidence

Phase 2 also failed to replicate the Phase 1 finding that an integrity policy removed fabrication.

## Reproduction or verification notes

Identity check: http-403. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-26. Requirement labels: WE-138, WE-268, WE-272, WE-273, WE-274.
