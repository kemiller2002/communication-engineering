---
id: HY-COMM-2026-DE95
title: Decision tables beat prose for rules with exceptions or disjunctions, after first use, and not for simple rules
research_area: comparative-communication
status: proposed
confidence: medium
created: 2026-12-03
author_agent: claude-code
supporting_evidence: [EV-COMM-2026-ADFB, EV-COMM-2026-AC26, EV-COMM-2026-FD89, EV-COMM-2026-494B]
contradicting_evidence: []
related_theories: [TH-COMM-2026-0001]
related_documents: [RP-COMM-2026-EA73, EX-COMM-2026-9D96, HY-COMM-2026-77D1]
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

When a reader consults a rule with the text open, a decision table or flow
that runs top to bottom gives a higher rate of correct answers than a plain
prose paragraph with the same content. Four conditions apply:

- (a) the question turns on an exception, an "or", a negated condition or a
  nested condition;
- (b) the reader has used the format at least once before;
- (c) the table carries a one-line "how to read this";
- (d) there is no advantage on questions that need only a single
  conjunctive line.

The table is also expected to expose undecided branches in the
specification while it is being written.

## Mechanism

Prose makes the reader hold and combine conditions in working memory. The
cost grows with "or", negation and grouping (COG-04, COG-05). A table moves
that work onto the page, one condition at a time. On first use the reader
must learn the format itself, which reverses the advantage (COG-04).

## Predictions

In EX-COMM-2026-9D96:

- T's find-and-explain rate exceeds P's on complex items by at least 15
  points, with comparable time.
- There is no difference on simple items.
- T's first practice item is slowest.

## Evidence that would support it

The predictions above. Replication on a rule from a published game.

## Evidence that would contradict it

- No complex-item advantage after practice.
- An advantage on simple items as large as on complex ones, which would
  suggest a generic layout effect, not a logic effect.
- Readers misapplying tables after practice.

## Tests performed

**Laboratory.** Holland & Rose found a large, logic-dependent advantage for
algorithms after practice, and a reversal on first exposure (COG-04).
Kammann (COG-02) and Wright & Reid (COG-01) found the same direction.

**Applied, and partial:**

- Simplified English helped only the complex procedure (ENG-18, ENG-20).
- Aids beat memory for critical steps in medicine (MED-08, MED-15, MED-16),
  but those studies compare aid with no aid, not format with format.
- Badly designed aids sometimes slowed or misled people (MED-11).
- No verified flowchart-versus-text test of emergency procedures exists
  (ENG-08).

**Constructed demonstration.** Writing format T for Lend a Hand exposed two
undecided branches that passed a prose check (LOOKUP-DEMONSTRATION.md §1.1).

## Current assessment

Proposed, Medium (0.55 judgment). The laboratory evidence is consistent and
logic-dependent, but it uses artificial rules. No rulebook test exists.

## Next experiment

`EX-COMM-2026-9D96`.
