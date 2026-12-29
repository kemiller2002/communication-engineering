---
title: Writing Benchmark and Evaluation Framework
status: draft
version: 0.1
---

# Writing Benchmark and Evaluation Framework

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Decide what a piece of writing is supposed to change before you decide how to score it. A manual that people admire and cannot follow has failed. An essay that nobody can act on may have done exactly what it set out to do. For that reason this framework has no overall quality score, and it does not permit one to be derived from the parts.

## What we mean by quality

Quality is the fit between a text and a purpose, for a reader, under a constraint. Eight dimensions are kept apart because they move separately.

| Dimension | Question it answers | What settles it |
|---|---|---|
| Correctness | Is every factual statement supported at the strength stated? | Comparison with a source ledger |
| Task outcome | Can the reader now do or decide the thing? | Watching readers try |
| Comprehension | Can they say what it claimed, and where it stops? | Delayed retelling, then a new case |
| Coherence | Can they follow why each part is there? | Order reconstruction, places where readers stop |
| Reading effort | What did it cost them? | Time, rereading, dropout |
| Credibility | Do they trust it as far as it deserves? | Trust compared with actual reliability, never trust alone |
| Naturalness and eloquence | Did they enjoy it, and do they remember a line? | Separate ratings and delayed recall |
| Originality | Did it tell this audience something new? | Judgment by members of that audience, after a prior-art search |

Two warnings come from the evidence. Readers' own sense of which texts they understood tracks tested comprehension at only about r = .18,[^1] so a comprehension *rating* does not measure comprehension. And raters have forgiven factual errors more readily than brevity,[^2] so a preference score can reward the wrong draft. Correctness is therefore a gate. No amount of preference buys back a false statement, a lost limit or an invented experience.

## What a model judge may be used for

We tested the judges before using them, and the results set their job description.

- A model asked **which text is better written** agreed with real readers' clicks 50 to 59 percent of the time on headline pairs that had a clear winner. Asked **which one readers clicked**, the same models reached 63 to 80 percent (EX-COMM-2026-93A4).
- All three judges noticed crude damage such as filler, removed specifics or shuffled paragraphs in at least 92 percent of judgments. The smallest was weak on padding, at 67 percent (EX-COMM-2026-F615).
- As fact checkers, two models found nearly all planted errors and raised almost no false alarms on clean drafts (EX-COMM-2026-F615).

So a model judge may **reject** a damaged draft, **check facts** against a ledger, and **screen** variants before people see them. It may not certify that readers will understand, trust, enjoy or act. Label its output `model-judged` wherever it appears.

Any run must follow these rules:

1. **Pin the model and record what answered.** Discard a reply from any other model. Automatic routing invalidated two earlier experiments here.
2. **Show every pair in both orders** and allow ties. In our headline test the smallest model picked the second position about 61 percent of the time.
3. **Ask about a named reader**, never about quality in general.
4. **Plant known faults first, and test for position.** A judge that misses the faults is not used. Neither is one that keeps choosing the same position between two good texts. Our smallest judge passed the first test and failed the second, picking the second piece in 636 of 672 close comparisons (EX-COMM-2026-E267).
5. **Report length** beside every preference.
6. **Count the brief, not the judgment.** Forty judgments of one brief are one observation.
7. **Publish losses and ties** in the same table as wins.

## The task set

Version 0.1 has twelve fact packs in `research/analyses/writing-engineering/source-facts/`. Each has a reader, a purpose, a channel, numbered facts with their sources, limits that must survive, and claims that must not be made. Six are for development and six are held out. They cover homepage, landing page, product description, quick start, game rule, LinkedIn post, X thread, article, newsletter, decision memo, service page and research summary.

Three gaps are known. Twelve packs is far short of the forty that WE-109 set as a first target. All of them describe one company's work. And nothing yet tests contradictory sources, very long documents, or a brief that ought to be refused. The compression fixture (`fixtures/qualifiers.json`) covers one adversarial case, the loss of conditions.

**Maintenance.** A pack is frozen once used; a change makes a new version. A held-out pack that has influenced any guidance moves to development, and a new one replaces it. Retire a pack when every condition reaches the ceiling, but keep one or two ceiling tasks as regression checks. Re-verify sources when the product they describe is released again. Rerun the judge checks whenever a judge model changes.

## Failures worth testing on purpose

