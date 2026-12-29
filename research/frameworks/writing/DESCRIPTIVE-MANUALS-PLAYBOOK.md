---
title: Descriptive manuals playbook
status: draft
---

# Descriptive manuals playbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Before you choose a structure, finish this sentence: "After reading this page, the reader can ______ without help." If the blank holds an action to do now, write the task first. If it holds a kind of problem to solve next month, teach. If it holds a fact to be found again, build something searchable. Most bad manuals are good answers to the wrong one of these.

The research will not support a stronger rule than that. We asked which order works best: task, concept, example, story or layers. No order won for every reader, and two respectable findings point in opposite directions depending on what the reader already knows.

## What the evidence settles

For a novice who has the tool in hand, start with the task. Two experiments on Carroll's Minimal Manual found that a shorter manual with real tasks and error recovery taught people more efficiently than a commercial one.[^1] A separate team later reported that readers of a minimal manual completed about 50% more test tasks and recovered from more of their own errors.[^2] (`human-causal`, for old office software.) Do not summarize this as "shorter is better." The manuals changed several things at once, and one of them was *added* text about what to do when something goes wrong.

First success is not learning, however. A review of instruction research describes a trade: directions that closely match the task help the first attempt, while more general ones, which make the reader work, help with later and different tasks.[^3] So a quick start that everybody finishes may teach nobody. Decide whether that matters. For a printer cartridge it does not.

The reader's knowledge matters as much as the outcome. Across 60 experiments, people new to a subject learned more from heavily guided instruction (d = 0.51), and people who already knew it learned more from less guidance (d = -0.43).[^4] (`human-causal` for learning; `conjecture` for looking things up.) This is the best argument against one friendly explanation for everybody. Give the beginner a path and give the expert a way off it.

## Choosing the structure

| Page | The reader wants to | Begin with | Breaks when |
|---|---|---|---|
| Quick start | get one real result | the first action | it hides a requirement |
| Tutorial | gain a skill | a complete correct example | the reader already has the skill |
| How-to | finish a job | conditions, then step 1 | it stops to teach |
| Reference | confirm a fact | the fact, under its own name | the name is one only insiders know |
| Explanation | predict what will happen | the connection that causes it | nobody can predict anything from it |
| Troubleshooting | recover | the symptom as the reader sees it | it is filed by cause |
| Policy | know what is allowed | who must do what | advice is mixed with duty |
| Specification | build something that conforms | scope and defined terms | exceptions live elsewhere |
| Rulebook | settle a question at the table | see the [rulebook playbook](RULEBOOK-WRITING-PLAYBOOK.md) | the rules are silent |

The table is our own (`house-preference`). It extends Diátaxis, a well-known practitioner scheme of tutorials, how-to guides, reference and explanation.[^5] We found no test of the claim that the kinds must live on separate pages, and the Minimal Manual was designed to serve learning and later reference in one book.[^1] Use the kinds to diagnose a confused page. They do not oblige you to make four.

## Put background on trial

Writers add background because it is true. Ask instead what the reader could work out from it.

Kieras and Bovair taught people a control panel either by rote or with a model of what was inside. The group with the model learned faster, remembered better and found shortcuts. When the researchers looked for the part that helped, it was how the components and controls were connected. Motivation, descriptions of the parts and general principles did not do it.[^6] Reasons for each step also helped people who then built a different circuit.[^7]

Then the counterevidence. In a later experiment with a fictitious machine, system information made the instructions harder to read and lowered people's confidence in themselves. Its performance benefit was limited to speed on tasks they got right.[^8] Put together, these studies suggest a test, not a ban: **keep an explanation if a reader who lost one step could rebuild that step from it.** Move the rest behind a link. (The studies are `human-causal`; the test is our inference.)

### A concept, before and after

*Before.* "The `no-cache` directive is an important part of HTTP caching. It controls how caches behave and helps ensure freshness. It should not be confused with `no-store`, which is stricter."

Everything in that paragraph is defensible, and a developer would still get it wrong, because "stricter" suggests two points on one scale.

