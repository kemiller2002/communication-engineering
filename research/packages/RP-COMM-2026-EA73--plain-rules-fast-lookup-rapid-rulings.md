---
id: RP-COMM-2026-EA73
identifier: RP-COMM-2026-EA73
title: Plain rules, fast lookup, and rapid rulings - lessons from medicine, engineering, law, sport, and games
research_area: comparative-communication
discipline: [technical-communication, human-factors, medical-informatics, legal-drafting, standards-engineering, game-studies, cognitive-psychology]
author_agent: claude-code
version: 1.0.0
status: review
confidence: medium
completion: complete
priority: medium
related_projects: [PROJECT-CHARTER-communication-engineering]
related_documents: [MS-COMM-2026-940A, JR-COMM-2026-4AD6, EX-COMM-2026-9D96, HY-COMM-2026-DE95, HY-COMM-2026-2436, HY-COMM-2026-51DA, HY-COMM-2026-7749, HY-COMM-2026-40F3, RP-COMM-2026-9D88, HY-COMM-2026-77D1, HY-COMM-2026-CFF5, HY-COMM-2026-0002, EV-COMM-2026-0004, EV-COMM-2026-0005, TH-COMM-2026-0001]
supersedes: []
superseded_by: []
tags: [rule-lookup, rulings, plain-language, checklists, standards, jury-instructions, rulebooks, cross-discipline]
keywords: [rule lookup, decision tables, obligation words, exception placement, interpretation channels, rapid rulings, cognitive aids, find-then-explain testing, Aevor]
created: 2026-12-03
updated: 2026-12-03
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

# Research State Snapshot

- **Theory Version:** TH-COMM-2026-0001 (conditional fit), unchanged. This
  package adds a cross-discipline application.
- **Knowledge Base Version:** not established.
- **Highest Confidence Areas:**
  - Only "must" and "may" carry a consistent sense of obligation (measured).
  - Decision formats beat prose for rules with exceptions or "or", after
    first use (measured in the laboratory).
  - A rule document changes practice only when placed and rehearsed
    (measured in medicine).
- **Lowest Confidence Areas:** whether any rapid-ruling protocol works. All
  fields use these protocols, and none has measured them.
- **Largest Remaining Unknown:** whether the laboratory format effects hold
  in a rulebook at a game table (EX-COMM-2026-9D96).
- **Active Research Streams:** this package and the rulebook stream
  (RP-COMM-2026-9D88). The P0 portfolio is unaffected.
- **Recently Invalidated Ideas:**
  - "question-form headings speed lookup";
  - "plain rewriting removes complexity";
  - "the SRE playbook 3x figure is evidence".
- **Priority Changes:** EX-COMM-2026-9D96 joins EX-COMM-2026-C78D as this
  stream's discriminating step. It is gated by RQ-COMM-004.

# Executive Summary

The question was how to write rules plainly, make them fast to find, and
settle rules questions quickly. Medicine, engineering, law and sport all face
the same problem as a rulebook mid-session, so the evidence was gathered
from all of them. Four research passes produced about 100 sources. Each was
recorded with the outcome it *actually* measured and how far it was
verified. Nine high-consequence claims were re-checked against primary text.

**Strongest measured findings:**

1. **Obligation words.** Only "must" and "may" were read consistently.
   "Should" and similar terms varied widely between readers (Lomotan 2010;
   EV-COMM-2026-95FE).
2. **Format follows logic.** For conditional rules, decision tables and
   flowcharts beat prose on accuracy and speed. The gain grows with "or",
   negation and nesting, vanishes for simple "and" rules, and reverses on
   first exposure (Holland & Rose 1981; Wright & Reid 1973; Kammann 1975;
   EV-COMM-2026-ADFB). Simplified English likewise helped only complex
   procedures (EV-COMM-2026-FD89).