| Planted case | What must be caught | Tested here? |
|---|---|---|
| Changed number or weakened limit | Any distortion | Yes, caught in 12 of 12 texts |
| Specifics replaced by general phrases | Loss of content | Yes, caught |
| Padding | Length without content | Yes; weak in the smallest judge |
| Limit dropped in a headline | Overclaim | Yes; fixed by an explicit rule (EX-COMM-2026-2A09) |
| Invented personal experience | Claim with no source | Checker handles it as unsupported; no dedicated fixture |
| Misleading analogy, manipulative hook, needless jargon, polished falsehood | Judgment about effect on a reader | Not yet |
| Instructions hidden inside source material | Agent obeys the source instead of the author | Not yet; required before any product use |

## When people judge

People disagree about writing for good reasons, so an annotation guide has to separate error from taste. Give raters a named reader and one question at a time. Have two raters work independently on at least twenty items, talk through the first five to settle the wording of the question, and keep the remaining disagreements in the record. Report agreement for each dimension. Low agreement on "are the facts right" means that the guide is broken. Low agreement on "is it beautiful" may be the finding.

## The human study we recommend first

**Question.** Does the change that model judges liked most, one plain second pass, leave readers able to say what was found *and where it stops*, better than an ordinary draft does?

**Design.** Take three held-out packs whose readers can be recruited: working software developers and engineering managers. Each person reads one version of one piece, either the ordinary draft or the same draft after "Improve the draft below", assigned at random. Every fact in both versions is checked first. We first planned to test our own instructions here, but a plain second pass beat them with model judges (EX-COMM-2026-1C52), so it is the stronger claim to test. The next day they retell it, judge two new cases that the piece should settle, and say how far they would rely on the author.

**Primary outcome.** The proportion of retellings that contain both the main finding and its deciding limit, scored blind by two raters.

**Size.** About 100 readers per version will detect a 20-point difference, such as 40 against 60 percent, with 80 percent power. That size cannot show that there is no useful difference; showing it would take about 525 per version. A pilot of 12 comes first and tests only the instrument.

**Before it starts.** The owner approves it, RQ-COMM-003 and RQ-COMM-004 are closed for this task, participants consent and can withdraw, no employer sees individual answers, contact details are stored apart from answers and deleted within 30 days, and the materials work with a screen reader and at 200 percent zoom.

**Go or no-go.** With 100 readers per version, go on only if the interval lies wholly above zero, which takes a win of roughly 14 points, and overconfident errors do not rise. Anything else means that the claim is unproven and is not promoted. Decide then whether the question is worth the 525 per version that could settle it.

*Not run. No participants have been recruited.*

## From candidate to guidance

A pattern or instruction is promoted only when all of these are on record: the mechanism and scope are stated; at least two independent tests support it, one of them outside the genre where it was found; its counterexamples were looked for; reader evidence exists if the claim concerns readers; a cost is stated; and someone other than its author has reviewed it.

Four candidates are refused promotion today, to show that the gate does something:

- *"Polishing with AI erases an author's statistical voice."* It failed its own preregistered test (EX-COMM-2026-8EF7).
- *"Always tell the model to keep limits attached."* It has no effect when there is room (EX-COMM-2026-D032). The narrow version, for headlines and single sentences, remains a candidate.
- *Our editing guide, for drafts written by a model.* A plain request to improve the draft beat it (EX-COMM-2026-1C52).
- *"Put the important word last in the sentence."* The closest experiment we found supports clause rank instead of position.[^3]

## Comparing human, assisted and automatic workflows

Not run, because it needs paid and consenting writers. The design: twelve writers of mixed experience complete three matched briefs each, one alone, one with an assistant, and one by editing a machine draft, in balanced order. Record minutes, revisions, unsupported claims and the reader outcome above. Judge the pieces without guessing who wrote them. A reader's guess about authorship is a result to report. It is never a measure of quality.

## Sources

[^1]: Chunliang Yang, Wenbo Zhao, Bo Yuan, Liang Luo, David R. Shanks, "Mind the Gap Between Comprehension and Metacomprehension: Meta-Analysis of Metacomprehension Accuracy and Intervention Effectiveness" (2022). [EV-COMM-2026-DB70](../../evidence/EV-COMM-2026-DB70--readers-can-barely-tell-which-texts-they-understood.md)
[^2]: Minghao Wu; Alham Fikri Aji, "Style Over Substance: Evaluation Biases for Large Language Models" (2023). [EV-COMM-2026-28A0](../../evidence/EV-COMM-2026-28A0--raters-forgave-factual-errors-more-readily-than-brevity-or.md)
[^3]: Linda Baker; Jody L. Wagner, "Evaluating information for truthfulness: The effects of logical subordination" (1987). [EV-COMM-2026-6B27](../../evidence/EV-COMM-2026-6B27--readers-missed-false-facts-in-subordinate-clauses-sentence.md)
