---
title: Adversarial review of the writing campaign, part 2 (coverage and conclusions)
status: draft
---

# Adversarial review of the writing campaign, part 2 (coverage and conclusions)

## Verdict

The campaign claims more than it delivered, mainly in its status labels. Of 51 labels marked `researched`, 24 miss a named part of their own acceptance condition, and for most of them the disposition's own `gap` field says so. Of the `specified` labels, 20 lack part of the design itself. Several dispositions err the other way: they still say that work is missing after it was done.

The experiment numbers are sound. I recomputed the win rates, sign-flip tests and Holm corrections for the seven-way comparison from the raw judgments, and the Holm corrections for idea against style from its summary. All matched. The weak point is one verdict. "A supplied point and voice hurt" does not survive a reading of the flags it rests on. A second fault matters in practice: the instruction file offers a headline rule that is not the rule that was tested.

The samples contain no invented Aevor mechanic. They do contain an unsupported sales claim, an invented hope, a disclosure left out of an article that is about that very test, and a quick start that omits a completion condition.

This reviewer is a language model from the same family as the authors. I read every `researched` and `specified` entry against its acceptance text and checked artifacts selectively, so an unlisted label has not been certified. Experiment EX-COMM-2026-1C52 was still running and is not judged.

## 1. Status changes

### Marked `researched`, should be lower

| Label | Right status | Missing piece |
|---|---|---|
| WE-005 | partially-investigated | The backlog has no owner or uncertainty column, items 5 to 16 name no rival explanation, and no question maps to a work item ID |
| WE-007 | partially-investigated | Evidence records have no licensing field, and 43 of 359 titles were not matched automatically |
| WE-009 | partially-investigated | Evidence labels are not in every handbook: the evaluation framework and integration roadmap label none of their own recommendations |
| WE-011 | specified | Separate measures are named, but none was built or tried |
| WE-029 | partially-investigated | Analogy was not compared with literal explanation; strong verbs and abstraction ladders were not studied |
| WE-039 | partially-investigated | Four techniques only, with no exercises beyond "rank them" and no evaluation instructions per technique |
| WE-044 | partially-investigated | No headline variants were evaluated for accuracy, recall or expectation fulfillment |
| WE-046 | partially-investigated | Risk reversal was not researched |
| WE-053 | partially-investigated | No successful campaign was analyzed, so there is no comparison |
| WE-111 | partially-investigated | The author-supplied voice condition used notes written by an AI, not by an author |
| WE-114 | partially-investigated | Only facts and limits were checked; human authority, accessibility and harmful persuasion had no guardrail check |
| WE-136 | partially-investigated | Clarity, Fides/Arca and the business repository are named in the requirement and have no verified owner or boundary |
| WE-145 | partially-investigated | The five "what the fields contribute" claims in the package cite no record |
| WE-146 | partially-investigated | There are no editing exercises |
| WE-148 | partially-investigated | Accessible navigation is absent from both playbooks |
| WE-153 | partially-investigated | There is no manual, only an unexecuted quick start, and no sample has a claim-by-claim ledger |
| WE-175 | partially-investigated | The comprehension and confidence tasks were not run |
| WE-215 | partially-investigated | There are no comprehension tests with intended readers |
| WE-247 | partially-investigated | The options matrix has no channel or differentiation column |
| WE-258 | partially-investigated | There is no Localization and Accessibility handbook and no Continuous Learning handbook, only sections in other books |
| WE-261 | partially-investigated | Reflective practice has no source, and the matrix does not cover interviewer bias by method |
| WE-287 | partially-investigated | The longitudinal validation design is an outline |
| WE-297 | partially-investigated | There is no human or editor-assisted arm, and rework was not measured |
| WE-157 | partially-investigated | The cited package reports no validate, build or verify result; cite the output |

### Marked `specified`, should be `partially-investigated`

`specified` means that the design exists and is untried. In these cases part of the design does not exist.

