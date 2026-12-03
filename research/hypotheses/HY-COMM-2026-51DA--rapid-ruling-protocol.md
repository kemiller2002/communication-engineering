---
id: HY-COMM-2026-51DA
title: A written rapid-ruling protocol settles live rules questions faster, with fewer reopened rulings, than reading to consensus
research_area: comparative-communication
status: proposed
confidence: low
created: 2026-12-03
author_agent: claude-code
supporting_evidence: [EV-COMM-2026-DF3E, EV-COMM-2026-5864, EV-COMM-2026-C066, EV-COMM-2026-AC26]
contradicting_evidence: []
related_theories: [TH-COMM-2026-0001]
related_documents: [RP-COMM-2026-EA73]
supersedes: []
superseded_by: []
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

# Hypothesis

## Statement

At a game table, a protocol agreed in advance resolves live rules questions
in less time, with fewer reopened rulings, than unstructured discussion of
the rule text. The protocol has six parts:

1. a written precedence rule;
2. a single decider who must rule;
3. a time-boxed lookup;
4. a provisional ruling, noted, with play continuing;
5. a read-back;
6. finality for the session, with a between-session review channel.

Players' sense of fairness is no lower.

## Mechanism

- Precedence settles direct contradictions without anyone deciding.
- A mandatory decider removes negotiation.
- Provisional rulings move the costly search to a time when nobody is
  waiting.
- Finality prevents relitigating.

Every one of these is designed into rules systems in sport, competitive
games and engineering (SPT-03, SPT-05, SPT-06, SPT-07, SPT-09, ENG-10,
ENG-12, ENG-13).

## Predictions

At observed tables with the protocol:

- shorter median time from question to resumed play;
- fewer rulings reopened in the same session;
- fairness ratings not lower than at tables without it.

## Evidence that would support it

The predictions above, from a table-observation study.

## Evidence that would contradict it

- No time saving.
- Fairness ratings fall, for example because quieter players feel
  overruled.
- Provisional rulings are later reversed so often that play feels
  arbitrary.

## Tests performed

None measured anywhere. The convergence across golf, football, Magic, chess,
board games, standards bodies and law is design evidence only (register
§8). The two measured components come from medicine:

- read-back caught errors in 3.5% of critical calls, at about 13 seconds
  each (MED-33);
- an embedded expert decider cut preventable errors by 66% (MED-34).

Both were single programmes without randomization.

## Current assessment

Proposed, Low (0.35 judgment). Plausible and widely adopted. The effect has
never been measured.

## Next experiment

A table-observation study. Record every rules question at six or more
groups, half using the ruling card (LOOKUP-DEMONSTRATION.md §3). Measure
time to resume, reopenings and a short fairness rating after the session.
Gate it by RQ-COMM-004.
