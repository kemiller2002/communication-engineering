---
id: EV-COMM-2026-FFDC
title: "Heavy AI users felt less voice in the essay and were just as satisfied"
research_area: writing-engineering
evidence_type: secondary
source_title: "How LLMs Distort Our Written Language (user study)"
source_author: "Marwa Abdulhai; Isadora White; Yanming Wan; Ibrahim Qureshi; Joel Z. Leibo; Max Kleiman-Weiner; Natasha Jaques"
source_uri: https://arxiv.org/pdf/2603.18161
source_date: "2026-03"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, quasi-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:49.701Z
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

In a study that offered an LLM to one randomized arm, participants who generated most of their essay with it rated it less creative and less in their own voice than controls did, with similar satisfaction.

## Exact claim supported or contradicted

Satisfaction is not a voice check. Ask about voice separately.

## Source provenance

quasi-experiment; 100 participants writing on whether money leads to happiness; 55 had access to an LLM. Read at the source, by section where the source is long.

## Relevant excerpt or data

Less in own voice t(69)=5.799, p<0.001; less creative t(69)=2.110, p=0.0385. Neutral stances rose 68.9% relative to control (p<0.036). 28 of 55 with access used it lightly or not for generation, and resembled controls.

## Limitations

The paper calls this a randomized trial, but the heavy-use contrast compares self-selected users with controls, so causation is not established. Stance was labeled by a model. Preprint.

## Counterevidence

Light users showed no loss, so access to a model is not itself the problem.

## Reproduction or verification notes

Identity check: page-reachable. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-13. Requirement labels: WE-199, WE-231, WE-238.
