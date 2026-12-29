---
id: EX-COMM-2026-0F93
title: Do the finished portfolio samples beat ordinary drafts?
research_area: writing-evaluation
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [experiments/writing-portfolio-samples-01/final/, research/analyses/writing-engineering/source-facts/]
outputs: [experiments/writing-portfolio-samples-01/]
tags: [portfolio, samples]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:51:40.946Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W6)

## Research question

When an agent that has absorbed the whole campaign writes the twelve Echelon samples with care, do blind judges prefer them to ordinary drafts from the same facts?

## Design

The campaign's lead agent wrote one sample per fact pack before reading any ordinary draft from EX-COMM-2026-E267. Each is compared with the four ordinary drafts for its pack (two writers, two samples), in both orders, by the three admitted judges. The samples are then checked for distorted facts, unsupported statements and omitted limits.

## Rules fixed before running

The unit is the pack (n = 12), with an exact sign-flip test. Improvement means a win rate of 0.60 or above with p under 0.05. Every pack is reported, including losses. Samples are not revised to win. If the check finds a real factual fault, the correction is made and recorded, and the original comparison stands.

## Limits

This is a demonstration, not a test of a method. The writer had far more context than the baseline did, and comes from the same model family as the judges. Four baselines per pack are not independent packs.

## Results

**No improvement.** The samples won 51.4 percent of 288 judgments (95 percent interval 40.6 to 60.8, p = .86), so the rule for improvement was not met.

| Slice | Win rate | 95% interval |
|---|---|---|
| Judge `claude-haiku-5-5` | 46.9% | 38.5 to 53.1 |
| Judge `claude-sonnet-5-6` | 44.8% | 34.4 to 56.3 |
| Judge `claude-opus-5-6` | 62.5% | 42.7 to 80.2 |
| Baselines written by `claude-sonnet-5-6` | 59.7% | 47.2 to 70.8 |
| Baselines written by `claude-opus-5-6` | 43.1% | 32.6 to 52.1 |

By pack: FP-01 58, FP-02 54, FP-03 63, FP-04 42, FP-05 8, FP-06 71, FP-07 71, FP-08 33, FP-09 42, FP-10 63, FP-11 71, FP-12 42 percent.

The checker found no distorted fact and no omitted limit in any sample, and flagged unsupported statements in seven of twelve. On reading each flag, four samples were corrected: FP-01, FP-10, FP-11 and FP-12. The rest were false alarms, or statements supported in another pack or in the pack's own notes. A reviewer then found faults that the model checker had missed, and FP-04, FP-05, FP-07, FP-08 and FP-09 were corrected as well, with further changes to FP-10 and FP-11. So a model checker that passes a draft has not shown that the draft is sound. The judged versions are kept in `experiments/writing-portfolio-samples-01/as-judged/` and the comparison was not rerun. Cost: $3.93.

**Reading.** A writer with the whole campaign in context, writing with care, did not beat an ordinary request that already contained good facts, a named reader and explicit limits. The likely reason is that the fact pack does most of the work that the handbooks recommend. That explanation is untested. The clearest loss, on game rules, went to drafts that used numbered steps where ours used prose.