*After.* "Despite its name, `no-cache` lets a cache keep a copy. The cache has to check with the server before using that copy again. `no-store` forbids keeping it. So a price list that changes without warning can use `no-cache`: if nothing has changed, the server can say so without sending the whole list again. A page showing someone's bank balance is a candidate for `no-store`, although the standard warns that this alone does not guarantee privacy."

The facts come from RFC 9111, sections 5.2.2.4 and 5.2.2.5. The revision opens with the misconception because the name plants it. It then gives the one connection, keep and check, from which the reader can answer a case the text never mentions: may a logo use `no-cache`? It leaves out the form of `no-cache` that takes field names, so it would fail as a reference entry.

## Write steps that report back

A step has two halves, the action and what should then be true. Writers tend to drop the second. In a study of 59 older people using a phone manual, a version with verification steps could improve confidence and usability, especially after a setback.[^9]

### A procedure, before and after

*Before*, adapted from a real line in the Aevor repository: "Run `node check-pregens.mjs` in this folder to check the characters against the guide."

*After.*

> **Check that an edited character is still legal**
>
> You need Node and the whole Aevor repository. The checker reads the dice model from another folder, so a copy of the `characters` folder will not work alone.
>
> 1. Open a terminal in `design/playtest/edition-1/characters`.
> 2. Run `node check-pregens.mjs`.
> 3. Read the end of the output. `PASS: 12 characters are legal` means you are done.
> 4. If you see `FAIL`, each line below it names a character and the rule that was broken, such as "Cora Whitfield: there are not four skills at +2." Correct `pregens.json` and run it again.
>
> If you see `ERR_MODULE_NOT_FOUND`, you are running a copy outside the repository.
>
> The checker cannot tell you whether a character is any fun to play.

We ran all three outcomes in a scratch copy on December 29, 2026, with Node 22. The third was an accident: we copied the one folder and it failed. The original line had left out a requirement that its author had no reason to notice, which is the usual way requirements go missing. Run your procedure somewhere it has never worked. The new version is much longer, and for the author, who runs it daily, it is worse. That is the expertise problem in miniature.

**Put a precaution inside the step it protects.** Of 80 people using a water-repellent sealer, 4% read the precautions on a label typical of the time and 10% complied. With explicit precautions in the directions, those figures became 78% and 65%.[^10] (`human-causal`, for one product.) A danger that begins before step 1 still belongs at the top, and the law may require a separate block as well.

**Do not write branches as a paragraph.** A 1975 study put understanding of ordinary printed instructions at about two-thirds correct, even with the page open, and found flowcharts faster and more accurate.[^11] We would try a short table first, since it is easier to maintain and to read aloud with assistive technology. That is `practitioner` judgment; the study compared flowcharts only with paragraphs.

A good procedure still does nothing by existing. When Ontario introduced surgical safety checklists across 101 hospitals, neither deaths nor complications fell significantly.[^12] Publishing is not the outcome. Watch someone use it.

## Examples, and when to hold them back

Worked examples produced a medium gain in mathematics (g = 0.48), and correct examples alone did better than incorrect or mixed ones.[^13] Show the beginner a right answer first and bring in the tempting wrong one later. Extending this to manuals is `conjecture`.

One finding cuts the other way. Across 53 studies, students who struggled with a problem *before* being taught did better than those taught first (g = 0.36).[^14] The catch is that teaching always followed. A manual cannot promise that, and a reader who fails alone may simply close it. Use the pattern in a course or a guided exercise. Overviews need similar care: one synthesis of advance organizers found that they helped overall, but that abstract and written-only ones did less well, with no special benefit for low-knowledge readers.[^15]

## Where an enjoyable story does harm

Stories are easier to understand and remember than essays. A synthesis of more than 33,000 participants puts the difference at g = 0.55. Yet in the studies that held content constant, the estimate was as large but its interval ran from -0.13 to 1.27.[^16] We therefore cannot say how much of the advantage belongs to the story form.

Harm comes from *irrelevant* interest. Entertaining details that do not carry the lesson can hinder learning,[^17] though a few studies disagree. The short personal stories in the phone manual helped, and they were about people completing the same procedure.[^9] So the question to ask of an anecdote is whether the reader who remembers only the anecdote now knows something they need. If they do, keep it. If not, move it to the introduction, where a returning reader never has to step over it.

