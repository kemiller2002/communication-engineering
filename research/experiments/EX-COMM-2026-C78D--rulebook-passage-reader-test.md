---
id: EX-COMM-2026-C78D
title: Rulebook passage reader test - continuation, enjoyment, comprehension, transfer, and lookup
research_area: communication-measurement
status: proposed
created: 2026-12-03
author_agent: claude-code
tests_hypotheses: [HY-COMM-2026-CA84, HY-COMM-2026-CEE9, HY-COMM-2026-77D1, HY-COMM-2026-915E]
related_theories: [TH-COMM-2026-0001]
inputs: [research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md]
outputs: []
related_documents: [RP-COMM-2026-9D88, MS-COMM-2026-74F9, HY-COMM-2026-0003, HY-COMM-2026-CFF5]
tags: [reader-test, rulebooks, engagement, comprehension, transfer, lookup, preregistration-draft]
provenance:
  contributions:
    EXE-20261203T141133358Z-b1d39e28:
      operations: [created]
      at: 2026-12-03T14:33:06.000Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
      reason: "TTRPG rulebook engagement research (WI-0012)"
---

# Experiment

**Status: proposed. Nobody has run it, and this file contains no results.**
No simulated or model-generated reader reactions may be entered as results.
Before recruiting, the facilitator must complete the repository's
ethics/privacy gate for participant work (RQ-COMM-004; see
`context/RESEARCH-QUEUE.md`). The test is minimal-risk, and it collects only
gaming experience and responses.

## Research question

When two first-read rule explanations state the same mechanic, does one that
leads with a consequence and stages a choice (treatment B) make readers more
willing to continue reading than an accurate procedure-first draft (treatment
C)? Does it do so without lowering comprehension or transfer? Separately, does
a compact reference entry (treatment A) improve live lookup?

## Hypotheses tested

- **HY-COMM-2026-CA84:** B raises voluntary continuation over C, and
  comprehension is not inferior.
- **HY-COMM-2026-CEE9:** B's choice-staging, counterfactual example improves
  transfer to a new situation over C's single-outcome example.
- **HY-COMM-2026-77D1:** a packet with A-style reference entries improves
  lookup accuracy and/or time over a packet with teaching prose only.
- **HY-COMM-2026-915E:** continuation/enjoyment and comprehension/transfer
  will not move together for every reader and passage. Report the
  cross-tabulation regardless of the main result.

## Variables

| Kind | Variable | Levels / measure |
|---|---|---|
| Independent (within reader) | First-read treatment | B or C (each reader gets one rule in B and the other in C) |
| Independent (within reader) | Rule | Lend a Hand (ordinary, hypothetical) / Resolve (Aevor, cost and uncertainty) |
| Independent (between readers) | Lookup packet | with A reference entries / prose only |
| Counterbalancing | Order | which rule is read first |
| Stratifier | Experience | newcomer (0 sessions ever) / player (≥1 session) |
| Outcome 1 | **Voluntary continuation** | chose to open the optional next section (yes/no); seconds spent if yes |
| Outcome 2 | **Enjoyment** | three 1–5 items, asked only after outcome 1 is recorded |
| Outcome 3 | **Comprehension** | 4 items per rule, keyed to specification lines (0–4) |
| Outcome 4 | **Transfer** | 1 new situation per rule, rubric 0–3 |
| Outcome 5 | **Lookup** | found the rule (y/n); seconds to find; ruling correct (y/n) |

Do not combine these outcomes into one score. The repository's measurement
rules (HY-COMM-2026-0003, EV-COMM-2026-0009) and its "single-score
communication quality" anti-pattern both forbid it.

## Method

### Design

There are four reader sequences. Assign them in rotation so that each
sequence has the same number of readers within each experience stratum.

| Sequence | First passage | Second passage |
|---|---|---|
| S1 | Lend a Hand — B | Resolve — C |
| S2 | Resolve — C | Lend a Hand — B |
| S3 | Lend a Hand — C | Resolve — B |
| S4 | Resolve — B | Lend a Hand — C |

