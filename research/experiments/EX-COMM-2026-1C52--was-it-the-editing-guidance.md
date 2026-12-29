---
id: EX-COMM-2026-1C52
title: Was it the editing guidance, or any second pass?
research_area: writing-evaluation
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: []
related_theories: []
inputs: [experiments/writing-seven-conditions-01/, research/frameworks/writing/agent-instructions/EDIT.md]
outputs: [experiments/writing-edit-controls-01/]
tags: [editing, control, follow-up]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T07:09:00.949Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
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

**Any second pass gets the credit, and the guidance made the pass weaker.**

| Comparison | Win rate | 95% interval | p | Holm p | Held out | By judge (small / middle / large) |
|---|---|---|---|---|---|---|
| Generic against ordinary | 77.8% | 73.4 to 81.9 | .0005 | .0015 | 75.3% | 55.7 / 83.9 / 93.8 |
| Guided against generic | 36.5% | 30.9 to 43.1 | .0039 | .0078 | 37.2% | 49.0 / 38.5 / 21.9 |
| Sham against ordinary | 46.4% | 44.1 to 48.8 | .0195 | .0195 | 46.9% | 45.8 / 44.8 / 48.4 |

| Edit | Three-word sequences kept | Mean words | Pieces with a fact problem |
|---|---|---|---|
| Guided (`EDIT.md`) | 94.9% | 405 | 3 of 48 (from EX-COMM-2026-E267) |
| Generic | 63.3% | 398 | 4 of 48 |
| Sham | 85.4% | 396 | 5 of 48 |

864 judgments, 96 new pieces, $16.69.

By the rules above, the guidance does not get the credit for the win in EX-COMM-2026-E267. The sham edit did not win, so the judges were not simply rewarding altered text. The sham changed more than the requested five percent.

**Prediction.** Correct on both counts, and the guided edit did worse than predicted: it lost.

**Reading.** The guide tells an editor to change little, and the judges preferred the edit that changed more. Whether that preference is worth having is a separate matter. EX-COMM-2026-8EF7 showed that free polishing replaces much of an author's wording, and these judges come from the same family as the editors, so they may share their taste. For a draft written by a model there is no author to protect, and the plain request is simpler and did better.
