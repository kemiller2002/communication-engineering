# Prior art and integration matrix

Compiled 2026-12-29 (workstream S, WI-0012). All integration work below is proposed and none has been performed. "WE" labels are the 300 candidate requirements in `.praxis/processing/*/source/`. Sibling paths are relative to each public repository at the commit named.

## A. Existing Communication Engineering records

| Records | Relevant WE | Already answered | Limits |
|---|---|---|---|
| EV-COMM-2026-0001; TH-COMM-2026-0001; RQ-COMM-002 | 002, 003, 105 | Quality depends on purpose, audience and constraints. Brief fields exist. | The theory is a candidate. No participant data from this program. |
| EV-COMM-2026-0002, 0003, 0007, 0008; HY-COMM-2026-0003 | 063, 078, 117 | For procedures, unassisted correct completion comes first, with critical errors and assistance as guardrails. | Covers procedures only, not marketing or social writing. |
| EV-COMM-2026-0009, 0010 | 115, 119, 175, 177 | Measure liking separately from performance. Durable learning needs delayed tests. | Weak correlation is context dependent. |
| EV-COMM-2026-0004, 0005, 0006; HY-COMM-2026-0002 | 038, 070, 218, 219 | Plain language is useful but not a universal optimum. Most summary criteria lack direct support. | Few genres. Accessibility boundary is a standard, not an outcome. |
| EV-COMM-2026-E9D5, 3377, 5479, 7D8D, 6A2D, D6B2, 6F00, 8434, E90A; HY-COMM-2026-CFF5, D246 | 028, 030, 060, 061, 068, 201, 203 | Explanatory progression in Descartes, Euclid, Darwin, *Brown*, RFC 9110 and Asimov. Proof obligation predicts structure better than surface style. | Textual analysis; second rater outstanding (RQ-COMM-013). CFF5 is only proposed. |
| EV-COMM-2026-BDC6, 3DFC, 3FFC, 2676, 6A27; HY-COMM-2026-45A8; DF-COMM-2026-96CF | 031, 035, 182, 183, 191 to 196 | Literary functions such as recoverable omission and motif. Select functions; do not rank or imitate writers. | No reader effect was measured. |
| EV-COMM-2026-455B, 92F1, 9B6C, A4F7; HY-COMM-2026-F19E | 211 to 217 | Situated authority and translation limit what may be transferred. | Needs community and translation review. |
| Experiments 01 to 03 (`experiments/operational-context-0[1-3]`) | 098, 099, 111, 297 | Guidance made no measured difference on complete briefs. | At ceiling, one session, one run per condition. |
| Experiments 04 and 05 | 098, 099, 105, 110 | Guidance recovered 8 of 8 missing inputs, against 3 and 4.5. | Same model and session. The score counts questions asked, not text quality. |
| Experiments 06 to 08 | 112, 229, 297 | Added context changed the auto-routed model. | Invalidated and unscored. One task, account and tool. |
| Requirements CE-PF-001 to 012; two preflight prototypes | 099, 105, 130, 131, 140 | Deterministic missing-input computation. | Research only. Inputs must already be classified. |
| `agent-context/` (six files) | 021, 114, 129, 252 | Anti-patterns, decision checklist and outcome matrix. | Bounded and partly provisional. |
| DF-COMM-2026-0001; roadmap RQ-COMM-006 to 010 | 005, 008, 140 | Dependency order and promotion gates; an AI strategy selector (RQ-COMM-009) comes last. | RQ-COMM-006 to 010 are ideas, not studies. |

**Not covered by any existing record:** AI-sounding prose and overediting (011 to 020, 022 to 024), marketing copy (041 to 058), social writing (079 to 092), voice profiles (093 to 097), original thought (161 to 170), expert elicitation (261 to 265), compression (266 to 270), skill effects (286 to 290) and economics (241 to 250). Marketing-engineering covers several in part.

## B. Sibling repositories

