---
title: Information Density Handbook
status: draft
---

# Information Density Handbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

"Make it shorter" and "add more detail" are both bad instructions, because each names a direction and leaves out the reader. The useful question is what this reader must be able to do after reading, and which statements they need to do it correctly. This handbook defines density in those terms, says which repetition to keep, and shows how to shorten a finding without changing what it says.

Recommendations carry a maturity grade. Most are `conjecture`, since much of the research measures memory for textbook passages and we are applying it to working documents.

## What density means here

A dense text gives a particular reader a lot of what they need, soon. The same page can therefore be dense for one person and empty for another.

Take a sentence from a coding trial: "C vs A p ≈ 0.002 on amended tasks." The analyst checking the trial has the answer at once. The manager deciding whether to adopt the tool has nothing, since they cannot tell what C and A are. The sentence is relevant to both of them and usable by only one.

So ask two questions of every sentence. Would this reader's decision change without it? If not, cut it, however short or new it is. Can this reader use it as written? If not, explain it, even though that makes it longer.

Two results rule out a universal target. Studying summaries beat reading the original prose for retaining main points, partly because detail was gone.[^1] That counts against maximum detail. In the other direction, school readers who knew little about a subject understood a more explicit text better, while knowledgeable readers did better on inference tasks with a less explicit one.[^2] A later study found this only among less skilled readers who knew the subject, and skilled ones did better with the links in.[^3] For experts, cut definitions and keep connections. A meta-analysis of 60 studies found the same crossover for instructional help in general, and found it somewhat lopsided: help was worth more to novices than its absence was to experts.[^4] So when one page must serve a mixed group, explain for the less informed reader and give the expert headings to skip by. The grade is `conjecture` for professional documents, because the studies tested learners. It fails for a page used only by specialists under time pressure.

An even density is not the goal either. Speakers do smooth information within an utterance,[^5] a finding sometimes stretched into advice about whole documents. Long texts rise and fall instead, partly following their structure.[^6] A hard definition followed by an easy example is a sound shape.

## Which repetition to keep

Repetition earns its place by doing something the first statement could not do from where it stood. The adjacent restatement almost never qualifies:

> Packages are advisory. They should not act as a gate. In other words, treat them as advice.

The same idea, returned to three sections later with a consequence attached, does qualify: "Because nobody has tried packages on real work, the gate waits for that trial." Spaced return to the main point helped retention separately from the removal of detail.[^1] For readers of a briefing, who must remember rather than look up, end a long section by bringing the point back changed. Do not do it in reference material, where nobody reads straight through.

Other repetitions have different jobs. A heading repeats its section and helps readers remember how a text is organized, though a slanted one can bias what they take from it;[^7] write headings that state the subject and never a conclusion the section does not support. A premise reminder belongs where the reasoning depends on something stated more than a page earlier. A text equivalent for a chart repeats the chart on purpose, and an editor cutting for length should not touch it. A recap that merely lists the headings again can go. Those four judgments are `practitioner`.

Repeated facts deserve more suspicion than repeated ideas. Every copy of a number is a copy that can go stale. State it once and link to it, unless the reader would have to leave a procedure to find it.

## Faults that length hides

Most "too long" and "too short" complaints are really about a missing or misplaced statement. Diagnose by writing down the question the reader could not answer.

An overcompressed instruction leaves out a condition: "Re-run the import after fixing errors" (a hypothetical product). The reader asks whether the first run left anything behind. Corrected: "Fix the errors, then re-run the import. Rows that succeeded the first time are skipped, so you will not create duplicates." It is three times as long and quicker to act on.

An unsupported bridge hides a leap: "Agents scored 0.99 on Markdown, so our documentation is clear." The reader asks clear to whom. Corrected: "Agents scored 0.99 on questions about Markdown records. We have not tested whether people find those records clear."

Irrelevant detail answers a question nobody asked: "The compiler, written in F# and first run in November, finds amended requirements." Unless the reader maintains the compiler, the correction is deletion: "The compiler finds amended requirements." These corrections are ours, and no independent reviewer has judged them.

## What must survive compression

Shortening and expanding are not mirror images. An expanded text can add an explanation the source lacks. A shortened one removes statements, and those that go first are the ones that made the claim true. In a comparison on 100 medical articles, summaries by three models had nearly five times the odds of a broad generalization that expert summaries had. Models varied: in the same paper, the Claude versions tested did not differ significantly from the source abstracts.[^8] A general request for accuracy did not fix it, and was associated with more overgeneralization. A specific rule did in our own synthetic test. Told to drop a finding before dropping its limit, models kept the limit in 97 to 100 percent of single sentences and headlines, against about 70 percent without the rule (EX-COMM-2026-2A09). Given enough room, limits survived without any rule (EX-COMM-2026-D032). Model rewriting also raises stated certainty more often than it lowers it, and the shift accumulates over repeated passes.[^9]

