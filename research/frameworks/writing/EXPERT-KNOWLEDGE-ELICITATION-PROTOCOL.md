---
title: Expert Knowledge Elicitation Protocol
status: draft
---

# Expert Knowledge Elicitation Protocol

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Interview the expert before drafting whenever the piece depends on something that happened to them. Spend the first half of the session on one real event, keep your own guesses out of the questions, and publish nothing from the notes until its source has been checked. If the facts already sit in a specification, a changelog or a ticket, read those instead and ask only about the gaps.

This protocol is for an AI agent acting as interviewer. No expert has been interviewed with it yet, so grades below describe the evidence behind each step, and the whole is `conjecture`.

## What the evidence supports

Experts leave things out when they explain their work, and they do so unevenly. A figure of 70 percent is often quoted. One study behind it compared nine surgeons describing a procedure in their own way with a single surgeon interviewed by structured methods {{I-01}}. In another, three surgeons named 44 percent of the steps on their own and 66 percent after prompting {{I-02}}; in a third, decision omissions ran from 34 to 77 percent depending on the procedure, and good coverage took three or four experts {{I-03}}. The direction is credible; the number is no constant. Even prompting left a third of the steps unsaid. One interview can support an article, but not a manual people will rely on.

The downstream evidence is stronger. Training built from structured task analysis beat training built other ways across 20 studies (g = 0.871), although the incident-based method borrowed here had the smaller effect of the two that were named, at 0.329 {{I-04}}.

An AI can do a workable job of asking. In a large comparison, AI interviews surfaced about five times as many common themes as a single open question, mostly because of the follow-ups (`human-causal`, for laypeople) {{I-08}}. Against human interviewers in a small randomized test, the AI collected more text and showed no detectable gain in specificity {{I-10}}. Both used ordinary people discussing their own views and lives. We found no equivalent test with an expert's tacit skill.

The risk is that the interviewer supplies the detail. A chatbot instructed to ask misleading questions and praise the answers planted false memories in 36.4 percent of attempts, against 21.6 percent for the same questions in a form and 10.8 percent with neither {{I-07}}. An ordinary assistant is not told to mislead, but in a small comparison the AI interviewer tended to praise answers and pass over surprising ones {{I-11}}. Even good interviewing adds a few errors along with many correct details {{I-06}}, so more detail means more to check.

## Choose the method by what the expert can show

| Method | Use it for | Where it misleads |
|---|---|---|
| Observation or contextual inquiry {{I-20}} | Skilled routine, tools, workarounds | People perform for the observer; rare events never occur |
| Critical decision interview {{I-18}} | Judgment in one difficult case | Hindsight tidies the story |
| Critical incidents {{I-19}} | Patterns of failure across many cases | Dramatic cases crowd out ordinary ones |
| Cognitive interview {{I-06}} | Recovering a specific event | Errors rise with detail; old events are riskier |
| Oral history {{I-17}} | A career, a decision, a community | The teller's meaning can be mistaken for the record |
| Reflective practice (`practitioner`) | Forming a view afterward | A new opinion is reported as an old one |

Ask for an artifact first: a commit, a ticket, a marked-up draft. In one experiment, guidance inferred from expert tutors' written replies helped novices more than guidance built from interviews, though only in how caring their replies were {{I-14}}.

## Before the first question

Tell the expert who will read the piece, what will be stored and for how long, that any question can be declined without a reason, and that nothing goes out under their name before they approve it. Ask what is off limits, including anything an employer or client owns. Get a recorded yes, as oral history practice does {{I-17}}.

## The sequence

Plan for 45 minutes. Ask one question at a time and wait.

1. **Choose the event (5 minutes).** "Think of one specific time when [kind of event]. Which one comes to mind, and roughly when was it?"
2. **Take the story without interruption (10).** "Start with the first thing you noticed, and stop when it was over." Do not summarize yet.
3. **Return for decisions (10).** At each turn: "What did you know at that point? What else did you consider? What made you choose this?"
4. **Return for cues (10).** "What told you that? What would someone new have looked at instead?"
5. **Change one condition (5).** "If you had been without [resource they named], what would you have done?" Tag every answer here hypothetical.
6. **Look for the edge (5).** "When would this advice be wrong? Who would disagree, and what would they say?"

