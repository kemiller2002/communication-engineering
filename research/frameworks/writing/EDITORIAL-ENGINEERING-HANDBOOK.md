---
title: Editorial Engineering Handbook
status: draft
---

# Editorial Engineering Handbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Most advice about editing concerns how to do more of it. The evidence we found points somewhere less comfortable: editing helps modestly on average, helps weak drafts most, and can damage a sound one, especially when the editor is a language model that was asked only to tidy up. The decisions that matter most are therefore whether to edit, what the edit may not touch, and when to stop.

Each recommendation carries a maturity grade, from `human-causal` (tested on real readers) down to `conjecture`. Very little here earns the top one.

## Decide whether the piece should exist

The cheapest edit is the article nobody commissioned. Before drafting, answer one question in writing: who will do something differently after reading this, and what? "Raise awareness" is no answer. "A support lead will stop sending the old setup guide" is.

An answer leads to one of six decisions. **Commission** when the reader, the action and the sources are all in hand. **Research further** when the reader is clear but a claim the piece depends on is not. **Combine** when an existing page already serves the same reader, because two half-answers cost more to maintain than one. **Defer** when a dated event will change the facts. **Redirect** when prose is the wrong form. **Decline** when no reader's action changes, and leave a note saying what would reopen the question.

Our own findings supply the test case. Two trials in this repository found that a short set of preflight questions surfaced all the missing inputs in an underspecified writing request, scoring 10 of 10 against 5 and 6.5 for ordinary drafting. But both trials used the same model, a replication on another was confounded, and no reader was tested. The right decision is to publish the method in the repository and decline the announcement. The finding that a style edit can alter claims is different: it has a clear reader and an immediate action, so commission it with its limits attached.

Medium belongs in the same decision. When readers compare options on the same attributes, ask for a table: in a registered trial with 2,305 adults, a small table of harms and benefits was understood better than the same facts in prose.[^1] That is `human-causal` for medical facts and only `practitioner` for a software comparison. Pictures and diagrams also help comprehension on average,[^2] but every one needs a text equivalent that carries the same information. Choose prose when the relation between ideas is the content, a demonstration when the reader must see a sequence happen, and a conversation when the reply will change what you say next.

The rubric is a `house-preference`; we found no study of commissioning decisions. It fails when publication is owed regardless of appetite: corrections, safety notices and negative results get published even if nobody asked.

Apply the same question to what is already published. Once or twice a year, list pages that overlap, have expired or have no owner. Propose to merge, update or retire each one, and let the owner decide. An agent may recommend retirement but never deletes or republishes on its own authority.

## Write the protected list before touching a sentence

The strongest finding here is a warning. Researchers asked three production models to revise essays that students had written in 2021. Even when the instruction was to make minimal edits, pronouns fell by 31 to 56 percent and adjectives rose by 40 to 87 percent, where human revisers moved each part of speech by less than 5 percent.[^3] Grammar-only requests also shifted meaning. In a small case comparison, a general model made about three times as many corrections as a human editor, and only 61 percent were improvements.[^4] A vague request for minimal edits did not limit scope in those studies. A specific one did in ours. Told to change only errors or obstacles and otherwise return the text, two models kept 99.7 percent of the wording, while three rounds of ordinary polishing replaced 27 to 32 percent of the three-word sequences (EX-COMM-2026-8EF7). So give the narrow instruction first, when the draft has an author.

When a model wrote the draft, do the opposite. We gave the same 48 drafts to two editors. One followed our careful guide and kept 95 percent of the three-word sequences. The other was told only "Improve the draft below" and kept 63 percent. Model judges preferred the plain edit 64 percent to 36, with about the same number of fact problems (EX-COMM-2026-1C52). Restraint protects a voice. It has little to offer where there is none.

That test measured wording and not meaning. For text that makes claims, also keep a list, made before the edit, of what may not change: numbers, named scope, conditions, negations, hedges, attributions, and anything the author says is unknown. Here is a passage about the trials above.

> **Before.** In two same-model trials, the preflight condition found every missing input we had listed in advance, scoring 10 out of 10 both times; ordinary drafting scored 5 and 6.5. We have not tested whether readers understood the resulting notices any better, and our attempt to repeat the result on a second model was confounded. Use the preflight when a request leaves the audience or the action unstated. Skip it when the request is already complete.

