# Rules people can find, apply, and settle quickly: a cross-discipline playbook

**Package:** RP-COMM-2026-EA73
**Evidence:** [`CROSS-DISCIPLINE-REGISTER.md`](CROSS-DISCIPLINE-REGISTER.md)
(rows MED, ENG, LAW, SPT, COG) and evidence records EV-COMM-2026-B3F4,
AC26, 12E0, 95FE, ADFB, 4505, DF3E, C066, 494B, 5864, FD89
**Demonstration:** [`LOOKUP-DEMONSTRATION.md`](LOOKUP-DEMONSTRATION.md)
**Test:** `EX-COMM-2026-9D96` (proposed, not run)
**Builds on:** `research/analyses/ttrpg-rulebooks/AUTHORS-GUIDE.md` §D
(reference), RP-COMM-2026-9D88
**Created:** 2026-12-03

## What this covers

Medicine, engineering, law and sport all face the problem a rulebook faces
mid-session. Someone in the middle of a task hits a question about a rule.
They need the answer now, it must be right, and the people around them must
accept it. This playbook takes what those fields do, sorts it by the
evidence behind it, and turns it into moves for game rulebooks and other rule
documents.

It has four parts:

1. **Write the rule plainly** (§1).
2. **Make the rule fast to find** (§2).
3. **Settle a rules question quickly** (§3).
4. **Get the rule used** (§4).

It ends with the places where the fields disagree (§5) and a one-page pass
(§6).

## How to read the strength of each recommendation

- **Measured:** at least one study measured an outcome that matters here:
  finding, understanding or correctly applying a rule, missed steps, or time.
  The domain and the size of the effect are given.
- **Convention:** several fields independently require it in standards or
  official rule texts. Nobody has measured its effect.
- **Inference:** reasoned from measured findings in a neighbouring task. It
  has not been tested on rules.

No study anywhere has measured rule lookup in a game rulebook. No study
measured any rapid-ruling protocol in any field. Every recommendation for
games is therefore a transfer, and §5 says where the transfer is weakest.

---

## §1. Write the rule plainly

### 1.1 Make every rule decidable and executable

**Move.** Write each rule as four parts:

- a **trigger** the reader can check against the situation;
- an **action** the reader can carry out;
- a **cost or consequence**;
- the **exceptions**.

If a reader cannot tell whether the trigger holds, the rule will produce a
dispute no matter how well it reads.

**Evidence.** Convention plus one measured case. GLIA audits every clinical
recommendation for Decidability and Executability (MED-32). The Ottawa ankle
rule is a short list of observable, yes/no criteria, and it was 100%
sensitive (MED-19). The UK drafting guidance rejects "unless the context
otherwise requires" because the reader cannot decide it (LAW-10).

**Test.** For each rule, write one situation where the trigger clearly
holds, one where it clearly fails, and one at the boundary. If two readers
disagree on the boundary case, rewrite the trigger.

### 1.2 Put the condition before the action

**Move.** Write "When X, do Y" or "If X, do Y". Define IF (may or may not
happen) and WHEN (expected to happen) once, and use them consistently.

**Evidence.**

- **Convention:** FAA AC 120-71B §4.8, "Conditions should always precede
  actions" (ENG-05, re-checked).
- **Measured, but conflicting:** in reading-time studies, Spoehr et al.
  found condition, then action, then consequence fastest. Dixon found
  action-first faster for some tasks (COG-08).
- **Inference:** someone looking up a rule is scanning for their
  situation, so the situation should come first.

**Where it fails.** Multi-step procedures: here, stating the *goal* first is
the better-supported finding (COG-08).

### 1.3 State rules affirmatively, and don't stack "or", negation and grouping in one sentence

**Move.**

- Write what the reader does, not what they don't.
- Split a sentence that combines "or", "not" and a nested group.
- When a rule has two or more "or" branches or exceptions, move it to a
  table or flow (§2.1).

**Evidence.** Measured, in the laboratory.

