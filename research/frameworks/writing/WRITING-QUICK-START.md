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
| **Concrete detail** | Helps belief, so it must be true {{D-12}} | Helps when it is part of the task | An example settles a rule | One number beats three | Recalled better {{C-19}}, unless irrelevant {{C-20}} |
| **Contrast** | Useful against a real alternative | Use for "this, not that" at a known error | Separates two easily confused rules | Overused; needs two real facts | Works when both halves happened |
| **Story** | A case study owes a source | Usually in the way {{E-10}} | Keep it apart from the rule {{E-27}} | One incident, owned by the author | Remembered better {{G-03}}, and it did not explain better {{G-02}} |
| **Stating a limit** | Builds a checkable claim; may cost some sales {{D-31}} | At the step {{E-16}} | Beside the rule | Beside the claim, in the same sentence if there is only one | Beside the claim, in its own main clause; clause rank mattered for spotting errors {{C-08}} |
| **A question** | Rarely | "What should I see?" | No | Only if you will use the answers | When the text answers it {{G-08}} |
| **Technical detail** | After the claim, for those who check | Only if it predicts a step {{E-04}} | Sizes instead of adverbs {{E-29}} | One mechanism | As much as the argument needs |

Transfers that failed or are unproven: call-to-action wording studied in shops does not tell you about a consulting page; emotional wording that spreads news says nothing good about technical posts; caveat placement has not been tested on readers in any of these genres.
