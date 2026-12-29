---
title: Editorial Engineering Handbook
status: draft
---

# Editorial Engineering Handbook

Most advice about editing concerns how to do more of it. The evidence we found points somewhere less comfortable: editing helps modestly on average, helps weak drafts most, and can damage a sound one, especially when the editor is a language model that was asked only to tidy up. The decisions that matter most are therefore whether to edit, what the edit may not touch, and when to stop.

Each recommendation carries a grade. `human-causal` means randomized evidence on readers. `practitioner`, `house-preference` and `conjecture` mean what they say. Very little here earns the first grade.

## Decide whether the piece should exist

The cheapest edit is the article nobody commissioned. Before drafting, answer one question in writing: who will do something differently after reading this, and what? "Raise awareness" does not answer it. "A support lead will stop sending the old setup guide" does.

An answer leads to one of six decisions. **Commission** when the reader, the action and the sources are all in hand. **Research further** when the reader is clear but a claim the piece depends on is not. **Combine** when an existing page already serves the same reader, because two half-answers cost more to maintain than one. **Defer** when a dated event will change the facts. **Redirect** when prose is the wrong form. **Decline** when no reader's action changes, and leave a note saying what would reopen the question.

Our own findings supply the test case. Two trials in this repository found that a short set of preflight questions surfaced all the missing inputs in an underspecified writing request, scoring 10 of 10 against 5 and 6.5 for ordinary drafting. It is a tempting announcement. But both trials used the same model, a replication on another was confounded, and no reader was tested. The right decision is to publish the method in the repository and decline the announcement. The finding that a style edit can alter claims is different: it has a clear reader and an immediate action, so commission it with its limits attached.

Medium belongs in the same decision. When readers compare the same attributes across several options, ask for a table: in a registered trial with 2,305 adults, a small table of harms and benefits was understood better than the same facts in prose {{H-33}}. That is `human-causal` for medical facts and only `practitioner` for a software comparison. Pictures and diagrams also help comprehension on average {{H-34}}, but every one needs a text equivalent that carries the same information. Choose prose when the relation between ideas is the content, as in an argument, an explanation of cause, or a judgment. Choose a demonstration when the reader must see a sequence happen, and a conversation when the reply will change what you say next.

The rubric is a `house-preference`. We found no study of commissioning decisions. It fails when publication is owed regardless of appetite: corrections, safety notices and negative results get published even if nobody asked.

Apply the same question to what is already published. Once or twice a year, list pages that answer the same question, pages whose facts have expired, and pages nobody owns. Propose to merge, update or retire each one, and let the owner decide. An agent may recommend retirement but never deletes or republishes on its own authority.

## Write the protected list before touching a sentence

The strongest finding in this research is a warning. Researchers took essays that students had written in 2021 and asked three production models to revise them. Even when the instruction was to make minimal edits, pronouns fell by 31 to 56 percent and adjectives rose by 40 to 87 percent, where human revisers moved each part of speech by less than 5 percent {{H-12}}. The authors report that grammar-only requests also shifted meaning. A small case comparison points the same way: a general model made about three times as many corrections as a human editor, and 61 percent of them were improvements {{H-24}}. So an instruction to be careful does not limit scope. Something outside the instruction has to.

That something is a list, made before the edit, of what may not change: numbers, named scope, conditions, negations, hedges, attributions, and anything the author says is unknown. Here is a passage about the trials above.

> **Before.** In two same-model trials, the preflight condition found every missing input we had listed in advance, scoring 10 out of 10 both times; ordinary drafting scored 5 and 6.5. We have not tested whether readers understood the resulting notices any better, and our attempt to repeat the result on a second model was confounded. Use the preflight when a request leaves the audience or the action unstated. Skip it when the request is already complete.

> **After an edit for polish.** Across two trials, the preflight condition consistently identified every missing input, nearly doubling the performance of ordinary drafting. While reader comprehension remains an area for further study, the approach offers a robust way to strengthen incomplete requests. Apply the preflight whenever a request could benefit from greater clarity.

The second version is smoother and shorter, and it misleads in five places. "Same-model" has gone, and with it the main limit on the result. "Nearly doubling" hides the fact that one comparison was a smaller gain. "We have not tested" has become research apparently under way. The failed replication has vanished. A rule with an exit, skip it when complete, has become a rule that covers everything.

We wrote that edit to contain those faults, then ran a small word-matching script over both versions. It flagged the lost numbers, the missing "same-model," the lost "not" and "skip," and the arrival of "consistently," "nearly" and "robust." It could not see that "area for further study" misstates the position, or say that a failed replication had disappeared. A light edit that changed only connections between clauses triggered no flags. One constructed example proves nothing about rates. It does show the division of labor: a script can find missing tokens cheaply, and a person must judge the implication.

So run the audit in that order. Compare the edited text with the original, never with the previous model output, because losses accumulate across passes. After twelve rounds of machine translation and back, 57 percent of source facts were still supported and hedges had declined in most runs {{H-23}}. Sort every surviving difference into five bins: claim added, claim deleted, claim changed, qualification lost, and wording only. The first four go to the author. The audit is a `conjecture` as a method; the danger it addresses is `model-judged` in large part, since the studies measured text and did not ask authors whether their meaning had moved. Skip it when the text makes no claims.

When a fact is corrected at its source, use the same ledger to find every page, post or manual that repeats it. Each one gets a review request. None is silently rewritten.

