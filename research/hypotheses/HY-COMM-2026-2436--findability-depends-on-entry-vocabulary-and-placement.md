---
id: HY-COMM-2026-2436
title: Rule findability depends on entry vocabulary, headings, and exception placement more than on prose readability
research_area: comparative-communication
status: proposed
confidence: medium
created: 2026-12-03
author_agent: claude-code
supporting_evidence: [EV-COMM-2026-4505, EV-COMM-2026-95FE, EV-COMM-2026-494B, EV-COMM-2026-5864, EV-COMM-2026-B3F4]
contradicting_evidence: []
related_theories: [TH-COMM-2026-0001]
related_documents: [RP-COMM-2026-EA73, HY-COMM-2026-77D1, RP-COMM-2026-9D88]
supersedes: []
superseded_by: []
provenance:
  contributions:
    EXE-20261203T164044952Z-5b7b58d7:
      operations: [created]
      at: 2026-12-03T17:04:24.000Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
      reason: "Plain rules, fast lookup, and rapid rulings research (WI-0013)"
---

# Hypothesis

## Statement

Whether a reader reaches the right rule in a rule document depends mainly
on four things:

- (a) whether the index or headings contain the reader's own word for the
  situation;
- (b) whether the entry the reader opens contains the exception, or links to
  it in both directions;
- (c) heading wording, grouping and order;
- (d) layout stability across editions, for returning readers.

Sentence-level readability matters much less, and readability-formula scores
do not predict findability.

## Mechanism

People follow information scent (COG-09). Two people rarely choose the same
term (COG-16). A rule that is perfectly readable but filed under the
designer's word, or under the general mechanic when the reader looks under
the exceptional thing, is never read.

## Predictions

- Adding player-vocabulary aliases to an index raises the find rate more
  than rewriting the target entries for readability.
- Readability scores do not correlate with find rates across entries.

## Evidence that would support it

An index-alias study (Recommended Next Research in RP-COMM-2026-EA73).

## Evidence that would contradict it

- Find rates track readability scores.
- Aliases add nothing over a good table of contents.

## Tests performed

**Measured:**

- Vocabulary agreement below 20%, and several-fold gains from aliases
  (COG-16).
- An index beat the table of contents and full-text search (COG-17).
- Headings helped search, and question headings did not (COG-13).
- Heading wording and grouping drove findability in leaflets (MED-25).
- The resource lacked the answer 26% of the time (MED-03).
- Searchers' own terms retrieved little of the relevant material (MED-07).

**Convention:** index every way a procedure may be named (ENG-05 §4.2.6);
put exceptions right after the rule (ENG-14).

**Argument:** readability formulas cannot score retrieval aids (COG-18). The
WI-0012 corpus showed exception placement deciding lookup success.

## Current assessment

Proposed, Medium (0.5 judgment). Every component is measured outside rule
documents. The comparison against readability is an inference.

## Next experiment

An index-alias study. Collect 30 real rules questions from play, have
readers search a rulebook index with and without player-vocabulary aliases,
and score find rates.