3. **Lookup must be nearly free.** People use imperfect memory when lookup
   costs even slightly more (Gray & Fu 2004). Two people pick the same term
   less than 20% of the time, and aliases multiply access (Furnas 1987).
   About half of clinicians' questions are never looked up
   (EV-COMM-2026-4505, B3F4).
4. **The document is not the intervention.** Simple, accurate rules changed
   clinical practice only with local implementation. Education alone and
   mandates without verified use showed no change. Aids on hand went unused
   until someone was named to read them (EV-COMM-2026-12E0, AC26).
5. **Plain legal language helps, including experts, but does not remove
   conceptual difficulty.** Comprehension gains appeared in every
   jury-instruction study located, and lawyers did better with plain
   versions too. Tax rewrites saved no measurable time (EV-COMM-2026-C066).

**Strongest convergent convention (unmeasured):** every field that rules
live has built the same toolkit:

- a scoped precedence rule ("specific governs general, only for the rule it
  addresses");
- a single decider who must decide;
- a provisional ruling with play continuing and review later;
- finality ("the wrong ruling stands");
- a formal interpretation channel with yes/no questions, fixed statuses and
  dated publication;
- periodic promotion of interpretations back into the text, to avoid golf's
  "hidden rules".

No field publishes data on how well these work (EV-COMM-2026-DF3E, 5864).

**Demonstration finding (text observation):** writing a rule as a decision
table exposed two undecided branches in a specification that had passed a
prose conformance check. It also exposed an unevenly applied check in
WI-0012's own demonstration.

The deliverables are:

- a playbook with a one-page pass;
- a cross-discipline register;
- a format demonstration with a table ruling card;
- a runnable lookup test;
- an Aevor application with three choices.

Confidence is Medium (0.55 judgment) for the writing and format findings,
and Low for anything about ruling protocols or rulebook-specific effects.

# Original Objective

The user's request: research explaining rules plainly and for fast lookup,
and how to resolve rules questions quickly, expanding outside games into
disciplines such as engineering and medicine.

## Success Criterion

- Every source row names its measured outcome and verification status.
- The playbook labels every move.
- The demonstration passes conformance.
- The test is runnable.
- The Aevor conclusions are kept separate.

# Scope

## Included

See `MS-COMM-2026-940A`. The sources are in
`research/analyses/rule-lookup/CROSS-DISCIPLINE-REGISTER.md`.

## Excluded

- Participant data.
- Legal advice.
- Paywalled standard text, marked secondary where used.
- Aevor rule changes.

## Scope Changes

- Law and sport were added alongside the requested engineering and
  medicine, because they hold the clearest live-ruling institutions.
- Software documentation was included only as far as it bears on reference
  use.

# Repository Context

- **RP-COMM-2026-9D88 and HY-COMM-2026-77D1:** this package supplies
  cross-discipline support for their reference and layering claims, and a
  test of the lookup clause.
- **HY-COMM-2026-0002 and EV-COMM-2026-0004/0005:** consistent with them.
  Plain language helps on measured comprehension, but not universally, and
  not against conceptual difficulty.
- **HY-COMM-2026-0003:** outcomes are measured separately. EX-9D96 scores
  find, explain, time, confidence and recall separately.

# Current Understanding

A rule is used well when four things hold:

1. **It is decidable**, with a trigger the reader can check, and written
   affirmatively with closed obligation words.
2. **It is reachable**, through the reader's own vocabulary, with its
   exceptions where the reader lands.
3. **It is in a format matched to its logic:** prose for simple
   conjunctions, a table for exceptions and "or", and a short sentence when
   it must be remembered.
4. **It is present and rehearsed** at the point of decision.

When the text still doesn't settle a question live, fields stop reading and
switch to institution: precedence, a decider, a provisional ruling, and
finality. They defer accuracy to a review channel that feeds back into the
text.

# Key Discoveries

1. **"Must" and "may" are the only reliable obligation words** (MED-27,
   re-checked). Standards bodies independently close the verb set (ENG-09,
   ENG-11, ENG-15).
2. **The decision-format advantage is logic-dependent and costs extra on
   first use** (COG-04). Tables are worse for later recall (COG-01).
3. **Vocabulary mismatch is the hidden lookup failure** (COG-16, MED-07).
   Aviation guidance already requires indexing every name for a procedure
   (ENG-05, re-checked).
4. **Question-form headings are not supported** (COG-13).
5. **Exceptions belong right after the rule, and a pile of them signals a
   bad base rule** (NEC Style Manual, re-checked).
6. **Rules must not hide in notes or examples** (ISO §24.5/§25.5; NEC
   §2.1.10).
7. **Live ruling is an institution, not a text** (golf Rule 20, re-checked;
   the VAR principles; Magic's Head Judge; chess arbiters).
8. **Interpretation channels share a format:** yes/no, one section, one
   edition, no new requirements, fixed statuses (ENG-10, ENG-12, ENG-13).
9. **Documents unused are documents useless:** 22–33% use of aids on hand,
   and 54% use in real crises (MED-10, MED-13).
10. **A decision table works as a specification check** (demonstration,
    text observation).

# Evidence Registry

| ID | Claim/Observation | Source and Method | Supports/Contradicts | Quality and Limits |
|---|---|---|---|---|
| EV-COMM-2026-B3F4 | Point-of-care questions: pursuit, time, barriers | Observational studies, a systematic review | HY-2436 | Medium; no format comparison |
| EV-COMM-2026-AC26 | Cognitive aids, reader role, read-back, embedded decider | Simulation RCTs, reviews, programme evaluations | HY-DE95, HY-51DA, HY-7749 | Medium; simulation; aid vs none |
| EV-COMM-2026-12E0 | Document versus implementation | Before/after studies, natural experiment, surveys | HY-7749 | Medium; non-comparable designs |
| EV-COMM-2026-95FE | Obligation words, layered labels, find-then-explain testing, GLIA | Survey, RCTs, regulation, user tests | HY-2436, HY-77D1, HY-CFF5 | Medium; mostly preference for layering |
| EV-COMM-2026-ADFB | Decision formats vs prose; negation; condition order | Laboratory experiments | HY-DE95, HY-40F3 | Medium; artificial rules |
| EV-COMM-2026-4505 | Lookup cost, vocabulary, indexes, headings, interruption | Experiments, surveys, theory | HY-2436, HY-7749, HY-40F3 | Medium; non-rule domains |
| EV-COMM-2026-DF3E | Rapid-ruling designs in sport and games | Primary rule texts | HY-51DA, HY-77D1 | High as text; no outcomes |
| EV-COMM-2026-C066 | Plain legal language: gains and limits | Experiments, evaluations, drafting guidance | HY-2436, HY-7749, HY-0002 | Medium; comprehension only |
| EV-COMM-2026-494B | Aviation and nuclear procedure design | Guidance, field study, document audit, two experiments | HY-DE95, HY-40F3, HY-2436 | Medium; trained crews |
| EV-COMM-2026-5864 | Normative verbs, exception and note placement, interpretation channels | Standards texts | HY-51DA, HY-2436 | High as text; convention only |
| EV-COMM-2026-FD89 | Simplified English outcomes; documentation use | Experiments, observational study | HY-DE95, HY-77D1 | Medium; single domains |

# Hypothesis Registry

| ID | Statement | Evidence For | Evidence Against | Unknowns | Confidence | Disposition | Implications |
|---|---|---|---|---|---|---|---|
| HY-COMM-2026-DE95 | Decision tables beat prose on exception or "or" questions after first use, not on simple ones | ADFB, FD89, AC26, 494B | first-use reversal (as a condition); MED-11 | effect in rulebooks | Medium 0.55 | proposed | playbook §2.1; EX-9D96 |
| HY-COMM-2026-2436 | Findability depends on vocabulary, headings and exception placement more than readability | 4505, 95FE, 494B, 5864, B3F4 | none | size vs readability | Medium 0.5 | proposed | playbook §2.2–2.3 |
| HY-COMM-2026-51DA | A written rapid-ruling protocol settles live questions faster without lowering fairness | DF3E, 5864, C066, AC26 | none (unmeasured) | everything | Low 0.35 | proposed | playbook §3; table study |
| HY-COMM-2026-7749 | A better reference changes play only when present and rehearsed | 12E0, AC26, 4505, C066 | none | game transfer | Medium 0.55 | proposed | playbook §4 |
| HY-COMM-2026-40F3 | Campaign rules need a memory sentence and a consultation table | ADFB, 494B, 4505 | ENG-04 practice | recall over sessions | Low 0.4 | proposed | playbook §2.8; Aevor choice 1 |

# Failed Assumptions

| Assumption | Why plausible | Challenge and counterexample | Provisional conclusion | What could change it |
|---|---|---|---|---|
| Question headings speed lookup | Widely recommended; physicians ask for question-shaped resources | No general advantage in nine experiments (COG-13) | Not recommended | A rulebook test |
| Plain rewriting removes complexity | Comprehension gains in law | Tax rewrites; Masson & Waldron (LAW-07, LAW-12, LAW-13) | Plain wording plus flagging the concept | — |
| Tables are always better | Strong laboratory effect | No gain for simple rules; reversal on first use; worse recall (COG-01, COG-04) | Format by logic; two forms | EX-9D96 |
| Distributing a better reference fixes misapplication | Intuitive | Ottawa education-only null; 22–33% aid use (MED-10, MED-20) | Place and rehearse | A table study |
| Universally adopted ruling protocols must be proven | Adoption everywhere | No field publishes outcome data | Convention only | A table study |
| A prose conformance check catches omissions | WI-0012 relied on it | It caught C's R7 omission but passed A's identical one | Use a table as a second check | — |

# Open Questions

1. Do laboratory format effects survive in a real rulebook, where readers
   must also find the page?
2. Do player-vocabulary aliases raise find rates more than rewriting?
3. Does a ruling protocol shorten interruptions without lowering fairness?
4. Read-do or do-confirm for game procedures? This is untested even in
   aviation.
5. How large is the first-use cost of tables, and does a one-line "how to
   read this" remove it?

# Recommended Next Research

1. **EX-COMM-2026-9D96:** a pilot of 12, then 36 or more, after the
   RQ-COMM-004 gate.
2. **An index-alias study (HY-2436):** collect 30 real rules questions from
   forums and tables, and test find rates with and without aliases.
3. **A table-observation study (HY-51DA, HY-7749):** six or more groups,
   with the ruling card versus without, and the reference sheet present and
   rehearsed versus not.

# Research Backlog

- Read the paywalled standards first-hand: ANSI Z535.6, ASD-STE100 and
  ISO from an official copy.
- Obtain the full texts of Wright & Reid 1973 and Charrow & Charrow 1979.
- Look for internal dispute data from organized play programs (Magic
  judges, golf committees).
- Survey errata practice in published tabletop RPGs.

# Suggested Specialized Research Agents

- **Lookup-test facilitator:** runs EX-9D96.
- **Rulings ethnographer:** observes table disputes.
- **Standards librarian:** obtains official copies of paywalled standards.

# Parallel Research Opportunities

- The index-alias study can run with EX-9D96, using the same participants
  on a separate day.
- Aevor's existing playtest can key logged lookups to specification lines
  at no cost.

# Risks

- **Promoting convention to evidence.** Mitigated by labeling each source
  in the register and each move in the playbook.
- **Transfer from high-stakes, trained settings to play.** Mitigated by
  limits stated per move.
- **Secondary-source dependence** for some landmark studies (marked S).
- **Analyst bias in the demonstration.** Mitigated by conformance tables
  and a blinded scorer in EX-9D96.

# Cross-Discipline Opportunities

- Medical leaflet testing protocols could be run on rulebooks directly.
- Rulebook interpretation logs could adopt the IETF and ASME statuses.
- Game "golden rules" give legal drafting a compact model of scoped
  precedence.

# Knowledge Relationships

- **Extends:** RP-COMM-2026-9D88, HY-COMM-2026-77D1 and HY-COMM-2026-CFF5.
- **Consistent with:** HY-COMM-2026-0002, EV-COMM-2026-0004/0005 and
  HY-COMM-2026-0003.
- **Feeds:** RQ-COMM-014 (rulebook stream), widened here to cover lookup and
  rulings.

# Theory Impact Assessment

Supports TH-COMM-2026-0001. The right form of a rule depends on the reader's
situation: consulting or remembering, simple or exception-bearing logic,
live or after the fact. No theory change without reader evidence.

# Research Quality Metrics

- **Domain passes:** 4.
- **Sources:** about 100. In the register: 35 medicine, 24 engineering,
  13 law, 11 sport/games and 21 cognition rows.
- **Verification:** each row is marked P, A, S or U. U rows are never used
  as support.
- **High-consequence claims re-checked by the analyst:** 9 (register §6).
- **Common claims corrected:** 8 (register §7).
- **Second coder:** none (debt).
- **Participant data:** none.

# Research Debt

- No second coder.
- Several landmark studies are secondary only.
- Paywalled standards were read second-hand.
- The ruling-card wording is untested.
- The demonstration's first-use cost is not measured.

# Repository Updates

**Created:**

- `MS-COMM-2026-940A`;
- this REP;
- `JR-COMM-2026-4AD6`;
- `EX-COMM-2026-9D96`;
- 11 evidence records;
- 5 hypotheses;
- `research/analyses/rule-lookup/` (register, playbook, demonstration,
  Aevor application).

**Modified:**

- `context/CURRENT-STATE.md`;
- `context/RESEARCH-QUEUE.md`;
- `research/frontier/PORTFOLIO-ROADMAP.md`;
- `HANDOFF.md`;
- registries (generated).

**Unchanged:** the WI-0012 files (its R7 inconsistency is corrected in the
new demonstration, not in place), the theory, and agent-context.

# Website Updates

The research publisher picks up `research/**/*.md`. No configuration
change.

# AI Consumption Notes

- Use the playbook's labels. Never present a ruling-protocol move as
  measured.
- Do not cite the SRE 3x figure or the Kimble comprehension percentages as
  evidence.
- Aevor conclusions live only in `rule-lookup/AEVOR-APPLICATION.md` and
  `ttrpg-rulebooks/AEVOR-APPLICATION.md`.
- Never enter simulated responses into EX-9D96.

# Handoff Instructions

Start with the playbook and its one-page pass, then the register. To
continue, prepare the EX-9D96 materials (print-ready pages for P, E, T and
the filler rule), clear RQ-COMM-004, and run the 12-reader pilot.

# Research Journal

`JR-COMM-2026-4AD6`.

# Appendix

## Artifacts

- `research/analyses/rule-lookup/CROSS-DISCIPLINE-REGISTER.md`
- `research/analyses/rule-lookup/PLAYBOOK.md`
- `research/analyses/rule-lookup/LOOKUP-DEMONSTRATION.md`
- `research/analyses/rule-lookup/AEVOR-APPLICATION.md`
- `research/experiments/EX-COMM-2026-9D96--rule-lookup-format-test.md`

# Completion Checklist

- [x] Four domain passes with outcomes and verification status per source
- [x] High-consequence claims re-checked against primary text
- [x] Playbook with labeled moves and a one-page pass
- [x] Demonstration with conformance checks
- [x] Runnable lookup test (proposed; not run)
- [x] Aevor application kept separate
- [x] Index and registries updated
