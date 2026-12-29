---
title: Engineering Original Thought Handbook
status: draft
---

# Engineering Original Thought Handbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Before drafting, write down the one thing your reader would do differently if your point were true. If you cannot, more drafting will not supply it. Go back to the material or decline the piece. This handbook gives a procedure for finding a point, testing it cheaply, and stopping when the test fails.

Methods for having ideas can be taught, but the effect is smaller than their reputation. A 2024 meta-analysis of 169 creativity-training studies found an effect of 0.53 standard deviations, which fell to about 0.3 after correction for publication bias {{A-01}}. In school writing, inquiry and prewriting activities improved finished text by about the same amount, while setting clear goals for the product did more than twice as well {{A-19}}. The rival explanation, that good ideas come mostly from knowing the subject and choosing well, survives. We found no study that settles it. So the procedure puts little weight on generating and more on material and selection.

**Our own test did not support the procedure for AI writers.** We gave two models the same evidence and asked for either the main point or a point found by a compressed version of these steps. Judged alone, the found points did somewhat better, winning 63 percent, short of statistical significance. Judged as finished articles they did no better, winning 44 to 47 percent (EX-COMM-2026-205A). The judges were models and the evidence was supplied in full. Use the procedure when you have to find the material yourself or when a wrong thesis would be costly. Do not expect it to improve an article whose evidence is already on the page.

## What kind of new is it?

"Original" covers four different claims, and each owes different proof.

*Originality of expression* means that the wording or form is fresh. *Originality of observation* means that you noticed something particular and can show it: a count, a log entry, a scene. *Originality of synthesis* means that known facts, put together, support a conclusion none of them supports alone. *Empirical discovery* means that something about the world was unknown and is now shown, which takes a method and a search of earlier work.

Most good articles offer observation or synthesis. Trouble starts when a rephrasing is sold as a discovery. When 13 experts looked for the origins of 50 AI-written research documents, they judged 24% to be paraphrased or substantially borrowed from existing work {{A-24}}. Search before you write "new."

## The procedure

Run these steps in order. An agent can complete them from a set of source files. Every step is `conjecture` as writing advice, even where the study behind it was a good one, because almost none of those studies rated a thesis. The procedure fails when the material is thin: no step makes up for a ledger with three entries.

**1. Collect the material and mark its origin.** Open a ledger and enter each fact with its source. Prefer original records, because a summary has already discarded what did not fit. Close observation is trainable: medical students who took a course in looking at art made about five more accurate observations on a test, while classmates barely changed {{A-26}}. Nobody has shown that this produces better theses.

**2. Hunt for what does not fit.** Ask four questions of the ledger. Which two results disagree? Which result would have surprised the person who designed the study? What did everyone measure, and what did nobody measure? Could the result have come out any other way? Setting two cases side by side and naming their shared relation taught a principle better than studying each alone {{A-06}}.

**3. Write several questions, then choose one.** In one experiment, generating several statements of a problem and then converging gave more creative solutions than generating alone {{A-12}}. Put the chosen question in a sentence that could be answered no.

**4. Produce at least three answers separately.** People who brainstorm together produce fewer and weaker ideas than the same number working apart {{A-03}}. For an agent, generate each candidate from a different part of the ledger, without showing it the others. Changing models helps less than you might expect, because models resemble one another more than people do {{A-27}}. Particular source material is the better route to a particular idea.

**5. Reverse the result.** For each candidate, suppose the evidence had come out the other way and write what you would have concluded. If the conclusion survives, the evidence was not doing any work. Instructions to consider the opposite reduced bias more than instructions to be fair {{A-13}}. A steelman you write yourself is still weaker than a reader who disagrees: real dissenters improved groups' solutions more than assigned devil's advocates did {{A-14}}.

**6. Try to support it before you commit.** Spend a short, fixed period on the hardest claim: look up the source, run the count, search for the idea in print. Untested ideas are easy to overrate. Experts first rated a set of AI research ideas above human ones. After researchers had carried the ideas out, the AI ideas had lost about two points of ten and the human ideas about 0.6, and the lead was gone {{A-23}}.

**7. Score, choose, and record the losers.** Use the rubric below. Keep each rejected candidate with its reason, so the next writer does not revive it.

Then decide how to draft. If the thesis is settled, outline it, on paper or in your head; outlined documents were rated higher in Kellogg's experiments, and rough drafting gave no advantage {{A-15}} (`human-causal` for short documents). If you have material and no thesis, write fast to find one, state its center in a sentence, and start again. In a keystroke study, the activities that went with discovery related to text quality in opposite directions {{A-16}}, a reason to doubt that one draft can do both jobs.

People should also take a break after serious preparation; the average benefit is modest {{A-02}}. No evidence we found gives an agent an equivalent.

## Analogies: near first, and say where they break

On one innovation platform, ideas drawn from nearer sources were more likely to be shortlisted by experts {{A-05}}. Start with a neighboring field and accept an analogy only if you can state its mechanism, its limit and a prediction that could fail.

Here is one that passes. A quality check built from the same checklist as the work it grades resembles an acceptance test written by the programmer who wrote the code. In both, whatever the author forgot is missing twice. The likeness breaks at correction: the programmer eventually sees production fail, while a document may never report back. It transfers only where one source shaped both the work and the check. It predicts that an answer key written by someone who has never seen the checklist will show a smaller advantage for the checklist. If not, discard the analogy.

## Comparing candidate ideas

