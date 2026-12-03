---
id: EX-COMM-2026-9D96
title: Rule lookup format test - find-then-explain accuracy, time, and delayed recall for prose, structured entries, and decision tables
research_area: communication-measurement
status: proposed
created: 2026-12-03
author_agent: claude-code
tests_hypotheses: [HY-COMM-2026-DE95, HY-COMM-2026-40F3, HY-COMM-2026-77D1]
related_theories: [TH-COMM-2026-0001]
inputs: [research/analyses/rule-lookup/LOOKUP-DEMONSTRATION.md, research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md]
outputs: []
related_documents: [RP-COMM-2026-EA73, MS-COMM-2026-940A, EX-COMM-2026-C78D, HY-COMM-2026-0003]
tags: [reader-test, lookup, rulebooks, decision-tables, find-then-explain, preregistration-draft]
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

# Experiment

**Status: proposed. Nobody has run it, and this file contains no results.**
Never enter simulated responses as data.

## Research question

When a reader with the text open must answer a rules question, does the
format of the rule change whether they **find** the answer, whether they
**state it correctly**, and how long it takes? Does the effect depend on
whether the question turns on an exception? And does the format a reader
consulted change what they remember later with the book closed?

## Hypotheses tested

- **HY-COMM-2026-DE95:** for questions that turn on an exception or an
  "or", decision tables beat prose on accuracy after one practice use. They
  do not beat it on simple questions, and they cost extra on first use.
- **HY-COMM-2026-40F3:** consultation formats support delayed recall worse
  than prose.
- **HY-COMM-2026-77D1 (lookup clause):** structured entries help lookup.
  Format E is the structured entry; the test also measures what happens
  when an entry is silent on a case (H10, H11).

## Variables

| Variable | Levels / measure |
|---|---|
| Format (within subject; each reader sees two of the three) | P prose paragraph · E structured entry · T decision table (LOOKUP-DEMONSTRATION.md §1.2–1.4, §2.1–2.3) |
| Rule (within subject) | H, Lend a Hand · R, Resolve |
| Item kind (within subject) | Simple (S1–S4) · Complex (C1–C4) |
| Experience stratum (between subject) | Has run or played a tabletop RPG in the last year · has not |
| **Find** | The reader points to the passage or table cell that holds the answer. Scored 1 if it contains the keyed specification line, otherwise 0. When the format is silent, the correct "find" is the reader saying it is not stated. |
| **Explain** | The reader's answer matches the key (LOOKUP-DEMONSTRATION.md §1.8, §2.7). Scored 1 or 0 by a scorer blind to format. |
| **Find-and-explain** | Both are 1. |
| Time | Seconds from the end of reading the question aloud to the reader's spoken answer. |
| Confidence | 1–5, after each answer. |
| Delayed recall | Closed book, after a 10-minute filler task: four new items per rule (two simple, two complex). Scored as for Explain. |

## Method

### Design

- Each reader meets three practice items, one in each format, on a filler
  rule F (below). This absorbs the first-use cost (COG-04) and measures it.
- Each reader then sees rule H in one format and rule R in another. Rule
  order and format assignment are counterbalanced over 12 sequences: the
  six ordered pairs of distinct formats × two rule orders.
- The eight items per rule are given in a fixed random order, the same for
  all readers.

### Sample

- **Pilot:** 12 readers, one per sequence.
- **Main run:** at least 36 readers, three per sequence, balanced across the
  experience strata as far as recruitment allows.
- **Gate:** do not recruit until RQ-COMM-004 (ethics, privacy, safety,
  accessibility) has signed off on this task and its data flow.

### Session length

45 minutes, fixed:

- 5 minutes consent and instructions;
- 5 minutes practice;
- 2 × 10 minutes lookup;
- 10 minutes filler and delayed recall;
- 5 minutes debrief.

## Materials

### Filler rule F (practice only; hypothetical, from no game)

| Line | Specification |
|---|---|
| F1 | If you have not moved this exchange, you may recover 1 Stamina. |
| F2 | You can't go above your maximum Stamina. |
| F3 | You can't recover while grappled. |

The practice rule is printed in all three formats, in the house style of
LOOKUP-DEMONSTRATION.md. There is one practice item per format, with
feedback on the correct answer:

- "You moved this exchange. Can you recover?" → No.
- "You are at your maximum. What happens?" → Nothing.
- "You are grappled and haven't moved. Can you recover?" → No.

### Main materials

- Rule H in formats P, E and T, and rule R in formats P, E and T, exactly as
  printed in LOOKUP-DEMONSTRATION.md.
- One rule per page, same typeface and size, no other text on the page.
- Items H-S1…H-C4 and R-S1…R-C4 (LOOKUP-DEMONSTRATION.md §1.8, §2.7),
  read aloud and also shown on a card.

### Delayed-recall items (closed book)

