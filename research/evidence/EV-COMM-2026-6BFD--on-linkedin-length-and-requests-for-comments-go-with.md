---
id: EV-COMM-2026-6BFD
title: "On LinkedIn, length and requests for comments go with engagement; ending on a question and adding a link go with less"
research_area: writing-engineering
evidence_type: secondary
source_title: "AI writing on social media is associated with greater engagement and productivity (extends EV-PME-L-2026-0023, which was read as abstract only)"
source_author: "Changyang Wu; Lynnette Hui Xian Ng; Meryl Ye; Yutong Zhang; James K. He; Felix Wallis; Steve Rathje"
source_uri: https://arxiv.org/abs/2611.35492
source_date: "2026-11-26"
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
      at: 2026-12-29T06:52:44.649Z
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

Within the same author's posts, longer posts and explicit comment requests drew more engagement. Links, bulleted lines, hashtags and closing questions drew less. AI-assisted posts drew more, almost entirely through these features.

## Exact claim supported or contradicted

Engagement rewards features that can be produced without a better idea. Requests to comment raise comments far more than reactions, which is what one expects when a count is solicited.

## Source provenance

observational; 995,629 public LinkedIn posts of 50 or more words by 420,288 authors, June 2025 to February 2026; within-author model on 559,149 posts by 106,968 authors. Read at the source, by section where the source is long.

## Relevant excerpt or data

Post twice as long as the author's others: 24% more engagement. Post with a link: 17% less. Coefficients on log engagement: closing question -0.06, hashtags -0.04, bulleted lines -0.04, emoji -0.01. Request to comment: +0.47 on log comments and +0.08 on log reactions. AI score with features controlled: +0.01, not significant. Ten features accounted for 92.4% of the AI association.

## Limitations

Observational preprint. AI use is inferred by a detector (EditLens; mean score 0.504). No impressions or shares. No measure of comprehension, credibility or comment quality. Data end five months before the change in EV-COMM-2026-1136.

## Counterevidence

EV-COMM-2026-1136 shows the comment-request advantage reversing. EV-COMM-2026-AC8A reports more reactions with hashtags.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: F-04. Requirement labels: WE-079, WE-081, WE-083, WE-084, WE-088, WE-090.