> **After an edit for polish.** Across two trials, the preflight condition consistently identified every missing input, nearly doubling the performance of ordinary drafting. While reader comprehension remains an area for further study, the approach offers a robust way to strengthen incomplete requests. Apply the preflight whenever a request could benefit from greater clarity.

The second version is smoother and shorter, and it misleads in five places. "Same-model" has gone, and with it the main limit on the result. "Nearly doubling" hides the fact that one comparison was a smaller gain. "We have not tested" has become research apparently under way. The confounded replication has vanished. A rule with an exit, skip it when complete, has become a rule that covers everything.

We planted those faults, then ran a small word-matching script over both versions. It flagged the lost numbers, the missing "same-model," the lost "not" and "skip," and the arrival of "consistently," "nearly" and "robust." It could not see that "area for further study" misstates the position or that a confounded replication had disappeared. A light edit that changed only connections between clauses triggered no flags. One constructed example proves nothing about rates, but it shows the division of labor: a script finds missing tokens cheaply, and a person must judge the implication.

Run the audit in that order. Compare the edited text with the original, never with the previous model output, because losses accumulate across passes. After twelve rounds of machine translation and back, 57 percent of source facts were still supported and hedges had declined in most runs.[^5] Sort every surviving difference into five bins: claim added, claim deleted, claim changed, qualification lost, and wording only. The first four go to the author. The audit is a `conjecture`. The danger it addresses is largely `model-judged`, since the studies measured text and did not ask authors whether their meaning had moved. Skip it when the text makes no claims.

When a fact is corrected at its source, use the same ledger to find every page, post or manual that repeats it. Each one gets a review request. None is silently rewritten.

## Put the passes in order, then expect to break it

Twenty experienced writers in Nancy Sommers's case study described looking first for the shape of the argument, next at the reader, and only later at wording, while twenty students mostly exchanged one word for another.[^6] That observation does not prove the expert order causes better texts. The logic is economic: polish applied to a paragraph you later cut is wasted, and it makes the paragraph harder to cut.

We use five passes. The *developmental* pass asks whether the idea deserves the reader's time and whether the evidence carries it. The *structural* pass orders the argument and removes what does no work. The *line* pass repairs sentences a reader would stumble on. *Verification* checks claims, quotations and links against their sources. The *proof* pass catches the remaining errors, and access checks such as headings, link text and image alternatives travel with it. Verification follows the line pass because that is where claims drift. If it exposes a hole in the argument, go back; experienced writers do.

Two details have direct evidence. Tell the structural editor in so many words that removal is allowed. People asked to improve things tend to propose additions, and in a preregistered replication a one-line reminder raised the odds of at least one proposed removal.[^7] Those studies concern ideas, not paragraphs, so the grade is `conjecture`. Then do the proof pass aloud. In two experiments, reading aloud caught more typos, grammar slips and wrong words than silent reading did.[^8] That is `human-causal` for finding errors in short texts. The claim that it exposes bad rhythm or a false tone remains `practitioner`. Someone who cannot comfortably read aloud can use text-to-speech or a listener, though we found no test of whether either is equivalent.

Give verification real time. A Cochrane review of biomedical papers reported a median quotation error rate of 20 percent.[^9]

## Spend expertise, not ceremony

Buy a missing competence before you add a step. Pooled trials found that a statistical reviewer improved final manuscripts, while a checklist did not.[^10] This handbook contains checklists in disguise, so the finding counts against it too.

Roles follow from who can be wrong about what. The subject expert owns whether it is true. The author owns what is meant, and has the last word on voice. The editor owns whether the reader can use it, and may query a claim but not rewrite it. A legal or compliance reviewer owns exposure and joins only when there is some. An approver owns the decision to publish. One person may hold several roles on a small piece, but the model that wrote a claim should not be the one that checks it. Asked to review their own reasoning without outside information, models scored worse, not better.[^11] The test was mathematics and question answering, so for prose the grade is `conjecture`.

Give models the work where their marks help. In one study, telling a model exactly where professional writers saw a paragraph fail made its rewrite no better, so the rewriting looks like the weak link.[^12] Ask for a capped list of quoted problems, then write the repairs yourself. This suits a person's own draft. If the draft came from a model, that study also found model edits better than none.

