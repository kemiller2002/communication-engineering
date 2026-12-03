# Controlled editorial demonstration: one rule, three treatments

**Package:** RP-COMM-2026-9D88  
**Mission:** MS-COMM-2026-74F9  
**Created:** 2026-12-03  
**Status:** original demonstration prose; no reader has seen these passages.
Every claim below about what a version "asks the reader to do" is an analytic
prediction. Whether it changes reader behavior is the question
`EX-COMM-2026-C78D` is designed to answer.

This file holds two controlled demonstrations. Each one fixes the mechanic in
a written specification **before** any prose. It then gives three treatments
of the same rule:

- **A.** A compact reference entry for use during play.
- **B.** A first-read explanation meant to make the reader curious about using
  the rule.
- **C.** A plausible weaker draft that shows a failure the research found.

All three treatments must state the same trigger, choices, timing, costs,
outcomes and exceptions. A conformance table after each set checks every
specification line against every treatment. Annotations then name the exact
editorial moves.

Demonstration 1 uses an explicitly **hypothetical** mechanic that belongs to
no published game. Demonstration 2 uses Aevor's Resolve mechanic. Its
conclusions about Aevor are kept apart from the general findings in
[`AEVOR-APPLICATION.md`](AEVOR-APPLICATION.md).

---

## Demonstration 1 — an ordinary rule: "Lend a Hand" (hypothetical)

### Specification H (written before prose)

This is a hypothetical cooperation rule. It is written for this
demonstration and is not taken from any game in the corpus. It assumes a
generic game in which an action may be rolled "with advantage" (roll two
dice and keep the better one). Each participant gets one action per exchange.

| Line | Element | Specification |
|---|---|---|
| H1 | Trigger | Another character is about to roll for an action. You are present, could plausibly contribute, and have not acted this exchange. |
| H2 | Choice | Say how you help. The GM decides whether that help is plausible. |
| H3 | Timing | Declare before the roll. |
| H4 | Effect | The acting character rolls with advantage. |
| H5 | Cost | Helping uses your action for this exchange. |
| H6 | Outcome on failure | If the roll fails, you also suffer the failure consequence that the GM named for the action. |
| H7 | Exception: stacking | Only one helper per roll. Further helpers add nothing. |
| H8 | Exception: impossibility | Help cannot make an impossible action possible. |
| H9 | Exception: implausible help | If the GM rules the help implausible, it has no effect and your action is not used. |

### Treatment A — compact reference entry

> **Lend a Hand**
> **When:** someone is about to roll, you could plausibly help, and you
> haven't acted this exchange.
> **Do:** before the roll, say how you help. If the GM agrees, they roll
> with advantage.
> **Cost:** this is your action.
> **If they fail:** you suffer the consequence too.
> **Limits:** one helper per roll. Help can't make the impossible possible.
> If the GM rules your help wouldn't work, you keep your action.

*67 words.*

### Treatment B — first-read explanation

> Helping is a promise to go down together.
>
> Dov is on his knees at a jammed cellar door, working the lock. Something
> heavy is dragging itself up the stairs behind them. Ines has a choice. She
> can watch the stairs, which is her own action and keeps her clear of
> whatever happens at the door. Or she can brace the warped door with her
> shoulder so that the bolt slides free. If she braces it, Dov rolls with
> advantage: he rolls two dice and keeps the better. But if he still fails,
> the GM's warning applies to both of them, and both are caught at the door
> when the thing arrives.
>
> If the stairs were empty, Ines would simply help, because her action would
> have nothing better to do. The rule matters when your action has another
> use and the failure has teeth.
>
> To lend a hand, say how you help before the roll, while you still have
> your action this exchange. If the GM agrees the help could work, the roller
> gets advantage, and your action is spent. If the GM rules it couldn't work,
> nothing happens and you keep your action. Only one person can help a
> given roll. A second helper changes nothing, so the rest of the group
> should look for something else to do. No amount of help makes an
> impossible task possible.

*215 words.*