- In prose, accuracy and speed got worse with "or", grouping and compound
  negation. The hardest form cost about 6 seconds and about 33% more errors
  (COG-04).
- Negation adds a constant processing cost (COG-05).
- Marking what applies was faster than deleting what doesn't (COG-07).
- Centre-embedded clauses hurt comprehension even for expert lawyers
  (LAW-06).
- Rewrites that removed negatives, passives and embeddings improved jury
  comprehension (LAW-01, LAW-02, LAW-04).

### 1.4 Use a closed set of obligation words, and define them once

**Move.** Pick three or four words and define each one on the first page,
for example:

- **must:** required;
- **may:** permitted, your choice;
- **can't:** forbidden, and no effect can override it unless it says so;
- **the GM decides:** a judgment call.

Never use "should" for a rule. Keep "should" for advice, and say that it is
advice.

**Evidence.**

- **Measured.** Among 12 obligation terms, only "must" (median 100, IQR 5)
  and "may" (median 37) carried a consistent meaning. "Should", "is
  indicated" and the rest were read very differently by different people
  (MED-27, re-checked).
- **Convention across four fields:**
  - RFC 2119/8174 (ENG-09);
  - ISO Directives §7 (ENG-11);
  - MIL-STD-38784B §4.8.8 (ENG-15);
  - GRADE's fixed strength wording (MED-28);
  - Magic's "can't beats can" (SPT-06, re-checked).

**Where it fails.** Marking the words in capitals, as RFC 8174 does, fights
readability guidance against all caps (ENG-05 §4.5.4). Use a consistent
typeface or a glossary instead.

### 1.5 One term, one meaning, and match what's on the sheet

**Move.**

- Use the exact word printed on the character sheet, card or board.
- Never use a game term in its everyday sense nearby. If "action" is a
  game term, don't write "take action to escape".

**Evidence.**

- **Convention:** AC 120-71B §4.3.2 and §5.4 (ENG-05); the NUREG-0899
  vocabulary list and label match (ENG-06); ASD-STE100 (ENG-17).
- **Measured:** controlled language improved comprehension *and* locating
  information, but only for complex procedures (ENG-18, ENG-20).

### 1.6 Keep rules out of examples and notes

**Move.**

- Examples and notes illustrate. They never add, change or limit a rule.
- If an example reveals something the rule doesn't say, move it into the
  rule.
- If readers need a note to understand a rule, rewrite the rule.

**Evidence.** Convention: ISO Directives §24.5 and §25.5 (ENG-11); NEC Style
Manual §2.1.10 (ENG-14, re-checked); MIL-STD-38784B, under which no warning
or note may contain a step (ENG-15). This also matches the WI-0012 finding
that example-only rules drift (RP-COMM-2026-9D88).

### 1.7 Put exceptions right after the rule, and treat a pile of them as a defect

**Move.**

- Put each exception immediately after the rule it modifies, with the
  required ones before the permissive ones.
- Number them when there are two or more.
- When a third exception appears, consider rewriting the base rule.

**Evidence.** Convention: NEC Style Manual §2.1.9.1.1 and §2.1.9.3 (ENG-14,
re-checked). WI-0012's corpus finding refines this: co-location, repetition
at the point of use, and two-way links all worked. A one-way link failed
(RP-COMM-2026-9D88).

### 1.8 Flag what is costly or irreversible *before* the step

**Move.** If a choice spends something that won't come back, or can't be
undone, say so in the trigger line, not afterwards.

**Evidence.** Convention:

- AC 120-71B §4.8 says to identify irreversible actions in the preceding
  condition (ENG-05).
- MIL-STD-38784B §4.8.10 puts warnings before the step (ENG-15).
- Z535.6 requires stating the hazard, the consequence and how to avoid it
  (ENG-16).

**Where it fails.** Overuse dilutes the flag (ENG-04, ENG-05 §4.7).

### 1.9 Plain wording does not fix a counter-intuitive rule

