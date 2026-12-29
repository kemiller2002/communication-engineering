---
id: EV-COMM-2026-A92F
title: "Asking a model to keep the voice shrinks the drift but keeps its direction"
research_area: writing-engineering
evidence_type: secondary
source_title: "Voice Under Revision: Large Language Models and the Normalization of Personal Narrative"
source_author: "Tom van Nuenen"
source_uri: https://arxiv.org/pdf/2604.22142
source_date: "2026-04-24"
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
      at: 2026-12-29T06:53:08.397Z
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

Three frontier models moved all 13 style markers of personal narratives in the same direction; a voice-preserving instruction reduced the average effect by about a third.

## Exact claim supported or contradicted

The instruction mainly suppresses embellishment. It does not restore what the model removes, so the removals need their own check.

## Source provenance

model-evaluation; 300 personal narratives, mean 244 words, rewritten by GPT-5.4, Claude Sonnet 4.6 and Gemini 3.1 Pro under three prompts. Read at the source, by section where the source is long.

## Relevant excerpt or data

Mean |d| fell from 1.11 (improve) to 0.76 (preserve voice), a 32% cut; direction agreement 85%. Generic rewriting cut contraction density 31% and first-person pronouns 9%, raised commas 67% and dashes 326%. Pronoun and function-word drift fell only 10 to 15% under the voice instruction.

## Limitations

Single-author preprint under review. Counts of style markers; no reader or author judged whether the voice survived. Short texts.

## Counterevidence

Contraction loss was close to zero under the voice instruction, so some features do respond to being asked.

## Reproduction or verification notes

Identity check: page-reachable. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-14. Requirement labels: WE-093, WE-095, WE-100, WE-199, WE-238.
