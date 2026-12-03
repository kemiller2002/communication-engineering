---
id: HY-COMM-2026-77D1
title: Teach and reference layers derived from one specification improve lookup and prevent drift
research_area: comparative-communication
status: proposed
confidence: medium
created: 2026-12-03
author_agent: claude-code
supporting_evidence: [EV-COMM-2026-5327, EV-COMM-2026-A405, EV-COMM-2026-8B01, EV-COMM-2026-2532, EV-COMM-2026-BFB8, EV-COMM-2026-3377]
contradicting_evidence: [EV-COMM-2026-BBDB]
related_theories: [TH-COMM-2026-0001]
related_documents: [RP-COMM-2026-9D88, EX-COMM-2026-C78D]
supersedes: []
superseded_by: []
provenance:
  contributions:
    EXE-20261203T141133358Z-b1d39e28:
      operations: [created]
      at: 2026-12-03T14:33:10.000Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
      reason: "TTRPG rulebook engagement research (WI-0012)"
---

# Hypothesis

## Statement

For rulebooks, a compact question-shaped reference entry improves mid-session
lookup accuracy or time over teaching prose alone, when two conditions hold:

- (a) both layers are derived from one written specification and re-checked
  after every change;
- (b) each exception appears in every entry a disputing reader is likely
  to open, or is linked in both directions.

This extends HY-COMM-2026-CFF5 from technical documentation to rulebooks.

## Mechanism

Reference form matches 'reading to locate'. A single specification prevents
the layers from drifting. Placing the exception at every entry point matches
how readers browse headings.

## Predictions

The A-packet beats prose only on LK1 and LK2. Specification-checked revisions
show fewer cross-layer mismatches.

## Evidence that would support it

The lookup advantage in `EX-COMM-2026-C78D`, and a documentation-audit
reduction in mismatches.

## Evidence that would contradict it

No lookup advantage, or readers trusting a stale or partial box over the
prose.

## Tests performed

Corpus: drift in nearly every multi-layer text (T-B01, T-B03, T-B05, O-26–
O-31), and exception placement (T-C01–T-C11). Contradicting case: Lady
Blackbird's perfect consistency still confused one reader (O-30), and
Ironsworn shows that repetition at the point of use can substitute for
co-location (T-C09).

## Current assessment

Proposed, Medium (0.5 judgment) for the drift-prevention claim. Low for the
lookup benefit.

## Next experiment

The lookup phase of `EX-COMM-2026-C78D`, plus a single-change documentation
audit.