| Label | Missing piece |
|---|---|
| WE-036 | Two dispositions disagree; the acceptance condition is an isolated comparison of passes, and none was run |
| WE-065 | No review tests for ambiguous obligations or conflicts |
| WE-086 | Newsletter, article and site versions were not written |
| WE-095 | Only 2 of 11 dimensions have examples, and ranges are not set |
| WE-102 | No source-of-truth record design |
| WE-103 | The eight checklists were not written; accessibility gets one sentence |
| WE-104 | The schema has no review trigger or exclusions field |
| WE-115 | No anchor examples or rater instruction for the dimensions |
| WE-135 | Interfaces for voice profile, prompt modules and project context are not defined |
| WE-138 | No relevance test, context budget or abstention rule |
| WE-144 | One sentence of policy, with no escalation cases |
| WE-214 | No reviewer rubrics or source-to-target trace |
| WE-231 | No metadata schema or retention period |
| WE-233 | No storage scope or versioning design |
| WE-235 | One paragraph, with no dependency index |
| WE-237 | Rollout and monitoring are not described |
| WE-255 | No multi-author fixture |
| WE-260 | No owner or role proposed |
| WE-277 | No sample editorial portfolio with sources |
| WE-281 | Combine, defer and redirect have no example; timeliness, risk and opportunity cost are barely treated |

WE-285 and WE-288 are borderline. The first has no benefit criteria, and the second has exercises by role where the text asks for skill level.

### Out of date: more was done than the entry says

| Label | Entry says | What exists |
|---|---|---|
| WE-092 | Deferred, "all twenty drafts" missing | Ten LinkedIn drafts, ten X posts and a thread, with ledger notes. Use partially-investigated or better |
| WE-074 | Deferred, no quick start written | Sample FP-04 is a Praxis quick start. Use partially-investigated: no manual, and its commands were never run |
| WE-016 | The factorial study was not run | EX-COMM-2026-205A crossed point with style. It covers part of the question. Use partially-investigated |
| WE-199 | "No version series was compared here" | EX-COMM-2026-8EF7 compared three successive passes |
| WE-098 | The workflows were not compared | EX-COMM-2026-E267 compared several of them on preference and cost |

### Findings that misdescribe the artifact

| Label | Claim | Correction |
|---|---|---|
| WE-005 | Each question has "a decision, a rival explanation, a next test and an owner" | Only the first four have a rival explanation, and none has an owner |
| WE-108 | "Seven experiments were preregistered" | There are nine records, including the pending one |
| WE-136 | "Fourteen repositories were read" | The matrix lists 13 sibling repositories |
| WE-153 | "Thirteen content types", each with a source pack, ordinary draft, analysis and check | There are 12 packs; the separate LinkedIn and X collections had no baseline or check |
| WE-159 | The leading questions "are Praxis work items" | The backlog cites no work item ID, and I found no work item for these questions in the repository |
| WE-258 | "The supplemental handbooks exist" | Two of the seven are sections, not handbooks |

The dashboard has the same fault. It says that 347 evidence records are "all identity-checked". The saved verdicts show 316 of 359 titles matched, 28 pages merely reachable, 14 requests failed (9 refused, 4 not found, 1 server error) and 1 title that differs.

## 2. Conclusions against data

### Wrong or overstated

