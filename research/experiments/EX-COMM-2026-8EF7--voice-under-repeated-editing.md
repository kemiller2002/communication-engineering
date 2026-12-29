---
id: EX-COMM-2026-8EF7
title: Does repeated AI polishing erase authorial voice?
research_area: authorial-voice
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-8175]
related_theories: []
inputs: [Project Gutenberg public-domain books 16722 35793 8092 365 15210 1434 13739 37660 1956 67628 78310 1325]
outputs: [experiments/writing-voice-editing-01/]
tags: [voice, editing, stylometry, homogenization]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:50.737Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W4)

## Research question

When a model is asked to improve a passage again and again, do different authors become harder to tell apart, and
does an instruction to protect the voice prevent it?

## Method

Twelve essayists and memoirists who published between 1890 and 1925, three passages each (about 450 words, fixed
positions in the book, no hand selection). Each passage goes through three successive edits by each of two pinned
models under two instructions: *polish* ("Improve this passage") and *guarded* (change only errors or obstacles,
keep unusual choices, return it unchanged if nothing qualifies).

Scoring uses no model. Attribution: rank the true author among twelve by Burrows-style Delta on function words
against a separate 9,000-word reference from the same book. Spread: mean Delta between passages of different
authors. Retention: share of the original's three-word sequences that survive. Length and sentence variation are
reported.

## Predictions fixed before running

1. Under *polish*, attribution and spread fall below the unedited level by the third pass.
2. Under *guarded*, attribution stays within 10 points of the unedited level at every pass.
3. Most of the loss under *polish* happens in the first pass.

## What would count against

If *polish* leaves attribution within 10 points of the unedited level, the claim that AI polishing flattens voice is
not supported at this scale. If unedited attribution is below 50 percent (chance is 8.3), the measure is too weak
and no conclusion is drawn from it.

## Limits

Some loss may be modernization of century-old English. The models may recognize a passage and restore it from
memory, which would hide loss. Function-word distance measures a habit that readers do not consciously notice.

## Results

Run 2026-12-29. 36 passages by 12 authors, 432 edits, $10.94. Raw data and summary: `experiments/writing-voice-editing-01/`.

| Version | True author ranked first | Difference between authors | Original three-word sequences kept | Sentence-length SD |
|---|---|---|---|---|
| Unedited | 50.0% [28, 72] | 2.91 | 100% | 14.4 |
| sonnet, polish, pass 3 | 47.2% [25, 69] | 2.96 | 73% | 11.8 |
| opus, polish, pass 3 | 44.4% [25, 64] | 3.00 | 68% | 12.0 |
| sonnet, guarded, pass 3 | 47.2% [25, 69] | 2.91 | 99.8% | 14.4 |
| opus, guarded, pass 3 | 47.2% [25, 69] | 2.91 | 99.7% | 14.2 |

Chance attribution is 8.3 percent.

**Prediction 1 failed.** After three rounds of polishing, attribution was 3 and 6 points below the unedited level, inside the 10 points we had said would count against the claim, and authors did not move closer together. By the rule fixed in advance, the claim that polishing flattens voice is **not supported at this scale** on this measure. Prediction 2 held. Prediction 3 is moot.

**What did change.** Polishing replaced 27 to 32 percent of the author's three-word sequences and cut the variation in sentence length by about a sixth, most of it in the first pass. The guarded instruction kept 99.7 percent of the wording and returned 22 to 24 of 36 passages untouched. The bounded instruction therefore does what it says, and the reason to use it is control over the author's words. This experiment gives no evidence that it saves a statistical fingerprint.

**Limits.** Unedited attribution sat exactly at the 50 percent floor, so the measure is barely strong enough and the intervals are wide. Function words may be the last thing an editor touches; content, stance and pronouns, where the literature finds larger drift (EV-COMM-2026-D576, EV-COMM-2026-D35E), were not scored. The authors are canonical, long dead and possibly memorized, and a modern amateur may be flattened more.
