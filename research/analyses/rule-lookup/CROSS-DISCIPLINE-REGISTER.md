# Cross-discipline register: plain rules, fast lookup, and rapid rulings

**Package:** RP-COMM-2026-EA73
**Mission:** MS-COMM-2026-940A
**Created:** 2026-12-03 (sources retrieved 2026-12-03)
**Companion files:** [`PLAYBOOK.md`](PLAYBOOK.md),
[`LOOKUP-DEMONSTRATION.md`](LOOKUP-DEMONSTRATION.md),
[`AEVOR-APPLICATION.md`](AEVOR-APPLICATION.md)

This register is the single home for source facts in this package. Every
other file cites its row codes. Quotes are 12 words or fewer; everything else
is paraphrase.

## How to read this register

**Row prefixes:**

| Prefix | Domain |
|---|---|
| MED | Medicine: point-of-care questions, cognitive aids, labeling, guidelines, decision rules |
| ENG | Engineering and safety-critical operations: aviation, nuclear, standards bodies, codes, military manuals, software |
| LAW | Law: jury instructions, plain-language studies, drafting guidance, canons, tax rewrites |
| SPT | Sport and competitive games: golf, football, Magic, chess, board games |
| COG | Cognitive psychology, HCI and document design |

**Source type:**

- **Exp:** an experiment.
- **Obs:** an observational study or survey.
- **Rev:** a review or meta-analysis.
- **Std:** a standard, regulation or official rule text.
- **Prac:** practitioner guidance or a practitioner claim.

**Verification status:**

- **P:** the primary text was read.
- **A:** the abstract was read (PubMed, Crossref or OpenAlex).
- **S:** secondary only: the bibliographic record is confirmed, and the
  content comes from a named secondary source.
- **U:** unverified. Never used as support.

**Outcome column.** This column names only what the source actually
measured. A standard or rule text measures nothing, so its outcome is "none".
This column is the main defense against the failure this package was most
exposed to: citing a preference or a convention as if it were a measured
effect on finding or applying a rule.

## 1. Medicine

