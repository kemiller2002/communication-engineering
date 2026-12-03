# Lookup demonstration: one rule, three consultation formats, one ruling card

**Package:** RP-COMM-2026-EA73
**Builds on:** `research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md`
(specification H, "Lend a Hand"; specification R, Aevor Resolve)
**Created:** 2026-12-03
**Status:** original demonstration text. No reader has used these formats.
Every claim about speed or accuracy below is a prediction that
`EX-COMM-2026-9D96` is designed to test.

## Purpose

The WI-0012 demonstration compared *teaching* treatments. This one holds the
rule fixed and varies only the **consultation format**, which is the thing
the playbook (§2.1) says should depend on the rule's logic:

- **P, prose paragraph:** one conforming paragraph, written plainly.
- **E, structured entry:** the WI-0012 Treatment A (When / Do / Cost /
  Limits).
- **T, decision table:** ordered checks, read top to bottom, ending in an
  outcome, with a one-line "how to read this".

Each rule also gets:

- **M, a memorable sentence:** the form to remember (playbook §2.8).
- An **alias list** for the index (playbook §2.2).
- **Keyed lookup questions** for the test.

---

## 1. "Lend a Hand" (hypothetical rule, specification H)

### 1.1 What building the table exposed

Specification H (EDITORIAL-DEMONSTRATION.md, H1–H9) passed WI-0012's
conformance check. Writing it as a decision table failed at once, because a
table must give an outcome in every branch, and two branches had none:

| Gap | The question H cannot answer | Where it surfaced |
|---|---|---|
| G1 | A second helper "adds nothing" (H7). Is the second helper's action used? | Step 3 of the table |
| G2 | Help "cannot make an impossible action possible" (H8). Is the helper's action used? | Step 4 of the table |

Both gaps are exactly the questions that come up in play. The prose and
structured-entry versions read smoothly because they never have to say which
way these cases go.

**This is the demonstration's main finding:** a decision format works as a
*specification check* as well as a lookup aid. That is a text observation
from one constructed case. It parallels how writing specification R first
exposed R9 in WI-0012.

To make the formats checkable, the gaps are closed with two **demo
assumptions**. They are labeled as such and belong to no game:

| Line | Element | Specification | Status |
|---|---|---|---|
| H10 | Redundant helper | A helper whose help adds nothing under H7 keeps their action. | Demo assumption (closes G1) |
| H11 | Help on an impossible action | Help offered on an action the GM rules impossible has no effect, and the helper keeps their action. | Demo assumption (closes G2) |

### 1.2 Format P: prose paragraph

> **Lend a Hand.** When another character is about to roll, and you are
> there, could plausibly help, and still have your action this exchange,
> you may help. Before the roll, say how you help. If the GM agrees your
> help is plausible, the acting character rolls with advantage, and helping
> uses your action for this exchange. If the roll fails, you also suffer the
> consequence the GM named for failure. Only one helper counts per roll:
> anyone else who offers adds nothing and keeps their action. Help cannot
> make an impossible action possible. If the GM rules the action impossible,
> or your help implausible, your help has no effect and you keep your
> action.

*About 120 words.*

### 1.3 Format E: structured entry (WI-0012 Treatment A, unchanged)

> **Lend a Hand**
> **When:** someone is about to roll, you could plausibly help, and you
> haven't acted this exchange.
> **Do:** before the roll, say how you help. If the GM agrees, they roll
> with advantage.
> **Cost:** this is your action.
> **If they fail:** you suffer the consequence too.
> **Limits:** one helper per roll. Help can't make the impossible possible.
> If the GM rules your help wouldn't work, you keep your action.

It is left unchanged on purpose. It is silent on H10 and H11, which is what
a typical published entry looks like.

### 1.4 Format T: decision table

