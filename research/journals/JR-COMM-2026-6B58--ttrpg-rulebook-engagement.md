---
id: JR-COMM-2026-6B58
title: TTRPG rulebook engagement, teaching, and lookup investigation
research_area: comparative-communication
author_agent: claude-code
created: 2026-12-03
related_mission: MS-COMM-2026-74F9
related_package: RP-COMM-2026-9D88
evidence_ids: [EV-COMM-2026-5327, EV-COMM-2026-F21D, EV-COMM-2026-A405, EV-COMM-2026-8B01, EV-COMM-2026-BBDB, EV-COMM-2026-2532, EV-COMM-2026-795A, EV-COMM-2026-B741, EV-COMM-2026-A13C, EV-COMM-2026-BFB8]
hypothesis_ids: [HY-COMM-2026-CA84, HY-COMM-2026-CEE9, HY-COMM-2026-77D1, HY-COMM-2026-915E]
theory_ids: [TH-COMM-2026-0001]
tags: [rulebooks, ttrpg, engagement, journal]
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

# Research Journal Entry

## Objective

Answer this question: when a reader already understands the paragraph in
front of them, what makes them want to read the next one? Then turn the
answer into an author's guide, a demonstration, and a reader test.

## Starting state

The repository had no game-related records. Several existing records were
relevant:

- **HY-COMM-2026-CFF5** (overview plus reference layers).
- **HY-COMM-2026-45A8** (inference contract).
- **HY-COMM-2026-0003 and EV-COMM-2026-0009** (separate outcome measures).
- **The "engagement-as-success" anti-pattern.** It creates a tension: this
  mission treats engagement as an outcome. The resolution is to measure
  engagement as one outcome *beside* the others, never as a success proxy.

## Actions taken

1. Read the governance, the REP specification and the prior packages.
   Opened WI-0012.
2. Ran four parallel research passes:
   - D&D and Pathfinder;
   - Fate, Blades and Dungeon World;
   - small and teach-through-play games;
   - empirical literature.
3. Re-checked six high-consequence claims directly against the downloaded
   source text.
4. Wrote the specifications before the prose for two demonstrations,
   checked conformance, and annotated them.
5. Designed a free-choice reader test.
6. Wrote the guide, the Aevor application and the records.

## Observations

See the register's T-A, T-B, T-C and O rows. Three surprises:

- The compact Fate Accelerated is slower to its first outcome than its
  parent.
- Ironsworn's separated exception still works, because it is repeated at
  the point of use.
- Lady Blackbird's eleven identical summaries still confused a reader.

## Evidence collected

Ten evidence records: six from the corpus and four from the literature.
The literature pass found no study of voluntary continued reading of
instructional text, and no empirical study of rulebook learning or lookup.

## Hypotheses considered

Four were recorded (CA84, CEE9, 77D1, 915E). Two were considered and not
recorded, because the evidence contradicted them or could not test them:

- "Lore openings always lose readers": untestable from text, and plausibly
  false for setting-motivated audiences.
- "Shorter is faster": contradicted by FAE.

## Attempts to falsify

- Looked for an exception that is separated from its rule yet still works.
  Ironsworn is one, and it narrowed HY-77D1.
- Looked for consistency that still fails. Lady Blackbird is one.
- Looked for voice that misleads. Blades is one.
- Looked for clarity that is inert. D&D 2024 rest and Fate Core recovery
  are examples.

## Decisions and rationale

- **Dungeon World instead of Apocalypse World**, because only Dungeon
  World's text is open.
- **Old-School Essentials excluded from findings**, because it could only
  be read second-hand.
- **Aevor demonstration** follows the approved d20 direction (2026-11-29)
  rather than the older 2d6 0.1 baseline. Prototype values and the
  demonstration's assumptions are labeled.
- **The register is the single home for corpus facts**, so that a finding
  is not scattered across several files.

## Failures and dead ends

- The MÖRK BORG download failed.
- The Old-School Essentials site was blocked to direct fetches.
- dungeonworldsrd.com returns HTTP 410.
- The Hasbro interview page returned 403.
- The Pathfinder Beginner Box and the Call of Cthulhu Keeper Rulebook are
  paid.

## Confidence changes

None to existing records. New hypotheses were set at Low to Medium.

## Files changed

See RP-COMM-2026-9D88, Repository Updates.

## Highest-value next step

Run the 8-reader pilot of EX-COMM-2026-C78D after the RQ-COMM-004 gate.
