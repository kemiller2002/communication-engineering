# Writing rulebooks people keep reading: an author's and editor's guide

**Package:** RP-COMM-2026-9D88  
**Evidence:** `CORPUS-AND-EVIDENCE-REGISTER.md` (rows C, T, O, D, R, L) and
evidence records EV-COMM-2026-5327, F21D, A405, 8B01, BBDB, 2532, 795A,
B741, A13C, BFB8  
**Demonstrations:** `EDITORIAL-DEMONSTRATION.md`  
**Reader test:** `EX-COMM-2026-C78D` (proposed, not run)  
**Created:** 2026-12-03

## How to read the strength of each recommendation

Each technique below is labeled with the kind of support behind it:

- **Repeated observation:** seen in three or more corpus texts, with
  counterexamples recorded.
- **Text observation:** seen in one or two texts.
- **Mechanism:** a plausible reason drawn from empirical work in other
  domains. No study measured it on rulebooks.
- **Hypothesis:** an untested prediction that the reader test is designed
  to check.

No recommendation here has been shown to make real readers keep reading.
None of the studies found measured that outcome (L-26/L-27 show how to
measure it). Treat every "helps" as a prediction to check.

---

## The central question

**When a reader already understands the paragraph in front of them, what
makes them want to read the next one?**

The best-supported answer has three parts:

1. **The paragraph left the reader with a question they can name and
   almost answer.** The most reliable question is about a **consequence or
   a choice**: "so what happens if I fail?", "then why wouldn't I always do
   that?".
2. **The question matters to something the reader is imagining doing.**
3. **The next paragraph answers it promptly.**

When all three hold, understanding and wanting more pull together. When
the reader cannot name what is missing, withholding produces confusion
instead.

What supports this answer:

- **Corpus texts that pull forward close the gaps they open.** Lady
  Blackbird's first page ends on four questions, and its GM page turns them
  into obstacle numbers (T-A08). Pathfinder's chimera example answers "what
  if I'd rolled lower?" in place (O-01). Blades' downtime says why the phase
  exists before the procedure (T-B06).
- **Texts that stall open a gap and never close it.** The 2014 D&D example
  of play shows a roll with no target and leaves a player's question
  unanswered (T-A01, O-11).
- **Mechanism.** Curiosity tracks a felt gap in knowledge (L-01). It peaks
  when people feel they *almost* know (L-04, L-05). It predicts willingness
  to pay to see an answer (L-02). Readers also report clear text as
  interesting: in one correlational study, ease of comprehension was the
  strongest source of reported interest (L-07).
- **Limits.** The curiosity studies used trivia, not rules. Curiosity added
  only a small boost to learning beyond prior knowledge (L-04).

This is a **mechanism plus repeated observation, not a demonstrated
effect.** HY-COMM-2026-CA84 states it as a testable hypothesis.

**Engagement and accuracy can come apart, in both directions:**

- **Loved but misplayed.** Blades' voice is vivid, and the same voice says
  one die is "a 50% chance of success" when a full success is 1 in 6
  (O-14).
- **Accurate but inert.** The 2024 D&D rest rules are clear and
  unambiguous, with no example and almost no reason to read on (O-13).

Measure engagement and accuracy separately, never as one score
(HY-COMM-2026-915E).

---

## The four readers

Every section of a rulebook serves one or more of these readers. Before
editing a passage, name which one it is for.

| Reader | What they need from the next five minutes | Their failure in the corpus |
|---|---|---|
| **Curious newcomer** (not committed to play) | A reason to imagine playing. A choice they can feel. | Setting tours and "what is a role-playing game" text that explain no rule (O-21). Openings that promise a scene and never resolve it (T-A01). |
| **First-session player** | To picture a character and make one decision with stakes. | The first choice arrives after a 14-page overview (T-A02) or 192 pages before guided play (T-A14). Pregenerated characters exist only as images (O-34). |
| **GM preparing to teach** | One procedure explained so they can say it aloud, plus the misunderstanding to expect. | Examples that do not show the misreading. Wording that differs between the teaching page and the sheet (O-29). Summaries that contradict the detail (O-28). |
| **Returning player settling a dispute** | The entry they will actually open must contain the exception. | The exception lives in another entry (T-C02, T-C04, T-C08). The compact book silently differs from its parent (T-C06). |