People do this too. University press releases that exaggerated were followed by exaggerated news.[^10] When researchers randomly assigned press releases to carry added cautions, however, the share of news items carrying one moved only from 10 to 15 percent, within the range of no effect.[^11] Writing the caveat down is not enough. It has to be hard to remove.

So we use one rule: a shorter version may drop a claim, but it may never keep a claim and drop its limit. A limit here is anything that would change what the reader does: scope, exception, condition, uncertainty, the comparison group, who ran the test, and what is unknown. Keep the decisive limit next to its claim, where an excerpt cannot separate them. When there is room, give it a main clause of its own, in the same sentence or the next. Neither placement has been tested on readers. Write each version from the source, never from the version above it. The usual objection is that qualifiers bore people, and in three experiments caveats did not lower readers' interest.[^12] The rule is `conjecture` as a whole, `model-judged` for the part about chains of rewriting. It fails when a claim needs five limits to be true. That claim should be narrowed, not decorated.

## The ladder, worked on a real finding

The facts come from Echelon's knowledge-store trials of compiled work-item packages,[^13] at commit `8305b8b`. Start with the sentence we were tempted to write:

> Compiled packages raise coding-agent success from 75% to 100% and cut the cost of each solved task by 24%.

Every number is accurate and the sentence is misleading. The saving is the success rate counted a second time, since tokens per run did not change. The gain appeared only where requirements had been amended out of sight. The compiler's author built the benchmark.

**One sentence.**

> Use compiled work-item packages as an advisory aid, not a gate: on a synthetic benchmark built by the compiler's author, coding agents solved 32 of 32 tasks with them against 24 of 32 without, and the whole gain came from requirements amended in places the work item never mentioned.

**One paragraph.**

> Use compiled work-item packages as an advisory aid, not a gate. On a benchmark whose requirements had been amended in records the work item never mentioned, coding agents solved 32 of 32 tasks with packages, 28 with keyword retrieval, and 24 with the existing workflow. The lead over the existing workflow is solid for this benchmark; the lead over retrieval is not statistically significant. Where the requirements were easy to find, every condition solved everything, so packages bought nothing. The benchmark is synthetic, the compiler's author built it, and both models came from one provider. Real repository work is untested.

**Half a page** is the paragraph plus three statements an implementer needs, each with its limit:

> Packages work by following links backward. An amendment names the requirement it changes, but the requirement does not name the amendment, so an agent reading forward never meets it. Every failed task failed on such an amendment, and in every failure the agent reported the task complete: eight times with the existing workflow, four with retrieval, never with packages. Do not expect a smaller bill. Tokens per run were flat, and the 24 percent lower cost per solved task restates the higher solve rate.

**Full reference** is the trial's own results file, `research/2026-compiler-integration/experiments/compiler-results.md` in the knowledge store. We link to it rather than writing a fourth account that could disagree.

| Statement | Sentence | Paragraph | Half page |
|---|---|---|---|
| Advisory, not a gate | kept | kept | kept |
| 32 of 32 against 24 of 32 | kept | kept | kept |
| Gain only on hidden amendments | kept | kept | kept |
| Synthetic, built by the compiler's author | kept | kept | kept |
| Retrieval solved 28; difference not significant | both linked | both kept | both kept |
| No gain where requirements were easy to find | linked | kept | kept |
| One provider's models; no real work tested | linked | kept | kept |
| Cost per solved task, and why it misleads | both linked | both linked | both kept |
| False completion reports: 8, 4, 0 | linked | linked | kept |
| How amendments are found | linked | linked | kept |
| Per-seed results, p-values, failed tests | linked | linked | linked |

Read the table by pairs. The sentence leaves out retrieval, and may, because it leaves out both the number and the warning about it. "Beat retrieval 32 to 28" alone would break the rule. We ran a small script over the tempting sentence, the one-sentence version and the paragraph. It flagged the first for three dropped limits and passed the other two. It checks declared words, so it would also pass a sentence that used the right words to say something false.

Keep the table only for findings that will be repeated at several lengths. For a one-time message, underline the claim and its limit before cutting, and check that both are still there.

## Length still has to be tested

Better recall of main points is one outcome. Readers who learned a topic from model-written syntheses gave sparser advice, less often adopted, than readers who followed links, across seven experiments.[^14] The two findings can both be right. A summary suits a reader who must remember the conclusion, and may shortchange one who must advise someone else.

The test is a content-parity trial: one procedure and one decision memo, each at three lengths from the same fact table, readers assigned at random, with correct action or decision as the primary outcome. Record time, scope errors and preference separately, and repeat the main question a week later. Report any length that loses.

## The weakest claim here

The weakest claim is that binding a limit to its claim in one sentence helps it survive. It follows plausibly from how limits get lost, but none of the studies above tested placement. Give one group the bound paragraph and another the same facts with limits in a closing section, have each write a one-sentence summary for a colleague, and count the summaries that still say the benchmark was synthetic. If the counts match, delete the rule about sentences and keep only the table.

## Sources