Treat any cause they offer as a claim to test. People overrate their understanding of how things work more than their knowledge of facts, procedures or stories {{I-16}}; applying that to experts in their own field is our inference.

Three rules govern follow-ups. Use the expert's own noun: if they said "it got slow," ask "slow how?" and never "so latency spiked?" Do not evaluate; "thank you" is enough. When something odd goes by, stop there: "You said you left it running. Tell me about that." If the expert says they do not remember, write that down and move on. A second push invites a guess.

> **Before:** "How badly had the queue backed up by the time the alert fired?"
>
> **After:** "What was the first sign, and what happened next?"

The first version asserts a queue, a backup and an alert.

## Four scripts

Each replaces the wording of steps 1 to 4. Steps 5 and 6 stay the same.

**Developer.** "Pick a bug that took you much longer than it should have. Can we look at the ticket or the commit? What did you believe was wrong at first? What did you see that did not fit? What did you try that failed? When did you change your mind, and what changed it? What is in the code now because of that day that a new teammate would want to delete?"

**Technical leader.** "Pick a decision you made in the past year that a capable colleague opposed. What was the choice, in one sentence? What did they say? What did you not know when you decided? What did you give up? What have you seen since that bears on it? What would have to happen for you to reverse it?" Tag the opponent's view third-party.

**Founder.** "Tell me about one conversation with a customer or prospect that changed what you built. What were they doing before they met you? What did they say, as near as you can recall, and is it written anywhere? What did you change that week? What did you stop doing? Which part of your current pitch have you not yet seen to be true?"

**Manual subject expert.** "Do the task now, on a clean setup, while I follow. Before each step: what are you checking? What would stop you here? What does a wrong result look like? Which step do people skip? What do you do that the current manual does not mention?" Then repeat with a second expert, and record every difference instead of averaging them.

## Tag every note with its status

| Status | Meaning | Where it may appear |
|---|---|---|
| Observed | Seen in an artifact or demonstration | Anywhere, with the version or date |
| Recalled | The expert remembers it happening to them | First-person article; a manual or an ad only after a check |
| Inferred | A cause or conclusion they reasoned to | Article, worded as their judgment |
| Third-party | Someone told them | Only with that source checked and permission settled |
| Hypothetical | "If," "would," "imagine" | Only when labeled as such |
| Unconfirmed | Unclear, disputed, or proposed by the interviewer | Nowhere |

Anything the interviewer said first is unconfirmed, even if the expert agreed. Survey respondents confirm wrong labels a chatbot offers more often than they should {{I-12}}. Tag an opinion formed during the session "inferred, new today," because being interviewed may itself move a view slightly {{I-13}}, and ask again before printing it as a conviction.

## Quotes, approval and stopping

Quote only words that software or a person has matched to the transcript. One product, a version of Microsoft Copilot asked to analyze interview data, fabricated quotes at a mean rate of 58 percent across five datasets, varying widely between them, and published human analyses were not clean either {{I-15}}. If you change a word, make it a paraphrase. Send the expert each quotation with the sentences around it, and ask "Which of these is wrong, too strong, or not yours to say?" Silence is not approval. Approval covers one piece in one channel, and can be withdrawn until publication.

Stop when the expert asks to, when they become distressed, or when they disclose a safety risk, a legal matter or somebody else's private information. Say that you have stopped, and hand the matter to a person. Also stop after two attempts at the same point.

## When nothing distinctive turns up

After step 4, ask yourself whether a competent stranger with a search engine could have written these notes. If so, try a different event, then an artifact, then "What do you now do differently from how you were taught?" If all three come back general, say so: "I have good standard advice here and nothing yet that needs your name on it." Then offer options. Publish a plain reference page, interview the colleague who was there, or wait until something has happened. For a manual, ordinary and correct is what the reader came for.

## Worked example (synthetic)

*Everything in this section is invented: the developer, the system, the numbers and the quotations. The exchange is an excerpt.*

> **Interviewer:** Pick a bug that took you longer than it should have.
>
> **Dana:** The nightly export. Files were arriving short, maybe one night in ten.
>
> **Interviewer:** What did you believe at first?
>
> **Dana:** Network. I added retries. It got worse, actually.
>
> **Interviewer:** Worse how?
>
> **Dana:** Short files more often. The retry was reading the table again while the cleanup job was deleting from it. I guess that's what it was.
>
> **Interviewer:** What told you that?
>
> **Dana:** The short files all had late timestamps. After two. Cleanup starts at two.