The same rule may need a different form for each reader. Section D covers
how to keep those forms in agreement.

---

## A. Drafting an opening

### A1. Put a choice with stakes on the first page or two

- **Editorial move.** Find the first place where your draft lets a reader
  decide something that matters in play. Measure the words before it. Then
  move a concrete situation containing that decision forward. Leave the
  full rules where they are.
- **Mechanism.** The choice is the first question the reader can feel
  ("which would I pick?"). The rules after it become the answer.
- **Helps when:** the game's appeal lies in decisions. The four fastest
  texts all do this (Lasers & Feelings' number choice in ~150 words, Lady
  Blackbird's brig, Alone Against the Flames' entry 144, Dungeon World's
  sample move; T-A07–A11).
- **Fails when:**
  - the choice cannot be understood without rules the reader hasn't seen.
    Ironsworn's first in-text choice is hypothetical, and pp. 2–4 carry
    eight forward page references (T-A14).
  - the teach-through-play route skips the general rule. Alone Against the
    Flames uses "Push" without saying what failure costs (T-A11).
- **Test.** Measure distance to the first meaningful choice, as in the
  T-A table. Then run the free-choice continuation measure on two openings
  (`AEVOR-APPLICATION.md`, Choice 3).
- **Status:** repeated observation (distance varies widely and does not
  follow book length). The effect on continuation is a hypothesis.

### A2. Close every gap the opening opens