What about the person on their tenth visit? We expected to find studies showing that narrative slows repeat lookup, and we found none. It seems obvious that a fact in paragraph nine takes longer to reach than one in a table. We are calling it `conjecture` until somebody measures it.

## Being found, and staying true

In interviews, 25 computer users explained why they avoided help systems: they could not navigate them, and they did not know what word to search for.[^18] Title a page with what the stuck person would type. "The page prints twice" will be found by someone who has never heard of duplex binding. Fail this and nothing else in this playbook gets read. When documentation for an unfamiliar API was rebuilt on published guidelines, developers made fewer errors and worked faster.[^19] The abstract gives no sizes, and the guidelines were tested as a bundle.

Then keep the page true. Most of more than 3,000 GitHub projects had, at some point, documentation naming code that had been deleted.[^20] Separate what lasts from what changes. Explain in prose why a cache must check before reuse; generate the list of options from the program, or check it by script.

## Testing a manual

Score unassisted correct completion first, with critical errors counted separately (EV-COMM-2026-0007, EV-COMM-2026-0008). Do not accept "it was clear" as a substitute (EV-COMM-2026-0009). Claim that a page *teaches* only after a delayed or different task (EV-COMM-2026-0010).

The weakest claim here is the one most of the advice leans toward: that a document with skippable layers beats one good page. It follows from the expertise research, but no study we retrieved tested it, and it is still an open hypothesis (HY-COMM-2026-CFF5). To settle it, take one real task and one set of facts. Write a story-led page, a bare reference page, and a linked pair. Randomly give each to beginners and to experienced users. Measure first completion, critical errors, and the time to find a fact again a week later. If the linked pair does not beat the better single page for either group, drop the advice, because two layers cost twice the upkeep and can contradict each other.

## Sources

