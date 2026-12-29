---
title: Writing Quick Start and Decision Guide
status: draft
version: 0.1
---

# Writing quick start and decision guide

*Drafted by a language model from the cited records. No person has reviewed it yet.*

You have something to write and about ten minutes to spend on doing it better. Spend them before the first draft.

## Ten minutes, any piece

1. **Name one reader and what they will do next** (two minutes). "Engineering lead, deciding on Monday whether to try this on one repository" is enough. If nobody will do or think anything differently, stop here and say so.
2. **Write the point as a sentence somebody could dispute** (three minutes). Look at whatever surprised you. If you have no such sentence, you need more material, not better prose.
3. **Choose two or three particulars that prove it** (two minutes): a number with its source, a case, a mechanism.
4. **Write the limit that would change the reader's decision** (one minute). Put it beside the claim.
5. **List what you don't know** (two minutes). Ask for it, or say that it is missing. Never fill it in.

Then draft. If a model wrote the draft, ask it once to improve the draft; in our tests that helped more than any guidance we wrote (EX-COMM-2026-1C52). Trace every fact back to its source, cut what any competitor could have written, and revise twice at most, unless a named defect remains. The [editorial handbook](EDITORIAL-ENGINEERING-HANDBOOK.md) covers that case.

## By genre

| You are writing | Start with | The check that matters most | Go deeper |
|---|---|---|---|
| A page that sells | The reader's problem, then what you can prove today | Can a stranger say what it is, who it suits and what the click costs? | [Marketing](MARKETING-COPYWRITING-PLAYBOOK.md) |
| A procedure or manual | The first action, with what the reader should see afterward | Watch someone do it without helping | [Manuals](DESCRIPTIVE-MANUALS-PLAYBOOK.md) |
| Game rules | When the rule applies | Give a stranger five odd situations and look for silence | [Rulebooks](RULEBOOK-WRITING-PLAYBOOK.md) |
| A LinkedIn or X post | The finding with its limit in the same breath | Would it still be true if it were copied without the link? | [LinkedIn](LINKEDIN-WRITING-PLAYBOOK.md), [X](X-WRITING-PLAYBOOK.md) |
| An article | The case that made you change your mind | Reverse the evidence. Would you have written it anyway? | [Original thought](ENGINEERING-ORIGINAL-THOUGHT-HANDBOOK.md), [Thought leadership](PROFESSIONAL-THOUGHT-LEADERSHIP-PLAYBOOK.md) |
| A decision memo | The recommendation, then what would change it | Can the decider act after the first paragraph? | [Information density](INFORMATION-DENSITY-HANDBOOK.md) |
| A correction, refusal, apology or outage notice | What the reader should do now | Is every promise one you can keep? | [Difficult messages](CROSS-CULTURAL-AND-ADVANCED-GENRES-HANDBOOK.md) |

## How much care does it deserve?

Two questions decide: what happens if it is wrong, and how sure are you?

| | You are sure of the facts | You are not |
|---|---|---|
| **A mistake is cheap** | Write it once, check the numbers, send it | Say what you don't know and send it |
| **A mistake is costly** | A second person checks every claim against its source | Do not publish. Find out, or give the reader the open question |

Medical, legal, financial and safety content goes to a qualified person whatever the table says. When the evidence behind advice in these handbooks is marked `conjecture`, and your own judgment of your reader disagrees, go with your judgment and write down what happened.

Five examples of the guide in use:

- *Release note for a small bug fix.* Cheap and sure: one pass, no thesis.
- *A post about a test with six participants.* Unsure: the number goes in the first sentence.
- *Homepage claim that a tool reduces defects, with no measurement.* Costly and unsure: do not publish it. Say what the tool does.
- *Procedure that deletes data.* Costly and sure: warn at the step itself, and have someone unfamiliar run it.
- *"Write something about AI trust for Friday."* No reader and no point. Send the no-publish note.

## When a draft fails, find out where

Repairing sentences is the most common response to a draft whose problem lies elsewhere. Work down this table and stop at the first row that fits.

| What you notice | Most likely cause | A rival explanation | How to tell | Fix |
|---|---|---|---|---|
| Fluent, and you remember nothing | No point | You already knew it | Ask for the point in one sentence that could be disputed | Go back to the material |
| Sounds sure, and you don't believe it | Evidence gap | Tone puts you off | Ask for the source of its strongest sentence | Find proof or lower the claim |
| You are lost by the third paragraph | Order, or a missing step | You lack background | Have someone put shuffled paragraphs back in order | Rebuild the outline |
| Experts are bored or beginners are lost | Two readers in one text | The subject is hard | Ask each group where they skipped | Split it, or move background aside |
| Every sentence is fine and it is still tiring | Too much that need not be there | Layout | Cut a third and ask a reader what is missing | Cut |
| It doesn't sound like the author | Edited too far | The author's sample was unusual | Compare it with the draft before editing | Restore their sentences |
| Good article, bad post | Wrong form for the channel | Weak idea exposed by brevity | Say it aloud in ten seconds | Choose one claim |
| Three reviewers, three directions | Nobody owns the purpose | Real disagreement among readers | Ask each reviewer who the reader is | Decide the reader, then edit |

*This table is house judgment. It has not been tested against real editing sessions.*

## The same move in different places