> **Lend a Hand: can I help, and what happens?**
> *How to read this: start at 1. Answer each question. Follow the arrow to
> the next step or to an outcome, and stop at the first outcome.*
>
> | Step | Question | Yes | No |
> |---|---|---|---|
> | 1 | Are you there, and do you still have your action this exchange? | → 2 | **You can't help.** |
> | 2 | Is the roll still to come? | → 3 | **Too late to help.** |
> | 3 | Is someone already helping with this roll? | **Your help adds nothing. You keep your action.** | → 4 |
> | 4 | Does the GM rule your help plausible *and* the action possible? | **You help.** They roll with advantage. Your action is used. If they fail, you share the consequence the GM named. | **No effect. You keep your action.** |

Design notes:

- Every question is phrased affirmatively (playbook §1.3).
- The table runs top to bottom (COG-03).
- The one "and" left in step 4 joins two conditions that are both the GM's
  call, so it adds no reading branch.

### 1.5 Form M: memorable sentence

> When someone is about to roll, you may spend your action to help: they
> roll with advantage, and if they fail, you share the consequence.

24 words. Condition first, affirmative. It carries the cost and the risk.
It leaves out the exceptions, which live in T.

### 1.6 Index aliases

> help · helping · assist · aid · back up · team up · work together ·
> cooperate · advantage (from another player) · two dice · second helper ·
> "can two people help?" · impossible action (help on) · implausible help

### 1.7 Conformance check against H1–H11

| Line | P | E | T | M |
|---|---|---|---|---|
| H1 Trigger | ✓ | ✓ ("present" is implied by "could plausibly help") | ✓ step 1 | partial (no "haven't acted") |
| H2 Choice; GM judges plausibility | ✓ | ✓ | ✓ step 4 | — |
| H3 Before the roll | ✓ | ✓ | ✓ step 2 | ✓ ("about to roll") |
| H4 Advantage | ✓ | ✓ | ✓ | ✓ |
| H5 Uses your action | ✓ | ✓ | ✓ | ✓ |
| H6 Share the failure | ✓ | ✓ | ✓ | ✓ |
| H7 One helper | ✓ | ✓ | ✓ step 3 | — |
| H8 Impossibility | ✓ | ✓ | ✓ step 4 | — |
| H9 Implausible: action kept | ✓ | ✓ | ✓ step 4 | — |
| H10 Redundant helper keeps action | ✓ | **silent** | ✓ step 3 | — |
| H11 Impossible: action kept | ✓ | **silent** | ✓ step 4 | — |

M is a memory form and is not meant to conform fully. Its omissions are
deliberate, and T carries them.

### 1.8 Keyed lookup questions

Simple items need one line of the specification. Complex items need an
exception or an interaction between lines.

| Item | Kind | Question | Keyed answer | Spec |
|---|---|---|---|---|
| H-S1 | Simple | Ana is about to pick a lock. Ben hasn't acted, says he holds the lantern steady, and the GM agrees. How does Ana roll? | With advantage | H4 |
| H-S2 | Simple | Ben helped. Ana's roll fails, and the GM had said failure means the guard hears. What happens to Ben? | The guard hears him too: he shares the consequence | H6 |
| H-S3 | Simple | When must Ben say he is helping? | Before Ana rolls | H3 |
| H-S4 | Simple | What does helping cost Ben? | His action this exchange | H5 |
| H-C1 | Complex | Ben and Cal both offer help on Ana's roll. What does Cal's help add, and does Cal lose his action? | Nothing; Cal keeps his action | H7, H10 |
| H-C2 | Complex | The GM rules Ben's help implausible. Can Ben still act this exchange? | Yes | H9 |
| H-C3 | Complex | Ben attacked earlier this exchange. Can he help Ana now? | No | H1 |
| H-C4 | Complex | The GM rules Ana's leap across a forty-foot gap impossible. Ben offers help. What happens, and does Ben lose his action? | No effect; Ben keeps his action | H8, H11 |

Prediction: on H-C1 and H-C4, format E will produce disagreement or guessing,
because it is silent on those cases. P and T should not. On simple items, P
and E should be no slower than T (COG-04).

---

## 2. Aevor Resolve (specification R, prototype values)

All values follow specification R exactly, including its Approved, Prototype
and Demo-assumption labels. Nothing here changes an Aevor rule. The
Aevor-specific conclusions are in [`AEVOR-APPLICATION.md`](AEVOR-APPLICATION.md).