Every reader reads each rule exactly once. That avoids the "second draft gets
a free advantage" problem, because nobody reads two drafts of the same rule.
Each rule appears in B and C equally often, and equally often first and
second. The lookup packet (with or without A entries) alternates within each
sequence.

### Sample

- **Pilot:** 8 readers (2 per sequence). The pilot only checks timing, item
  difficulty and floor/ceiling effects. It is not analyzed for hypotheses.
- **Main run:** at least 32 readers (8 per sequence), roughly half newcomers.
  This is enough to detect only large differences in continuation rate. It
  cannot estimate small effects. Report counts and proportions with
  confidence intervals, not significance verdicts alone.

### Session length

The session runs for a fixed 40 minutes, so stopping early cannot shorten it.
This is essential. Without it, "stop" also means "go home sooner" and
continuation stops measuring interest. Payment and session length are the
same whatever the reader chooses.

## Materials

1. **First-read passages.** Use treatments B and C for each rule, verbatim
   from `research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md`. Print
   them in the same font, size and column width, with no illustrations and
   no titles beyond the rule name. Before printing, delete the word counts,
   the annotations and the "(prototype values)" tag, and replace C's
   "see Chapter 9" with "see the Advancement chapter". Readers must not see
   any label that identifies a version.
2. **Optional continuation sections.** These are identical whichever version
   the reader saw (texts below). They exist so that "open the next section"
   is a real option with real content.
3. **Neutral waiting option.** Use a page of an unrelated, mildly pleasant
   activity (for example, a short logic puzzle). A reader who stops waits with
   it until the next timed block. Record whether they use it, but do not
   analyze that.
4. **Lookup packet.** The packet is eight pages. It contains the two
   target rules, written as B prose, plus six filler rules of similar length
   for a hypothetical game: Moving Under Fire, Picking a Lock, Rest and
   Recovery, Bargaining, Firearms Jams, Carrying Capacity. Filler rules may
   be drafted by the facilitator to the same template, but they must not
   mention helping or Resolve. The "with A" packet adds the two A entries as
   boxed sidebars on the pages where those rules appear. Both packets have
   the same table of contents.

### Optional continuation texts (identical across versions)

> **Lend a Hand — more ways to help.** Not all help is a roll. If you can
> make someone's task certain (holding a ladder that will not slip, for
> example), tell the GM; they may skip the roll entirely. Help can also be
> refused: the roller may decline a helper whose consequence they don't
> want to share …
>
> *(Continue for about 250 words. Write it before the pilot, freeze it,
> and do not change it between versions.)*

> **Resolve — when to save it.** Groups differ in how they treat Resolve.
> Some spend early to survive. Others hoard for advancement. Here are three
> questions to ask before you spend …
>
> *(Continue for about 250 words; same freezing rule.)*

## Facilitator script

Read these lines aloud exactly as written. Text in brackets is instruction
to the facilitator.

1. "Thank you for coming. You'll read two short rules from tabletop
   role-playing games and answer some questions. There are no trick
   questions and no right speed. The session lasts forty minutes whatever
   you choose, and your payment is the same either way."
2. "Please read the first rule as you would read a rulebook you were
   thinking of playing. Take as long as you like." [Hand over passage 1.
   Start the timer when the reader looks at it; stop it when they look up or
   turn the page over.]
3. [When the reader finishes]: "You've reached the end of the required part
   for this rule. You now have a choice, and either one is fine. You can
   read the next section of this rule, which is about a page. Or you can
   skip it and do this puzzle until we move on. Which would you like?"
   [Record the choice **before saying anything else**. If they continue,
   time the reading.]
4. [After the continuation or puzzle block ends]: hand over the enjoyment
   sheet. "Please answer these quickly; there's no right answer."
5. Hand over the comprehension sheet. "Please answer from memory. If you
   don't know, write 'don't know'. That's useful to us."
