---
id: EV-COMM-2026-3E16
title: "Who posts predicts spread far better than what the post says, and more than half the variance stays unexplained"
research_area: writing-engineering
evidence_type: secondary
source_title: "Exploring Limits to Prediction in Complex Social Systems"
source_author: "Travis Martin; Jake M. Hofman; Amit Sharma; Ashton Anderson; Duncan J. Watts"
source_uri: https://doi.org/10.1145/2872427.2883001
source_date: "2016-04-11"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, observational, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:23.185Z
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

For link-sharing on Twitter, content features alone explained almost none of the variance in cascade size. The poster's past success explained most of what could be predicted.

## Exact claim supported or contradicted

A high-performing post is mostly evidence about the account. It is weak evidence about the wording.

## Source provenance

observational; Tweets with URLs from popular domains on Twitter. Read at the source, by section where the source is long.

## Relevant excerpt or data

Content-only models: R2 well below 0.05. Basic user features: close to 0.2. Adding the user's past success: 0.42 on the full data and 0.48 on the restricted data. Adding content on top did not appreciably improve performance.

## Limitations

Content features were coarse (domain, topic, time) and did not measure prose quality. Past success may contain years of good writing. Tweets with links only.

## Counterevidence

EV-COMM-2026-78FC shows wording is detectable once author and topic are fixed.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: F-03. Requirement labels: WE-083, WE-090.
