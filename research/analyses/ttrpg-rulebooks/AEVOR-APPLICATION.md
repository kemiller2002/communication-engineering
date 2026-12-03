# Aevor application: three editorial choices worth testing

**Package:** RP-COMM-2026-9D88  
**Created:** 2026-12-03  
**Scope:** This page applies the general findings to Aevor. Everything here
is Aevor-specific and provisional. It does not feed back into the general
guide's claims.

## Source state checked

- `kemiller2002/aevor` was read at commit `c0b1b84`.
  `design/mechanics/resolve-and-d20.md` (last changed in `1f0d473b`) is an
  **approved design direction**, and its numbers are prototype values.
- `design/playtest/aevor-0.1.md` is an older frozen experimental baseline
  that uses 2d6 and a different Resolve effect (+2). The two documents
  disagree about Resolve.
- `design/meaningful-uncertainty-and-dramatic-resolution.md` states the
  design intent that the demonstration relies on. Stakes should be
  understandable before commitment, and finite Resolve represents agency
  that should not routinely nullify the dice.
- The owner has stated that Aevor is designed for long-running campaigns, not
  occasional one-shots. That raises the weight of two reading situations:
  the **returning player who needs a ruling** and the **GM teaching across
  several sessions**.

No Aevor rules text intended for players exists yet. These recommendations
are therefore choices to make *while drafting*, each paired with the test
that would justify keeping it.

## Choice 1 — Teach Resolve as one decision, not two chapters

**The choice:** Explain spending and advancement in the same passage,
framed as one decision: spend a piece of your future now, or keep it.
Demonstration treatment B does this. Treatment C does the opposite: it puts
the cost ("see Chapter 9") somewhere else.

**Why it is the most promising:** The design document makes Resolve both
the in-play intervention and the advancement currency. That double role is
the only thing that makes spending a difficult choice. A reader who meets
the two halves separately learns "spend whenever short" first. The corpus
shows this split-placement risk elsewhere (see `CORPUS-AND-EVIDENCE-REGISTER.md`,
traces of costs and exceptions stated away from the triggering rule).

**Test:** `EX-COMM-2026-C78D`, the Resolve rule, B versus C.

**Result that would justify adopting it:** The Resolve B passage shows
higher voluntary continuation than C (at least 20 percentage points), with
comprehension no more than half an item lower. Readers who saw B also score
the trade-off item (rubric item c) more often than readers who saw C.

**Result that would reject it:** Continuation and trade-off scores are
equal or lower for B. Readers then misremember the
mechanics because the narrative example crowded out the procedure.

## Choice 2 — Derive the reference card and the teaching text from one specification table

**The choice:** For every procedure, keep a single specification table (the
format of specifications H and R). Write both the teaching prose and the
compact reference entry from it. Re-run the conformance check whenever a
number changes.

**Why it matters for Aevor specifically:** Aevor's numbers are explicitly
prototype values. Two design documents already disagree about Resolve
(2d6 +2 versus d20 max(10, d20)). The most useful line in the reference entry,
"short by 10 or less → one point succeeds", is a derived property. It
becomes silently false if the minimum of 10 changes. Campaign play means
players return to the reference card session after session, so a stale card
does more damage than a stale introduction.

**Test:** Two parts.

1. The lookup task in `EX-COMM-2026-C78D` (LK2, with versus without A
   entries).
2. A documentation audit. Change one prototype value, regenerate both
   layers from the table, and count the mismatches a reviewer finds with and
   without the conformance check.

**Result that would justify adopting it:** The A packet yields more correct
or faster-correct rulings on LK2. The audit finds fewer cross-layer
mismatches when the conformance check is used.

**Result that would reject it:** Lookup does not improve, or the extra layer
produces readers who trust a stale box over current prose.

## Choice 3 — Open with a decision inside a campaign situation, and put the 1927 material where it changes a choice

**The choice:** The book's opening, and each rules chapter's opening, should
give the reader a situation where a character must decide something that
the rule makes difficult, within the first page or two. Put period detail
(Chicago, 1927) where it changes the stakes of that decision. A setting
overview should not come before any decision.

**Why:** The corpus traces show the distance from a book's first page to
the first meaningful choice varies enormously. Long setting or
"what is role-playing" preambles postpone the choice without explaining any
rule. The Resolve demonstration also applied a substitution test: the
*situation* (a valuable ledger leaving reach) carried rule-relevant stakes,
while the *date stamp* added only tone. Because Aevor is campaign-first, the
opening should lead into a campaign's first session, not a disposable
one-shot.

**Test:** Draft two versions of the first ten pages, each about 3,000
words:

- (a) Setting overview → character → rules.
- (b) A campaign-opening situation with one decision → the rules that
  decision uses → setting introduced as it bears on later choices.

Then measure:

- voluntary continuation into chapter 2 (same free-choice procedure as
  `EX-COMM-2026-C78D`);
- whether the reader can state one thing their character could do in the
  first session;
- recall of three setting facts that bear on play.

**Result that would justify adopting it:** Version (b) yields higher
continuation and more readers who can state a first-session action, with
setting recall not lower.

**Result that would reject it:** Setting-first produces equal or greater
continuation among the target campaign groups. That outcome is plausible if
Aevor's audience is drawn mainly by the period.

## A design observation surfaced by writing (not a writing finding)

Writing specification R first made one property of the prototype explicit.
Under the current prototype values, *n* points of Resolve guarantee success
for any shortfall of 10*n* or less (see the arithmetic in
`EDITORIAL-DEMONSTRATION.md`). Aevor's validation backlog already lists
"guaranteed success" for testing. This note only records that the property
is broad under the present numbers. Aevor's design goal is that Resolve
should not routinely nullify the stakes of dice. That goal makes this worth
checking in the planned simulations. It is a balance question for Aevor's
designers, not a conclusion of this research.
