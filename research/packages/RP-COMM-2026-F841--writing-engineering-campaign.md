---
id: RP-COMM-2026-F841
identifier: RP-COMM-2026-F841
title: Does Communication Engineering make writing better? First writing engineering campaign
research_area: writing-engineering
discipline: [rhetoric, psychology, technical-communication, marketing, human-computer-interaction]
author_agent: anthropic/claude-code
version: 1.0.0
status: review
confidence: medium
completion: partial
priority: high
related_projects: [PROJECT-CHARTER-communication-engineering]
related_documents: [MS-COMM-2026-6108, JR-COMM-2026-1E85, DF-COMM-2026-22D0, RQ-COMM-2026-BE6D, RQ-COMM-2026-2ABD, RQ-COMM-2026-E26A]
supersedes: []
superseded_by: []
tags: [writing-engineering, evaluation, handbooks]
keywords: [original thought, eloquence, editing, voice, limits, model judges]
created: 2026-12-29
updated: 2026-12-29
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T07:09:01.624Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Research State Snapshot

- **Theory version:** TH-COMM-2026-0001 v0.2.0, candidate, unchanged
- **Knowledge-base version:** 347 new evidence records
- **Highest-confidence areas:** short formats lose conditions unless told to keep them; model judges catch crude faults and are poor judges of what readers like
- **Lowest-confidence areas:** every effect on human readers
- **Largest remaining unknown:** whether readers understand, trust or act better
- **Active research streams:** reader study design; Aevor rule questions; elicitation
- **Recently invalidated ideas:** that a found point improves articles; that a supplied point helps most. Not supported, by a weak test: that polishing dissolves statistical voice
- **Priority changes:** people before more models

# Executive Summary

Not on this evidence, when the request already contains good facts, a named reader and clear limits. The method's new writing instructions won 62 percent of model judgments against an ordinary request, which did not pass our significance rule, and only 53 percent on held-out briefs. What clearly helped was a second pass: telling the model "Improve the draft below" won 78 percent, and that needs none of our guidance. It also beat our own editing guide, 64 percent to 36. One narrow rule did earn its place. In headlines and single sentences, telling the model to drop a finding before dropping its condition raised the survival of conditions from about 70 to 99 percent. No human reader has been involved.

