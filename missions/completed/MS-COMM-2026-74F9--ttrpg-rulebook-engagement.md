---
id: MS-COMM-2026-74F9
title: Investigate how tabletop RPG rulebooks sustain voluntary reading, teach play, and support live rulings
status: completed
priority: medium
research_area: comparative-communication
discipline: [technical-communication, instructional-design, game-studies, reading-psychology, editing]
created: 2026-12-03
owner_agent: claude-code
artifact_tier: full-rep
depends_on: [RP-COMM-2026-572D, RP-COMM-2026-0002]
related_projects: [PROJECT-CHARTER-communication-engineering]
required_framework: [framework/REP-SPECIFICATION.md, framework/policies/RESEARCH-POLICY.md, framework/policies/EVIDENCE-POLICY.md]
outputs:
  - research/packages/RP-COMM-2026-9D88--ttrpg-rulebook-engagement.md
  - research/journals/JR-COMM-2026-6B58--ttrpg-rulebook-engagement.md
  - research/analyses/ttrpg-rulebooks/CORPUS-AND-EVIDENCE-REGISTER.md
  - research/analyses/ttrpg-rulebooks/AUTHORS-GUIDE.md
  - research/analyses/ttrpg-rulebooks/EDITORIAL-DEMONSTRATION.md
  - research/analyses/ttrpg-rulebooks/AEVOR-APPLICATION.md
  - research/experiments/EX-COMM-2026-C78D--rulebook-passage-reader-test.md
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

# Mission

## Objective

Produce an evidence-backed writing guide for tabletop RPG rulebooks. The
guide should help books that people choose to keep reading, that teach play,
and that remain useful for a ruling mid-session. Central question: *when a
reader already understands the paragraph in front of them, what makes them
want to read the next one?*

## Why this matters

The repository already treats engagement as an unsafe proxy for
communication success (agent-context anti-pattern "Engagement-as-success").
This mission treats voluntary continuation as a **separate outcome**,
measured beside comprehension, transfer and lookup, never instead of them.
Rulebooks are a natural test bed: one document must persuade a newcomer,
teach a procedure, and serve as reference under time pressure.

## Scope

### Included

- A comparison corpus of 8–12 legally accessible rulebooks, including:
  - a teach-through-play game;
  - a dense reference game;
  - a strongly voiced game;
  - a concise, low-setting game;
  - edition and quickstart comparisons.
- Four reader situations:
  - the curious newcomer;
  - the player preparing for a first session;
  - the GM preparing to teach;
  - the returning player who needs a ruling.
- Opening-route traces for every book. Mid-book procedure and live-lookup
  traces for a matched subset.
- Empirical literature on curiosity, interest, examples, comprehension and
  retrieval. Adjacent fields used selectively.
- A controlled editorial demonstration, a runnable reader test, an author's
  guide, and an Aevor application.

### Excluded

- Inferring enjoyment from sales, awards, layout quality or rules accuracy.
- Reproducing copyrighted rules text beyond short quotation.
- Running participant studies (the test is proposed only).
- Balance judgments about Aevor.

## Existing context

- `RP-COMM-2026-572D` and `HY-COMM-2026-CFF5`: overview plus reference
  layers.
- `HY-COMM-2026-45A8`: the inference contract.
- `HY-COMM-2026-0003` and `EV-COMM-2026-0009`: separate objective and
  subjective outcomes.
- Agent-context anti-patterns: engagement-as-success, example capture,
  specification dumping, compression amputation.

## Initial hypotheses

1. Readers continue when a passage reveals a consequence or choice that the
   next passage resolves.
2. Examples help transfer when they vary the controlling circumstance.
3. Teach and reference layers help different reader situations and drift
   apart unless they are derived from one specification.
4. Engagement and comprehension can dissociate.

## Success criteria

- Every close-reading claim has an edition-specific location.
- Each technique states its move, its mechanism, where it helps, where it
  fails, and a test.
- The demonstrations pass a specification conformance check.
- The reader test is runnable by the project as written.
- The guide ends with a one-page editorial pass.

## Stop conditions

Stop when the deliverables exist and further desk reading no longer changes
the recommendations. Reader evidence is the next discriminating step.
