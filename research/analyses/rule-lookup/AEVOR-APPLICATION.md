# Aevor application: lookup, rulings, and Resolve

**Package:** RP-COMM-2026-EA73
**Scope:** this file is the only place where this package draws conclusions
about Aevor. The general findings are in [`PLAYBOOK.md`](PLAYBOOK.md). It
follows the pattern of `research/analyses/ttrpg-rulebooks/AEVOR-APPLICATION.md`
(WI-0012), which it extends and does not replace.
**Created:** 2026-12-03

## Aevor sources read (read-only)

All files are in the `kemiller2002/aevor` repository, read at commit
`c0b1b84`:

- `design/mechanics/resolve-and-d20.md`, last changed at `1f0d473`
  (unchanged since WI-0012). Approved direction; numbers are prototype. Its
  test list includes "whether players need to know target difficulty before
  spending and when an outcome becomes final".
- `design/playtest/aevor-0.1.md`, a frozen 2d6 baseline. Its test protocol
  records "clarifications, rule lookups", and its provisional target is "no
  required maneuver lookup".
- `design/declarative-roleplaying.md`, which says to communicate known
  risks, infeasibility and trade-offs "before commitment when possible".
- `docs/website/gm-experience-requirements.md`, WEB-GM-012: "printable quick
  reference … from canonical data".
- **Design intent, from the owner's statement recorded in project memory:**
  Aevor is built for long-running campaigns, not one-shots. That matters
  here, because rules are revisited over many sessions, so how well a rule
  is *remembered* counts as much as how fast it can be *consulted* (playbook
  §2.8, COG-01).

Nothing below changes an Aevor rule or value. Each choice is a writing or
process recommendation with an evidence label, offered for Aevor's own
decision.

---

## Choice 1. Give Resolve two forms from one specification: a sentence to remember and a table to consult

**Recommendation.**

- Teach the memorable sentence (LOOKUP-DEMONSTRATION.md §2.4).
- Print the decision table with the shortfall guide (§2.3) on the character
  sheet or GM screen.
- Generate both from specification R, the canonical data WEB-GM-012
  already asks for.
- Keep Aevor's memory items (what a player must do without looking) to
  about three, with no conditions in them, for example:
  1. the base roll and the 15+ extension;
  2. "short and not yet narrated → you may spend";
  3. "each point adds at least 10".

**Why.**

- Over a campaign, players will act from memory, whether or not lookup is
  available, unless lookup is nearly free (COG-10). Consultation formats
  support memory worse than short sentences (COG-01). So Aevor needs both
  forms.
- Aviation keeps memory items under three, with no conditionals (ENG-05
  §4.2.5). The 0.1 target of "no required maneuver lookup" is consistent
  with that.
- The shortfall guide turns R9, Aevor's own design observation from
  WI-0012, into the answer to the most likely live question: "if I spend,
  will it work?"

**Evidence label.** Measured in the laboratory (COG-01, COG-04, COG-10) plus
Convention (ENG-05). Untested for Aevor.

**What would change it.** A playtest where players consistently misapply the
spending loop from memory would argue for the table at every table, not only
as a reference.

## Choice 2. Settle R1 and R6 before writing any reference text, because they are the ruling questions

**Recommendation.**

Two open Aevor decisions should be closed before reference text is written.
They are the specification lines that WI-0012 filled with demo assumptions:

- **R1:** can Resolve improve an already successful result?
- **R6:** do players know the difficulty before spending?

The Aevor test question "when an outcome becomes final" is the same issue
as R1's "the GM hasn't said what happens yet". It needs a concrete, checkable
marker, for example "the GM has begun describing the result", or the table
will argue about it.

**Why.**

- Building decision tables exposed two undecided branches in a
  specification that had passed a prose check (LOOKUP-DEMONSTRATION.md
  §1.1). Any branch a specification leaves open becomes a live ruling.
- GLIA's Decidability test (MED-32) asks exactly this: can the condition be
  determined at the moment of use?
- Aevor's declarative-roleplaying principle of communicating infeasibility
  and risk *before commitment* points toward settling R6 as "players know
  the difficulty". That matches the playbook's advice to flag cost before
  the step (§1.8). This is an inference from Aevor's own principle, not a
  recommendation on balance.

**Evidence label.** Text observation (constructed cases) plus Convention
(MED-32).

**Suggested playtest measure.** In the existing protocol, key every logged
"clarification" and "rule lookup" to a specification line (R0–R9). This
costs nothing extra. It shows which lines generate questions, and that is
the question-frequency data the playbook uses to decide what goes on the
card (§2.4).

## Choice 3. Adopt a session-zero ruling card and a between-session clarification log

**Recommendation.**

- Agree a ruling card at session zero (LOOKUP-DEMONSTRATION.md §3):
  1. precedence;
  2. the GM must rule;
  3. a lookup of about a minute;
  4. otherwise a provisional ruling, noted, and play on;
  5. a read-back;
  6. the ruling stands for the session.
- Between sessions, turn each noted ruling into a yes/no question keyed to
  a rule line and the document version.
- Mark each one **Confirmed**, **Held** (the fix waits for the next
  version), or **Rejected** (it would change design intent, so it goes to
  design).
- Promote any repeat into the rule text.

**Why.**

- Campaign play has a natural review point between sessions. That is what
  golf's "play two balls, Committee decides later" (SPT-03) and the
  engineering interpretation channels (ENG-10, ENG-12) need: someone with
  time to look properly, after play has continued.
- For a game in prototype, the log also separates *wording* problems
  (Confirmed or Held) from *design* problems (Rejected → design). The
  0.1 protocol already says not to change the baseline silently during
  comparative tests; the statuses make that rule operable.

**Evidence label.** Convention across sport, games and engineering. No field
has measured the effect of these protocols (register §8).

---

## Not recommended here

- **Pricing rules claims** (the chess two-minute penalty, SPT-09). It is
  unmeasured, and it risks deterring quieter players. That is a poor fit
  for a cooperative campaign game.
- **RFC-style capitalized key words.** Use a short defined set (must, may,
  can't, the GM decides) in ordinary type instead (playbook §1.4).