[^1]: Lynne M. Reder; John R. Anderson, "Effects of spacing and embellishment on memory for the main points of a text" (1982). Abstract only. [EV-COMM-2026-CFDA](../../evidence/EV-COMM-2026-CFDA--spacing-the-main-points-and-removing-detail-each-helped.md)
[^2]: Danielle S. McNamara; Eileen Kintsch; Nancy Butler Songer; Walter Kintsch, "Are Good Texts Always Better? Interactions of Text Coherence, Background Knowledge, and Levels of Understanding in Learning From Text" (1996). Abstract only. [EV-COMM-2026-F95E](../../evidence/EV-COMM-2026-F95E--explicit-connections-help-novices-and-can-cost-experts.md)
[^3]: Tenaha O'Reilly, Danielle S. McNamara, "Reversing the Reverse Cohesion Effect: Good Texts Can Be Better for Strategic, High-Knowledge Readers" (2007). Abstract only. [EV-COMM-2026-4DC8](../../evidence/EV-COMM-2026-4DC8--skilled-expert-readers-also-did-better-with-the-cohesive.md)
[^4]: Leonard Tetzlaff; Bianca Simonsmeier; Tabea Peters; Garvin Brod, "A cornerstone of adaptivity: A meta-analysis of the expertise reversal effect" (2025). Abstract only. [EV-COMM-2026-2690](../../evidence/EV-COMM-2026-2690--guidance-that-helps-novices-hurts-people-with-prior.md)
[^5]: T. Florian Jaeger, "Redundancy and reduction: Speakers manage syntactic information density" (2010). Abstract only. [EV-COMM-2026-5027](../../evidence/EV-COMM-2026-5027--speakers-tend-to-smooth-information-across-an-utterance.md)
[^6]: Eleftheria Tsipidi; Franz Nowak; Ryan Cotterell; Ethan Wilcox; Mario Giulianelli; Alex Warstadt, "Surprise! Uniform Information Density Isn't the Whole Story: Predicting Surprisal Contours in Long-form Discourse" (2024). Abstract only. [EV-COMM-2026-3507](../../evidence/EV-COMM-2026-3507--long-texts-do-not-hold-information-density-constant.md)
[^7]: Julie Lemarié; Robert F. Lorch Jr.; Marie-Paule Péry-Woodley, "Understanding How Headings Influence Text Processing" (2012). Abstract only. [EV-COMM-2026-3D90](../../evidence/EV-COMM-2026-3D90--headings-help-readers-remember-organization-and-can-also.md)
[^8]: Uwe Peters; Benjamin Chin-Yee, "Generalization bias in large language model summarization of scientific research" (2025). [EV-COMM-2026-CECB](../../evidence/EV-COMM-2026-CECB--model-summaries-overgeneralized-science-and-asking-for.md)
[^9]: Catarina G. Belem; Shang Wu; Hongyu Yao; Mark Steyvers; Sameer Singh; Padhraic Smyth, "From 'May' to 'Is': Certainty Distortion in Language Model Rewriting" (2026). Abstract only. [EV-COMM-2026-09C9](../../evidence/EV-COMM-2026-09C9--model-rewriting-raises-expressed-certainty-and-the-shift.md)
[^10]: Petroc Sumner; and others, "The association between exaggeration in health related science news and academic press releases: retrospective observational study" (2014). Abstract only. [EV-COMM-2026-12D6](../../evidence/EV-COMM-2026-12D6--exaggeration-in-news-tracks-exaggeration-in-the-press.md)
[^11]: Rachel C. Adams; Aimée Challenger; Luke Bratton; Jacky Boivin; Lewis Bott; Georgina Powell; Andy Williams; Christopher D. Chambers; Petroc Sumner, "Claims of causality in health news: a randomised trial" (2019). Abstract only. [EV-COMM-2026-B922](../../evidence/EV-COMM-2026-B922--adding-caveats-upstream-moved-news-only-modestly-when.md)
[^12]: Lewis Bott, Luke Bratton, Bianca Diaconu, Rachel C. Adams, Aimeé Challenger, Jacky Boivin, Andrew Williams, Petroc Sumner, "Caveats in science-based news stories communicate caution without lowering interest" (2019). Abstract only. [EV-COMM-2026-773E](../../evidence/EV-COMM-2026-773E--caveats-made-news-read-as-more-cautious-without-lowering.md)
[^13]: Echelon Knowledge Store, "Executive report and coding trial results, EKS-RESEARCH-2026-002" (2026). [EV-COMM-2026-98DA](../../evidence/EV-COMM-2026-98DA--compiled-packages-helped-only-when-requirements-were.md)
[^14]: Shiri Melumad; Jin Ho Yun, "Experimental evidence of the effects of large language models versus web search on depth of learning" (2025). Abstract only. [EV-COMM-2026-5BC1](../../evidence/EV-COMM-2026-5BC1--learning-from-model-syntheses-produced-shallower-knowledge.md)