| Repository and commit | Owns | Can supply | Campaign could supply | Proposed integration |
|---|---|---|---|---|
| marketing-engineering `6826ff1` | Evidence on marketing, distribution and professional positioning | 300 opened sources; `research/professional-marketing-engineering/evidence-register.md`; `deliverables/developer-marketing-handbook.md` in the same folder; blinded-comparison kit `cycle-3/test-kits/step-1-blinded-comparison/`; guardrail prompts `cycle-3/ai-guardrail-test/` | Copy structures and an editing process for its handbook | Cite EV-PME IDs here and do not copy records. Reuse its blinded kit and fact-ledger format for WE-113 and WE-106. |
| echelon-knowledge-store `8305b8b` | Knowledge representation, compilation and retrieval | `research/2026-knowledge-representation/strategy/executive-report.md`; `research/2026-compiler-integration/strategy/executive-report.md`; `evidence-integrity/threat-model.md` beside it | A writing-task test case: claim ledger to channel drafts | Answer WE-271 to 275 from its findings, add no second store, and trial a package that links claims to drafts for WE-235. |
| praxis `4ca1991` | Work lifecycle, provenance and record governance | `docs/agent-provenance.md`; `docs/requirements-preservation.md`; `docs/learning/governed-improvement-proposals.md` (proposed contract only) | A tested quick start and clearer refusal messages | Use its improvement-proposal states for WE-237 and WE-240. Offer FP-04 results as a documentation issue. |
| echelon-foundry `f468777` | Public company site | `src/pages/index.html`; publication rule in `case-study-publication.js`; `docs/methodology-proposals/README.md` | Reviewed homepage and service copy (FP-01, FP-11) | Offer copy with its claim ledger. Report the evidence gap in section C, item 5. |
| echelon-diagnostic-framework `2ec513e` | EDF specification and its claim state | `README.md`; `docs/framework-engineering/claim-and-confidence-policy.md`; `research/2026-comparative-program/REPORT.md` | A design for its untested question: does the format help people state and challenge a diagnosis? | Joint reader study. EDF is a finished example of publishing a null result (WE-006). |
| folio `f3502ed` | Print components and publication recipes | `docs/recipes/JOURNAL-PUBLICATION.md`; `docs/AGENT-USAGE.md` | Real long-form and manual content as fixtures | Render handbooks through it (WE-137). Keep numbering authored as text, as its rules require. |
| forma `3b1c496` | Screen design system and marketing-site shell | `docs/MARKETING-SITES.md`; `docs/CATALOG-AUTHORING.md` | Guidance on microcopy and headings | Propose content-slot guidance (WE-050, 209). Add no style authority here. |
| visual-engineering `1a2eb04` | Visual and interface standards | `framework/standards/APPLICATION-POLISH.md`; `agent-context/UI-FOUNDATIONS.md` | Text side of text and figure decisions | Shared medium-selection rule (WE-069, 283, 284). It keeps layout and hierarchy. |
| aevor `b3ec635` | Game canon, rules and player copy | `design/playtest/edition-1/rules/rules.md`; `design/playtest/edition-1/feedback/observation-guide.md`; `docs/website/player-facing-copy-and-page-specification.md`; `docs/ai-transparency-and-public-positioning.md` | Rule-explanation variants for its first human tables | Its WEB-COPY-004 already defines a copy ledger, so align WE-106 with it. Ask to add one rule-comprehension question to human tests. |
| aevor-virtual `4807a28` | Remote play application | `docs/interface-experiments.md`; `docs/research/recruitment.md` | Microcopy and error-message variants | Offer variants as an experiment after its pilot stage (WE-209). |
| signal `8ba0272` | Survey engine and results reports | `PROJECT-CHARTER.md`; `docs/measurement/baseline-sources.md` | Reader instruments: comprehension, trust, preference | Candidate tool for WE-122 and WE-156. Check anonymity and consent first. |
| textus `5f59dfe` | Publishing Markdown from GitHub | `docs/MAKING-A-REPORT.md`; `docs/requirements/PUBLICATION-OPERATIONS.md` | Editorial states and correction rules | Map WE-279 and WE-295 onto its registry lifecycle. Its README says it is not ready for production. |
| Echelon-AI-Native-Enterprise-Design-Framework `763ff8c` | Deciding which work goes to code, AI or people | `README.md`; `methodology/` | Editorial workflow as a case | Low priority (WE-239). |

One further framework repository is private and was excluded. The business repository was not among the clones, so FP-11 lists price and duration as unknown.

## C. Answered questions, conflicts and overlaps

**Already answered well enough to stop repeating**

1. *Should guidance be always on?* No, on current evidence (WE-099). `HANDOFF.md` says not to run another comparison on fully specified first drafts. New work should use incomplete briefs, or outcomes that are not at ceiling.
2. *Should Markdown be replaced for agents?* No. The knowledge store recommends Markdown as the source with compiled outputs (WE-271 to 275).
3. *Can AI-text detectors serve as a gate?* WE-020 rules this out as policy. Only its literature review remains.
4. *Does a strict "supported claims only" prompt help?* It pointed the same way in one external benchmark and one small internal test. It did not remove the need for human review (WE-101, 114).

**Conflicts to resolve**

