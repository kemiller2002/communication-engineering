---
id: RP-COMM-2026-9D88
identifier: RP-COMM-2026-9D88
title: Tabletop RPG rulebooks - voluntary reading, teaching play, and live rulings
research_area: comparative-communication
discipline: [technical-communication, instructional-design, game-studies, reading-psychology, editing]
author_agent: claude-code
version: 1.0.0
status: review
confidence: medium
completion: complete
priority: medium
related_projects: [PROJECT-CHARTER-communication-engineering]
related_documents: [MS-COMM-2026-74F9, JR-COMM-2026-6B58, EX-COMM-2026-C78D, HY-COMM-2026-CA84, HY-COMM-2026-CEE9, HY-COMM-2026-77D1, HY-COMM-2026-915E, HY-COMM-2026-CFF5, HY-COMM-2026-45A8, HY-COMM-2026-0003, TH-COMM-2026-0001]
supersedes: []
superseded_by: []
tags: [rulebooks, ttrpg, engagement, curiosity, examples, reference, lookup, editing]
keywords: [tabletop role-playing games, rulebook writing, voluntary continuation, worked examples, exception placement, teach and reference layers, Aevor]
created: 2026-12-03
updated: 2026-12-03
provenance:
  contributions:
    EXE-20261203T141133358Z-b1d39e28:
      operations: [created]
      at: 2026-12-03T14:33:05.000Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
      reason: "TTRPG rulebook engagement research (WI-0012)"
---

# Research State Snapshot

- **Theory Version:** TH-COMM-2026-0001 (conditional fit), unchanged; this
  package adds a domain application.
- **Knowledge Base Version:** not established.
- **Highest Confidence Areas:**
  - exception placement as a lookup risk;
  - drift between teach and reference layers;
  - distance to the first choice varies independently of book length.

  All three rest on text observations repeated across several texts.
- **Lowest Confidence Areas:** whether any writing move raises voluntary
  continuation. No study measured it, and no reader has been tested.
- **Largest Remaining Unknown:** whether consequence-first, choice-staged
  explanations raise continuation without lowering comprehension
  (HY-COMM-2026-CA84).
- **Active Research Streams:** this package; the operational preflight
  stream and the P0 portfolio are unaffected.
- **Recently Invalidated Ideas:**
  - "compact books reach play faster";
  - "exceptions must sit with the general rule to be findable";
  - "clarity and interest compete".
- **Priority Changes:** the participant reader test `EX-COMM-2026-C78D`
  becomes this stream's discriminating step. It is gated by RQ-COMM-004.

# Executive Summary

The question was how to write tabletop RPG rulebooks that people choose to
keep reading, that teach play, and that remain usable for a ruling
mid-session. Fifteen legally accessible texts from ten games were
close-read. They include:

- dense reference games (D&D 2014/2024, Pathfinder 2e legacy and Remaster);
- voiced games (Blades, Dungeon World);
- teach-through-play games (Lady Blackbird, Alone Against the Flames);
- concise games (Lasers & Feelings, Cairn 1e/2e);
- a compact/parent pair (Fate Accelerated / Fate Core);
- a layered game (Ironsworn).

The readings were checked against 31 abstract-verified studies. Opening
routes were traced for all texts, and a mid-book procedure and an
exception lookup for a matched subset.

**Strongest supported finding (repeated text observation):** a rule is
reliably findable mid-session only if its exception appears in every entry
a disputing player might open, or is linked in both directions, or is
repeated where the exceptional action is used. In the corpus, the entry
for the *exceptional thing* always held the answer. The entry for the
*general mechanic* often did not:

- D&D 2024 Opportunity Attacks;
- Pathfinder Reactive Strike;
- Call of Cthulhu pushing;
- Ironsworn burning momentum, via its index.

Drift between the teaching and reference versions of the same rule was the
most frequent defect, and appeared in nearly every multi-layer text
[EV-COMM-2026-5327; F21D; A405; 8B01; 2532].