| Row | Source | Type | Outcome measured | Finding | Status | EV |
|---|---|---|---|---|---|---|
| MED-01 | Ely et al. 1999, BMJ 319:358 (10.1136/bmj.319.7206.358) | Obs | Questions raised, pursued and answered; pursuit time | 103 family doctors raised 1,101 questions. 64% were not pursued; 80% of pursued ones were answered in a mean of under 2 minutes. Three generic question types made up 24% of all questions. | A | B3F4 |
| MED-02 | Ely et al. 2002, BMJ 324:710 | Obs (qual.) | Taxonomy of obstacles | 59 obstacles were identified. Among the most salient: vague questions, a resource that lacks the topic, and not knowing when to stop searching. | A | B3F4 |
| MED-03 | Ely et al. 2005, JAMIA 12:217 | Obs (qual.) | Obstacle frequency; stated format preferences | 55% of 1,062 questions were pursued. The chosen resource lacked the answer 26% of the time. Physicians *asked* for bottom lines, lists, tables, bold subheadings and algorithms; this is a stated preference, not a tested effect. | A | B3F4 |
| MED-04 | Del Fiol et al. 2014, JAMA Intern Med 174:710 | Rev | Questions raised, pursued and answered (11 studies, 7,012 questions) | 0.57 questions per patient seen; 51% pursued; 78% of those answered. Main barriers were lack of time and doubt that an answer exists. The pattern was stable over time. | A | B3F4 |
| MED-05 | Hoogendam et al. 2008, JMIR 10:e29 | Obs | Self-judged answer found; logged time | A synthesized topic resource gave a full or partial answer in 83% of searches, against 63% for a literature index; mean times were 241 s and 291 s. Correctness was not checked. | A | B3F4 |
| MED-06 | Isaac et al. 2012, J Hosp Med 7:85 | Obs (ecological) | Length of stay and mortality, not lookup | A very small association between hospital access to a reference and outcomes, open to confounding. Not cited as lookup evidence. | A | B3F4 |
| MED-07 | Shariff et al. 2013, JMIR 15:e164 | Exp (search engines) | Recall and precision of retrieved results | Searchers' own terms retrieved little of the relevant material: recall was 11% in one engine and 22% in the other. | A | B3F4 |
| MED-08 | Arriaga et al. 2013, NEJM 368:246 | Exp (randomized crossover, simulation) | Missed critical steps | 6% of critical steps were missed with crisis checklists, against 23% without (adjusted RR 0.28). 17 teams, 106 scenarios. | A, re-checked | AC26 |
| MED-09 | Harrison et al. 2006, Anesth Analg 103:551 | Obs (simulation video) | Use of the aid; treatment score | 79% of teams used the aid, but few used it extensively. Use correlated with score (r = 0.59–0.68). | A | AC26 |
| MED-10 | Burden et al. 2012, Simul Healthc 7:1 | Exp (pilot, before/after) | Completion of critical steps | Only 22–33% of residents used an aid that was on the cart. After a dedicated "reader" was introduced, every critical action was completed. | A, re-checked | AC26 |
| MED-11 | Marshall 2013, Anesth Analg 117:1162 | Rev (23 studies) | Performance, time, teamwork | Ten simulation studies favored aids. In three, aids brought no benefit or made people slower and more often wrong. Aid design was "rarely considered". | A | AC26 |
| MED-12 | Goldhaber-Fiebert & Howard 2013; Goldhaber-Fiebert et al. 2015 | Prac; Obs (pre/post survey) | None; then self-reported familiarity and intention | A create–familiarize–use–integrate model. Brief training raised stated intention to use, but actual use was not measured. | A | AC26 |
| MED-13 | Goldhaber-Fiebert et al. 2020, Anesth Analg 131:1815 | Obs (interviews about real crises) | Reported use and impact | Manuals were used in 54% of applicable real crises. Among non-uses, 56% self-identified omissions or delays. | A | AC26 |
| MED-14 | Burian et al. 2018, Anesth Analg 126:223 | Prac | None | A checklist lifecycle model; failures are attributed to design, training, workflow fit and culture. | A | AC26 |
| MED-15 | Field et al. 2014, Resuscitation 85:138 | Exp (crossover, simulation) | Correct protocol steps | 84.7% of steps were correct with an electronic aid, against 73.8% from memory. | A | AC26 |
| MED-16 | Corazza et al. 2022, Intern Emerg Med 17:2143 | Rev (meta-analysis) | Guideline adherence; time to critical actions | Adult aids improved performance (SMD 1.16), with high heterogeneity (I² = 79%). The pooled data cannot isolate the effect of format. | A | AC26 |
| MED-17 | Haynes et al. 2009, NEJM 360:491 | Obs (before/after, uncontrolled) | Complications and death | Deaths fell from 1.5% to 0.8% after a checklist *implementation program*. | A | 12E0 |
| MED-18 | Urbach et al. 2014, NEJM 370:1029 | Obs (population natural experiment) | Mortality and complications | After a mandated rollout, mortality went from 0.71% to 0.65% (not significant) across about 215,000 procedures. Actual checklist use was not measured. | A, re-checked | 12E0 |
| MED-19 | Stiell et al. 1992; 1994 (Ottawa ankle rules) | Obs (derivation); Exp (controlled before/after) | Sensitivity; radiography rate | A short list of observable, binary criteria was 100% sensitive. Local implementation cut ankle X-rays by 28%. | A | 12E0 |
| MED-20 | Cameron & Naylor 1999, CMAJ 160:1165 | Exp (quasi-experimental) | Radiography rate | Well-rated education sessions alone produced no change (73% → 78%). | A | 12E0 |
| MED-21 | Graham et al. 2001, Ann Emerg Med 37:259 | Obs (survey) | Self-reported awareness and use | Awareness was above 69% in most countries, but frequent use ranged from over 70% to under a third by country. | A | 12E0 |
| MED-22 | FDA 2006 labeling rule, 71 FR 3922 | Std | Pre-rule preference surveys only | Highlights (at most half a page), then a contents index, then numbered full information. 80% of physicians wanted a summary of half a page or less. No study of retrieval after the rule was found. | P | 95FE |
| MED-23 | Directive 2001/83/EC art. 59(3) (as amended by 2004/27/EC); 2009 readability guideline | Std | None | Leaflets must reflect user consultation. The "90% find, 90% of those understand" criterion is confirmed only through secondary regulatory pages. | P (art.); S (criterion) | 95FE |
| MED-24 | Dickinson, Raynor & Duman 2001, Patient Educ Couns 43:147 | Exp (two groups of 20) | Find and understand 15 items | The redesigned leaflet met the criterion on 8 of 15 items, against 3 of 15 for the template version. | A | 95FE |
| MED-25 | Pander Maat, Lentz & Raynor 2015, PLoS One e0139250 | Exp (n = 128, two languages) | Findability (expected location) | Grouping, order, granularity and heading wording drove findability. One new heading hurt it, and effects differed by language. | A | 95FE |
| MED-26 | Dickinson et al. 2016, Ther Innov Regul Sci 50:581 | Obs (n = 20) | Use of a headline section | The headline section was used 39% of the time, with no harm observed. | A | 95FE |
| MED-27 | Lomotan et al. 2010, Qual Saf Health Care 19:509 | Obs (survey, n = 445) | Perceived obligation, 0–100 | "Must" scored 100 (IQR 5); "may" 37; "may consider" 33. "Should" and the other terms had wide, overlapping ranges. | A, re-checked | 95FE |
| MED-28 | Andrews et al. 2013 (GRADE 14), J Clin Epidemiol 66:719 | Prac | None | Each recommendation strength comes with stated implications for each audience. | A | 95FE |
| MED-29 | Neumann et al. 2018, J Clin Epidemiol 99:33 | Exp (randomized) | Preference; understanding; intended action | 81–86% wanted a recommendation alongside the evidence summary, and fewer than half interpreted the summaries correctly. | A | 95FE |
| MED-30 | Kristiansen et al. 2015, Chest 147:754; Brandt et al. 2017, BMJ Open e011569 | Obs (think-aloud); Exp (randomized) | Usability; preference (primary); understanding | 72% preferred the multilayered format. Correct understanding was 72% against 58%, not significant (p = 0.06). | A | 95FE |
| MED-31 | Vandvik et al. 2013, Chest 144:381 | Prac | None | Guideline content is authored once as structured content and exported to every format. | A | 95FE |
| MED-32 | Shiffman et al. 2005 (GLIA), BMC Med Inform Decis Mak 5:23 | Std (appraisal instrument) | Content validity | An audit applied to each recommendation; its key dimensions are **Decidability** (can the condition be determined?) and **Executability** (is the action clear?). | A | 95FE |
| MED-33 | Barenfanger et al. 2004, Am J Clin Pathol 121:801 | Obs (program evaluation) | Errors caught; time per call | Read-back caught errors in 3.5% of 822 critical-result calls, at about 13 seconds per call. | A | AC26 |
| MED-34 | Leape et al. 1999, JAMA 282:267 | Obs (before/after with control unit) | Preventable adverse drug events | An embedded pharmacist on rounds cut preventable events by 66%, and 99% of recommendations were accepted. | A | AC26 |
| MED-35 | Raynor et al. 2007, HTA 11(5) | Rev | Knowledge and value | Most leaflets were not valued and in most cases did not raise knowledge. | A | 95FE |