### 2.1 Format P: prose paragraph

> **Resolve** *(prototype values).* The GM states the difficulty before you
> roll. Roll a d20 and add your modifier; the difficulty can be higher than
> 20. On a natural 15 or more, roll another d20 and add it, and keep going
> while the extra die also shows 15 or more. When your total is below the
> difficulty and the GM hasn't yet said what happens, you may spend 1
> Resolve. Roll a d20 and add the die or 10, whichever is higher; a natural
> 15 or more on that roll also earns a free extra d20. You may spend again
> after seeing each result, with no limit. Because each point adds at least
> 10, one point always succeeds when you are short by 10 or less, and *n*
> points always cover a shortfall of 10 × *n*. Spent Resolve is gone. It
> does not come back after a fight, and what you keep is what you may
> invest in advancement when the section ends. An impossible action stays
> impossible, and you spend nothing on it. Spending Resolve never erases
> your character's history.

*About 180 words.*

### 2.2 Format E: structured entry

This is WI-0012 Treatment A (EDITORIAL-DEMONSTRATION.md, Demonstration 2),
unchanged.

### 2.3 Format T: decision table, plus a shortfall guide

> **Resolve: can I spend, and should I?** *(prototype values)*
> *How to read this: the GM states the difficulty, and you roll d20 +
> modifier, adding a free d20 on each natural 15+. Then start at 1 and stop
> at the first outcome.*
>
> | Step | Question | Yes | No |
> |---|---|---|---|
> | 1 | Is the action impossible? | **It fails. Spend nothing.** | → 2 |
> | 2 | Has the GM said what happens? | **Too late to spend.** | → 3 |
> | 3 | Is your total at or above the difficulty? | **You succeed.** | → 4 |
> | 4 | Do you want to spend 1 Resolve? | Roll d20 and add the die or 10, whichever is higher; a natural 15+ adds a free d20. **Go back to 3.** | **You fall short. Accept the result.** |
>
> | Short by | Points that guarantee success |
> |---|---|
> | 1–10 | 1 |
> | 11–20 | 2 (one point may already be enough) |
> | 21–30 | 3 |
> | 10 × *n* or less | *n* |
>
> **Cost:** spent Resolve never comes back. Unspent Resolve is what you
> invest in advancement at the end of a section. Spending never erases your
> character's history.

Step 1 is a yes/no question rather than the more natural "Can this be done
at all?" so that it reads affirmatively and the "Yes" column holds the
outcome. The test should check whether that phrasing slows readers.

### 2.4 Form M: memorable sentence

> When you fall short and the GM hasn't said what happens, you may spend
> Resolve: each point adds at least 10, and what you spend is gone.

25 words. It carries the trigger, the guaranteed floor and the permanent
cost. It leaves out the extensions, the impossibility rule and the
advancement link, which live in T.

### 2.5 Index aliases

> Resolve · spend a point · reroll · push · boost · try again · fail by a
> little · short · miss · guaranteed success · sure thing · after the roll ·
> impossible action · advancement (spending vs. saving) · luck / hero point /
> inspiration *(terms players bring from other games)*

### 2.6 Conformance check against R0–R9

| Line | P | E (Treatment A) | T | M |
|---|---|---|---|---|
| R0 Base roll and extensions | ✓ | — (assumed known) | ✓ "how to read" line | — |
| R1 Trigger: short and outcome not yet set | ✓ | ✓ | ✓ steps 2–3 | ✓ |
| R2 Spend or accept | ✓ | ✓ | ✓ step 4 | ✓ ("may") |
| R3 Spend again, no cap | ✓ | ✓ | ✓ "go back to 3" | — |
| R4 Paid roll max(10, d20); 15+ extension | ✓ | ✓ | ✓ | partial ("at least 10") |
| R5 Gone; no refresh; advancement link | ✓ | ✓ | ✓ cost line | partial ("gone") |
| R6 GM states the difficulty first | ✓ | implicit | ✓ "how to read" line | — |
| R7 Impossible: nothing spent | ✓ | **partial** (does not say nothing is spent) | ✓ step 1 | — |
| R8 History not erased | ✓ | absent (deliberate in WI-0012) | ✓ cost line | — |
| R9 Guaranteed floor | ✓ | ✓ (one point only) | ✓ shortfall guide | ✓ ("at least 10") |