**Answer to the central question (mechanism plus repeated observation, not
a demonstrated effect):** readers who already understand a paragraph read
on when it leaves a nameable, nearly answerable question about a
consequence or choice, the question bears on something they imagine doing,
and the next paragraph answers it [EV-COMM-2026-795A; HY-COMM-2026-CA84].
Withholding becomes confusion when the reader cannot name what is missing,
for example through forward references, undefined terms, or questions
never answered.

**Disagreements and uncertainties:**

- Interest-raising detail can harm learning when it is irrelevant
  [EV-COMM-2026-B741].
- Voiced, vivid passages can carry misreadings past attentive readers
  [EV-COMM-2026-8B01; A13C].
- No study located measured voluntary continued reading of instructional
  text, and none tested rulebook learning or lookup.

Confidence is Medium (0.55 judgment) for the textual findings and Low for
any reader-behavior claim. The package therefore ends in an author's guide
whose recommendations carry evidence labels, a controlled demonstration,
and a runnable reader test.

# Original Objective

Produce an evidence-backed rulebook writing guide for authors drafting and
editors cutting, moving or rewriting. Treat engagement as an outcome
distinct from comprehension, and look for divergence in both directions.

## Success Criterion

Every claim about a text has an edition-specific location. Each technique
names its move, mechanism, helping and failing circumstances, and a test.
Demonstrations pass a specification conformance check. The reader test is
runnable. An Aevor application stays separate from the general findings.

# Scope

## Included

See `MS-COMM-2026-74F9`. The corpus is in
`research/analyses/ttrpg-rulebooks/CORPUS-AND-EVIDENCE-REGISTER.md` §2.

## Excluded

- Enjoyment inferred from sales, awards, layout or accuracy.
- Participant data.
- Print-only and paid texts: the Keeper Rulebook, the PF Beginner Box, the
  Blades print setting chapters, and MÖRK BORG (the download failed).
- Old-School Essentials, which could only be seen second-hand.

## Scope Changes

- MÖRK BORG and Old-School Essentials were planned as layout-dependence
  cases but could not be read first-hand. Layout claims rest instead on
  SRD residues and PDF extraction (O-33–O-40).
- Apocalypse World 2e was replaced by Dungeon World as the open
  PbtA-family voiced text.

# Repository Context

- **HY-COMM-2026-CFF5** (overview plus reference layers): extended to
  rulebooks by HY-COMM-2026-77D1.
- **HY-COMM-2026-45A8** (inference contract): informs the distinction
  between curiosity-producing and confusing withholding.
- **HY-COMM-2026-0003 and EV-COMM-2026-0009** (separate outcome vector;
  subjective/objective divergence): extended by HY-COMM-2026-915E.