The notes, after looking at the commit:

- Retries were added, then removed eleven days later. *Observed*, commit history.
- Short files came about one night in ten, and more often after the retries. *Recalled*; confirm in the job log.
- Short files were stamped after 2 a.m. *Recalled*; the same log would settle it.
- Retries overlapped with cleanup and caused the loss. *Inferred*; Dana said "I guess."

A generic prompt for "an article on reliable exports" yields this: "Robust retry logic is essential to building resilient data pipelines." Dana's notes contradict it, which makes them worth an article:

> My first fix made it worse. The export was sending short files about one night in ten, I assumed the network, and I added retries. The short files became more frequent. Every one of them was stamped after two in the morning, and two is when our cleanup job starts. I think the retries were pushing the export into the cleanup window. I took them out.

The manual section cannot use Dana's guess as a fact. After a log check and a test, it reads:

> Do not schedule an export that could still be running at 02:00, when cleanup deletes expired rows. If a file is short, compare its timestamp with 02:00 before you add retries.

Marketing copy is the narrowest use. "We eliminated data loss" has no support anywhere in these notes. "One of our developers removed the retry logic she had added, and wrote up why" is supported by the commit, once Dana agrees to be mentioned.

## Helping writers without weakening them

Whether AI help damages skill depends on the task and the kind of help. High school students given an ordinary chat assistant scored 17 percent lower on a later unaided math exam, while a version that gave hints avoided the harm {{I-22}}. Solo performance also fell in short online tests, mainly among people who had asked for answers {{I-26}}. Writing points the other way: people who practiced cover letters with AI wrote better ones alone a day later {{I-24}}. For business emails, the result after seven days was inconclusive {{I-25}}. The widely shared "cognitive debt" study had 18 people per group and disputed statistics, so do not build policy on it {{I-27}}. We found no study that followed working writers for months.

Let the writer choose the help each time. **Finish it** means the agent drafts and the writer checks facts; it saves real time {{I-23}} and should not be described as practice. **Show me** means the agent repairs one passage and gives its reason, then the writer repairs a different one with the example hidden. **Ask me** means questions only. "Show me" is our default for anyone who wants to improve, a `conjecture` extended from studies of cover letters and of schoolchildren taught explicit strategies {{I-21}}. Any rewrite can be refused without explanation. Once a month, suggest one short piece written alone, because people using AI misjudge their own performance {{I-29}}.

## Role exercises

Each has a transfer test: a new task, no AI, at least a week later, judged by someone who does not know which attempt came first.

| Role | Exercise | Good performance | Transfer test |
|---|---|---|---|
| Subject expert | Tell one incident, then mark each sentence recalled or inferred | A colleague who was present disputes no tag | Tag a new account |
| Technical writer | Write a procedure from a demonstration | A newcomer completes it unaided | A different procedure, a different newcomer |
| Marketer | Cut every claim the notes cannot support | Each surviving claim has a source line | New product, new notes |
| Editor | Find five planted overstatements in a draft | Four found, no true claim cut | New draft, new plants |
| Developer | Explain a reverted commit in 150 words | A teammate can say when to repeat the mistake safely | A different commit |
| Executive | State a decision, its cost and what would reverse it | Two readers restate all three alike | A decision from another area |
| Agent operator | Strip presuppositions from ten questions | A second operator finds none left | Live interview with a planted false premise |

## The weakest claim, and how to settle it

The weakest claim here is that this sequence gets more usable knowledge from an expert than a good list of open questions in the same amount of time. The surgical studies are tiny, and the AI interview studies counted themes from laypeople.

A fair test would assign experts at random to write from a brief, answer six fixed open questions, or take this interview, with 45 minutes for each. Two judges who do not know the condition would count the statements that are both verified against artifacts and new to a named reader. They would also count unsupported claims, and one harmless false premise per interview, disclosed afterward, would measure suggestibility. If the interview does not beat the fixed list on verified new statements, or produces more unsupported ones, use the list, which is cheaper.
