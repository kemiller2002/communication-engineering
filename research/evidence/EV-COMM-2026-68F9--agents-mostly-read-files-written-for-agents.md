---
id: EV-COMM-2026-68F9
title: "Agents mostly read files written for agents"
research_area: writing-engineering
evidence_type: secondary
source_title: "From Agent Behaviour to Agent-Friendly Documentation: An Empirical Study of How Coding Agents Discover, Read, and Write Technical Documentation"
source_author: "Zhijun Gao; Jing Chen"
source_uri: https://arxiv.org/abs/2608.20195
source_date: "2026-08-20"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, observational, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:42.554Z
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

In recorded coding sessions, instruction files and agents' own working notes made up most documentation interactions, while classical technical documentation and API references were a small share.

## Exact claim supported or contradicted

The audiences have already split in practice, whether or not they needed to.

## Source provenance

observational; 557 agent coding sessions with 3,033 documentation interactions, and 33,097 agent pull requests.. Read at the source, by section where the source is long.

## Relevant excerpt or data

Agent-facing files 60.5% of interactions; classical documentation 10.6%; API references 1.3%. 70.2% of interactions were self-initiated and 7.5% failure-driven.

## Limitations

Read in part (results tables). Public datasets; instruction files injected automatically by the harness are only partly observable. Usage is not usefulness.

## Counterevidence

EV-COMM-2026-18DE: reading those files did not reliably improve success.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-21. Requirement labels: WE-271, WE-275.