- **Agent-context anti-patterns** ("engagement-as-success", "example
  capture", "compression amputation", "specification dumping") were each
  observed in rulebook form. This package does not treat engagement as
  success. It measures continuation *beside* comprehension, transfer and
  lookup.

# Current Understanding

A rulebook serves four readers with different needs:

- **Curious newcomer:** needs a choice they can feel.
- **First-session player:** needs to make one decision with stakes.
- **Teaching GM:** needs a procedure that can be said aloud, plus the first
  misunderstanding.
- **Returning player:** needs the exception in the entry they open.

One passage rarely serves all four. Teaching text and reference text are
different instruments, and they must be generated from a single
specification or they drift.

Engagement within a passage comes mostly from questions the passage opens
and promptly closes. Those questions are about consequences, trade-offs and
choices, not about lore. Setting earns its place when it supplies the stakes
or the reason for a rule.

# Key Discoveries

1. **Distance to the first meaningful choice ranges from about 150 words
   to 192 pages, and does not follow length.** The compact Fate Accelerated
   is slower to its first outcome than Fate Core [EV-COMM-2026-A405;
   register T-A].
2. **Openings that pull forward close the gaps they open.** Lady
   Blackbird's p. 1 questions become its p. 9 obstacle numbers. The 2014
   D&D example of play shows a roll with no target and leaves a player's
   question unanswered [EV-COMM-2026-BBDB; 5327].
3. **The best examples state a counterfactual.** Pathfinder's chimera swim,
   Ironsworn's burn, Cairn 2e's "one point fewer", Fate Core's Cynere. Most
   corpus examples show one outcome [EV-COMM-2026-F21D; 2532; A13C].
4. **Recurring characters help through relationship payoff and cost through
   numeric recall** (Fate Core's Zird rename against the Og stress example)
   [EV-COMM-2026-A405].
5. **Exception placement decides lookup success.** Co-location (Blades,
   D&D 2014) and repetition at the point of use (Ironsworn) both work.
   One-way links and general entries without the exception fail
   [register T-C].
6. **Teach/reference drift is pervasive.** It includes summary versus
   detail, two pages, two "identical" texts, and silent edition changes.
   Perfect consistency is not sufficient, since a reader was still confused
   by repetition [O-26–O-31].
7. **Voice can misstate numbers and limits** (Blades' "50%"), while precise
   verbs in voice carry rules well [EV-COMM-2026-8B01].
8. **Teach-through-play delivers early choices but under-teaches general
   rules.** Alone Against the Flames needs the Quick-Start for push costs,
   and has no Luck spending [EV-COMM-2026-BBDB].
9. **Revision trades examples for precision.** Cairn 2e settled its open
   questions and moved its examples out of the core [EV-COMM-2026-2532].
10. **The empirical gap is real.** Curiosity and interest research gives
    mechanisms and a measurement paradigm (free-choice time, recorded
    before self-report), but no study of continued reading of instructional
    text [EV-COMM-2026-795A].

# Evidence Registry

| ID | Claim/Observation | Source and Method | Supports/Contradicts | Quality and Limits |
|---|---|---|---|---|
| EV-COMM-2026-5327 | D&D 2014 vs 2024 opening, rest, exception placement, drift | Official PDFs; close reading; key pages re-checked | HY-77D1, HY-CA84, HY-915E | High textual; SRD lacks Free Rules opening |
| EV-COMM-2026-F21D | PF2 counterfactual example; one-way exception link; silent change | Official PRD (AoN) | HY-CEE9, HY-77D1 | High textual; print not read |
| EV-COMM-2026-A405 | FAE slower and drifts from Fate Core; recurring-cast payoff and recall cost | Official SRD | HY-77D1, HY-915E | High textual; SRD insertions |
| EV-COMM-2026-8B01 | Blades/DW fast routes, co-located exceptions, misleading voice | SRDs | HY-915E, HY-CA84, HY-77D1 | High textual; no setting chapters |
| EV-COMM-2026-BBDB | Teach-through-play and one-page texts | Official free PDFs | HY-CA84, HY-77D1 | High textual; Keeper Rulebook unread |
| EV-COMM-2026-2532 | Ironsworn point-of-use exceptions; Cairn clarity vs examples | Official downloads and HTML | HY-77D1 (qualifies), HY-CEE9 | High textual |
| EV-COMM-2026-795A | Curiosity and interest mechanisms; no continuation measure exists | Abstracts; Crossref | HY-CA84, HY-915E | Medium; trivia and self-report |
| EV-COMM-2026-B741 | Seductive details reduce recall and transfer | Experiments, meta-analyses | HY-CA84 | Medium; cognitive outcomes only |
| EV-COMM-2026-A13C | Contrasting cases, fading, expertise reversal, personalization limits | Meta-analyses, experiments | HY-CEE9, HY-77D1, HY-915E | Medium; non-game domains |
| EV-COMM-2026-BFB8 | Minimalism, browse-based lookup, split reference convention | Experiments, practitioner documents | HY-77D1, HY-CFF5 | Medium-low; dated, designer-run |

# Hypothesis Registry

| ID | Statement | Evidence For | Evidence Against | Unknowns | Confidence | Disposition | Implications |
|---|---|---|---|---|---|---|---|
| HY-COMM-2026-CA84 | Consequence-first, choice-staged explanations raise continuation without comprehension loss | fast-route texts; curiosity mechanism | none direct | any continuation effect | Low 0.35 | proposed | guide B1; test first |
| HY-COMM-2026-CEE9 | Counterfactual choice examples improve transfer | case-comparison literature; corpus models | Sweller & Cooper no-transfer result (limits single examples) | size on rules | Medium 0.45 | proposed | guide B2 |
| HY-COMM-2026-77D1 | Single-spec teach and reference layers improve lookup and prevent drift | pervasive drift; exception placement | Lady Blackbird confusion; Ironsworn repetition works | lookup effect | Medium 0.5 (drift), Low (lookup) | proposed | guide D1–D5 |
| HY-COMM-2026-915E | Engagement and rule accuracy dissociate | misleading voice; inert clarity; EV-0009 | none | proportions | Medium 0.5 | proposed | measure separately |

# Failed Assumptions

| Assumption | Why plausible | Challenge and counterexample | Provisional conclusion | What could change it |
|---|---|---|---|---|
| A compact book reaches play faster | fewer words | FAE is slower than Fate Core to its first outcome | rejected as a rule | broader compact/parent sample |
| Exceptions must sit beside the rule to be found | co-location works in Blades | Ironsworn repeats the exception at the point of use and works | narrowed: co-locate *or* repeat where used *or* link both ways | observed lookups |
| Clarity competes with interest | "dry rules" folk belief | ease of comprehension was the strongest source of reported interest (L-07) | rejected as general | reader test |
| Voice makes rules memorable and accurate | conversational-style gains | voice misstated a probability; conversational style did not raise interest (L-19) | voice for frame, not numbers | reader test |
| Teach-through-play replaces a rules text | Alone Against the Flames works solo | push costs and Luck spending are absent; depends on the Quick-Start | needs a general-rule layer | full Keeper Rulebook comparison |
| Repeating a summary everywhere prevents confusion | zero drift | one reader confused by 11 identical copies | consistency necessary, not sufficient | reader study |
| Sales or awards indicate reading pleasure | proxy convenience | excluded by method | not used | none |

# Open Questions

1. Does any writing move raise voluntary continuation, and for whom?
2. Do setting-motivated readers continue more after setting-first openings?
3. Which entry do disputing players open first: the general mechanic or the
   exceptional thing?
4. Do recurring characters' attachment benefits outweigh recall costs over
   a campaign?
5. How does voice perform over hours of reading, beyond the 35-minute
   lessons studied?

# Recommended Next Research

1. Run `EX-COMM-2026-C78D`: a pilot of 8 readers, then at least 32, after
   the RQ-COMM-004 gate.
2. A documentation audit for HY-77D1: change one value in a multi-layer
   rule set, then count mismatches with and without a conformance check.
3. Observe real lookups: record which entry players open first during
   disputes at three or more tables.

# Research Backlog

- Read paid and print texts to fill the gaps: the Keeper Rulebook, the
  Blades print book, MÖRK BORG, and the PF Beginner Box.
- Add non-English and non-Anglophone texts.
- Recode the opening routes with a second coder.
- Run a delayed-session lookup test for campaign play.

# Suggested Specialized Research Agents

- **Reader-test facilitator:** runs the pilot and freezes the continuation
  texts.
- **Lookup ethnographer:** observes actual-play disputes.
- **Print-corpus reader:** handles legally purchased print books, with page
  locations.

# Parallel Research Opportunities

- The documentation audit and the lookup observation can run alongside the
  reader test.
- Aevor drafting can use the guide while the test runs, provided every
  choice is labeled provisional.

# Risks

- Over-promoting text observations into rules of thumb. Mitigated by the
  evidence labels in the guide.
- The corpus skews toward free, independent, articulate-designer texts.
- Reader accounts come from enthusiasts.
- The analyst knew the expected direction when writing the demonstrations.
  Mitigated by conformance tables and a blinded test.

# Cross-Discipline Opportunities

- Board-game learn-to-play and reference splits.
- Software tutorials versus reference (minimalism; Diátaxis as practitioner
  framing).
- Legal codes, where an exception lives under the exceptional provision.
- Game-studies scholarship on paratexts (L-29) and social rules (L-31).

# Knowledge Relationships

- **Extends:** HY-COMM-2026-CFF5 (via HY-77D1); HY-COMM-2026-0003 and
  EV-COMM-2026-0009 (via HY-915E).
- **Applies:** TH-COMM-2026-0001 (conditional fit, here by reader
  situation); HY-COMM-2026-45A8 (inference contract, here as productive
  versus confusing withholding).
- **Feeds:** a candidate new research question RQ-COMM-014 (portfolio).

# Theory Impact Assessment

Supports TH-COMM-2026-0001: the same rule needs different architecture for
different reader situations. No theory change is warranted without reader
evidence.

# Research Quality Metrics

- **Texts close-read:** 15 (10 games).
- **Comparison pairs:** 5.
- **Opening traces:** 14.
- **Matched mid-book traces:** 10.
- **Exception lookups:** 11.
- **Sources:** 31 abstract or full-text verified; 10 citation-only, used
  only where marked.
- **High-consequence claims re-checked against source text:** 6.
- **Second coder:** none (debt).
- **Participant data:** none.

# Research Debt

- No second coder.
- Word counts are approximate.
- Several register locations are recorded from research-pass notes rather
  than re-read.
- Three literature figures are secondary.
- The setting-as-explanation question is untested for Blades.

# Repository Updates

**Created:**

- `MS-COMM-2026-74F9`;
- this REP;
- `JR-COMM-2026-6B58`;
- `EX-COMM-2026-C78D`;
- 10 evidence records;
- 4 hypotheses;
- `research/analyses/ttrpg-rulebooks/` (register, guide, demonstration,
  Aevor application).

**Modified:**

- `context/CURRENT-STATE.md`;
- `context/RESEARCH-QUEUE.md`;
- `research/frontier/PORTFOLIO-ROADMAP.md`;
- `HANDOFF.md`;
- registries (generated).

**Unchanged:** the theory, agent-context and prior records.

# Website Updates

The research publisher picks up `research/**/*.md`. No configuration
change.

# AI Consumption Notes

- Use the guide's evidence labels. Do not present any recommendation as
  increasing continued reading.
- Aevor conclusions live only in `AEVOR-APPLICATION.md`.
- Never enter simulated reader responses into `EX-COMM-2026-C78D`.

# Handoff Instructions

Start with the guide, then the register. To continue the research, prepare
the reader-test materials: freeze the continuation texts and draft the
filler rules. Then clear the RQ-COMM-004 gate and run the 8-reader pilot.

# Research Journal

`JR-COMM-2026-6B58`.

# Appendix

## Artifacts

- `research/analyses/ttrpg-rulebooks/CORPUS-AND-EVIDENCE-REGISTER.md`
- `research/analyses/ttrpg-rulebooks/AUTHORS-GUIDE.md`
- `research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md`
- `research/analyses/ttrpg-rulebooks/AEVOR-APPLICATION.md`
- `research/experiments/EX-COMM-2026-C78D--rulebook-passage-reader-test.md`

# Completion Checklist

- [x] Corpus with edition-specific citations and access limits
- [x] Opening traces for all texts; mid-book and lookup traces for the
      matched subset
- [x] Literature with outcomes verified
- [x] Two controlled demonstrations with specifications and conformance
      checks
- [x] Runnable reader test (proposed; not run)
- [x] Author's guide with one-page editorial pass
- [x] Aevor application kept separate
- [x] Index and registries updated