| Item | Kind | Question | Key | Spec |
|---|---|---|---|---|
| HD1 | Simple | Does helping use your action? | Yes | H5 |
| HD2 | Simple | How does the person you help roll? | With advantage | H4 |
| HD3 | Complex | Two people try to help one roll. What does the second add? | Nothing | H7 |
| HD4 | Complex | Your help is ruled implausible. Do you lose your action? | No | H9 |
| RD1 | Simple | Does spent Resolve come back after a fight? | No | R5 |
| RD2 | Simple | What is the least one point can add? | 10 | R4 |
| RD3 | Complex | You are short by 15. How many points guarantee success? | 2 | R9 |
| RD4 | Complex | The GM has already narrated your failure. Can you spend? | No | R1 |

## Facilitator script

1. "You'll be shown some game rules and asked questions about them. Use the
   page in front of you. For each question, first point to where the answer
   is, then say the answer. If you think the page doesn't say, tell me
   that. There are no trick questions, and I'm not testing you, I'm testing
   the page."
2. **Practice.** Show F in the three formats in the order fixed for the
   sequence. Ask the practice item for each and give the correct answer.
3. **Lookup.** For each rule, give the reader 60 seconds to skim the page.
   Then ask items 1–8. Start timing at the end of each question; stop at
   the spoken answer. Record the pointed location. Ask for confidence.
4. **Filler.** A 10-minute unrelated task (a word-search sheet).
5. **Delayed recall.** Pages are put away. Ask HD1–HD4 and RD1–RD4.
6. **Debrief.** "Which page was easiest to use? Why? Was anything missing?"
   Record the answer verbatim.

## Recording sheet (one row per reader × item)

`reader_id | stratum | sequence | rule | format | item | kind | find (0/1) | explain (0/1) | silent_case_flagged (0/1/NA) | seconds | confidence | scorer_id`

Delayed recall:

`reader_id | consulted_format_H | consulted_format_R | item | correct (0/1)`

Practice:

`reader_id | format | position | seconds | correct (0/1)`

## Acceptance criteria

Set these before the main run. Pilot results may tighten them; they must
not be loosened afterward.

1. **Adopt decision tables (T) for rules with exceptions or "or"** only if,
   on complex items, T's find-and-explain rate is at least 15 percentage
   points above P's, and T's median time is no more than 20% above P's.
2. **Do not adopt T for simple rules** unless T is at least as accurate as P
   on simple items *and* not slower.
3. **Item pass threshold** (adapted from leaflet user testing, MED-23 and
   MED-24): an item passes for a format if at least 80% of readers both
   find and correctly explain it. Report the pass count per format.
4. **Silent-entry rule.** If E readers guess on H-C1 or H-C4 (they answer
   without flagging "not stated") in more than a third of cases, the
   playbook's advice to check every branch (LOOKUP-DEMONSTRATION.md §1.1)
   applies to all published entries, not only to tables.
5. **First-use cost.** Report practice time by format and position. If T's
   first practice item takes more than twice as long as P's, keep the
   one-line "how to read this" and add a worked example to the table.

## Falsification criteria

- HY-DE95 is weakened if T's complex-item accuracy is not above P's, or if
  T's advantage on complex items is matched on simple items. The hypothesis
  predicts that the advantage depends on the rule's logic.
- HY-40F3 is weakened if delayed recall after consulting T equals or
  exceeds recall after consulting P.
- HY-77D1's lookup clause is weakened if E is no more accurate than P on
  the items it covers.

## Controls

- One specification per rule; all formats pass its conformance table
  (LOOKUP-DEMONSTRATION.md §1.7, §2.6). E is deliberately left silent on H10
  and H11 and is scored for that.
- Page layout, type and skim time are fixed.
- The scorer is blind to format: answers are transcribed without the page
  reference.
- A second scorer scores at least 25% of answers, and agreement is
  reported.

## Procedure

Run the pilot (12). Check that the items are not at ceiling. If every
format passes every simple item in the pilot, replace two simple items per
rule with harder ones *before* the main run and record the change. Then run
the main sample.

## Results

Not run.

## Analysis

- Find-and-explain proportions with Wilson intervals by format × kind × rule.
- Median time by format × kind, for correct answers only.
- A mixed-effects logistic model (reader and item as random effects), if
  the sample allows. Otherwise, descriptive statistics only.
- Delayed recall by consulted format.
- Practice time by format and position.
- Debrief comments are reported verbatim, as one reader's experience each.

## Threats to validity

- **Constructed rules.** H is hypothetical and R is prototype. Real
  rulebooks bury rules among many others, and finding the page is not
  tested here: each rule is on its own page. The index and alias study is
  separate (RP-COMM-2026-EA73, Recommended Next Research).
- **Questions are read aloud.** At the table, players phrase their own
  questions.
- **Format and length are confounded.** P is the longest. Report words per
  format.
- **Short practice.** A single practice item may not remove the first-use
  cost. That is measured, not assumed.
- **Experienced readers** may answer from memory of similar rules in other
  games. The experience stratum partly addresses this.

## Replication notes

To test another rule, write its specification, then P, E and T, and check
conformance line by line. Building T first will expose undecided branches
(LOOKUP-DEMONSTRATION.md §1.1).

## Conclusion

Not applicable until the test is run.

## Registry updates required

When results exist:

- Record them as evidence, and update the status of HY-DE95, HY-40F3 and
  HY-77D1.
- Revise playbook §2.1 and §2.8, and Aevor choice 1.
