---
id: MS-COMM-2026-940A
title: Investigate how to write rules plainly, make them fast to look up, and resolve rules questions quickly, across games, medicine, engineering, law, and sport
status: completed
priority: medium
research_area: comparative-communication
discipline: [technical-communication, human-factors, medical-informatics, legal-drafting, standards-engineering, game-studies, cognitive-psychology]
created: 2026-12-03
owner_agent: claude-code
artifact_tier: full-rep
depends_on: [RP-COMM-2026-9D88, RP-COMM-2026-572D]
related_projects: [PROJECT-CHARTER-communication-engineering]
required_framework: [framework/REP-SPECIFICATION.md, framework/policies/RESEARCH-POLICY.md, framework/policies/EVIDENCE-POLICY.md]
outputs:
  - research/packages/RP-COMM-2026-EA73--plain-rules-fast-lookup-rapid-rulings.md
  - research/journals/JR-COMM-2026-4AD6--plain-rules-fast-lookup-rapid-rulings.md
  - research/analyses/rule-lookup/CROSS-DISCIPLINE-REGISTER.md
  - research/analyses/rule-lookup/PLAYBOOK.md
  - research/analyses/rule-lookup/LOOKUP-DEMONSTRATION.md
  - research/analyses/rule-lookup/AEVOR-APPLICATION.md
  - research/experiments/EX-COMM-2026-9D96--rule-lookup-format-test.md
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

# Mission

## Objective

Extend the rulebook research (RP-COMM-2026-9D88) to three questions:

1. How should a rule be written so it is plain?
2. How should it be laid out so it is fast to look up?
3. How should a rules question be resolved quickly when it comes up live?

Answer them across disciplines that live with the same problem: medicine,
engineering and safety-critical operations, law, and sport and competitive
games, as well as tabletop RPGs.

## Why this matters

WI-0012 found exception placement and teach/reference drift to be the main
lookup risks in rulebooks, but it had no evidence on lookup itself. Other
fields have run studies, written standards and built ruling institutions
for the same problem. This mission collects that work, separates measured
effects from conventions, and turns it into a playbook.

## Scope

### Included

- **Medicine:** point-of-care question studies, cognitive aids and
  checklists, drug labeling and leaflet user testing, guideline formats and
  obligation words, decision rules, and read-back.
- **Engineering:** aviation checklists and QRH audits, FAA procedure
  guidance, nuclear EOP guidance, RFC and ISO normative language, standards
  interpretation and errata channels, the NEC exception convention, military
  manual warnings, Simplified Technical English, and documentation use in
  software.
- **Law:** jury-instruction comprehension studies, plain-language studies
  with lawyers, tax-law rewrite evaluations, drafting guidance, and
  precedence canons.
- **Sport and games:** golf 2019, IFAB 2016 and the VAR protocol, Magic's
  rules documents, the FIDE Laws, and board-game golden rules.
- **Cognition and HCI:** decision formats versus prose, negation, condition
  order, information foraging, headings, indexes, vocabulary, interruption.
- A demonstration on the existing H and R specifications, a runnable lookup
  test, a playbook, and an Aevor application.

### Excluded

- Participant studies (the test is proposed only).
- Legal advice.
- Paywalled standards read only second-hand, which are marked secondary.
- Changes to Aevor rules.

## Existing context

- RP-COMM-2026-9D88 and the authors' guide §D (reference).
- HY-COMM-2026-77D1 (single-specification layers).
- HY-COMM-2026-CFF5 (overview plus reference).
- HY-COMM-2026-0002 (plain language is not universal).
- EV-COMM-2026-0004 and 0005 (limits of plain-language evidence).

## Initial hypotheses

1. Decision formats help most for rules with exceptions.
2. Findability depends on vocabulary and placement more than readability.
3. Fast-ruling institutions converge on a small set of mechanisms.
4. Documents change practice only when they are placed and rehearsed.

## Success criteria

- Every source row names the outcome it actually measured, and its
  verification status.
- High-consequence claims are re-checked against primary text.
- The playbook labels every move Measured, Convention or Inference.
- The demonstration passes a line-by-line conformance check.
- The test is runnable as written.

## Stop conditions

Stop when all four domain passes are synthesized and further desk reading
does not change the playbook. The discriminating next steps are reader and
table studies.