**Move.** When a rule contradicts what readers expect, say so outright
("This is not how X usually works:") and give one worked example where the
expectation fails.

**Evidence.** Measured:

- Plain redrafting raised contract comprehension, but it stayed very low
  because the concepts clashed with readers' beliefs (LAW-07).
- Tax rewrites left the complexity "in the concepts" (LAW-12, LAW-13).
- Golf's rewriters name the trade-off themselves: simple rules are
  sometimes unfair, and fair ones need exceptions (SPT-01).

### 1.10 Don't use readability scores as evidence

Formulas cannot see headings, indexes, tables or where an exception sits
(COG-18). A rewritten tax act scored only "slightly more readable" (LAW-13).
Measure finding and applying rules directly (§2.4).

---

## §2. Make the rule fast to find

### 2.1 Choose the format by the logic of the rule

**Move.**

| Rule shape | Format |
|---|---|
| Simple "A and B → do C" | One plain sentence |
| Any "or", an exception, a negated condition, or a nested condition | A decision table or a flow, running left to right and top to bottom |
| A sequence the reader must carry out in order | Numbered steps, one action each, with the end marked |

- Put a one-line "how to read this" above every table or flow.
- Have readers use a format once before they need it in play.

**Evidence.** Measured, but in the laboratory, not on rulebooks.

- Flowcharts or tables beat prose on accuracy and speed (COG-01, COG-02,
  COG-04).
- The gain grows with logical complexity and vanishes for simple "and"
  rules (COG-04).
- On first exposure the advantage **reversed**: algorithms took 3–5 times
  longer and flowcharts were misused (COG-04).
- Reading direction mattered; the number of branches did not (COG-03).
- Simplified English helped only complex procedures (ENG-18).
- In medicine, any aid beat memory for critical steps (MED-08, MED-15,
  MED-16). But some aids slowed people or misled them when badly designed
  (MED-11).

**Test.** EX-COMM-2026-9D96.

### 2.2 Index every way a reader will name the problem

**Move.**

- For each rule, list the words players actually say: verbs, nicknames,
  the name of the thing that triggered the question, and the words from
  competing games.
- Put all of them in the index, pointing to the same entry.
- Index the *exceptional thing* as well as the *general mechanic*.

**Evidence.**

- **Measured:** two people chose the same term less than 20% of the time.
  A single designer-chosen term failed 80–90% of the time, and many aliases
  improved access several-fold (COG-16). A back-of-book index beat both the
  table of contents and full-text search on time and accuracy (COG-17).
  Searchers' own terms retrieved little of the relevant literature (MED-07).
- **Convention:** "include all likely parameters in the index" (ENG-05
  §4.2.6, re-checked).

### 2.3 Headings are the interface; question headings are optional

**Move.**

- Give every rule a heading that starts with the word the reader is
  scanning for.
- Keep the heading wording and order stable across editions.
- Test the headings with readers, including in translation.

**Evidence.** Measured:

- Headings helped search and retrieval, and their position didn't matter.
  **Question-form headings gave no general advantage** (COG-13).
- Heading wording, grouping, order and granularity drove findability, one
  new heading hurt it, and the effects differed by language (MED-25).
- Readers who know a document navigate by memory of where things are
  (COG-14), so moving entries between editions has a cost.

### 2.4 Organize around the questions people actually ask, and test with "find, then explain"

**Move.**

- Collect the real rules questions from play: forum threads, table
  disputes, support mail.
- Rank them, and make sure the top questions are answered where readers
  land first.
- Test with a fixed protocol. Give a reader a realistic question, ask them
  to find the place, then ask them to state the answer. Score finding and
  explaining separately.
- Set a pass threshold in advance, for example 16 of 20 readers both find
  and correctly explain.

**Evidence.**

- **Measured:** three generic question types made up 24% of doctors'
  questions (MED-01). The resource lacked the answer 26% of the time
  (MED-03).