| Move | Marketing | Manual | Rulebook | Social post | Article |
|---|---|---|---|---|---|
| **Concrete detail** | Helps belief, so it must be true[^1] | Helps when it is part of the task | An example settles a rule | One number beats three | Recalled better,[^2] unless irrelevant[^3] |
| **Contrast** | Useful against a real alternative | Use for "this, not that" at a known error | Separates two easily confused rules | Overused; needs two real facts | Works when both halves happened |
| **Story** | A case study owes a source | Usually in the way[^4] | Keep it apart from the rule[^5] | One incident, owned by the author | Remembered better,[^6] and it did not explain better[^7] |
| **Stating a limit** | Builds a checkable claim; may cost some sales[^8] | At the step[^9] | Beside the rule | Beside the claim, in the same sentence if there is only one | Beside the claim, in its own main clause; clause rank mattered for spotting errors[^10] |
| **A question** | Rarely | "What should I see?" | No | Only if you will use the answers | When the text answers it[^11] |
| **Technical detail** | After the claim, for those who check | Only if it predicts a step[^12] | Sizes instead of adverbs[^13] | One mechanism | As much as the argument needs |

Transfers that failed or are unproven: call-to-action wording studied in shops does not tell you about a consulting page; emotional wording that spreads news says nothing good about technical posts; caveat placement has not been tested on readers in any of these genres.

## Sources

[^1]: Jochim Hansen; Michaela Wänke, "Truth From Language and Truth From Fit: The Impact of Linguistic Concreteness and Level of Construal on Subjective Truth" (2010). Abstract only. [EV-COMM-2026-4422](../../evidence/EV-COMM-2026-4422--the-same-statement-seems-truer-when-phrased-concretely.md)
[^2]: Mark Sadoski; Ernest T. Goetz; Maximo Rodriguez, "Engaging texts: Effects of concreteness on comprehensibility, interest, and recall in four text types" (2000). Abstract only. [EV-COMM-2026-363E](../../evidence/EV-COMM-2026-363E--concrete-texts-were-recalled-better-in-all-four-text-types.md)
[^3]: Shannon F. Harp; Richard E. Mayer, "How seductive details do their damage: A theory of cognitive interest in science learning" (1998). Abstract only. [EV-COMM-2026-01E1](../../evidence/EV-COMM-2026-01E1--irrelevant-but-interesting-details-lowered-recall-and.md)
[^4]: NarayanKripa Sundararajan; Olusola Adesope, "Keep it Coherent: A Meta-Analysis of the Seductive Details Effect (read through the university press release)" (2020). metadata-only. [EV-COMM-2026-81FF](../../evidence/EV-COMM-2026-81FF--a-meta-analysis-of-58-studies-confirms-that-seductive.md)
[^5]: Wizards of the Coast, "Magic: The Gathering Comprehensive Rules, effective June 19, 2026 (rules 101, 207.2 and glossary)" (2026). [EV-COMM-2026-0357](../../evidence/EV-COMM-2026-0357--magic-defines-flavor-text-once-and-gives-it-a-fixed-look.md)
[^6]: Raymond A. Mar; Jingyuan Li; Anh T. P. Nguyen; Cindy P. Ta, "Memory and comprehension of narrative versus expository texts: A meta-analysis" (2021). [EV-COMM-2026-DE33](../../evidence/EV-COMM-2026-DE33--stories-are-understood-and-remembered-better-than-essays.md)
[^7]: Stefanie Golke, Romina Hagen, Jörg Wittwer, "Lost in narrative? The effect of informative narratives on text comprehension and metacomprehension accuracy" (2019). Abstract only. [EV-COMM-2026-4B46](../../evidence/EV-COMM-2026-4B46--wrapping-an-explanation-in-a-story-did-not-improve.md)
[^8]: Maren Becker; Nico Wiegand; Werner J. Reinartz, "Does It Pay to Be Real? Understanding Authenticity in TV Advertising" (2018). Abstract only. [EV-COMM-2026-E352](../../evidence/EV-COMM-2026-E352--overly-honest-advertising-can-hurt-sales.md)
[^9]: J. Paul Frantz, "Effect of Location and Procedural Explicitness on User Processing of and Compliance with Product Warnings" (1994). Abstract only. [EV-COMM-2026-F78C](../../evidence/EV-COMM-2026-F78C--precautions-placed-inside-the-directions-were-read-and.md)
[^10]: Linda Baker; Jody L. Wagner, "Evaluating information for truthfulness: The effects of logical subordination" (1987). [EV-COMM-2026-6B27](../../evidence/EV-COMM-2026-6B27--readers-missed-false-facts-in-subordinate-clauses-sentence.md)
[^11]: Quentin W. King-Shepard, Julia Walker, Timothy J. Nokes-Malach, Shana K. Carpenter, Scott H. Fraundorf, "The Effect of Prequestions on Learning: A Multilevel Meta-Analysis" (2025). Abstract only. [EV-COMM-2026-125F](../../evidence/EV-COMM-2026-125F--questions-asked-first-help-readers-learn-the-answers-and.md)
[^12]: David E. Kieras; Susan Bovair, "The Role of a Mental Model in Learning to Operate a Device" (1984). Abstract only. [EV-COMM-2026-5663](../../evidence/EV-COMM-2026-5663--a-how-it-works-model-helped-only-when-it-let-people-infer.md)
[^13]: Echelon Foundry (Aevor project), "Do GMs rule alike on magic? (Aevor Playtest Edition 1 report)" (2026). [EV-COMM-2026-FCAB](../../evidence/EV-COMM-2026-FCAB--four-simulated-game-masters-agreed-once-an-adverb-was.md)