6. Hand over the transfer situation. "Here is a new situation using the
   same rule. Tell me what you would do and why, out loud. I'll write it
   down." [Write down the reader's words verbatim. Do not prompt beyond "Anything
   else?"]
7. Repeat steps 2–6 for the second rule.
8. [Short break of about 3 minutes, unrelated conversation.]
9. Lookup phase: "Imagine you're in the middle of a game and the group
   disagrees about a rule. Here's the rulebook. I'll read the disagreement;
   please find the rule and tell me the ruling." [Hand over the packet,
   closed. Start the timer when you finish reading the question. Record when
   the reader's finger or eyes settle on the correct rule (found), the time,
   and their stated ruling. Stop at 120 seconds if not found.]
10. Debrief: "Was there any point where you wanted to stop reading? Was there
    any point where you were confused?" [Record verbatim. Explain the purpose
    of the study.]

## Questions

### Enjoyment (1 = not at all, 5 = very much)

E1. I enjoyed reading this rule.
E2. I would like to try this rule in a game.
E3. The writing made me curious about what happens when the rule is used.

### Comprehension — Lend a Hand (keyed to specification H)

| Item | Question | Correct answer | Spec |
|---|---|---|---|
| LC1 | When must a helper say how they help? | before the roll | H3 |
| LC2 | What does helping cost the helper? | their action that exchange | H5 |
| LC3 | Two characters both try to help the same roll. What happens? | only one helps; the second adds nothing | H7 |
| LC4 | The roll fails. What happens to the helper? | they suffer the failure consequence too | H6 |

### Comprehension — Resolve (keyed to specification R)

| Item | Question | Correct answer | Spec |
|---|---|---|---|
| RC1 | When may you spend Resolve? | after the roll, when the total is short, before the GM establishes the outcome | R1/R3 |
| RC2 | You are 7 short and spend one point. What is your chance of success? | certain | R4/R9 |
| RC3 | What happens to Resolve you have not spent when the section ends? | it carries forward and can be invested in advancement | R5 |
| RC4 | Can Resolve let you do something impossible? | no | R7 |

### Transfer situations

**Lend a Hand.** "Your friend is crossing a frozen river and the ice under
them is cracking. A guard is walking toward the shore, and you had planned to
talk the guard away. The GM says that if your friend's roll fails, whoever is
on that ice goes into the water. What do you do, and what happens if the
roll fails?"

Rubric (1 point each):

- (a) Recognizes that helping uses the action they would have spent on the
  guard (H5).
- (b) Recognizes that if they help and the roll fails, they go into the water
  too (H6).
- (c) Bases the decision on the controlling circumstance (the guard, or the
  water), not on a generic preference.

**Resolve.** "The difficulty is 25. Your total is 11, so you are 14 short.
You have 2 Resolve, and the section ends after this scene. If you fail, the
person you came to rescue is taken. Would you spend? How many points could it
cost you, and what do you give up?"

Rubric (1 point each):

- (a) States that one point succeeds only on a high die (natural 14+), or
  that success with one point is uncertain (R4).
- (b) States that two points make it certain (R9).
- (c) Names the trade-off: points spent now are not available to invest at
  the section end (R5).

### Lookup disputes

| Item | Dispute read aloud | Correct ruling | Spec |
|---|---|---|---|
| LK1 | "Three players all want to help the fighter break the door. One says each helper gives another advantage." | Only one helper per roll; the others add nothing. | H7 |
| LK2 | "A player rolled, the GM said 'the train is gone', and now the player wants to spend Resolve to make the jump after all." | Not allowed: the outcome has been established. | R1 |

## Recording sheet (one row per reader per rule)