| Task | Who decides | When to skip |
| --- | --- | --- |
| Spelling, links, list format | Script or model, spot-checked | Never for published work |
| Sentence repair | Editor, author may refuse | Text is a draft for discussion |
| Order and cuts | Editor proposes, author agrees | Format is fixed by law or contract |
| Truth of claims | Subject expert, from the source | No claims are made |
| Thesis, stance, admissions | Author only | Never delegated |

## Stop early, and know what stopping looks like

An editor's appetite is not a measurement. In one study, models refining their own output believed it was improving while an outside measure stood still.[^13] Human editing has its own version: review and editing at a leading medical journal moved the main text's readability from 17.16 to 16.85 on the fog index, statistically clear and practically invisible, while the papers grew longer.[^14]

Our rule is this. Every round must name the defect it exists to fix. Two rounds per defect are allowed. A third needs new information: a source, a reader's misunderstanding, or the author's objection. Stop when the last round changed no reader's likely action and fixed no error. Then compare the final version with the first and restore anything that was better before. The cap of two is a `house-preference`, chosen because early rounds tend to do most of the work.[^15] It is wrong whenever the facts change.

Some texts should barely be edited at all. A sound draft has little to gain: at the same journal, manuscripts in the weaker half improved two to three times as much as those in the stronger half.[^16] Leave alone testimony, a personal apology, regional usage that is correct where it is spoken, and a message valued because it came quickly from a person.

The guard against overediting is a burden of proof. A change needs a reason that names a reader and a problem. "Smoother," "more professional" and "tighter" are not reasons. Consider two sentences from a hypothetical report: "The checklist was perfect. Nobody could find it." A polisher would offer "Although comprehensive, the checklist suffered from limited discoverability." The first tells a manager what to fix. When a sentence's only fault is that it differs from its neighbors, keep it and ask a second reader, because one expert's verdict is weak evidence. Reviewers of the same scientific manuscript agreed at a mean kappa of .17.[^17] They were judging merit rather than sentences, so the lesson is by analogy.

## What we are least sure of

The weakest claim here is that the protected list and audit catch damaging edits better than an attentive person reading two versions side by side. We rely on it, and the trial evidence on checklists runs against it. The test is simple. Plant eight known claim changes in each of ten passages, give half of a group of editors the ledger and half only the two versions, and allow equal time. If the ledger group catches no more, keep the script and drop the ceremony. One further caution: a language model drafted this handbook, and a model from the same family was among those tested in the study it leans on most.[^3] Have a person check its account of models against the source.

## Sources

