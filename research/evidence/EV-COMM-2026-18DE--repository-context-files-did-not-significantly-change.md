---
id: EV-COMM-2026-18DE
title: "Repository context files did not significantly change success and raised cost"
research_area: writing-engineering
evidence_type: secondary
source_title: "Evaluating AGENTS.md: Are Repository-Level Context Files Helpful for Coding Agents?"
source_author: "Thibaud Gloaguen; Niels Mündler-Sasahara; Mark Niklas Müller; Veselin Raychev; Martin Vechev"
source_uri: https://arxiv.org/abs/2602.11988
source_date: "2026-02-12"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:08.077Z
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

Across coding agents, generated context files had no significant effect on task success and raised cost by over 20%; developer-written files showed a small, non-significant gain. Repository overviews did not help agents find files faster.

## Exact claim supported or contradicted

What an agent can discover for itself is redundant in a context file. The value lies in what it cannot discover: non-standard practices.

## Source provenance

model-evaluation; Four agent and model pairs on SWE-bench tasks and a benchmark of issues from repositories with developer-written files.. Read at the source, by section where the source is long.

## Relevant excerpt or data

Generated files: -0.5% (p = .87) and -2% (p = .37); cost +20% and +23%. Developer files: +2.4% (p = .21), cost up to +19%; better than generated files, p = .038. With other documentation removed, generated files improved success by 2.7%. No correlation between file length and success.

## Limitations

Read in version 3, results and ablation sections. Python repositories; issue-fixing tasks. Non-significant differences do not exclude a small benefit.

## Counterevidence

EV-COMM-2026-1F02 found lower runtime with AGENTS.md. The knowledge-store literature note records +4% for developer files, from an earlier version; version 3 says 2.4%, not significant.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-19. Requirement labels: WE-271, WE-274, WE-267.