| Where | Problem | Fix |
|---|---|---|
| EX-COMM-2026-E267, `WRITING-EXPERIMENT-RESULTS.md`, the package and the dashboard: a supplied point "hurt" | The preference result fails correction (39.2%, Holm p = .178). The Harm verdict therefore rests only on the fact-problem rule, 9 of 48 against 3. The record itself says that at least six of the nine flags are the author's own point, which the checker could not see. Remove those six and F has 3 of 48, the same as A, so the rule is not broken. | "Formally Harm under the preregistered rule, but the rule was triggered by a flaw in the check. Lower preference is suggestive (39%, corrected p = .18)." In the "What we got wrong" table, replace "It hurt" with "It did not help, and may have hurt" |
| Same record: "The preference result does not depend on the checker" | True, but the reader is not told there that the preference result is not significant | Add the corrected p in the same sentence |
| `agent-instructions/README.md`: "If the finding holds only under a condition, keep the condition in the same sentence", said to have raised survival from 70 to 99 percent | This wording was never tested. The tested rule was: "every finding you keep must keep its limiting condition in the same sentence or the next one. If there is no room for both, drop the finding, not the condition." The untested line drops the operative half | Print the tested rule verbatim |
| `WRITING-EXPERIMENT-RESULTS.md`, compression section, and X draft 2: "about 70" to "99 percent" | The average hides the model. From the cell means, plain survival was 32% for the smallest model, 85% for the middle one and 92% for the largest. The largest gained about 8 points, which is under the 10-point bar that the record set for the average. The record says this; the summary does not | Add: "Most of the gain came from the smallest model. The largest rose from 92 to 100 percent" |
| `WRITING-EXPERIMENT-RESULTS.md`: polishing left voice recognizable "almost as well as before"; the package calls the opposite idea "invalidated" | With 12 authors, the intervals run from about 25 to 70 percent, and unedited accuracy sat exactly on the floor below which the record said no conclusion would be drawn. The record says so; the summary and package do not. The test could not have detected a moderate loss | "Not supported by a weak test", not "invalidated" |
| E267 cost table: E at 4.6 cents | This is the editing call only. E also needs the first draft, so the workflow costs about 6.6 cents, more than three times A and about as much as C (6.2) | Add the draft cost and say so beside the 74 percent |

### Checked and correct

- Holm-corrected values in E267 are B .314, C .314, D .088, E .007, F .178, G .243 and D against C .023. The held-out rates match.
- Without the smallest judge, the pattern is the same: E 79% (Holm p = .010), D against C 67% (.023), D 68% (.088, still short), F 35% (.164).
- The smallest judge chose the second text in 636 of 672 judgments. The other two also leaned that way (426 and 410 of 672), which the record does not mention. Showing both orders cancels it.
- In EX-COMM-2026-205A, Holm p is .287 for both the style contrast and points alone, and 1.00 for the rest.
- The figures I checked in 93A4, F615, D032, 2A09, 8EF7 and 0F93 match their summaries.
- For every completed experiment, Git shows the record committed before the first output.

### Alternative explanations that are missing

- **D against C.** The two guides differ in length, content, purpose and author. The package's "a 500-word guide beat a 4,900-word one" invites a reading about length. The older files were written for analysis, not drafting, and the newer guide's author shares a model family with writer and judge.
- **Portfolio (0F93).** The lead agent also wrote the notes used in condition F, and several samples repeat them nearly word for word (FP-06, FP-07, FP-12). The samples are partly a second test of the notes that scored lowest in E267. I found no document that says so.
- **Planted faults (F615).** All 72 judgments of identical pairs were ties, so the position test could not reveal position bias. The admission rule passed every judge without testing what it was meant to test.

## 3. Samples