[^1]: Cameron Brick; Michelle McDowell; Alexandra L. J. Freeman, "Risk communication in tables versus text: a registered report randomized trial on 'fact boxes'" (2020). Abstract only. [EV-COMM-2026-F779](../../evidence/EV-COMM-2026-F779--a-small-table-beat-the-same-facts-in-prose.md)
[^2]: Daibao Guo; Shuai Zhang; Katherine Landau Wright; Erin Margaret McTigue, "Do You Get the Picture? A Meta-Analysis of the Effect of Graphics on Reading Comprehension" (2020). Abstract only. [EV-COMM-2026-261E](../../evidence/EV-COMM-2026-261E--pictures-and-diagrams-help-comprehension-on-average-though.md)
[^3]: Marwa Abdulhai; Isadora White; Yanming Wan; Ibrahim Qureshi; Joel Z. Leibo; Max Kleiman-Weiner; Natasha Jaques, "How LLMs Distort Our Written Language" (2026). [EV-COMM-2026-D576](../../evidence/EV-COMM-2026-D576--models-asked-only-to-fix-grammar-still-changed-meaning.md)
[^4]: Ella T. August; Rachel Gray; Zaria Griffin; Matilda Klein; and others, "Does ChatGPT enhance equity for global health publications? Copyediting by ChatGPT compared to Grammarly and a human editor" (2026). Abstract only. [EV-COMM-2026-E3B3](../../evidence/EV-COMM-2026-E3B3--a-general-model-made-three-times-as-many-corrections-as-a.md)
[^5]: Quang Minh Nguyen; Maida Aizaz; Braahmi Padmakumar, "The Broken Telephone Changes Tone: Examining Nuanced Linguistic Cues in LLM Chains-of-Translation" (2026). [EV-COMM-2026-5BA6](../../evidence/EV-COMM-2026-5BA6--repeated-model-passes-shed-facts-and-hedges.md)
[^6]: Nancy Sommers, "Revision Strategies of Student Writers and Experienced Adult Writers" (1980). [EV-COMM-2026-055C](../../evidence/EV-COMM-2026-055C--experienced-writers-revise-for-argument-first-students-swap.md)
[^7]: Adrien Alejandro Fillon; Fabien Girandola; Nathalie Bonnardel; Lionel Souchet, "The Overlooking of Subtractive Changes: Replication and Extension to Stronger Cues and Social Norms" (2025). Abstract only. [EV-COMM-2026-BCB6](../../evidence/EV-COMM-2026-BCB6--the-overlooking-of-removals-replicated-and-a-cue-helps.md)
[^8]: Cassandra Cushing; Glen E. Bodner, "Reading aloud improves proofreading (but using Sans Forgetica font does not)" (2022). Abstract only. [EV-COMM-2026-B354](../../evidence/EV-COMM-2026-B354--proofreading-aloud-caught-more-errors-than-reading-silently.md)
[^9]: Elizabeth Wager; Philippa Middleton, "Technical editing of research reports in biomedical journals" (2008). Abstract only. [EV-COMM-2026-F619](../../evidence/EV-COMM-2026-F619--editing-improves-research-papers-modestly-on-thin.md)
[^10]: Rachel Bruce; Anthony Chauvin; Ludovic Trinquart; Philippe Ravaud; Isabelle Boutron, "Impact of interventions to improve the quality of peer review of biomedical journals: a systematic review and meta-analysis" (2016). Abstract only. [EV-COMM-2026-9021](../../evidence/EV-COMM-2026-9021--a-specialist-reviewer-improved-papers-checklists-and.md)
[^11]: Jie Huang; Xinyun Chen; Swaroop Mishra; Huaixiu Steven Zheng; Adams Wei Yu; Xinying Song; Denny Zhou, "Large Language Models Cannot Self-Correct Reasoning Yet" (2024). [EV-COMM-2026-1D1F](../../evidence/EV-COMM-2026-1D1F--without-outside-information-model-self-correction-made.md)
[^12]: Tuhin Chakrabarty; Philippe Laban; Chien-Sheng Wu, "Can AI writing be salvaged? Mitigating Idiosyncrasies and Improving Human-AI Alignment in the Writing Process through Edits" (2025). [EV-COMM-2026-B7A2](../../evidence/EV-COMM-2026-B7A2--professional-edits-beat-model-edits-and-finding-the-flaw.md)
[^13]: Wenda Xu; Guanglei Zhu; Xuandong Zhao; Liangming Pan; Lei Li; William Yang Wang, "Pride and Prejudice: LLM Amplifies Self-Bias in Self-Refinement" (2024). [EV-COMM-2026-3E36](../../evidence/EV-COMM-2026-3E36--self-refinement-can-raise-the-model-s-own-score-while.md)
[^14]: J. C. Q. Roberts; R. H. Fletcher; S. W. Fletcher, "Effects of Peer Review and Editing on the Readability of Articles Published in Annals of Internal Medicine" (1994). Abstract only. [EV-COMM-2026-31FF](../../evidence/EV-COMM-2026-31FF--readability-gains-from-the-same-editorial-process-were-tiny.md)
[^15]: Aman Madaan and 15 co-authors, "Self-Refine: Iterative Refinement with Self-Feedback" (2023). [EV-COMM-2026-EC8B](../../evidence/EV-COMM-2026-EC8B--self-critique-loops-help-most-in-the-first-rounds-on-tasks.md)
[^16]: Steven N. Goodman; Jesse Berlin; Suzanne W. Fletcher; Robert H. Fletcher, "Manuscript Quality before and after Peer Review and Editing at Annals of Internal Medicine" (1994). Abstract only. [EV-COMM-2026-4390](../../evidence/EV-COMM-2026-4390--peer-review-plus-editing-improved-manuscript-quality-mostly.md)
[^17]: Lutz Bornmann; Ruediger Mutz; Hans-Dieter Daniel, "A Reliability-Generalization Study of Journal Peer Reviews: A Multilevel Meta-Analysis of Inter-Rater Reliability and Its Determinants" (2010). Abstract only. [EV-COMM-2026-E474](../../evidence/EV-COMM-2026-E474--expert-reviewers-agree-with-each-other-only-weakly.md)
