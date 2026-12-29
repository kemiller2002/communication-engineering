---
title: Comparative Writing Experiment Results
status: draft
version: 0.1
---

# Comparative writing experiment results

**The question.** Does Communication Engineering help an AI agent write measurably better than an ordinary request does, for the intended reader?

**The short answer.** Not on this evidence, when the request already contains good facts, a named reader and clear limits. The method's new writing instructions won 62 percent of model judgments against an ordinary request, which did not pass our significance rule, and only 53 percent on held-out briefs. What clearly helped was a second pass: telling the model "Improve the draft below" won 78 percent, and that needs none of our guidance. It also beat our own editing guide, 64 percent to 36. One narrow rule did earn its place. In headlines and single sentences, telling the model to drop a finding before dropping its condition raised the survival of conditions from about 70 to 99 percent. No human reader has been involved.

Nothing in this document shows what happens to a human reader. Apart from one set of recorded clicks, every outcome was measured by a model or a counting rule.

## Asking for the same piece in seven ways

Two models wrote twelve pieces, twice each, under seven conditions. All conditions received the same reader, facts, limits and prohibitions. Three models then compared each result, blind and in both orders, with the ordinary version. (EX-COMM-2026-E267)

| What was added to the request | Won against ordinary | Held-out packs only | Verdict |
|---|---|---|---|
| A separate editing pass with our 160-word guide | 74% | 71% | Improvement, but see the next section |
| Our new 500-word writing instructions | 62% | 53% | Inconclusive |
| One to three patterns the agent chose | 59% | 57% | Inconclusive |
| A paragraph asking for quality | 57% | 50% | Inconclusive |
| The repository's current 4,900-word guidance | 57% | 48% | Inconclusive |
| A supplied point and voice note | 39% | 42% | Harm by our rule, on weak grounds |

The supplied note did not help and may have hurt. The preference is not significant after correction (p = .18), and the harm verdict came from fact flags, at least six of which punished the draft for repeating the author's own note. An AI also wrote that note, so the result says little about real authors.

The new instructions beat the older, longer guidance directly, 62 percent to 38 (corrected p = .023), at less than half the cost. The two differ in purpose as well as length: the older files were written for analysis, not drafting.

The ordinary request was hard to beat because it was not really ordinary. It already contained a named reader, checked facts, stated limits and a list of claims to avoid. A person who types one line into a chat window has none of that. **So this experiment holds constant the part of our method that may matter most.** The earlier trials in this repository point the same way: guidance made no measurable difference when the facts were supplied, and helped the agent notice gaps when they were not. That help was partly circular, since the guided side was shown a checklist containing seven of the eight things it was scored on finding.

## Was it the editing guide, or any second pass?

Any second pass, and a plain one did better. The editing result above was the only clear win for our guidance over an ordinary request, so we designed a follow-up to break it, and it broke. (EX-COMM-2026-1C52)

| Comparison | Won | Corrected p |
|---|---|---|
| "Improve the draft below" against the ordinary draft | 78% | .001 |
| Our editing guide against "Improve the draft below" | 36% | .008 |
| Neutral rewording of the ordinary draft against the draft itself | 46% | .020 |

The third row shows that the judges were not rewarding change for its own sake.

The two edits differ in how much they touch. The plain edit kept 63 percent of the draft's three-word sequences and our guide kept 95 percent. Fact problems were about equal, 4 pieces in 48 against 3. So the guide does what it was written to do, protect a text, and it pays for that in the judges' eyes. Use it when the draft has an author whose words matter. When the draft came from a model, use the plain request and check the facts afterward.

## A better idea or a better style?

Neither won. We crossed two ways of finding a point with two ways of finishing an article, over twelve topics. The deliberately found point against the styled finish came out at 48 percent. Judged as a single sentence, the found points did better (63 percent, not significant after correction), and the advantage disappeared in the finished article. An edit for eloquence won only 42 to 46 percent, and the judges disagreed about it: the smallest liked it and the two larger ones did not. (EX-COMM-2026-205A)

## Our best effort against ordinary drafts

An agent that had read everything in this campaign wrote twelve finished samples with care. They won 51 percent. The worst loss was the game rules, at 8 percent. See the [sample portfolio](../../../experiments/writing-portfolio-samples-01/SAMPLE-PORTFOLIO.md). (EX-COMM-2026-0F93)

## Keeping limits in short formats

This is the clearest practical result. When models had to shorten a finding to one sentence or a headline, its condition survived about 70 percent of the time. One added rule, drop the finding before its condition, raised that to 99 percent (a gain of 29 points, p = .008). Most of the gain came from the smallest model, which rose from 32 percent. The largest rose from 92 to 100. With more room the rule changed nothing, because conditions survived 97 to 100 percent of the time anyway. (EX-COMM-2026-2A09, EX-COMM-2026-D032)

The test counted whether the condition was present. It did not test whether anyone noticed it.

## Does repeated polishing erase an author?

We could not show that it does, and the test was weak. After three rounds of AI polishing, a statistical method still matched passages to their authors about as often as before (47 and 44 percent against 50, where chance is about 8). The intervals are wide, so a moderate loss could have gone unseen. But 27 to 32 percent of the three-word sequences had been replaced, and sentence lengths had become more even. A narrow instruction, change only errors or obstacles, kept 99.7 percent of the wording. The authors were public-domain essayists and memoirists, so this says nothing about whether living authors would feel misrepresented. (EX-COMM-2026-8EF7)

## Can the judges be trusted?

Only for some jobs. On headline pairs with a clear winner among real readers, asking a model which was *better written* matched the readers 50 to 59 percent of the time. Asking which one readers *clicked* matched 63 to 80 percent. All three judges caught crude faults, such as filler and scrambled order, and the fact checkers caught every planted distortion. (EX-COMM-2026-93A4, EX-COMM-2026-F615)

One judge should not have passed. In the seven-way comparison, the smallest model chose whichever piece it saw second in 636 of 672 judgments. Presenting both orders stopped this from favoring either side, but it pulled every percentage toward 50. The two larger judges show bigger effects: 75 and 83 percent for the edited drafts, 65 and 71 percent for the new instructions. We kept the smallest judge because the rules were fixed in advance. Next time, admission should require a stable choice between two good texts.

## What we got wrong

| We predicted | What happened |
|---|---|
| A supplied point would help most | It did not help, and may have hurt |
| A separate edit would help little | It helped most, and our guide was the weaker way to do it |
| A found point would beat a styled article | A draw |
| Polishing would erase an author's statistical voice | We could not show that it does |
| Models would drop limits when summarizing | They kept them, except in the shortest formats |

## Limits that apply to all of it

- **One provider.** The writers, judges and checkers are related models and may share tastes.
- **Few independent units.** Twelve briefs or topics can detect only large effects.
- **One company's subjects.** The facts describe Echelon projects.
- **Prior exposure.** The instructions were written by an agent that had seen the held-out packs, though not used them for tuning.
- **No people.** The [evaluation framework](WRITING-BENCHMARK-AND-EVALUATION-FRAMEWORK.md) describes the reader study that should come next.
- **Settings.** Temperature could not be controlled. Every reply came from the model we asked for.

## What it cost

Model calls for the nine experiments cost about $129 at list prices ($6.83, $6.72, $2.26, $1.44, $10.94, $47.88, $16.69, $32.31 and $3.93). Human time was not measured. Raw replies, prompts and code are in `experiments/writing-*` and `research/prototypes/writing-lab-fsharp-v0.1/`.