Findings:

- **A correction to WI-0012.** WI-0012's conformance table marked
  Treatment C "partial" on R7 because C does not say that nothing is spent
  on an impossible action. Treatment A has the same omission ("Resolve
  can't make an impossible action possible") and was marked as conforming.
  Under the same standard, A is **partial** on R7. This file records the
  correction; the WI-0012 table is left as published.
- WI-0012 already recorded A as only implicit on R6, and R8 as a deliberate
  omission that belongs in the advancement section. As a *consultation*
  entry, though, A leaves a player unable to answer R-C3 ("do I lose a
  point?") from the entry alone. Format T closes all three lines in one
  extra line of text.
- A line-by-line conformance check done in prose let an omission through
  for one treatment and caught it for another. Building the table did not
  (§1.1). This is a second, small piece of evidence that the decision
  format works as a specification check.

### 2.7 Keyed lookup questions

| Item | Kind | Question | Keyed answer | Spec |
|---|---|---|---|---|
| R-S1 | Simple | What does one point of Resolve add? | A d20: the die or 10, whichever is higher | R4 |
| R-S2 | Simple | Mae is short by 7 and the GM hasn't narrated. If she spends one point, can she still fail? | No | R9 |
| R-S3 | Simple | Does spent Resolve come back after the fight? | No | R5 |
| R-S4 | Simple | Mae's paid roll shows a natural 17. What else happens? | She rolls a free extra d20 and adds it | R4 |
| R-C1 | Complex | Mae is short by 14, spends one point, and rolls a natural 6. May she spend again? Must she? How many more points guarantee success? | She may and need not; one more point guarantees it | R2, R3, R9 |
| R-C2 | Complex | The GM has already said the door holds. Can Mae spend now? | No | R1 |
| R-C3 | Complex | The GM rules the action impossible. Can Mae spend to make it work, and does she lose a point trying? | No, and no point is spent | R7 |
| R-C4 | Complex | Mae's total already equals the difficulty. Can she spend to do better? | No (under the demo assumption in R1) | R1 |

---

## 3. A table ruling card

This is playbook §3.1 compressed to what a GM can keep beside the screen.
It is original text, written for any game.

> **When a rules question comes up**
>
> 1. **Precedence first.** Specific beats general, but only for the rule it
>    addresses. "Can't" beats "can". Cards beat the book, and the book
>    beats the quick-start.
> 2. **The GM decides.** Anyone may offer a reading. The GM rules, and must
>    rule.
> 3. **Look for about a minute.** Use the index word you'd say aloud.
> 4. **Not found? Rule by the nearest rule, write it down, and play on.**
> 5. **Say the ruling in one sentence.** The player says it back.
> 6. **It stands tonight.** We revisit it between sessions, not mid-scene.
> 7. **Long procedure?** One person reads the steps aloud and one acts.
>
> *Between sessions:* turn each note into a yes/no question about one rule.
> Mark it Confirmed (the book says so), Held (unclear; the fix waits for the
> next edition) or Rejected (it would change the design).

**Status:** Convention, assembled from SPT-03, SPT-05, SPT-06, SPT-07,
SPT-09, MED-08, MED-10, MED-33 and ENG-10. No outcome data exist for any
version of this card.

---

## 4. What this demonstration shows, and what it does not

**Shows (text observation, constructed cases):**

- A decision table forces an outcome in every branch, and that exposed two
  undecided cases in a specification that had passed a line-by-line check.
- WI-0012's own prose conformance check was applied unevenly to
  Treatments A and C on R7, which the table made visible.
- Every format can be checked line by line against one specification.

**Does not show:**

- That any format is faster or more accurate for real readers.
- That the first-use cost of tables (COG-04) is small enough at the table.
- That memorable sentences are remembered better over a campaign (COG-01
  predicts it).

`EX-COMM-2026-9D96` tests all three.