## 2. Engineering and safety-critical operations

| Row | Source | Type | Outcome measured | Finding | Status | EV |
|---|---|---|---|---|---|---|
| ENG-01 | Degani & Wiener 1990, NASA CR-177549 | Obs (field: 42 crews, 72 legs) | None quantified, by design | Distinguishes challenge-verification-response (configure from memory, then verify) from the do-list (call, do, respond). Its 16 guidelines are proposals, for example "state the actual value, not 'checked'" and "put critical items near the top". | P | 494B |
| ENG-02 | Degani & Wiener 1993, Hum Factors 35:345 | Obs | As ENG-01 | Journal version of ENG-01. The authors' claim that it transfers to medicine is untested. | S | 494B |
| ENG-03 | Burian 2006, HFES | Prac | None | Internal and external checklist-design factors. | U | — |
| ENG-04 | Burian 2014, NASA/TM-2014-218382 | Obs (document audit: 11 airlines' QRHs) | Document features only | 162–383 checklists per QRH, and 1–87 memory items. 12% of memory items were conditionals, timers or notes, not simple actions. Some flow lines across pages were hard to follow. Do-Confirm versus Read-Do is listed as **untested**. | P | 494B |
| ENG-05 | FAA AC 120-71B (2017) | Std (advisory) | None | §4.2.5: memory items should be fewer than three and have no conditionals. §4.2.6: index every way a procedure may be identified. §4.8: conditions always precede actions, using defined IF/WHEN. §4.6.3: numbered steps aid place-keeping after interruption. §5.1.2: flow first, then a verifying checklist. | P, re-checked | 494B |
| ENG-06 | NUREG-0899 (1982), via NUREG-0800 §13.5.2 App. A | Std | None | A plant-specific writer's guide sets entry conditions, a vocabulary list, a limit on actions per step, warnings kept whole on one page, and minimal cross-referencing. The regulator audits the *process* that generates procedures. | S | 494B |
| ENG-07 | Converse 1995, NUREG/CR-6398 | Exp (8 licensed crews) | Errors; time to start and complete; workload | Computerized procedures gave about half the errors in accident scenarios, but paper was faster to start a procedure. No difference under normal conditions. | A | 494B |
| ENG-08 | Xu et al. 2008, Reliab Eng Syst Saf 93:1500 | Exp (n = 40) | Errors; time; workload | Flowchart *style* affected errors but not time. It compared two flowchart styles, not flowchart against text. | S | 494B |
| ENG-09 | RFC 2119 (1997); RFC 8174 (2017) | Std | None | MUST, SHOULD and MAY have defined meanings, and only in capitals. Use them sparingly. | P | 5864 |
| ENG-10 | IESG errata statement (2021) | Std | None | An erratum ends as Verified, Hold for Document Update, or Rejected. Errata fix "bugs" and may not change intent. | P | 5864 |
| ENG-11 | ISO/IEC Directives Part 2, 9th ed. (2021) | Std | None | Closed verb forms: shall, should, may, can (§7). Notes (§24.5) and examples (§25.5) contain no requirements. The foreword and introduction are informative. | P (unofficial mirror) | 5864 |
| ENG-12 | ASME B11 module (2024) | Std (process) | None | Inquiries are framed for a yes/no answer. An interpretation may not go beyond the text. Intent interpretations need an approved revision first. Cases are provisional rules. Answers are published in a searchable database. | P | 5864 |
| ENG-13 | ICC Policy CP#11 | Std (process) | None | Questions must be answerable yes or no, one section each, two most recent editions only. The local official has final authority. ICC says the service is "not for time-sensitive" issues. | P | 5864 |
| ENG-14 | NEC Style Manual (2026) | Std | None | §2.1.9.3: exceptions immediately follow the rule, mandatory before permissive. §2.1.9.1.1: a growing pile of exceptions means revise the rule. §2.1.10: informational notes contain no requirements, and needing one to understand a rule means the rule needs rewriting. | P, re-checked | 5864 |
| ENG-15 | MIL-STD-38784B (2020) | Std | None | §4.8.10: warnings and cautions *precede* the step, in the order warning, caution, note. None may contain steps. §4.8.8: "shall" binds; "should" and "may" do not. | P | 5864 |
| ENG-16 | ANSI Z535.6 (2006; 2023), via Kundinger 2008 | Std | None | Each safety message states the hazard, the consequence and how to avoid it. Signal words follow strict definitions. | S | 5864 |
| ENG-17 | ASD-STE100 Issue 9 (2025) | Std | None | A controlled language: one word, one meaning; one instruction per sentence; sentence-length limits. Rule details come from secondary sources. | S | FD89 |
| ENG-18 | Shubert et al. 1995, JTWC 25:347 | Exp (n = 130) | Comprehension; content location; time | Simplified English improved comprehension *and* location for the complex procedure only, with no effect on time. | S | FD89 |
| ENG-19 | Spyridakis et al. 1997, IEEE TPC 40:4 | Exp | Translation quality | Results were mixed by language: gains for Spanish, none for Chinese. | S | FD89 |
| ENG-20 | Chervak, Drury & Ouellette 1996, HFES | Exp (175 technicians) | Comprehension | Simplified English helped, most on difficult workcards. Layout had no effect. | S | FD89 |
| ENG-21 | Treynor Sloss 2016, *Site Reliability Engineering*, Introduction | Prac (claim) | None reported | A playbook "produces roughly a 3x improvement in MTTR". No data or method is given. **Reported as a claim only.** | P | FD89 |
| ENG-22 | Meng, Steinhardt & Schubert 2019, CDQ 7(2) | Obs (n = 11) | Time distribution across documentation types | Reference pages and examples were used most. Use of conceptual pages split the group. Too few participants for statistics. | P | FD89 |
| ENG-23 | Robillard & DeLine 2011, EMSE 16:703 | Obs (survey and interviews) | Self-reported obstacles | Documentation factors include intent, examples, matching the API to a scenario, penetrability, and format. | P | FD89 |
| ENG-24 | Diátaxis | Prac | None | Four separate modes: tutorial, how-to, reference, explanation. | P | FD89 |

## 3. Law

| Row | Source | Type | Outcome measured | Finding | Status | EV |
|---|---|---|---|---|---|---|
| LAW-01 | Charrow & Charrow 1979, Colum L Rev 79:1306 | Exp | Accuracy of oral paraphrase | About a third to a half of the content came through, and rewrites that removed the problem features improved it substantially. | S | C066 |
| LAW-02 | Elwork, Sales & Alfini (1977; 1982 book) | Exp (mock juries) | Correct answers on legal points after deliberation | About 40% correct with the original instructions, against 78% with revised ones. The exact publication behind these figures is unconfirmed. | S | C066 |
| LAW-03 | Diamond & Levi 1996, Judicature 79:224; Severance & Loftus 1982 | Exp | Comprehension accuracy | Diamond & Levi: about 50% against 60%, a modest gain. Severance & Loftus found improvement but the abstract gives no sizes. | S; A | C066 |
| LAW-04 | Randall c. 2014 (Massachusetts pilot) | Exp (n = 58) | Share of questions answered correctly by ≥90% of subjects | 30% for the current instructions against 52% for plain versions, a significant difference. Passive verbs and presupposition hurt comprehension. | P | C066 |
| LAW-05 | Kimble 2012 and Michigan Bar Journal summaries | Rev (practitioner compilation) | Preference; persuasiveness; accuracy and speed in some studies | 80–86% of 1,462 judges and lawyers preferred plain versions. The comprehension figures (45% more accurate, 16% faster) could not be confirmed from the original studies. | P (summaries); U (comprehension figures) | C066 |
| LAW-06 | Martínez, Mollica & Gibson 2022, Cognition 224:105070; 2023, PNAS 120:e2302672120 | Exp (preregistered) | Recall; comprehension; lawyers' ratings | Centre-embedding and jargon hurt recall and comprehension, for lawyers too. Lawyers rated plain versions as no less enforceable. | A; P | C066 |
| LAW-07 | Masson & Waldron 1994, Appl Cogn Psychol 8:67 | Exp | Paraphrase; question answering | Simplifying helped, but comprehension stayed very low because the concepts contradicted readers' prior beliefs. | A | C066 |
| LAW-08 | California Rules of Court 2.1050; CALCRIM (2005) | Std | None | Official instructions are written to be understandable to the average juror, with regular updates and public comment. No outcome evaluation was found. | P | C066 |
| LAW-09 | Plain Writing Act 2010, Pub. L. 111-274 | Std | None | Defines plain writing. Regulations are excluded, and §6 bars judicial review. | P | C066 |
| LAW-10 | UK OPC Drafting Guidance (March 2024) | Prac (official) | None | 4.1.18: avoid "unless the context otherwise requires". 4.1.22: provide an index of defined terms. 11.1.32–35: "subject to" is imprecise, so state what the other provision does or add "(but see section x)". | P | C066 |
| LAW-11 | *RadLAX* 566 U.S. 639 (2012); ILC Articles on State Responsibility art. 55 | Std (canon) | None | "The specific governs the general", scoped "where and to the extent" the special rule applies. | P | C066 |
| LAW-12 | HMRC Research Report 104 (2011), on the UK tax-law rewrite | Obs (35 interviews) | Perceptions only | Non-lawyers valued the better navigation. Nobody could quantify time saved, the law got longer, and the complexity was in the concepts. Later amendments eroded the gains. | P | C066 |
| LAW-13 | Smith & Richardson 1999, Fiscal Studies 20:321 | Obs (readability analysis) | Readability measures | The rewritten Australian Act was only "slightly more readable", and both versions fell below benchmarks. | A | C066 |

## 4. Sport and competitive games

| Row | Source | Type | Outcome measured | Finding | Status | EV |
|---|---|---|---|---|---|---|
| SPT-01 | R&A/USGA 2019 Rules Modernisation archive pack | Std (rationale) | None | The Rules went from 34 to 24, and more than 300 Decisions were moved into the Rules to end "hidden rules". A Player's Edition addressed to "you", then the full Rules, then the Official Guide. The stated trade-off is simplicity against fairness. | P | DF3E |
| SPT-02 | R&A Additional Clarifications (quarterly) | Std (process) | None | Versioned interpretations on a fixed cadence (January, April, July, October). Some were absorbed into the Rules in the 2023 edition. | P | DF3E |
| SPT-03 | Rules of Golf (2023) Rule 20 | Std | None | 20.1: if unsure, the player "must decide what to do and play on". 20.1c(3): play two balls, then report to the Committee. 20.2a/b: rulings are final. 20.2c: naked-eye limit on video. 20.2d: "the wrong ruling stands" when it is too late to correct. | P, re-checked | DF3E |
| SPT-04 | IFAB *Laws of the Game* 2016/17, pp. 11–12; Elleray, FIFA.com | Std; Prac | None | Law and Interpretation were merged, and a Glossary and "Law changes explained" were added. About 10,000 words were removed (Elleray). The prediction of "fewer disputes" is untested. The 22,000 → 12,000 figure is unverified. | P | DF3E |
| SPT-05 | IFAB VAR protocol, Principles | Std | None | VAR reviews only clear and obvious errors in four categories (P1). The referee must always decide (P2). The original decision stands unless clearly wrong (P3). The referee decides finally (P5). There is no time limit, because accuracy is put before speed (P6). | P | DF3E |
| SPT-06 | Magic: The Gathering Comprehensive Rules, 6 Nov 2026 | Std | None | 101.1: card text overrides the rules, "only the rule that applies to that specific situation". 101.2: "can't" beats "can". 108.1: a card's wording is its Oracle text. Every rule is numbered, and subrule letters skip l and o. | P, re-checked | DF3E |
| SPT-07 | Magic Tournament Rules, 27 Feb 2026 | Std | None | Document precedence: a fact sheet outranks the MTR, which outranks the CR. 1.7: the Head Judge is the "final judicial authority". 2.9: a player may appeal only after the floor judge has ruled. 3.6: the Head Judge may overrule an Oracle error. | P | DF3E |
| SPT-08 | Magic Infraction Procedure Guide, Sept 2024 | Std | None | A fixed procedure: identify the infraction, then apply its fix. Only the Head Judge may deviate, and only in exceptional cases. | P | DF3E |
| SPT-09 | FIDE Laws of Chess (in force 2023) | Std | None | Basic Rules of Play are separate from Competition Rules. The Preface tells the arbiter to decide uncovered cases by analogy. 9.5: a draw claim cannot be withdrawn, and a wrong claim gives the opponent two minutes. 11.10: decisions may be appealed. | P | DF3E |
| SPT-10 | KeyForge Rulebook v1.3 (2019), "The Golden Rule" | Std | None | Card text wins over the rulebook. The rulebook is versioned, with changes marked in red. | P | DF3E |
| SPT-11 | FFG Rules References (*Legend of the Five Rings* v14 and others) | Std | None | Three tiers: card over Rules Reference over Learn to Play. | U (snippets only) | — |

## 5. Cognition, HCI and document design

| Row | Source | Type | Outcome measured | Finding | Status | EV |
|---|---|---|---|---|---|---|
| COG-01 | Wright & Reid 1973, J Appl Psychol 57:160 | Exp (n = 68) | Errors and speed with text present; performance from memory | Prose was slowest and most error-prone. Tables were fastest on easy problems; algorithms gave fewest errors on hard ones. **From memory, prose and short sentences improved over trials while tables and algorithms got worse.** | S | ADFB |
| COG-02 | Kammann 1975, Hum Factors 17:183 | Exp | Open-book comprehension accuracy and speed | Both flowchart formats beat paragraphs. | A | ADFB |
| COG-03 | Krohn 1983, Hum Factors 25:573 | Exp | Errors; viewing and solution time | Flowcharts worked best when they ran left to right and top to bottom. The number of branches did not matter. | A | ADFB |
| COG-04 | Holland & Rose 1981, AIR Document Design Project TR 17 (ERIC ED213027) | Exp | Response time; accuracy; preference | Prose got worse with "or", grouping, compound negation and commas; the hardest prose cost about 6 s and about 33% more errors, which flowcharts removed. There was no gain for simple "and" strings. **On first exposure the advantage reversed**: algorithms took 3–5 times longer and flowcharts were misused. | P | ADFB |
| COG-05 | Clark & Chase 1972; Carpenter & Just 1975 | Exp | Verification latency | Negation adds a roughly constant processing cost. | S | ADFB |
| COG-06 | Wright & Wilcox 1979 | Exp | Speed and accuracy of responding | Affirmative instructions were always best. The cost of a negative depends on the response the reader must make. | S | ADFB |
| COG-07 | Barnard, Wright & Wilcox 1979, J Occup Psychol 52:209 | Exp | Speed, errors, compliance on forms | Marking what applies was faster than deleting what doesn't. Many people ignored the response instructions. | A | ADFB |
| COG-08 | Dixon 1982, 1987; Spoehr, Morris & Smith 1983 (via Bovair & Kieras 1991) | Exp | Reading time | **Conflicting results.** Dixon found action-first read fastest, while Spoehr et al. found antecedent, then action, then consequent fastest. Stating the goal first helps procedures, and the best order depends on the task. | S (P for the review) | ADFB |
| COG-09 | Pirolli & Card 1999, Psychol Rev 106:643 | Theory | Model fit | "Information scent": people follow cues and leave a source when the rate of gain falls. | S | 4505 |
| COG-10 | Gray & Fu 2004, Cogn Sci 28:359 | Exp | Strategy choice; errors | People used imperfect memory instead of looking up even when lookup cost only slightly more, and errors rose. "Milliseconds matter." | A | 4505 |
| COG-11 | Wright, Creighton & Threlfall 1982, Ergonomics 25:225 | Obs (survey) | Self-reported likelihood of reading instructions | Willingness to read was driven by how simple people assumed the product was. People said they read less for products they use often. | A | 4505 |
| COG-12 | Novick & Ward 2006, SIGDOC | Obs (25 interviews) | Reported help-seeking | People avoid manuals, and finding the right search terms is a main barrier. | A | 4505 |
| COG-13 | Hartley & Trueman 1983, BJEP 53:205 | Exp (9 experiments) | Recall; search; retrieval | Headings helped search and retrieval. Their position did not matter. **Question headings gave no general advantage.** | A | 4505 |
| COG-14 | Klusewitz & Lorch 2000, Mem Cognit 28:667 | Exp | Search strategy | Familiarity with a text governed which pages people chose; headings shaped how they inspected a page. | A | 4505 |
| COG-15 | Lorch 1989, Educ Psychol Rev 1:209 | Rev | Mostly memory | Signalling helps memory for the signalled content only. | S | 4505 |
| COG-16 | Furnas et al. 1987, CACM 30:964 | Exp and simulation | Agreement on terms; access success | Two people chose the same term less than 20% of the time. A single designer-chosen term failed 80–90% of the time, and many aliases improved success several-fold. | A | 4505 |
| COG-17 | Abdullah & Gibb 2009, Library Review 58(1) | Exp (n = 45) | Retrieval time and accuracy | A back-of-book index beat both the table of contents and full-text search. | A | 4505 |
| COG-18 | Redish 2000, ACM JCD 24:132; Klare 1974; Bruce, Rubin & Starr 1981 | Rev | None | Readability formulas ignore layout and retrieval aids, so they cannot score findability. | A | 4505 |
| COG-19 | Kalyuga et al. 2003, Educ Psychol 38:23 | Rev | Learning; cognitive load | Help that benefits novices can hinder experts (the expertise reversal effect). | A | C066 |
| COG-20 | Altmann & Trafton 2002; Trafton et al. 2003, IJHCS 58:583 | Theory; Exp | Model fit; time to resume | Suspended goals decay unless cued. An 8-second warning before an interruption sped resumption. | A | 4505 |
| COG-21 | NN/g F-pattern (Pernice 2017) | Prac (eye-tracking) | Fixations | Readers scan the first words of lines and headings. Task success was not measured. | P | 4505 |

## 6. Claims checked against primary text by the analyst (2026-12-03)

| Claim | Checked against | Result |
|---|---|---|
| Magic CR 101.1 scopes card precedence to "only the rule that applies" | CR text file, 6 Nov 2026, line 227 | Confirmed |
| Magic CR 101.2 "can't" beats "can"; 108.1 Oracle text | Same file, lines 229 and 557 | Confirmed |
| Golf Rule 20.1 "decide what to do and play on"; 20.1c(3) second ball; 20.2d "the wrong ruling stands" | randa.org Rule 20 page | Confirmed |
| Lomotan: "must" median 100, IQR 5; "may" 37 | PubMed abstract | Confirmed |
| Arriaga: 6% against 23%, adjusted RR 0.28 | PubMed abstract | Confirmed |
| Burden: 22–33% use; all critical actions after the reader | PubMed abstract | Confirmed |
| Urbach: 0.71% against 0.65% | PubMed abstract | Confirmed |
| AC 120-71B §4.2.5, §4.2.6, §4.6.3, §4.8 | FAA PDF | Confirmed, wording as recorded in ENG-05 |
| NEC Style Manual §2.1.9.1.1, §2.1.9.3, §2.1.10.2 | NFPA PDF | Confirmed |

## 7. Corrections made to claims commonly repeated (and to this mission's brief)

- **"Playbooks cut MTTR 3x":** an uncited internal claim (ENG-21), not a result.
- **"Only 3% of developer events involve documentation":** this comes from
  Lethbridge et al. 2003, as cited in Meng, not from Meng's data (ENG-22).
- **Isaac 2012** measured hospital outcomes, not lookup (MED-06).
- **"Brandt 2015 BMJ":** the development paper is Kristiansen 2015 (Chest),
  and the trial is Brandt 2017 (BMJ Open) (MED-30).
- **Article 59(3)** belongs to Directive 2001/83/EC as amended, not to
  2004/27/EC itself (MED-23).
- **"Minimum interference – maximum benefit"** is from the 2017 VAR handbook,
  not the current protocol (SPT-05).
- **IFAB "22,000 → 12,000 words":** unverified; only "about 10,000 words
  removed" is sourced (SPT-04).
- **Kimble's comprehension percentages** are unconfirmed from the original
  studies (LAW-05).

## 8. Not found (searched for, and absent)

- A head-to-head test of a resuscitation flowchart against the same content
  as prose (MED, section 4).
- Any measurement of retrieval after the FDA Highlights rule (MED-22).
- Any controlled flowchart-versus-text test of emergency operating procedures
  (ENG-08).
- Any outcome data for the golf 2019 rewrite, IFAB 2016, or Magic's rules
  documents, including dispute counts and ruling times.
- Any outcome evaluation of California's plain-language jury instructions
  (LAW-08).
- **Any measured comparison of rapid-ruling protocols in any domain.** All of
  section 4 above is design, not evidence of effect.
- Any study of rule lookup in a game rulebook, or of question-form headings
  speeding lookup.