[^1]: John M. Carroll; Penny L. Smith-Kerker; James R. Ford; Sandra A. Mazur-Rimetz, "The Minimal Manual" (1987). Abstract only. [EV-COMM-2026-A20B](../../evidence/EV-COMM-2026-A20B--a-shorter-error-aware-manual-gave-faster-learning-than-a.md)
[^2]: Hans van der Meij; Ard W. Lazonder, "Assessment of the minimalist approach to computer user documentation" (1993). Abstract only. [EV-COMM-2026-7ABC](../../evidence/EV-COMM-2026-7ABC--minimal-manual-users-completed-about-50-more-test-tasks-and.md)
[^3]: Elsa Eiriksdottir; Richard Catrambone, "Procedural Instructions, Principles, and Examples: How to Structure Instructions for Procedural Tasks to Enhance Performance, Learning, and Transfer" (2011). Abstract only. [EV-COMM-2026-0547](../../evidence/EV-COMM-2026-0547--specific-instructions-help-the-first-attempt-more-general.md)
[^4]: Leonard Tetzlaff; Bianca Simonsmeier; Tabea Peters; Garvin Brod, "A cornerstone of adaptivity: A meta-analysis of the expertise reversal effect" (2025). Abstract only. [EV-COMM-2026-2690](../../evidence/EV-COMM-2026-2690--guidance-that-helps-novices-hurts-people-with-prior.md)
[^5]: Daniele Procida, "Diátaxis: Start here" (2026). [EV-COMM-2026-0394](../../evidence/EV-COMM-2026-0394--di-taxis-separates-tutorials-how-to-guides-reference-and.md)
[^6]: David E. Kieras; Susan Bovair, "The Role of a Mental Model in Learning to Operate a Device" (1984). Abstract only. [EV-COMM-2026-5663](../../evidence/EV-COMM-2026-5663--a-how-it-works-model-helped-only-when-it-let-people-infer.md)
[^7]: Edward E. Smith; Lorraine Goodman, "Understanding Written Instructions: The Role of an Explanatory Schema" (1984). Abstract only. [EV-COMM-2026-758D](../../evidence/EV-COMM-2026-758D--giving-a-reason-for-each-assembly-step-helped-on-a-second.md)
[^8]: Joyce Karreman; Michaël Steehouder, "Some Effects of System Information in Instructions for Use" (2004). Abstract only. [EV-COMM-2026-B443](../../evidence/EV-COMM-2026-B443--system-information-made-instructions-feel-harder-and.md)
[^9]: Nicole Loorbach; Joyce Karreman; Michaël Steehouder, "Verification Steps and Personal Stories in an Instruction Manual for Seniors: Effects on Confidence, Motivation, and Usability" (2013). Abstract only. [EV-COMM-2026-7848](../../evidence/EV-COMM-2026-7848--verification-steps-or-short-personal-stories-helped-older.md)
[^10]: J. Paul Frantz, "Effect of Location and Procedural Explicitness on User Processing of and Compliance with Product Warnings" (1994). Abstract only. [EV-COMM-2026-F78C](../../evidence/EV-COMM-2026-F78C--precautions-placed-inside-the-directions-were-read-and.md)
[^11]: Richard Kammann, "The Comprehensibility of Printed Instructions and the Flowchart Alternative" (1975). Abstract only. [EV-COMM-2026-09CC](../../evidence/EV-COMM-2026-09CC--printed-instructions-were-understood-correctly-about-two.md)
[^12]: David R. Urbach; Anand Govindarajan; Refik Saskin; Andrew S. Wilton; Nancy N. Baxter, "Introduction of Surgical Safety Checklists in Ontario, Canada" (2014). Abstract only. [EV-COMM-2026-DE79](../../evidence/EV-COMM-2026-DE79--mandating-a-surgical-checklist-across-a-province-brought-no.md)
[^13]: Christina Areizaga Barbieri; Dana Miller-Cotto; Sarah N. Clerjuste; Kamal Chawla, "A Meta-analysis of the Worked Examples Effect on Mathematics Performance" (2023). Abstract only. [EV-COMM-2026-2D96](../../evidence/EV-COMM-2026-2D96--worked-examples-have-a-medium-benefit-in-mathematics-and.md)
[^14]: Tanmay Sinha; Manu Kapur, "When Problem Solving Followed by Instruction Works: Evidence for Productive Failure" (2021). Abstract only. [EV-COMM-2026-41BA](../../evidence/EV-COMM-2026-41BA--trying-a-problem-before-being-taught-beat-teaching-first.md)
[^15]: Carol Leth Stone, "A Meta-Analysis of Advance Organizer Studies" (1983). Abstract only. [EV-COMM-2026-6EA5](../../evidence/EV-COMM-2026-6EA5--advance-organizers-help-but-not-in-the-way-the-theory.md)
[^16]: Raymond A. Mar; Jingyuan Li; Anh T. P. Nguyen; Cindy P. Ta, "Memory and comprehension of narrative versus expository texts: A meta-analysis" (2021). [EV-COMM-2026-DE33](../../evidence/EV-COMM-2026-DE33--stories-are-understood-and-remembered-better-than-essays.md)
[^17]: NarayanKripa Sundararajan; Olusola Adesope, "Keep it Coherent: A Meta-Analysis of the Seductive Details Effect (read through the university press release)" (2020). metadata-only. [EV-COMM-2026-81FF](../../evidence/EV-COMM-2026-81FF--a-meta-analysis-of-58-studies-confirms-that-seductive.md)
[^18]: David G. Novick; Karen Ward, "Why don't people read the manual?" (2006). Abstract only. [EV-COMM-2026-E929](../../evidence/EV-COMM-2026-E929--people-avoid-manuals-because-they-cannot-find-or-use-what.md)
[^19]: Michael Meng; Stephanie M. Steinhardt; Andreas Schubert, "Optimizing API Documentation: Some Guidelines and Effects" (2020). Abstract only. [EV-COMM-2026-A195](../../evidence/EV-COMM-2026-A195--developers-with-guideline-based-api-documentation-made.md)
[^20]: Wen Siang Tan; Markus Wagner; Christoph Treude, "Detecting outdated code element references in software repository documentation" (2023). Abstract only. [EV-COMM-2026-60E3](../../evidence/EV-COMM-2026-60E3--most-of-3-000-projects-had-documentation-naming-code-that.md)