| Sample | Problem | Fix |
|---|---|---|
| `final/FP-08.md` (article) | Reports the guided gain without saying that seven of the eight scored items were on the checklist only the guided side received. The campaign knows this: it is in the results document, the backlog and the portfolio note. An article with a section called "How far to trust this" cannot leave it out | Add one sentence to that section. Add it to memo FP-10 too, which relies on the same scores |
| `final/FP-07.md` (X) | "We hoped typed records would help" has no source; the pack states a research question, not a hope. The checker flagged nearly the same sentence as unsupported in condition F. The portfolio reports "Nothing unsupported was found" | "We tested whether typed records help coding agents more than Markdown does" |
| `final/FP-11.md` (service page) | "A diagnosis is worth buying when the argument over the cause has started to cost more than the failure" is an unsupported sales claim. "You leave it with clear next actions within 48 hours" also muddles the source, which promises next actions within 48 hours, not on the call | Cut the first; "Clear next actions follow within 48 hours" |
| `final/FP-04.md` (quick start) | Omits pack fact F14: in a new installation, completion needs a current checkpoint and no meaningful uncommitted change. It is also silent on two gaps the pack records, whether the installer puts `praxis` on the PATH and whether files created by `init` must be committed first. The installer script only prints a notice when its folder is not on the PATH, so step 1 can fail. Nobody ran the commands | Add the condition and a PATH note, then run it once from a clean machine |
| `LINKEDIN-DRAFTS.md` 10 | "Ours has four lines... It takes ten minutes" states a practice and a time that do not exist. The note below admits it, but the copy can be pasted without the note | Remove both from the copy |
| `LINKEDIN-DRAFTS.md` 2 | "A finding travels faster than its caveat. We measured how much faster." Nothing about speed or spread was measured. The quoted June sales example is not in the fixture | "Summaries can lose the caveat. We counted how often." Label the example as invented |
| `final/FP-10.md` (memo) | The stop condition about classification time is the writer's, not the project's. "Nothing since has changed the reasons" was flagged by the checker and kept without comment | Mark the first as a proposal; support or cut the second |
| `final/FP-09.md` (newsletter) | "When it does, we'll tell you what they made of it" commits the owner to something no source supports | Owner confirms or cut |
| `final/FP-05.md` (rules) | No invented mechanic; the rules match the Aevor file. It omits that nobody starts with +8 | Add four words to the rating line |

The study figures I checked in the LinkedIn and X drafts (surgeons, false memories, comprehension, rulebooks, button wording, uncertainty and link clicks) match the evidence records.

## 4. Ten consequential things asked for and not really done

1. **Any evidence from people.** Dozens of labels depend on it. The campaign says so plainly, but `researched` hides it in the matrix.
2. **A corpus of known-origin writing (WE-012).** Without it, the claims about human and AI prose rest on other people's samples.
3. **A real author's voice or material (WE-018, 094, 264).** The only test used an AI's notes, and its failure is reported as if it bore on authors.
4. **A product manual that someone has followed (WE-074, 063).** One quick start exists, and it was never executed.
5. **Accessibility (WE-070, 218, 220).** Deferred or thin throughout, although it is a listed guardrail.
6. **Injection and security tests (WE-139, 127).** Threats are listed and none was tried. This one needed no people.
7. **A second model provider (WE-125, 229).** Every writer and judge comes from one family.
8. **Incomplete, contradictory and refusable briefs (WE-110).** Earlier work here found guidance useful only when facts were missing. The main experiment then supplied all the facts.
9. **A 40-brief corpus beyond Echelon (WE-109).** There are twelve packs about one company, all read by the lead author.
10. **A working brief schema, claim ledger and output contract (WE-105, 106, 107).** Many handbooks tell the reader to keep a ledger, and none supplies a usable format.

## Response by the lead agent

- **Statuses.** All 44 proposed reductions were made, with the missing piece recorded as the gap. Four entries that understated the work were raised or updated. WE-285 and WE-288 were left as they were.
- **Conclusions.** All corrections were made in the experiment records, the results document, the package and the dashboard. The preregistered harm verdict for condition F still stands as written, with its weakness stated beside it.
- **Samples.** Every listed fault was corrected except one: the PATH advice in FP-04 points to the installer's own notice, because nobody has yet run the installation on a clean machine. The judged versions are kept in `experiments/writing-portfolio-samples-01/as-judged/`.
- **Experiment EX-COMM-2026-1C52** finished after this review and has not been independently reviewed. It strengthens the skeptical reading: a plain second pass beat the campaign's own editing guide.
- **The ten things not really done** are accepted as an accurate list. Items 1, 6, 7, 8 and 9 are in the backlog. Item 10, a usable brief and ledger format, is now there too.