1. WE-110 and WE-297 ask for fully specified tasks, while `HANDOFF.md` warns against repeating them. Resolution: keep a few as regression checks, and do not spend the main sample there.
2. WE-092 asks for at least twenty social drafts. WE-253, 281 and 285 ask authors to decline or consolidate weak pieces. Treat twenty as a ceiling set by available findings; WE-092 itself says "if verified source material supports them".
3. WE-096 (house style) and WE-132 (checks for house-style punctuation) could turn a preference into a quality rule. WE-009 governs: label the check as preference.
4. WE-151 and WE-258 grow a pattern and handbook set, while WE-138 and the routing result argue against large injected context. Build small, retrievable cards.
5. The homepage presents EDF without the null results that EDF's own README leads with. Any campaign copy must carry the qualification.
6. The charter and handoff treat the method as unproven and say not to package it, yet Folio, Forma, Signal, EDF, visual-engineering and echelon-foundry carry an installed Communication Engineering manifest (`.echelon/communication-engineering.json`). Changes to `agent-context/` may therefore reach other repositories. Check the installed scope before release.
7. WE-121, 122, 156 and 175 need human raters or participants. None is authorized, so results from model judges must be labeled `model-judged`.

**Overlaps to merge (primary label first)**

| Primary | Merge | Topic |
|---|---|---|
| 019 | 134, 199 | Overediting and stopping rules |
| 161 | 040 | Kinds of originality |
| 002 | 191 | Quality as several dimensions |
| 185 | 267, 269 | Redundancy and overexplaining |
| 188 | 034, 189 | Uncertainty and caveats |
| 163 | 106 | Idea ledger as an extension of the claim ledger |
| 256 | 101, 143 | Editing provenance |
| 235 | 279 | Correction propagation |
| 086 | 153, 296 | One source to many channels |
| 112 | 229 | Model identity and settings |
| 274 | 138 | Retrieval against full context |
| 088 | 264, 277 | Professional differentiation and perspective |
| 075 | 076, 210 | Aevor writing |
| 257 | 136, 295 | Integration |
| 142 | 299 | Release and regression gates |
| 300 | 160, 259 | Adversarial review |

Each merged label still needs its own disposition.

## D. Marketing-engineering evidence most relevant to writing

"Abstract" means that the original agent read only the abstract. Check it before relying on it.

| Topic | IDs (all prefixed EV-PME-) | What they show |
|---|---|---|
| Writing help | C-2026-0020 (abstract) | Nongenerative resume help raised freelance hiring by 8%. |
| AI and written signals | C-2026-0021, C-2026-0022, E-2026-0018 | Tailored writing became a weaker signal once AI tools were available. |
| Unsupported AI claims | L-2026-0005, L-2026-0006 | Unsupported claims in 96.7% of unguarded outputs in one synthetic benchmark. |
| AI disclosure, negative | E-2026-0019, A-2026-0043, L-2026-0025 (all abstracts) | Disclosed AI use lowered trust or perceived competence. |
| AI disclosure, no effect | A-2026-0037, L-2026-0024 (abstract) | Disclosure did not change rated competence in one code-review study. AI-altered posts (unlabeled) showed no trust effect. |
| Disclosure plus reasoning | A-2026-0036 | Showing diagnosis and checks brought disclosed AI work level with undisclosed. Useful for WE-088. |
| Sincerity and tone | G-2026-0032 (abstract), G-2026-0033 | Heavy AI help cast doubt on a manager's sincerity. AI tone changes did not change email reply rates. |
| Sameness | L-2026-0020 (abstract) | Human essays added more new ideas each than GPT-4 essays (WE-016, 161). |
| Human and AI together | L-2026-0016 (abstract) | On average worse than the better of the two alone, with gains in content creation (WE-286). |
| LinkedIn | G-2026-0016, G-2026-0037, L-2026-0023 (abstract), E-2026-0021 | Profile training raised employment by 7 points. Automated comments are prohibited. AI-assisted posts had more engagement, noncausally. LinkedIn retired skill quizzes. |
| Proof of expertise | E-2026-0001 (abstract), B2-2026-0011 (abstract), F-2026-0004 (abstract), F-2026-0003 | Reference letters raised callbacks. Good advice given first builds a following. Design affects judged credibility. |
| Self-promotion | C-2026-0014 (abstract) | Humblebragging did worse than plain bragging (WE-017, 087). |
| Trust | C-2026-0026 (abstract) | Ability, benevolence and integrity each matter (WE-046, 278). |
| Thought leadership | B2-2026-0005, I-2026-0033 (both secondhand), B2-2026-0004 (abstract) | Buyers report using it. Lead effects are associations. Many policy reports are never downloaded (WE-285). |

The disclosure findings disagree. The studies differ in audience, task and how normal AI use is for the readers. State no single rule.
