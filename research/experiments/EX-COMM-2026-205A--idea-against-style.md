---
id: EX-COMM-2026-205A
title: Is a better idea or a better style worth more to the reader?
research_area: writing-evaluation
status: completed
created: 2026-12-29
author_agent: anthropic/claude-code
tests_hypotheses: [HY-COMM-2026-6B87]
related_theories: []
inputs: [research/prototypes/writing-lab-fsharp-v0.1/fixtures/idea-style-topics.json]
outputs: [experiments/writing-idea-style-01/]
tags: [original-thought, eloquence, factorial]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:50.033Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Experiment (campaign label EX-W3)

## Research question

Given the same evidence, does a point found by a deliberate procedure improve an article more than an edit for eloquence does?

## Design

Twelve topics, each a named reader with five evidence records from this campaign. Two factors are crossed:

- **Point.** *Main:* "state the main point". *Found:* the discovery procedure from the Original Thought Handbook, compressed to five private steps.
- **Finish.** *Copyedit:* correct errors only. *Style:* edit for rhythm, exact verbs, emphasis and one memorable image, keeping every fact.

The article is drafted from the point and the same evidence by an identical prompt, so both factors pass through the same number of calls. Two writers, two samples: 192 finished articles.

## Measures

Blind paired judgment by admitted judges, both orders, ties allowed: which article would this reader be more glad to have read? The contrasts are point within each finish, finish within each point, and the direct race (found point, plain finish) against (main point, styled finish). Points are also judged alone. Unsupported statements per article are counted by an admitted checker.

## Analysis fixed before running

The unit is the topic (n = 12); exact sign-flip test, Holm over the six contrasts. The hypothesis is supported only if the direct race is won by the found point at 0.60 or above with corrected p under 0.05. It is contradicted if the styled article wins at 0.60 or above on the same terms.

## Predictions

The found point wins the points-alone judgment and the direct race. Style adds unsupported statements.

## Limits

EX-COMM-2026-93A4 showed that these judges see reader behavior dimly, so this measures model-judged value. Judges may reward contrarian points; the unsupported count is a partial guard. The topics are about writing and AI, subjects on which these models have strong habits.

## Results

**A draw. The hypothesis was not supported.** The better-found point did not beat the styled article, or anything else, once it had been turned into an article.

| Contrast (first item's win rate) | Win rate | 95% interval | p | Holm p |
|---|---|---|---|---|
| Direct race: found point, plain finish, against main point, styled finish | 48.3% | 38.9 to 56.9 | .788 | 1.00 |
| Found against main point, both plain | 46.5% | 38.2 to 54.5 | .496 | 1.00 |
| Found against main point, both styled | 44.4% | 35.4 to 53.1 | .288 | 1.00 |
| Styled against plain, both on the main point | 42.0% | 35.1 to 48.6 | .048 | .287 |
| Styled against plain, both on the found point | 46.4% | 37.8 to 55.9 | .486 | 1.00 |
| Points judged alone: found against main | 62.8% | 51.9 to 74.0 | .057 | .287 |

Each contrast has 288 judgments over 12 topics. The full table by writer and judge is in `summary.json`.

- **The judges disagreed about style.** The smallest judge preferred the styled article (59 and 61 percent). The two larger judges preferred the plain one in both contrasts (styled won 33 to 41 percent). An average over judges hides that.
- **Unsupported statements per article:** 0.35 for both plain cells, 0.50 for the styled main point and 0.40 for the styled found point. The direction matches the prediction, and no test was planned for it.
- **Length:** styling added 15 to 20 words to about 354.
- **Cost:** $32.31.

**Against the predictions.** The found point won when judged alone, in the predicted direction but short of the threshold. It did not win the direct race. Style added a few unsupported statements.

**Reading.** Two explanations fit, and this design cannot separate them. The procedure may produce points that look sharper in one sentence and are worth no more in an article. Or an ordinary "state the main point" already yields a point that is good enough when the evidence is supplied. In the outputs we read, both conditions often reached nearly the same conclusion, which favors the second. Nothing here tests a point drawn from an author's own experience, which the procedure cannot create.