- **Convention, with measured examples:** European leaflet testing with a
  find-and-understand criterion (MED-23). A redesign met the criterion on
  8 of 15 items, against 3 of 15 (MED-24).
- This is the most directly transferable method in the whole review.

### 2.5 Layer the documents, and say which layer wins

**Move.**

- Use three layers: a short learning text, a full reference, and an
  interpretations log.
- State the precedence on the first page of each. For example: "Card text
  beats this book; this book beats the quick-start; the latest dated
  clarification beats both."
- Periodically **promote** frequently used interpretations into the
  reference itself, so no rule lives only in the log.

**Evidence.**

- **Convention across fields:** FDA Highlights, then an index, then
  numbered sections (MED-22). Golf's Player's Edition, then the Rules, then
  the Official Guide (SPT-01). Magic's layers, ranked explicitly (SPT-06,
  SPT-07). Chess's Basic Rules versus Competition Rules (SPT-09).
- **Measured, but weak:** layered guideline formats were strongly
  preferred, while the gain in understanding was not significant (MED-30).
  Readers used a leaflet's headline section 39% of the time (MED-26).
- **Failure mode:** golf needed more than 300 Decisions folded back into
  the Rules to end "hidden rules" (SPT-01). This matches WI-0012's
  teach/reference drift finding.

### 2.6 Get in, stay in

**Move.**

- An entry should answer its question without sending the reader
  elsewhere.
- If a cross-reference is unavoidable, make it point both ways and say
  what the other entry does: "(exception: see Ambush)", not "subject to
  Ambush".

**Evidence.** Convention:

- Minimize cross-references (ENG-05 §4.2.4; ENG-06).
- "Subject to" is imprecise; say what the other provision does (LAW-10).
- An audit of aviation quick-reference handbooks found flows that bounced
  pilots through one checklist to reach another, and flow lines that were
  hard to follow across pages (ENG-04).

### 2.7 Make lookup nearly free, or expect people to misremember

**Move.**

- Put the most disputed rules at the table, on the sheet, card or screen,
  not only in the book.
- Number rules and steps so a place can be found again after an
  interruption.
- Before looking something up, say aloud or note where play stopped.

**Evidence.**

- **Measured:** people used imperfect memory instead of looking up even
  when lookup cost only slightly more, and errors rose: "milliseconds
  matter" (COG-10). About half of clinical questions are never looked up,
  mostly because of time or doubt that an answer exists (MED-04).
- **Self-report:** people skip instructions for things they think are
  simple or use often (COG-11).
- **Measured, in the laboratory:** suspended goals decay unless cued, and
  a short warning before an interruption speeds resumption (COG-20).
- **Convention:** numbered steps support place-keeping (ENG-05 §4.6.3).

### 2.8 Give a rule two forms when it must be both remembered and consulted

**Move.** For any rule players will use across a campaign, write:

- a **memorable sentence**: affirmative, condition first, under 25 words;
- a **consultation form**: a table or flow for adjudication.

Keep "memory items", the things players must do without looking, to two or
three per game, and with no conditions in them.

**Evidence.**

- **Measured:** tables and algorithms were best with the text present but
  got worse from memory, while prose and short sentences kept improving
  (COG-01).
- **Convention:** memory items should be fewer than three and have no
  conditional steps (ENG-05 §4.2.5, re-checked). Do it from memory, then
  confirm with the checklist (ENG-01, ENG-05 §5.1.2).
- **Counter-evidence:** real aviation quick-reference handbooks hold up to
  87 memory items, some with conditions (ENG-04), so the convention is
  routinely broken.

---

## §3. Settle a rules question quickly

Every field that rules live (sport, competitive games, medicine, aviation)
has converged on the same small set of mechanisms. None has measured how well
they work (register §8). They are design patterns, labeled Convention.

### 3.1 The live ruling protocol