Expert ratings mislead in a consistent way. Reviewers of research ideas agreed with one another only 56% of the time, where chance is 50%, and their overall scores followed novelty (r = .73) and almost ignored feasibility (r = .10) {{A-22}}. Elsewhere, evaluators marked down the most novel proposals {{A-09}}. Surprise can move a score either way.

The rubric therefore starts with two gates. *Support:* does the ledger hold evidence for the claim at the strength stated? *Prior search:* have you looked for the idea, and do you credit what you found? A candidate that fails either gate gets no score.

| Quality, scored 0 to 2 | 0 | 2 |
|---|---|---|
| Specificity | Could be about any subject | Names the case, condition and limit |
| Nonobviousness to a named audience | They would already say it | It contradicts or completes something they act on |
| Explanatory power | Restates the result | Says why results differ, and could be wrong |
| Usefulness | Nothing changes | A decision changes, and you can name it |

Record surprise in a separate column, unscored, as a reminder to check harder. Davis argued that interesting theories deny something their audience assumes {{A-10}}, which does not make the assumption false. If you cannot name someone who acts on the belief you are attacking, the piece is posturing. The rubric is `house-preference` built on these warnings. Nobody but its author has used it.

## Worked example: three theses from our own results

The material is five small experiments in this repository, each comparing an ordinary response with one guided by Communication Engineering instructions. All ran on one model, with one response per condition. The audience is a manager deciding whether to add writing guidance to a team's AI tools.

| Ledger entry | Kind |
|---|---|
| Experiments 01 to 03: with all facts supplied, both conditions scored 18/18, 23/23 and 12/12. | Third-party record |
| Experiments 04 and 05: with decisions missing from the request, scores were 5 against 10, and 6.5 against 10. | Third-party record |
| I compared the guidance checklist with the eight items on Experiment 04's answer key. Seven appear in it as direct questions, by my reading; the eighth follows from another. | First-person observation |
| Guidance helps when a request leaves decisions out. | Inference |
| Readers of the guided versions would decide better. | Speculation; no reader took part |
| A manager sends "write an update to leadership" with no decision named. | Hypothetical scenario |

**Candidate A: "Writing guidance doubles the quality of an unclear brief."** Rejected at the support gate. Eight of the ten points counted missing items noticed, and the guided response had been given a list that covers nearly all of them. Asking whether the result could have come out otherwise is what exposed this. Experiment 05, at 6.5 against 10, was not a doubling either.

**Candidate B: "Modern models no longer need writing guidance."** Rejected at the support gate, though it was the most quotable. It rests on three ties at full marks. A test on which both sides score the maximum cannot show that guidance is useless, only that the test had no room to show a benefit. Guidance could have lost those tests, but it could not have won them.

**Candidate C: "Fix the request before you tune the writing instructions."** Chosen, after the prior search cut it down. In these tests, guidance made no measured difference when the request held the facts and decisions, and it changed what got noticed when they were missing. But the general point is in print: an earlier study found that underspecified prompts are fragile, and that specifying every requirement does not consistently help {{A-29}}. So the piece must credit that work, and "fix" has to mean settling the open decisions, not lengthening the prompt. I score it 2 for specificity, 1 for nonobviousness, 1 for explanatory power and 2 for usefulness, since the manager spends the next hour on the request instead of the style prompt. It is a synthesis with narrow limits: one model, two incomplete tasks, a key close to the treatment and no readers.

The thesis changes the opening.

> **Before:** Clear communication has never mattered more. As teams adopt AI, our research shows that structured guidance can dramatically improve results.

> **After:** We gave an AI model writing guidance in five tasks. In three, the request already said everything it needed to, and the guidance changed no score. In the other two, the request left open such things as which readers it was for. The guided version noticed every gap we had listed, and the ordinary one missed about half. Look at your requests before you buy a better prompt. Whether readers benefit is untested.

## Questions worth a study

Contradictions are a cheap source of questions, provided you ask what evidence would separate the explanations. A randomized study of 41 students favored freewriting over training in problem solving {{A-17}}. One of 60 second-language writers favored outlining over freewriting {{A-18}}. Either outlining is better, or freewriting helps only when the writer still lacks content. Give everyone the same subject, hand half of them the facts, and cross that with drafting method. If freewriting wins only without the facts, the second explanation stands.

Likewise, distant analogies may be worse, or only harder to map. Give half the participants the finished mapping. If distant sources catch up, the trouble was the mapping.

## When to write nothing

Stop if no candidate passes both gates, if the best one scores 0 on usefulness, or if the piece would say what its audience already says. A second review asks four questions of a finished draft: what does it add, where did that come from, who would act on it, and what would be lost if we did not publish? Four weak answers mean stop, however good the sentences are.

Stopping should be useful to the person who asked. For Candidate A it would read: "I would not write this one. The title promises better briefs, and our scores count items noticed. A test with readers deciding from each brief would tell us. Until then I can offer a 60-word note on what we saw." Do not apply the rule to routine notices. A maintenance announcement owes its reader accuracy, not a thesis.

Writers given AI story ideas produced stories that readers rated as better and that resembled one another more {{A-21}}. Starting from your own ledger is the practical defense.

## The weakest claim here

It is that these seven steps, taken together, improve the finished text. For AI writers with the evidence supplied, our test found no improvement. For people it is open. The parts were studied on puzzles, product ideas and school essays, mostly without rating the idea apart from the prose. To settle it, give 40 writers the same source files, assign half to the procedure and half to equal time spent as they choose, and have blind readers from a named audience rate the thesis and the article separately. If the articles do not differ, keep the ledger and the gates, which prevent errors, and drop the rest.