## Put the passes in order, then expect to break it

Twenty experienced writers in Nancy Sommers's case study described looking first for the shape of the argument, next at the reader, and only later at wording, while twenty students mostly exchanged one word for another {{H-07}}. That observation does not prove the expert order causes better texts. The logic is economic: polish applied to a paragraph you later cut is wasted, and it makes the paragraph harder to cut.

We use five passes. The *developmental* pass asks whether the idea deserves the reader's time and whether the evidence carries it. The *structural* pass orders the argument and removes what does no work. The *line* pass repairs sentences a reader would stumble on. *Verification* checks claims, quotations and links against their sources. The *proof* pass catches the remaining errors, and access checks such as headings, link text and image alternatives travel with it. Verification sits after the line pass because the line pass is where claims drift. If verification or proof exposes a hole in the argument, go back; experienced writers do.

Two details have direct evidence. Tell the structural editor in so many words that removal is allowed. People asked to improve things tend to propose additions, and in a preregistered replication a one-line reminder raised the odds of at least one proposed removal {{H-27}}. The studies concern ideas, not paragraphs, so the grade here is `conjecture`. And do the proof pass aloud. In two experiments, reading aloud caught more typos and more grammar and word-choice errors than silent reading, although the participants did not expect it to {{H-09}}. That is `human-causal` for finding errors in short texts. The more common claim, that reading aloud exposes bad rhythm or a false tone, remains `practitioner`. Someone who cannot comfortably read aloud can use text-to-speech or a listener, though we found no test of whether either is equivalent.

Verification deserves more time than it usually gets. A Cochrane review of biomedical papers reported a median quotation error rate of 20 percent {{H-01}}.

## Spend expertise, not ceremony

Buy a missing competence before you add a step. Pooled trials found that a statistical reviewer improved final manuscripts, while a checklist did not {{H-05}}. This handbook contains checklists in disguise, so the finding counts against it too.

Roles follow from who can be wrong about what. The subject expert owns whether it is true. The author owns what is meant, and has the last word on voice. The editor owns whether the reader can use it, and may query a claim but not rewrite it. A legal or compliance reviewer owns exposure and joins only when there is some. An approver owns the decision to publish. One person may hold several roles on a small piece, but the role that checks facts should not belong to the model that wrote them. Asked to review their own reasoning without outside information, models scored worse, not better {{H-21}}. The test was mathematics and question answering, so for prose the grade is `conjecture`.

Give models the work where their marks help. In one study, telling a model exactly where professional writers saw a paragraph fail made its rewrite no better, so the rewriting looks like the weak link {{H-11}}. Ask for a capped list of quoted problems, then write the repairs yourself. This suits a person's own draft. If the draft came from a model, that study also found model edits better than none.

| Task | Who decides | When to skip |
| --- | --- | --- |
| Spelling, links, list format | Script or model, spot-checked | Never for published work |
| Sentence repair | Editor, author may refuse | Text is a draft for discussion |
| Order and cuts | Editor proposes, author agrees | Format is fixed by law or contract |
| Truth of claims | Subject expert, from the source | No claims are made |
| Thesis, stance, admissions | Author only | Never delegated |

## Stop early, and know what stopping looks like

An editor's appetite is not a measurement. In one study, models refining their own output believed it was improving while an outside measure stood still {{H-22}}. Human editing has its own version: review and editing at a leading medical journal moved the main text's readability from 17.16 to 16.85 on the fog index, a change that was statistically clear and practically invisible, while the papers grew longer {{H-03}}.

Our rule is this. Every round must name the defect it exists to fix. Two rounds per defect are allowed. A third needs new information: a source, a reader's misunderstanding, or the author's objection. Stop when the last round changed no reader's likely action and fixed no error. Then compare the final version with the first and restore anything that was better before. The cap of two is a `house-preference`, chosen because early rounds tend to do most of the work {{H-20}}. It is wrong whenever the facts change.

Some texts should barely be edited at all. A sound draft has little to gain: at the same journal, manuscripts in the weaker half improved two to three times as much as those in the stronger half {{H-02}}. Leave alone a personal statement, an apology, testimony, regional usage that is correct where it is spoken, and a message whose value is that it came quickly from a person.

The guard against overediting is a burden of proof. A change needs a reason that names a reader and a problem. "Smoother," "more professional" and "tighter" are not reasons. Consider two sentences from a hypothetical report: "The checklist was perfect. Nobody could find it." An editor may be tempted by "Although comprehensive, the checklist suffered from limited discoverability." The first is abrupt, slightly funny, and tells a manager what to fix. When a sentence's only fault is that it differs from its neighbors, keep it and ask a second reader, because one expert's verdict is weak evidence. Reviewers of the same scientific manuscript agreed at a mean kappa of .17 {{H-06}}. They were judging merit rather than sentences, so the lesson is by analogy.

## What we are least sure of

The weakest claim here is that the protected list and audit catch damaging edits better than an attentive person reading two versions side by side. It is plausible, we rely on it, and the trial evidence on checklists runs against it. The test is simple. Plant eight known claim changes in each of ten passages, give half of a group of editors the ledger and half only the two versions, and allow equal time. If the ledger group catches no more, keep the script and drop the ceremony. One further caution: a language model drafted this handbook, and a model from the same family was among those tested in the study it leans on most {{H-12}}. Have a person check its account of models against the source.