| Step | Do this | Borrowed from | Why it's fast |
|---|---|---|---|
| 1. Precedence first | Before looking anything up, apply the written precedence rule: specific beats general, but only for the rule it addresses; "can't" beats "can"; the higher-ranked document wins. | Magic CR 101.1–101.2 (SPT-06); KeyForge Golden Rule (SPT-10); *RadLAX*; ILC art. 55 (LAW-11) | Settles direct contradictions without anyone deciding |
| 2. One decider, who must decide | One named person (GM, referee, rules lead) gives the ruling. They may not defer it. | VAR principles P2 and P5 (SPT-05); golf 20.2 (SPT-03); Magic Head Judge (SPT-07); chess arbiter (SPT-09) | Removes negotiation |
| 3. Time-box the lookup | Search for about a minute. Real-world lookups run 2–5 minutes (MED-01, MED-05). At the table, set a shorter limit. | Inference from MED-01, MED-05 and COG-10 | Bounds the interruption |
| 4. If not found: provisional ruling, note it, play on | Rule by analogy to the nearest rule, write down the question and the ruling, and continue. | Golf 20.1, "decide what to do and play on", and 20.1c(3), two balls with the Committee deciding later (SPT-03); chess arbiter by analogy (SPT-09) | Play continues while the review gets the full facts |
| 5. Read it back | The decider states the ruling in one sentence, and the affected player repeats it. | Read-back caught errors in 3.5% of critical calls at about 13 s each (MED-33, measured) | Catches mishearing cheaply |
| 6. Finality | A ruling stands for the rest of the session even if later found wrong. Reopen only a clear and obvious error in one of a few named, high-stakes categories. | Golf 20.2d, "the wrong ruling stands" (SPT-03); VAR P1 and P3 (SPT-05) | Ends relitigating |
| 7. A reader for long procedures | For a rare multi-step procedure, one person reads the steps aloud while another acts. | Burden: all critical actions done once a reader was introduced (MED-10, measured, pilot); Arriaga (MED-08) | Prevents skipped steps |

**Optional, with caution: price frivolous claims.** In chess, a draw claim
cannot be withdrawn and a wrong one costs two minutes (SPT-09). This deters
bad-faith disputes, but it may also deter valid ones from less confident
players, and nobody has measured that.

### 3.2 After the session: the interpretations channel

1. **Log** each provisional ruling with the rule it concerns and the edition.
2. **Frame** each open question so it can be answered yes or no, about one
   rule, in one edition. The ASME and ICC processes return essay questions
   (ENG-12, ENG-13).
3. **Answer** with one of three statuses:
   - **Confirmed:** the text already says this.
   - **Held for the next edition:** the text is unclear, and the fix waits
     for a rewrite.
   - **Rejected:** the question would change the design intent, so it goes
     to design, not to errata.

   This mirrors the IETF errata statuses (ENG-10). An answer may not go
   beyond what the text supports (ENG-12).
4. **Publish** answers dated and keyed to rule numbers, on a fixed cadence:
   golf issues quarterly (SPT-02); KeyForge marks changes in red (SPT-10).
5. **Promote** any answer that gets asked repeatedly into the rule text at
   the next edition (SPT-01; §2.5).

### 3.3 Limits

- **These protocols trade accuracy for finality on purpose.** That suits
  play, where a wrong ruling costs less than a stopped game. It doesn't suit
  domains with real harm, which keep fuller appeal rights.
- **The decider's consistency depends on training.** Magic's Head Judge
  need not be certified (SPT-07).
- **Football's VAR keeps "no time limit"** (SPT-05). The bodies that
  designed these protocols still disagree on how far to trade speed against
  accuracy.

---

## §4. Get the rule used: the document is not the intervention

**Move.**

- Treat a reference as part of a routine, not as a finished object.
- Put it where the decision happens.
- Have people use it once in a low-stakes setting.
- Name who reads it and when.
- Check whether it is used, not only whether it is good.

**Evidence.** Measured, in medicine. This is the most consistent finding in
the review:

- A surgical checklist with an implementation program was followed by fewer
  deaths, in an uncontrolled study (MED-17). A province-wide mandate showed
  no significant change, and use was not measured (MED-18).
