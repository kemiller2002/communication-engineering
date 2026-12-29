---
id: EV-COMM-2026-C2A4
title: "Short pilots and forecasts picked research questions better than a checklist"
research_area: writing-engineering
evidence_type: secondary
source_title: "Generating and choosing research questions with AI agents"
source_author: "Brendan Barlow"
source_uri: https://doi.org/10.5281/zenodo.24208709
source_date: "2026-11-13"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: low
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, abstract]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:21.106Z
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

Trying a question cheaply predicted a new effect about as well as critique plus forecasting; a standard checklist did no better than chance.

## Exact claim supported or contradicted

Elaborate generation did not beat plain prompting here. Testing and searching did the useful work.

## Source provenance

model-evaluation; 168 AI-generated questions about small language models, each fully piloted. Read as an abstract only. Do not reuse an effect size without opening the full text.

## Relevant excerpt or data

AUROC: critique and forecast 0.684 (95% CI 0.59 to 0.78), screening pilot 0.712, FINER checklist 0.514, random scores 0.550. New-effect rates: plain prompting 28%, distant-field transfer 27%, gap mapping from abstracts 8%.

## Limitations

Single-author preprint, not peer reviewed; abstract only. One narrow field where pilots take minutes. Models did the judging.

## Counterevidence

Distant transfer matched plain prompting here, which is milder than the negative result in EV-COMM-2026-C9D3.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: A-25. Requirement labels: WE-162, WE-165, WE-168, WE-170.
