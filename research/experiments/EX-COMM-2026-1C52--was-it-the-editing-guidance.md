---
id: EX-COMM-2026-1C52
title: Was it the editing guidance, or any second pass?
research_area: writing-evaluation
status: active
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [experiments/writing-seven-conditions-01/, research/frameworks/writing/agent-instructions/EDIT.md]
outputs: [experiments/writing-edit-controls-01/]
tags: [editing, control, follow-up]
---

# Experiment (campaign label EX-W7)

## Research question

In EX-COMM-2026-E267 a separate editing pass that followed `EDIT.md` won 74 percent of judgments against the draft it started from, while changing only about 5 percent of the words. Did the guidance earn that, or would any second pass have done it? Or do the judges simply prefer text that a model has touched twice?

This experiment was designed after seeing that result, and exists to try to break it.

## Design

It reuses the 48 ordinary drafts and the 48 guided edits, and adds two edits of the same drafts by the same models with the same brief in view:

- **Generic edit.** "Improve the draft below."
- **Sham edit.** Reword about one word in twenty, neutrally, and fix nothing.

Three comparisons, judged as before by the same three judges in both orders: generic against ordinary, guided against generic, and sham against ordinary.

## Rules fixed before running

The unit is the pack (n = 12), exact sign-flip test, Holm over the three comparisons.

- **The guidance gets the credit** only if guided beats generic at 0.60 or above with corrected p under 0.05.
- **Any second pass gets the credit** if generic beats ordinary on those terms and guided does not beat generic.
- **The original result is discounted** if the sham edit beats the ordinary draft at 0.60 or above with corrected p under 0.05, because the judges would then be rewarding change itself.
- Anything else is reported as unresolved.

One judge, `claude-haiku-5-5`, chose whichever piece came second in 636 of 672 judgments in EX-COMM-2026-E267. Its votes cancel out across the two orders and pull every rate toward 50 percent. It stays in the main analysis for consistency, and each judge is reported separately.

## Prediction

The generic edit will also win. The guided edit will not clearly beat it.

## Results

Pending. Recorded after the run.