- **Editorial move.** List every question your opening raises ("what does
  the drawbridge do?"). For each one, record where it is answered. An
  opening question with no answer before the end of the chapter is either
  cut, or answered.
- **Mechanism.** Curiosity collapses or turns to frustration when the gap
  stays open (L-01). Readers who cannot tell what is missing are confused,
  not curious.
- **Helps when:** an example of play is used as a hook.
- **Fails when:** the answer is a page reference to a later chapter, which
  reads as homework.
- **Test.** Ask readers after the opening: "what were you wondering about
  at the end?". Check whether the book answers it within the chapter.
- **Status:** text observation (T-A01 vs T-A08) plus mechanism.

### A3. Show the target number in the first example roll

- **Editorial move.** In any example where a die is rolled, state the
  target and the arithmetic. A reader who can check the result is learning
  the rule. A reader who cannot is watching a story.
- **Status:** text observation (O-11 vs O-01).

### A4. Introduce setting where it changes a decision

- **Editorial move.** For each setting paragraph before the first rule,
  ask: does it explain why a rule exists, or what a character might do?
  - If yes, attach it to that rule (O-22, O-23, O-24).
  - If no, move it after the first choice, or into a setting chapter.
- **Substitution test.** Replace the setting nouns with generic ones. If
  every rule and stake survives, the setting was tone. Keep it only if the
  book's appeal *is* the setting. See the Chicago 1927 example in the
  demonstration file.
- **Helps when:** the setting supplies the stakes. In Alone Against the
  Flames, "Remember the year is 1927!" limits what can be bought (O-24).
  In Lady Blackbird, the situation *is* the tutorial (O-23).
- **Fails when:** it is a tour of worlds that tells the reader nothing
  about what to do (O-21). Interesting but irrelevant material placed
  before core content reduced recall and transfer in the seductive-details
  studies, and placing it *after* the core reduced the harm (L-08, L-09).
- **Status:** repeated observation plus mechanism. Whether setting-first
  openings lower continuation for setting-motivated audiences is untested.
  They might raise it.

---

## B. Teaching a procedure

### B1. Lead with the consequence, then give the procedure in full

- **Editorial move.** Make the first sentence of a rule explanation state
  the most interesting thing the rule *does to a decision*. For example,
  "Helping is a promise to go down together", not "A character may assist".
  Then end with a complete procedure paragraph, so the opening never has to
  carry rules alone.
- **Mechanism.** The consequence creates the question ("so when would I
  not help?"), and the procedure answers it.
- **Helps when:** the rule creates a trade-off.
- **Fails when:** the rule is pure bookkeeping (carrying capacity), so
  there is no consequence worth leading with. Use A-style reference form
  instead. It also fails when the lead is dramatic but inaccurate (O-14).
- **Test.** `EX-COMM-2026-C78D`, B versus C.
- **Status:** hypothesis (HY-COMM-2026-CA84). Demonstrated in two original
  rules.

### B2. Stage one decision in the example, and name what controls it

- **Editorial move.** Every example of a rule with a cost should show a
  character choosing, with one real alternative. Add one sentence that
  states the counterfactual: "If X were different, they would choose Y."
- **Mechanism.** Comparing contrasting cases before or alongside a
  principle improved learning (L-15, L-16). The counterfactual sentence is
  a minimal contrasting case.
- **Corpus models:**
  - Pathfinder's chimera swim (O-01): outcomes at three roll bands.
  - Ironsworn's burn example (T-B09): which die is cancelled and what
    would change.
  - Cairn 2e's "One point fewer and you'd have been diseased" (T-B08).
  - Fate Core's Cynere weighing two ways to absorb a hit (O-02).
- **Fails when:** the example shows only success. A reader who learns from
  it learns the cost doesn't exist, which is the repository's "example
  capture" anti-pattern (demonstration C).
- **Test.** Transfer item (c) in `EX-COMM-2026-C78D`.
- **Status:** repeated observation plus mechanism (HY-COMM-2026-CEE9).

### B3. Choose example details by what the decision depends on

- **Editorial move.** For each concrete detail in an example, ask: if I
  delete it, does any part of the decision disappear?
  - If yes, keep it. "Something heavy is dragging itself up the stairs"
    makes the cost of helping real.
  - If no, it is decoration. Move it, or cut it if space is short.
- **Mechanism.** Vivid details that are *relevant* raise perceived
  interest (L-07). Irrelevant ones hurt learning (L-08–L-10).
- **Status:** mechanism. Demonstrated in Edit 2 of both demonstrations.

### B4. Reuse characters for payoff, not for state

- **Editorial move.** Recurring characters work when a later rule pays off
  a relationship the reader already knows. Fate Core's renamed aspect
  *I've Got Zird's Back* lands because the reader knows the trio (O-03).
  They cost the reader when a later example depends on *numbers* set long
  before. To follow the Og example, the reader must remember Landon's
  stress boxes from character creation (O-04).
  - Rule of thumb: when a recurring character reappears, restate any number
    the example uses, in the example itself.
- **Helps when:** the book models long play. Ironsworn's Kuno shows burn
  and save decisions over a whole example (O-09). Campaign games benefit
  most.
- **Fails when:** a reader opens the book in the middle, which every
  returning player does.
- **Alternative.** Self-contained, one-off examples (Blades, O-08) cost no
  recall but build no attachment.
- **Status:** text observation. The trade-off is a hypothesis.

### B5. Use verbs that carry the rule

- **Editorial move.** Replace a permission noun ("assistance may be
  rendered") with a verb attached to an actor and a condition. Corpus
  sentences that do this: you can't roll an action unless the character is
  doing it; the fictional trigger and the move cannot come apart (O-17).
- **Mechanism.** Precise verbs make the trigger observable at the table.
  Conversational second-person style improved retention and transfer in
  short lessons (L-19, L-20). Note that it did **not** reliably raise
  interest (L-19).
- **Status:** text observation plus mechanism.

### B6. Give the GM the first misunderstanding, not only the rule

- **Editorial move.** For each procedure a GM will teach, add one sentence
  naming the most likely misreading and the correct reading. Where to look
  for it:
  - an outcome players will over-generalize (always spending resources);
  - an exception they will miss (the one-helper limit; no pushing in
    combat);
  - a word that means something else in ordinary English.
- **Corpus support.** The Call of Cthulhu Quick-Start teaches pushing with
  foreshadowing and a worked failure (T-B10). The D&D 2014 rest rule's
  "1 hour of walking, fighting…" invites a predictable argument (T-B01).
  The 2024 text fixed it by listing the interruptions (T-B02).
- **Status:** text observation.

---

## C. Sustaining a chapter (equipment, recovery, advancement, conditions)

### C1. Open quiet chapters with why the procedure exists

- **Editorial move.** Begin with what the phase is *for* in play, in one
  or two sentences: "a break for the players", "adventurers can't adventure
  every hour". Then give the procedure.
- **Corpus support.** Blades' downtime (T-B06) and D&D 2014 resting
  (T-B01) do this. D&D 2024 and Pathfinder resting do not (T-B02, T-B03).
- **Status:** repeated observation.

### C2. Hold attention with small scenes, not drama

- **Editorial move.** In a procedural chapter, insert a two- or
  three-sentence micro-scene that shows the procedure changing a
  character's situation. Examples: Blades' "Weird God Vibes" project and
  Zamira's pawned sword (T-B06), Fate Core's *Nearly Gutted* →
  *Bandaged* (T-B04).
- **Fails when:** it becomes a story the reader must remember later (B4).
- **Status:** text observation.

### C3. Break same-shaped runs

- **Editorial move.** Where three or more consecutive sentences have the
  same structure ("For a mild consequence… For a moderate consequence…"),
  convert the run to a table or labeled list. Then write *one* prose
  sentence about the interesting difference between the rows.
- **Why.** The monotony is not a clarity defect. Each sentence is clear
  (O-12). The reader cannot tell which row matters, so nothing invites the
  next sentence.
- **Counter-case.** A table with no prose is scannable but inert (O-13).
  Keep the one sentence of difference.
- **Status:** text observation.

### C4. Keep a consistent result shape

- **Editorial move.** Give every procedure of the same kind the same
  outcome ladder, in the same order and with the same labels. Blades
  repeats its 1–3 / 4–5 / 6 / critical ladder across downtime activities
  (T-B06), so each new activity is read by difference from the last.
- **Status:** text observation.

### C5. Let voice frame rules, but never state numbers in voice

- **Editorial move.** Voice is useful for the emotional frame of a rule.
  For example, the reassurance that pool dice come back (O-19), or the joke
  that you won't necessarily enjoy passing every roll (O-20). Probabilities,
  limits and exceptions go in plain statements. Check every voiced sentence
  that contains a number or a "never/always" against the specification.
- **Corpus support:** O-14, O-15, O-16. Transported readers notice fewer
  "false notes" (L-18). That is a plausible mechanism for why vivid voice
  can carry an error past an attentive reader.
- **Status:** text observation plus mechanism.

---

## D. Writing reference text

### D1. Write one specification and derive every layer from it

- **Editorial move.** Before writing prose for a procedure, fill in a table
  with these rows:
  - trigger
  - choices
  - timing
  - effect
  - cost
  - outcomes
  - exceptions
  - derived consequences

  Write the teaching text (B form) and the reference entry (A form) from
  it. Each time any value changes, re-run a conformance check (a table of
  specification lines against treatments). See both demonstrations.
- **Why.** Drift between layers is the most frequent defect in the corpus:
  - FAE gives two clearing times (T-B05) and a summary that disagrees with
    its detail (O-28).
  - Blades words the push option differently on two pages (O-29).
  - The two 2014 D&D texts disagree on rest wording (T-B01).
  - Pathfinder changed 6 hours to 8 without notice (T-B03).
  - The D&D 2024 SRD has step numbers carried over from another section
    (O-26) and a pointer to an index it lacks (O-27).
  - Cairn 1e has an example using armor its own list lacks (O-10).
- **Counter-case.** Lady Blackbird reprints its summary 11 times with zero
  drift (O-30), and a reader was still confused by the duplication.
  Consistency is necessary, not sufficient.
- **Status:** repeated observation (HY-COMM-2026-77D1, extending
  HY-COMM-2026-CFF5).

### D2. Put the exception in the entry a disputing player will open

- **Editorial move.** For each exception, list every entry a player might
  open mid-dispute. That means both the *general mechanic* (Opportunity
  Attacks; Burning Momentum; Pushing) and the *exceptional thing*
  (Teleportation; progress moves; Combat). Then do one of two things:
  - state the exception in each such entry; or
  - link in **both** directions.
- **Corpus support.**
  - The exceptional-thing entry worked every time.
  - The general-mechanic entry failed in D&D 2024's Opportunity Attacks
    entry (T-C02), Pathfinder's Reactive Strike (T-C04), Call of Cthulhu's
    pushing section (T-C08), and Ironsworn's Burning Momentum via its
    index (T-C09).
  - Pathfinder's links run only one way, from Step to Reactive Strike
    (T-C04).
  - Blades and the 2014 D&D paragraph place the exception with the rule
    (T-C01, T-C07).
- **Disconfirming case.** Ironsworn separates the rule and the exception,
  yet works in play, because the exception is printed in every progress
  move a player holds (T-C09). Repetition at the point of use can replace
  co-location.
- **Status:** repeated observation (HY-COMM-2026-77D1). Whether players in
  real disputes open the general entry first is untested. One old study
  found people browsing headings rather than the index (L-24).

### D3. State what the rule does not say

- **Editorial move.** When a ruling must be inferred by combining two
  entries, write the inference down once. Examples: Grappled plus
  Teleportation (T-C03); Armor plus Blast (T-C11). If you do not want to
  decide, say so ("the GM decides; most tables rule…").
- **Status:** text observation.

### D4. Make the reference entry a set of answers to table questions

- **Editorial move.** Label fields with the questions players ask: When?
  Do? Cost? If it fails? Again? Limits? Add a derived "sure thing" line
  only if you will keep it synchronized (demonstration A, Resolve).
- **Mechanism.** Minimalist manuals that supported reading to do, study
  and locate, and error recovery outperformed systematic manuals for
  novices in the designers' own evaluation (L-21, L-22). Publishers of
  complex board games split teaching (Learn to Play) from an alphabetical
  reference consulted during play (A01). That is a convention without
  outcome data. Expertise reversal (L-14) suggests that returning players
  are slowed by tutorial scaffolding in reference text.
- **Status:** mechanism. Lookup benefit is a hypothesis (HY-COMM-2026-77D1).

### D5. Decide when to teach once and when to repeat

Use this decision rule (hypothesis, from the corpus pattern):

| Rule type | Form |
|---|---|
| Used every session, with consequences or exceptions (the core roll, the resource spend) | Teach in full once (B form). Repeat as a compact entry (A form) where it is used: sheet, move, summary. Derive both from the specification (D1). |
| Used rarely, with an exception (teleport vs reactions) | One authoritative entry. Short pointers or a restated exception in every entry a dispute would open (D2). |
| Pure bookkeeping (encumbrance, rest timings) | Reference form only, with one sentence of why (C1). Don't write a B-form explanation that nobody needs. |

### D6. Check what survives outside the printed spread

- **Editorial move.** Before release, check every rules page four ways:
  1. **Plain text.** Copy it into a text editor. Does the reading order
     survive? Three-column pages do not (O-33).
  2. **Phone width.** Does the table become scattered cells?
  3. **Screen reader or read-aloud.** Are characters, tables or icons
     images (O-34, O-35)?
  4. **Web export.** Do "page 65", "the table" and "see the diagram"
     still point anywhere (O-36)?
- **Also.** Capitalized rules terms survive plain text and signal "this
  is a defined term" (O-40). Anchored headings survive phones (O-38).
  Silent web redirects between editions undermine citation and lookup
  (O-39).
- **Status:** repeated observation.

---

## E. Compact books and new editions

- **A compact version is not automatically faster.** FAE reaches its first
  outcome later than Fate Core, because it front-loads character creation
  (T-A05). It also quietly drops one of its parent's exceptions (T-C06).
  When cutting a parent book down, re-run the specification check against
  the parent's exceptions, not only its rules.
- **Clarifying an edition can cost examples.** Cairn 2e settled every open
  question its first edition left (T-C10) and removed the inline examples
  from its core rules (T-A13). Its designer explicitly traded minimalism
  for clarity (D-02). If examples move to another book, the core loses its
  teaching layer for players who never open that book.
- **Record silent changes.** Pathfinder's 6 → 8 hours (T-B03) is the kind
  of change a returning player will apply wrongly from memory. A
  change-list entry costs one line.

---

## F. What the research cannot tell you yet

1. Whether any of these moves raises **voluntary continuation**. No study
   measured that outcome for instructional text (L-26, L-27). The reader
   test is designed to.
2. Whether setting-first openings help readers who came for the setting.
3. How much voice helps over long reading. Conversational-style effects
   were small in lessons over 35 minutes (L-19), and a rulebook is read for
   hours.
4. Whether players in real disputes open the general entry or the
   exceptional one first.
5. Whether recurring characters raise attachment enough to offset recall
   costs.

---

## One-page editorial pass

Use this with a draft chapter in hand. Choose **one passage for each
column**, and write the one-line reason beside it. Do not score the
chapter: the evidence does not support numeric precision.

**Step 1: Mark the reader.** Mark one reader for the chapter: newcomer,
first-session player, teaching GM, or returning player. If the chapter
serves several readers, mark which sections serve which.

**Step 2: Make four picks.**

| | **Cut** one passage | **Rewrite** one passage | **Preserve** one passage | **Test** one passage with readers |
|---|---|---|---|---|
| **Look for** | Setting or "about this game" text before the first choice that explains no rule (A4). A detail whose deletion removes no part of any decision (B3). A same-shaped run of sentences that a table would carry (C3). A repeated rule copy that no reader situation needs (D5). | An example that shows only success, or hides its target number (A3, B2). A rule whose interesting consequence sits in a "Note that…" at the end (B1). A voiced sentence containing a number, "always" or "never" (C5). An exception missing from the entry a disputing player would open (D2). | A sentence that states a consequence or choice and is answered in the next paragraph (central question). An example with a counterfactual line (B2). A precise verb that makes a trigger observable (B5). A detail the decision depends on (B3). | Any rewrite where engagement and accuracy might trade off: a consequence-first opening, a long recurring example, a voice-heavy rule, or a new reference entry. |
| **Check before acting** | Run the specification conformance check. A cut must remove no trigger, cost, outcome or exception. If the passage explains *why* a rule exists, move it next to that rule instead of cutting it. | Write the specification first. Check the rewrite line by line. Keep a complete procedure paragraph after any narrative opening. | Name what the passage asks the reader to notice, remember or infer. If that is a recurring character's earlier *numbers*, restate them here. | Write three treatments (reference, first-read, current draft) with a conformance table. Use `EX-COMM-2026-C78D`'s free-choice continuation, comprehension, transfer and lookup measures, recorded separately. |
| **Write the reason as** | "Cut X: it delays the first choice by N words and carries no specification line." | "Rewrite X: the reader cannot tell what controls the decision; add the counterfactual." | "Keep X: it creates the question that the next paragraph answers." | "Test X: we expect higher continuation; we would revert if comprehension or transfer drops." |

**Step 3: Run four final checks on the chapter.**

1. Does every question the chapter opens get answered within it (A2)?
2. Is every number in this chapter the same here as on the sheet, the
   summary and the reference card (D1)?
3. Would a returning player who opens *this* chapter mid-dispute find the
   exception (D2)?
4. Does the chapter read correctly as plain text, at phone width, and
   aloud (D6)?