The rest of the package is in the [results](https://github.com/kemiller2002/communication-engineering/blob/main/research/frameworks/writing/WRITING-EXPERIMENT-RESULTS.md), the [quick start](https://github.com/kemiller2002/communication-engineering/blob/main/research/frameworks/writing/WRITING-QUICK-START.md) and the [backlog](https://github.com/kemiller2002/communication-engineering/blob/main/research/analyses/writing-engineering/PRIORITIZED-RESEARCH-BACKLOG.md).

# Original Objective

Establish how people and AI agents produce writing with original thought, clarity, eloquence, persuasion and voice, and test whether Communication Engineering improves it (MS-COMM-2026-6108).

# Scope

Included: 300 requirements from three intake documents, thirteen areas of source reading, nine model experiments, 22 framework documents, sample writing and one candidate component design. Excluded: publishing, human participants, changes to other repositories, and any change to `agent-context/`. One change of scope: two follow-up experiments were added to challenge earlier results.

# Repository Context

Prior work here covers explanatory progression, literary functions and a five-file operational context. Marketing evidence already held in marketing-engineering is cited by identifier and not copied.

# Current Understanding

Good facts, a named reader and stated limits seem to do most of the work. With those in place, long general advice adds little that model judges can see. Narrow instructions aimed at a known fault are the most reliable help we found.

What the fields contribute, and where they conflict:

- **Psychology** explains why readers misjudge their own understanding, and why experts and beginners need different texts. It says little about whole documents at work.
- **Rhetoric** offers techniques with small measured effects. Some well-known ones, such as putting the important word last, are not what the nearest experiment supports.
- **Technical communication** has the strongest link between a technique and a task outcome.
- **Marketing** has large samples and mostly small effects, and its measures reward attention.
- **Human-computer interaction** shows that people penalize text they believe a machine wrote, even when they prefer the text itself.

# Key Discoveries

1. Conditions attached to a finding survive compression to one sentence 99 percent of the time with one explicit rule, against about 70 without it (EX-COMM-2026-2A09).
2. A second pass improves a model's own draft (78 percent), and a plain "Improve the draft below" beats our editing guide 64 to 36 (EX-COMM-2026-1C52).
3. A 500-word drafting guide beat a 4,900-word analysis guide (EX-COMM-2026-E267). Length is only one of the differences.
4. An AI-written stand-in for an author's point and voice did not help and may have hurt (EX-COMM-2026-E267). It is no test of a real author.
5. Asking models what readers clicked works better than asking what is well written (EX-COMM-2026-93A4).

# Evidence Registry

347 records `EV-COMM-2026-*` created on 2026-12-29. An automated check matched the title of 316 of 359 readings, 28 more pages were reachable without a title match, 14 requests failed (four of those pages were later read by hand) and one title differs (`experiments/writing-citation-check/verdicts.json`). 205 readings rest on abstracts.

# Hypothesis Registry

| Hypothesis | State |
|---|---|
| HY-COMM-2026-0700, new instructions beat an ordinary request | Not supported, not refuted |
| HY-COMM-2026-6B87, idea beats style | Rejected as tested |
| HY-COMM-2026-8175 and 71BF, loss of limits and of voice | See each record |

# Failed Assumptions

That a more thorough guide is a better guide. That a judge who catches planted faults can compare two good texts. That an agent steeped in the research would outwrite one given only a good brief; it tied.

# Open Questions

See the [backlog](https://github.com/kemiller2002/communication-engineering/blob/main/research/analyses/writing-engineering/PRIORITIZED-RESEARCH-BACKLOG.md).

# Recommended Next Research

The reader study: do people retell the finding and its limit? It needs the owner's approval.

# Research Backlog

Seventeen ranked questions, four of which need people.

# Suggested Specialized Research Agents

An accessibility specialist and raters for non-Western traditions. Both should be people.

# Parallel Research Opportunities

Replication with a second provider, and the source-injection test, can run at once.

# Risks

Handbooks may be treated as proven because there are so many of them. Model judges may reward the taste they share with model writers. Sample copy may be published without approval.

# Cross-Discipline Opportunities

The rule about keeping conditions applies to alerts, dashboards and executive summaries.

# Knowledge Relationships

Extends RP-COMM-2026-572D (functions over personas) and RP-COMM-2026-0002 (outcomes over impressions).

# Theory Impact Assessment

TH-COMM-2026-0001 is unchanged. Its emphasis on fitting a purpose agrees with what we saw, but nothing here tests it on readers. No principle is promoted.

# Research Quality Metrics

- **Hypotheses tested:** 4. One was rejected, two were not supported, and one held only in a narrower form
- **Experiments:** 9, each registered before its outputs
- **Independent review:** one agent on evidence and one on coverage, both of the same model family
- **Research completeness:** first cycle

# Research Debt

- **Missing evidence:** human outcomes of any kind
- **Missing experiments:** second provider, contradictory sources, injected instructions
- **Weak areas:** cross-cultural work, long-form structure, abstract-only sources
- **Replication needed:** all of it
- **Tool limitations:** no control over temperature; one provider
- **Assumptions awaiting evidence:** that model preference tells us anything about these readers

# Repository Updates

Handbooks in `research/frameworks/writing/`, requirement records in `research/requirements/`, the lab in `research/prototypes/`, raw data in `experiments/writing-*`.

# Website Updates

None made. The owner decides whether anything here is published beyond the repository's own research site.

# AI Consumption Notes

Load `agent-instructions/` and at most three pattern cards. Do not load the handbooks into a prompt. Do not state any result here as an effect on readers.

# Handoff Instructions

Start with `HANDOFF.md`, then the [dashboard](https://github.com/kemiller2002/communication-engineering/blob/main/context/WRITING-CAMPAIGN-DASHBOARD.md).

# Research Journal

JR-COMM-2026-1E85.

# Appendix

[Traceability matrix](https://github.com/kemiller2002/communication-engineering/blob/main/research/analyses/writing-engineering/REQUIREMENTS-TRACEABILITY-MATRIX.md), [adversarial review](https://github.com/kemiller2002/communication-engineering/blob/main/research/analyses/writing-engineering/ADVERSARIAL-REVIEW.md), [sample portfolio](https://github.com/kemiller2002/communication-engineering/blob/main/experiments/writing-portfolio-samples-01/SAMPLE-PORTFOLIO.md).

# Completion Checklist

- [x] Required metadata is complete.
- [x] Important claims reference evidence, hypothesis, and theory IDs.
- [x] Competing explanations were considered.
- [x] Failed assumptions were recorded.
- [x] Theory impacts were assessed.
- [x] Research debt was recorded.
- [x] Registries were updated.
- [x] The next agent can continue without conversational context.
