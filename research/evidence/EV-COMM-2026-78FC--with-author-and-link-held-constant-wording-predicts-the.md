---
id: EV-COMM-2026-78FC
title: "With author and link held constant, wording predicts the more-shared version somewhat better than chance"
research_area: writing-engineering
evidence_type: secondary
source_title: "The effect of wording on message propagation: Topic- and author-controlled natural experiments on Twitter"
source_author: "Chenhao Tan; Lillian Lee; Bo Pang"
source_uri: https://doi.org/10.3115/v1/p14-1017
source_date: "2014"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, quasi-experiment, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:52:50.071Z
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

Wording has a detectable association with sharing after author and topic are controlled, but the better version is hard to pick, even in pairs chosen for a large difference.

## Exact claim supported or contradicted

This is the closest available estimate of the effect of wording alone. It is a prediction accuracy, not a share of variance and not a causal effect size.

## Source provenance

quasi-experiment; Twitter users posting two differently worded tweets with the same URL; 1.77 million candidate pairs; analysis restricted to authors with at least 5,000 followers and short time gaps. Read at the source, by section where the source is long.

## Relevant excerpt or data

Human judges averaged 61.3% on 100 pairs (106 subjects). The classifier reached 66.5% in cross-validation and 65.6% on held-out data. Chance is 50%.

## Limitations

Only the top and bottom 5% of pairs by retweet difference were kept, so accuracy on ordinary pairs would probably be lower. Second posts may be sent because the first did badly. Outcome is retweets, on Twitter before 2014.

## Counterevidence

EV-COMM-2026-3E16 finds content features nearly useless across authors.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: F-01. Requirement labels: WE-079, WE-081, WE-083.
