---
id: EX-COMM-2026-8EF7
title: Does repeated AI polishing erase authorial voice?
research_area: authorial-voice
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-8175]
related_theories: []
inputs: [Project Gutenberg public-domain books 16722 35793 8092 365 15210 1434 13739 37660 1956 67628 78310 1325]
outputs: [experiments/writing-voice-editing-01/]
tags: [voice, editing, stylometry, homogenization]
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

Pending. Recorded after the run.