### Treatment C — plausible weaker draft ("accurate and inert")

> **Cooperation**
>
> Throughout history, people have achieved more together than alone. From
> barn raisings to bank robberies, cooperation is at the heart of every
> great story, and the game reflects this.
>
> A character who has not yet acted in the current exchange may assist
> another character who is about to make a roll, provided that the assisting
> character is present and could plausibly contribute. The assisting player
> declares the nature of the assistance prior to the roll. The GM determines
> whether the assistance is plausible. Plausible assistance grants advantage
> on the roll. Assistance consumes the assisting character's action for the
> exchange.
>
> *Example:* Marcus wants to climb the wall. Lena helps by giving him a
> boost. Marcus rolls with advantage, gets a 17, and climbs the wall.
>
> Note that if the roll fails, the assisting character also suffers the
> stated consequence of failure. Only one character may assist a given roll.
> Assistance cannot render an impossible action possible. If assistance is
> judged implausible, it has no effect and the action is not consumed.

*172 words.*

### Conformance check against specification H

| Line | A | B | C |
|---|---|---|---|
| H1 trigger (present, plausible, not yet acted) | "When" line | "while you still have your action this exchange"; "say how you help"; Ines is present | second paragraph, first sentence |
| H2 say how; GM judges | "say how you help. If the GM agrees" | "say how you help … If the GM agrees the help could work" | "declares the nature … GM determines whether" |
| H3 before the roll | "before the roll" | "before the roll" | "prior to the roll" |
| H4 advantage | "they roll with advantage" | "the roller gets advantage" (defined in the example) | "grants advantage" |
| H5 uses your action | "this is your action" | "your action is spent" | "consumes the assisting character's action" |
| H6 shared failure | "you suffer the consequence too" | "the GM's warning applies to both of them" | "Note that if the roll fails …" |
| H7 one helper | "one helper per roll" | "Only one person can help a given roll" | "Only one character may assist" |
| H8 impossibility | "can't make the impossible possible" | "No amount of help makes an impossible task possible" | "cannot render an impossible action possible" |
| H9 implausible: no effect, action kept | "If the GM rules your help wouldn't work, you keep your action" | "If the GM rules it couldn't work, nothing happens and you keep your action" | "If assistance is judged implausible …" |

All three treatments conform. C is not wrong. Its weaknesses are order,
emphasis and example design, which is the point of including it. A rewrite
that fixes engagement while breaking a specification line would fail this
check.

### Annotations: what each version asks of the reader

**A asks the reader to find a field, not to read a paragraph.** Each label
(When / Do / Cost / If they fail / Limits) matches a question a returning
player asks at the table. The order follows the order of play: trigger,
declaration, cost, consequence, edge cases. The reader must already
understand "advantage" and "exchange", so A depends on a teaching layer
elsewhere. Predicted failure: a first-time reader can follow A and still not
see why anyone would decline to help, because A states the cost but stages
no choice.

**B asks the reader to notice a trade-off before learning the procedure.**
The first sentence states the consequence (shared failure) as a claim about
what helping *means*. The example then stages one decision with two
legitimate options (watch the stairs, or brace the door). The procedure
arrives only after the reader has a reason to want it. Three specific moves
carry this:

1. **Consequence-first opening sentence.** This is the rule's most
   interesting implication, placed where C places a history lesson.
2. **A counterfactual sentence** ("If the stairs were empty…"). It tells the
   reader which fictional circumstance controls the decision. This is the
   test this guide applies to every example: can the reader say what would
   change if the circumstances were different?
3. **The procedure is still complete.** Every specification line appears in
   B's last paragraph, so the engaging opening does not have to carry rules
   on its own. The "one helper" limit ends with a practical instruction
   ("look for something else to do"), not a bare prohibition.

B also asks for more working memory. The reader holds Dov, Ines, the door
and the stairs while learning a rule. Predicted failure: if Dov and Ines
reappear three chapters later without being reintroduced, a reader who
skipped this section must reconstruct them.