| Field | Value |
|---|---|
| Reader code | |
| Experience stratum (N/P) | |
| Sequence (S1–S4) | |
| Lookup packet (A / prose) | |
| Rule (LaH / Resolve) | |
| Treatment (B / C) | |
| Position (1st / 2nd) | |
| First-read time (s) | |
| **Continued? (Y/N)**, recorded before any rating | |
| Continuation time (s) | |
| E1 / E2 / E3 | |
| Comprehension items (1/0/DK each) | |
| Transfer rubric a / b / c | |
| Transfer verbatim | |
| Lookup found? (Y/N) | |
| Lookup time (s, cap 120) | |
| Lookup ruling correct? (Y/N) | |
| Debrief: wanted to stop where? | |
| Debrief: confused where? | |
| Facilitator notes / deviations | |

## Acceptance criteria

Set these before the main run. Pilot results may tighten them; they must not
be loosened afterward.

1. **Adopt consequence-first, choice-staged openings (B) as the default for
   rule explanations** only if both of these hold:
   - B's continuation rate is at least 20 percentage points above C's,
     pooled over rules.
   - B's mean comprehension is no more than 0.5 items below C's, and B's
     transfer is not lower.
2. **Revise rather than adopt B** if B raises continuation but lowers
   comprehension or transfer beyond those margins. Keep the opening, and
   strengthen the closing procedure paragraph.
3. **Do not claim an engagement benefit** if the difference in continuation
   is below 20 points. In that case, prefer the shorter, accurate draft with
   Edit 1 applied (C′), because it costs readers less time.
4. **Adopt A-style reference entries** if the "with A" packet produces
   (a) more correct rulings or (b) faster correct rulings with no fewer
   correct rulings.
5. **Report the dissociation table** (continued × comprehension ≥3/4) for
   every rule and treatment, whatever the main result.

## Falsification criteria

- HY-CA84 is weakened if C's continuation equals or exceeds B's in both
  experience strata.
- HY-CEE9 is weakened if B's transfer scores are not higher than C's on
  rubric item (c), the controlling circumstance.
- HY-77D1 is weakened if the A packet does not improve lookup accuracy or
  time, or if it reduces accuracy (for example, because readers trust the box
  over the prose).
- HY-915E is weakened if continuation and comprehension are almost perfectly
  aligned across readers.

## Controls

- Mechanics are held constant by the specification conformance tables in the
  demonstration file.
- Typography, length of the optional section, and session length are fixed.
- Continuation is recorded before any enjoyment question, so ratings cannot
  shape the choice.
- The facilitator does not know which version is "expected" to win. If
  possible, a second person prepares the packets and codes the versions as
  X/Y.

## Procedure

Follow the facilitator script. Score comprehension and transfer from the
written and verbatim records. A second scorer independently scores at least
25% of transfer answers. Report the agreement, and resolve disagreements
before analysis.

## Results

Not run.

## Analysis

Planned:

- Report continuation proportions with Wilson intervals by treatment, rule
  and stratum.
- Report comprehension, transfer and lookup by treatment.
- Report the dissociation table.
- Treat qualitative debrief comments as one reader's experience each, and
  quote them verbatim.

## Threats to validity

- B is longer than C. Report reading time, and interpret continuation
  alongside it.
- Rule confound: Resolve has more inherent drama than Lend a Hand. The
  design crosses rule with treatment, but the samples are small.
- The optional continuation text is identical, but its relevance differs by
  version. That is part of what is being measured.
- Lab reading is not leisure reading. People choosing whether to keep reading
  a book they bought may behave differently.
- The participant pool may over-represent enthusiasts. The newcomer stratum
  partly addresses this.
- Mechanics are hypothetical (Lend a Hand) or prototype (Resolve). Results
  about Aevor's Resolve depend on the prototype values.

## Replication notes

Swap in any rule from another game by writing a specification and three
treatments with a conformance table first.

## Conclusion

Not applicable until the test is run.

## Registry updates required

When results exist, record them as evidence. Update the four hypotheses'
status. Update the corresponding recommendations in
`research/analyses/ttrpg-rulebooks/AUTHORS-GUIDE.md` and `AEVOR-APPLICATION.md`.