- A simple, accurate decision rule cut X-rays by 28% with local
  implementation (MED-19). Well-liked teaching sessions alone produced no
  change (MED-20). Awareness ran far ahead of use (MED-21).
- An aid on the cart was used by only 22–33% of residents until a reader
  was assigned (MED-10). Emergency manuals were used in 54% of real crises
  after training (MED-13).
- In law, the tax rewrite helped non-lawyers navigate but saved no
  measurable time, and its structural gains eroded under later amendments
  (LAW-12).

**For games:**

- A quick-reference sheet that nobody opens fixes nothing.
- The first session should use the reference once on purpose.
- The rulings protocol in §3 should be agreed at session zero.

---

## §5. Where the fields disagree, and what is not known

| Question | What the evidence says | Status |
|---|---|---|
| Condition first or action first? | Conflicting reading-time results (COG-08). Aviation requires condition first (ENG-05). | Condition first for lookup is an Inference |
| Tables or prose? | Tables and flows win while the text is open, and lose for memory (COG-01). They cost extra on first use (COG-04). | Use both forms (§2.8); test it |
| Question-form headings? | No general advantage (COG-13). Physicians *asked* for question-shaped resources (MED-03). | Not supported |
| Does plain language help experts? | It helps lawyers on these measures (LAW-06). Added explanation can hinder experts (COG-19). | Plain syntax yes; layer the explanation |
| Read-do or do-confirm? | Untested (ENG-04). Convention: routine work is done from memory, then confirmed; rare or critical work is read and done step by step (ENG-01, ENG-05). | Convention only |
| Speed or accuracy in rulings? | Golf and Magic favor finality. VAR favors accuracy, with no time limit (SPT-03, SPT-05, SPT-07). | A value choice the game must state |
| Do layered documents speed lookup? | Strongly preferred; understanding gains not significant (MED-30). No retrieval study after the FDA rule (MED-22). | Convention, untested |
| Does any of this work in a rulebook? | No study. | EX-COMM-2026-9D96 |

---

## §6. One-page pass

**Write**

- [ ] Every rule has a checkable trigger, an action, a cost and its
      exceptions. The boundary case was tested with two readers.
- [ ] Condition before action. IF and WHEN are used consistently.
- [ ] Affirmative. No sentence stacks "or", "not" and a nested group.
- [ ] Obligation words come from a defined set: must, may, can't, the GM
      decides. "Should" appears only in marked advice.
- [ ] Terms match the sheet and cards, with one meaning each.
- [ ] No rule lives only in an example, sidebar or note.
- [ ] Exceptions sit right after the rule. Three or more triggered a
      rewrite of the base rule.
- [ ] Costly or irreversible choices are flagged in the trigger line.
- [ ] Counter-intuitive rules are flagged as such, with one example where
      the expectation fails.

**Find**

- [ ] Rules with "or", exceptions or nesting have a table or flow, with a
      one-line "how to read".
- [ ] The index lists players' words for every rule and for every
      exceptional thing.
- [ ] Headings start with the scanned-for word, and their order is stable
      across editions.
- [ ] The ten most-asked questions are answered where readers land first.
- [ ] Precedence among card, book, quick-start and clarifications is
      stated on page one.
- [ ] Cross-references point both ways and say what the other entry does.
- [ ] Campaign rules have both a memorable sentence and a consultation
      form. There are no more than three memory items.
- [ ] A find-then-explain test has been run, with a threshold set in
      advance.

**Rule**

- [ ] A named decider who must decide, agreed at session zero.
- [ ] Look up for about a minute, then make a provisional ruling, note it,
      and play on.
- [ ] Read the ruling back. It stands for the session.
- [ ] After the session: a yes/no question per rule and edition, answered
      Confirmed, Held or Rejected, published dated, and promoted into the
      text when asked repeatedly.

**Use**

- [ ] The reference is at the table, used once on purpose in the first
      session, and its use is checked.