**C asks the reader to sort an undifferentiated list.** Every sentence has
the same grammatical weight ("The assisting player declares… The GM
determines… Plausible assistance grants…"). The rule's one interesting
consequence (shared failure) is demoted to a "Note that" afterthought below
an example. The example shows only the success branch and contains no
decision, so it cannot show the cost. It is example capture in the sense of
the repository's anti-pattern list: a reader who learns from the example
alone learns that helping is free. The opening paragraph is setting-flavored
material that explains nothing about the rule.

### Edit 1 — improving engagement by deleting material (C → C′)

Delete C's first paragraph ("Throughout history … reflects this.").

- **What is lost:** nothing that any specification line needs. The
  paragraph names no trigger, cost or outcome.
- **What is gained:** the rule now starts at its trigger. In a one-page
  rule, the deleted paragraph was 30 of 172 words (17%). It sat before the
  first actionable sentence.
- **Mechanism (plausible, untested here):** a generic opening sets up no
  question that the next paragraph answers. The seductive-details
  literature [EV-COMM-2026-B741] also finds that interesting but irrelevant
  material tends to reduce learning of the main content. The deletion
  removes that risk at no cost to the rule.
- **When the deletion would be wrong:** if the paragraph had carried a *why*
  (for example, "help is risky because the helper exposes themselves"), it
  would explain the cost and should be kept and moved next to the cost.

### Edit 2 — improving engagement by adding a concrete detail (B₀ → B)

An earlier draft of B (B₀) had the same example without one clause:

> B₀: Dov is working a jammed lock. Ines can watch the stairs or brace the
> door …

B adds: "Something heavy is dragging itself up the stairs behind them."

- **What the clause adds:** it gives Ines's alternative action a value, so
  that declining to help becomes a real option. Without it, "watch the
  stairs" is a placeholder and the trade-off is invisible.
- **Test of the detail:** delete it and ask whether the cost line (H5) still
  matters to the reader. In B₀ it does not, because nothing threatens from
  the stairs. The detail earns its place because it is the condition the
  counterfactual sentence names.
- **Contrast with a seductive detail:** adding "the door is carved with
  angels from the 1871 fire" would be just as vivid and change nothing about
  the choice. That kind of addition belongs in setting material, if
  anywhere.

---

## Demonstration 2 — a rule with uncertainty and cost: Aevor's Resolve

### Source and status

- **Source:** Aevor design repository (`kemiller2002/aevor`),
  `design/mechanics/resolve-and-d20.md`, last changed in commit
  `1f0d473b` (2026-12-01). The file is headed "approved design direction;
  numerical implementation is a prototype, not balanced or final"
  (2026-11-29).
- **Conflicting older source:** `design/playtest/aevor-0.1.md` is a "frozen
  experimental baseline" that uses 2d6 and a +2 Resolve bonus. It predates
  the d20 direction. This demonstration follows the newer approved d20
  direction and does not use the 0.1 numbers.
- **Status of the values used below:**
  - **[Approved]**: a requirement in the "Approved requirements" section.
  - **[Prototype]**: a working-prototype value that Aevor has explicitly not
    finalized.
  - **[Demo assumption]**: an open Aevor decision. It is fixed here only so
    that the prose can be checked. It is **not** an Aevor rule.

### Specification R (written before prose)

| Line | Element | Specification | Status |
|---|---|---|---|
| R0 | Base roll | Roll d20 + capability modifier against a difficulty, which may exceed 20. A natural 15+ grants a free additional d20, which is added. A natural 15+ on that extension grants another. | Approved (difficulty >20, extension); Prototype (threshold 15); Demo assumption (extensions repeat) |
| R1 | Trigger | The total, including free extensions, is below the difficulty, and the GM has not yet established the outcome. | Approved ("after the initial roll"); Demo assumption (spending only when short: Aevor has left open whether Resolve can improve an already successful result) |
| R2 | Choice | Spend 1 Resolve, or accept the result. | Approved |
| R3 | Timing | After the roll and any extensions, before the outcome is established. You may decide again after seeing each paid roll. | Approved (after roll); Prototype (sequential spending, no cap, under test) |
| R4 | Effect | Roll a d20 and add the natural result or 10, whichever is higher. A natural 15+ on this paid roll grants a free extension. | Prototype |
| R5 | Cost | The point is spent. Resolve does not refresh after encounters. Unspent Resolve carries forward and is also what you may invest in permanent advancement at the end of a section. | Approved |
| R6 | Knowledge | The GM states the difficulty before the roll. | Demo assumption (open in Aevor: "whether players need to know target difficulty before spending") |
| R7 | Exception: impossibility | An inherently impossible action stays impossible. No Resolve is spent on it. | Approved ("remains impossible"); Demo assumption ("no Resolve is spent") |
| R8 | Exception: history | Spending Resolve does not erase character history. | Approved |
| R9 | Derived consequence | Because a paid roll adds at least 10, a total that is short by 10 or less always succeeds with one Resolve. With *n* Resolve, any shortfall of 10*n* or less can be guaranteed. | Derived arithmetically from R4 (Prototype); see check below |

**Arithmetic check for R9.** Success means the total equals or exceeds the
difficulty. A paid roll adds max(10, d20) ≥ 10, so any shortfall *s* ≤ 10 is
closed by one paid roll. If *s* ≤ 20, the first paid roll adds at least 10,
which leaves a shortfall of at most 10, and a second paid roll closes it.
Induction gives *s* ≤ 10*n* for *n* points. Worked case used below: shortfall
14. The first paid roll succeeds on a natural 14–20 (7 in 20). Otherwise it
adds 10–13, which leaves a shortfall of 1–4, closed with certainty by a
second point. So the expected cost is 1 point with probability 7/20 and 2
points with probability 13/20. Writing the specification first surfaced R9.
The Aevor design document lists "guaranteed success" as an untested property,
and R9 shows it holds broadly under the prototype numbers. That is an Aevor
design observation, not a writing finding (see
[`AEVOR-APPLICATION.md`](AEVOR-APPLICATION.md)).

### Treatment A — compact reference entry

> **Resolve** *(prototype values)*
> **When:** your total, after any free extensions, is below the difficulty
> and the GM hasn't said what happens yet.
> **Spend 1:** roll d20; add the die or 10, whichever is higher. Natural
> 15+: roll again and add.
> **Again?** You may spend another after seeing the result. No limit.
> **Sure thing:** short by 10 or less → one point succeeds.
> **Cost:** spent Resolve is gone. It doesn't come back after a fight, and
> what you keep is what you can invest in advancement when the section ends.
> **Never:** Resolve can't make an impossible action possible.

*85 words.*

### Treatment B — first-read explanation (with a 1927 Chicago situation)

> Every point of Resolve is a piece of your character's future that you can
> spend right now.
>
> Chicago, January 1927. Mae Kowalski has the ledger inside her coat, and the
> freight car carrying it out of the rail yard is pulling away. The GM sets
> the jump at difficulty 22. Mae's capability adds 3. She rolls a natural 9,
> for a total of 12. She is ten short.
>
> Mae has 3 Resolve. If she spends one, she rolls again and adds the die or
> 10, whichever is higher. Since she is exactly ten short, the jump is now
> certain. That point is gone, though. Resolve doesn't come back when the
> scene ends. At the end of the section, the points she still holds are the
> ones she can invest in becoming permanently better. So her question isn't
> "Can I make it?" It is "Is this ledger worth a piece of who Mae becomes?"
>
> If the freight car were only carrying crates, she would let the jump fail
> and keep the point.
>
> When the gap is wider, Resolve becomes a wager about how much you are
> willing to pay. Fourteen short, one point works if the die shows 14 or
> more, and a second point always finishes the job. Each time, you see the
> result before deciding whether to spend again. Some things no amount of
> Resolve can do: an impossible action stays impossible, and you spend
> nothing on it.
>
> The procedure in full: roll d20 plus your capability against the
> difficulty. A natural 15 or more lets you roll again and add. If your
> total is still short and the GM hasn't yet said what happens, you may
> spend Resolve, one point at a time, as above. A natural 15 or more on a
> paid roll also lets you roll again and add.

*282 words.*

### Treatment C — plausible weaker draft ("lore first, choice elsewhere")

> **Resolve**
>
> In the shadowed streets of the Prohibition era, it is not strength or
> luck that separates the survivors from the dead. It is Resolve: the iron
> will to keep going when the city wants you to fall. Resolve represents
> your character's inner fortitude, determination and refusal to yield.
>
> After rolling, if the total does not meet the difficulty and the outcome
> has not been established, a player may spend 1 Resolve to roll an
> additional d20 and add the higher of the natural result or 10. A natural
> result of 15 or higher on an additional die permits a further roll, which
> is added. Multiple expenditures are permitted on a single action. Resolve
> cannot make an impossible action possible.
>
> *Example:* Frank needs 22 and rolls a total of 12. He spends 1 Resolve,
> rolls a 6, adds 10, and reaches 22.
>
> Resolve is not regained at the end of an encounter. For the use of
> Resolve in advancement, see Chapter 9.

*150 words.*

### Conformance check against specification R

| Line | A | B | C |
|---|---|---|---|
| R0 base roll, extension | "after any free extensions" (base roll taught elsewhere) | last paragraph | "After rolling …"; base extension assumed from elsewhere |
| R1 trigger: short, outcome not established | "When" line | "If your total is still short and the GM hasn't yet said what happens" | "if the total does not meet … and the outcome has not been established" |
| R2 spend or accept | "Spend 1" | "If she spends one" / "let the jump fail" | "may spend 1 Resolve" |
| R3 sequential, after seeing result | "Again? … after seeing the result. No limit." | "you see the result before deciding whether to spend again" | "Multiple expenditures are permitted" (does not say decisions follow each result; **partial**) |
| R4 max(10, d20); natural 15+ extends | "Spend 1" line | Mae paragraph + last paragraph | second paragraph |
| R5 cost: no refresh; competes with advancement | "Cost" line | "Resolve doesn't come back … invest in becoming permanently better" | "not regained …"; advancement deferred to "Chapter 9" (**present only by cross-reference**) |
| R6 difficulty known first | implicit ("below the difficulty") | "The GM sets the jump at difficulty 22" | implicit |
| R7 impossibility | "Never" line | "an impossible action stays impossible, and you spend nothing on it" | "cannot make an impossible action possible" (does not say nothing is spent; **partial**) |
| R8 history not erased | **absent** | **absent** | **absent** |
| R9 derived certainty | "Sure thing" line | "the jump is now certain"; "a second point always finishes the job" | **absent** (derivable but not stated) |

**Check outcome.** No treatment contradicts the specification. R8 is
missing from all three. That is a deliberate omission and a finding: R8
concerns the record of play, not the moment of spending, so it belongs in
the advancement section. Leaving it out of the spending rule is defensible
as long as the advancement text carries it. An editor should record that
omission rather than discover it later. C is **partial** on R3, R5 and R7.
Its gaps fall exactly where the research predicts weaker drafts fail. The
competing use of the resource is moved to another chapter, and the decision
point between paid rolls is blurred into "multiple expenditures are
permitted".

### Annotations: what each version asks of the reader

**A** compresses the rule into the questions asked at the table: *Can I
spend now? What do I roll? Can I go again? Is it certain? What does it cost
me? What can't it do?* Its "Sure thing" line is the only place where A does
arithmetic for the reader. Its inclusion is a judgment call. It turns a
derived property (R9) into a lookup, which saves a table from re-deriving
it mid-session. The cost is one more line that must be kept in sync if the
prototype's 10 changes. That synchronization risk is real: R9 is the line
most likely to become silently false when the numbers change (see the
single-source practice in the guide).

**B** asks the reader to feel a trade-off before memorizing a procedure:

1. **Consequence-first opening.** The opening sentence makes the resource's
   double role (spend now / invest later) the subject, before any dice
   appear.
2. **Numbers chosen to expose the interesting case.** "Ten short" is the
   boundary at which one point makes success certain. A natural 9 against
   22 with +3 is ordinary arithmetic the reader can check. The example is
   built so that its most important consequence, certainty bought at a
   price, appears without a separate explanation.
3. **The question is reframed in the reader's terms**: "Is this ledger worth
   a piece of who Mae becomes?" This is the move most likely to create
   desire to use the rule. It is also the most likely to mislead if the
   advancement rules end up making Resolve cheap to replace.
4. **Counterfactual sentence**: "If the freight car were only carrying
   crates…" It names which fictional circumstance controls the decision.
5. **A second case with a wider gap.** It shows the rule's uncertain region
   (14 short) so that the reader does not generalize from the certain case.
   This is the guard against example capture.
6. **The procedure appears in full at the end.** The reader can skip the
   narrative on a reread.

**Does the 1927 Chicago situation earn its space?** Test it by substitution.
Replace "Chicago, January 1927 … rail yard" with "Mae has the ledger, and the
train carrying it is pulling away." Every specification line survives. The
setting words add one thing the rule needs: the ledger's value is legible as
*evidence someone wants destroyed*, which justifies the stakes in the
counterfactual. The year and city add tone but no rule information.
Verdict: the *situation* (a valuable object leaving reach) earns its space,
and the *date stamp* is optional flavor that costs about five words. For an
Aevor book where period play is the product, keeping the stamp is
reasonable. For a rules primer, drop it. That is a judgment for readers to
test, not a finding.

**C** shows two failures the corpus documents:

1. **Lore-first opening that describes the resource's meaning rather than
   its use.** "Inner fortitude" does not tell the reader when they would
   want to spend it.
2. **The choice is split across chapters.** The cost that makes spending
   interesting (forgoing advancement) is moved to "Chapter 9". A reader of
   C learns a mechanic with no reason to hesitate. Their first in-play
   decision will be "always spend when short", until they reach Chapter 9.
   Its example (Frank) has a total, a die and an addition, but no stakes and
   no alternative. So it is correct but cannot teach the decision.

### Edit 1 — improving engagement by deleting material (C → C′)

Delete the first paragraph of C ("In the shadowed streets … refusal to
yield.").

- **Specification impact:** none. The paragraph carries no rule.
- **Predicted effect:** the reader reaches the trigger in the first
  sentence. The repeated corpus observation is that lore-first openings
  postpone the reader's first possible choice without explaining the rule
  (see the corpus register, opening-route traces).
- **Counter-case:** if the setting had made Resolve scarce *for a reason the
  reader can use* (for example, "the Accord rations favors"), it would
  explain the no-refresh cost and should be kept beside that line.

### Edit 2 — improving engagement by adding a concrete detail (B₀ → B)

An earlier B₀ read: "She is ten short. She spends 1 Resolve and makes the
jump." B adds one sentence of concrete state, "Mae has 3 Resolve", and
the consequence that follows from it: "At the end of the section, the points
she still holds are the ones she can invest."

- **What the addition does:** it makes the opportunity cost countable. A
  reader can now picture Mae ending the section with 2 points instead of 3.
- **Why this is the right detail:** it is the variable the decision depends
  on. A detail about the freight car's color would add vividness without
  adding a decision.

---

## What these demonstrations show, and what they do not

- They show that the same specification can be written to emphasize lookup
  (A), decision (B) or bare compliance (C) without changing a single
  mechanical fact. Engagement and accuracy can therefore be varied
  independently in a reader test. That is the precondition for
  `EX-COMM-2026-C78D`.
- They show that writing a specification first catches omissions (R8) and
  exposes derived properties (R9) that prose drafting would likely miss.
- They do **not** show that B is more engaging, that C is less
  comprehensible, or that A supports faster lookup. Those are predictions.
  The demonstration passages are the stimuli; the evidence must come from
  readers.
