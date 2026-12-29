# Writing Engineering — operational depth and validation requirements

**Submitted:** 2026-12-28
**Source:** Kevin Miller's approval to add the remaining 40 focused research requirements and complete the initial 300-item intake.
**Lifecycle:** Pending Praxis intake; user-directed candidate requirements, not validated findings, official Praxis IDs, or production authorization.
**Companion sources:**
- [Original requirements, WE-001–160](writing-engineering-requirements-2026-12-28.md), original commit fe99b42b63c8c774cf39857aa980f96c9f7e8869.
- [Advanced requirements, WE-161–260](writing-engineering-advanced-requirements-2026-12-28.md), commit 22cbae5c48bfc90535defced9879c8a77c68f8e3.
**Provenance:** ChatGPT reviewed the two existing intake documents, identified remaining operational and validation gaps, and prepared this supplementary source. No new empirical studies, external interviews, implementation, or behavioral validation were performed while drafting it.

## 1. Intent and acceptance

Add 40 individually traceable requirements, WE-261–300, to the original 260. Preserve both existing documents unchanged. These are local intake labels, not canonical Praxis identifiers. The next runtime-capable agent shall claim the three sources under the existing inbox protocol, derive canonical records with provenance and lineage, eliminate duplication through a documented mapping, and retain every acceptance condition or provide a reasoned disposition.

The program's primary applications remain eloquent and distinctive prose, marketing, descriptive manuals and rulebooks, and professional social writing. This supplement focuses on knowledge elicitation, information density, dual human/agent knowledge consumption, long-term communication, editorial commissioning, human skill development, consequential multi-turn communication, and demonstrating measurable incremental benefit in actual Echelon workflows. It does not establish a new discipline, mandate new production infrastructure, or authorize external publishing, contacting people, or processing unauthorized data.

P0 means foundational or early validation; P1 means applied investigation; P2 means follow-up or prototype after appropriate evidence; P3 means production decisions conditional on demonstrated readiness. Existing Communication Engineering research gates, purpose-specific measurement, evidence maturity, reader autonomy, accessibility, model controls and rights/privacy obligations remain authoritative.

## 2. Eliciting expertise and authentic author material (P0/P1)

- WE-261. Research knowledge elicitation methods used in contextual inquiry, cognitive task analysis, expert interviews, critical incident technique, oral history, and reflective practice. **Acceptance:** comparative source-backed methods matrix describing suitable contexts, limitations, interviewer bias and risks of eliciting imagined rather than remembered details.
- WE-262. Design interview protocols that recover tacit expert knowledge: decisions, clues, exceptions, tradeoffs, failed attempts, lessons learned, and the reasons behind choices. **Acceptance:** original interview scripts for a developer, technical leader, founder, and manual subject expert; test open versus leading questions and use follow-ups that preserve uncertainty.
- WE-263. Design an author-material pipeline from authorized conversation, notes, demonstration or draft to verified observations, candidate arguments, examples, and reusable source records. **Acceptance:** consent, attribution, privacy, author correction and quote approval; distinguish observation, interpretation, memory, third-party evidence and hypothetical material.
- WE-264. Investigate how experts can uncover a distinctive professional perspective through interview-assisted reflection without inventing accomplishments, opinions, credentials, personal experiences or testimonials. **Acceptance:** source-grounded sample author profile and drafts, with uncertain or unauthorized claims omitted or marked for review; compare against generic prompting.
- WE-265. Evaluate the elicitation workflow using author experience, factual fidelity, tacit knowledge captured, novelty/usefulness to a named reader, editing burden and permission boundaries. **Acceptance:** preregistered comparison and ethical participant-study plan, with model proxies distinctly labeled and no claim of participant findings without actual participants.

## 3. Information density and faithful compression (P0/P1)

- WE-266. Define useful information density relative to reader purpose, prior knowledge and decision needs; distinguish word count, semantic novelty, explanatory depth, cognitive load and relevance. **Acceptance:** operational definitions and concrete counterexamples showing why neither maximum compression nor maximum detail is a universal objective.
- WE-267. Investigate redundancy types: literal repetition, repeated semantics, rhetorical reinforcement, navigation cues, accessibility support, recap, deliberate spacing and premise reminders. **Acceptance:** annotated examples, conditional deletion/retention guidance and controlled tests separating helpful reinforcement from filler.
- WE-268. Study expansion and compression as inverse but not lossless transformations: identify invariants such as source facts, dependencies, qualifiers, exceptions, intended action, author stance, uncertainty and proof. **Acceptance:** versioned detail ladder from one sentence to full reference and a traceability check highlighting what is omitted, retained or requires a link.
- WE-269. Develop methods for diagnosing underexplained reasoning, overcompressed instructions, repetitive exposition, irrelevant detail, unsupported bridges and cognitively overloaded passages. **Acceptance:** fixtures with independently reviewable corrections and before/after rationale; preserve reader comprehension and technical precision.
- WE-270. Test length and density tradeoffs across manuals, marketing, long-form essays and social posts using content-parity variants, retrieval/transfer, comprehension, useful reading time and reader preference. **Acceptance:** preregistered outcomes and disaggregated results; distinguish efficient writing from merely short writing and disclose null or adverse effects.

## 4. Human- and agent-consumable knowledge (P1/P2, gated)

- WE-271. Investigate writing and information architecture for dual audiences: human readers performing tasks or developing understanding, and agents retrieving, interpreting and applying facts or constraints. **Acceptance:** comparative research connecting knowledge-store work, information retrieval, documentation usability and evidence provenance without conflating agent retrieval accuracy with human understanding.
- WE-272. Define a shared knowledge representation linking claims, concepts, relationships, requirements, procedures, examples, evidence, uncertainty, audience-specific explanations and source versions. **Acceptance:** candidate typed F# domain design or interoperable schema mapping to existing Echelon knowledge-store research; explicit unknowns, provenance, IDs and no redundant canonical store.
- WE-273. Research deriving multiple human and machine views from a common authoritative record: manual section, quick reference, glossary, structured agent context and relevant retrieval fragments. **Acceptance:** proof-of-concept fixture showing every representation preserves required meanings, exceptions and source links; no unreviewed replacement of existing Markdown or repository formats.
- WE-274. Compare whole-document prompting, relevance-filtered context, structured lookup, compiler/query output and semantic retrieval on representative knowledge tasks. **Acceptance:** actual model identity, token/context cost, retrieval precision/coverage, constraint application, source fidelity and maintenance burden measured where available; documented failure modes.
- WE-275. Investigate how to make technical documentation and research machine-checkable without forcing unnatural prose: stable anchors, source links, explicit definitions, typed constraints, validated examples, executable fixtures and semantic versioning. **Acceptance:** human-readable example and agent-consumable representation tested separately; coordinate with Forma/Folio, Praxis and knowledge-store through verified interfaces, not unauthorized cross-repository edits.

## 5. Continuity, intellectual reputation and real-world communication effects (P1/P2)

- WE-276. Investigate communication as a sequence over time rather than isolated artifacts: conversational state, evolving evidence, commitments, misunderstandings, audience knowledge, changes in perspective and previously expressed claims. **Acceptance:** multi-interaction fixtures with accurate continuity and explicit correction of outdated information.
- WE-277. Develop a portfolio architecture for professional thought leadership: evolving research themes, coherent thesis development, complementary formats, independent pieces, references, intentional revisiting of topics and publication pacing. **Acceptance:** sample Echelon editorial portfolio with sources and meaningful distinctions between articles; no generic repetition or artificial engagement tactics.
- WE-278. Investigate longitudinal credibility and reader trust: consistency, warranted confidence, demonstrated expertise, correction behavior, disclosure, reader benefit and cumulative body of work. **Acceptance:** define measures distinguishing sustained warranted trust from popularity, algorithmic exposure or repeated contact; design ethical longitudinal observation without claiming unobserved effects.
- WE-279. Design correction, retraction and update workflows for previously approved or published writing, including outdated technical manuals, changed research findings and corrected marketing claims. **Acceptance:** source change triggers, affected-artifact mapping, materiality assessment, visible correction where warranted, ownership and version history; no automatic external modification without permission.
- WE-280. Research portfolio-level outcome and fatigue measures: repeated reader benefit, topic saturation, qualified relationships, substantive dialogue, source diversity, overpublication and credibility drift. **Acceptance:** measurement plan with audience/distribution confounds, privacy constraints, stopping signals and explicit nonpublication options.

## 6. Editorial commissioning, multimodal selection and content restraint (P0/P1)

- WE-281. Investigate editorial commissioning as an upstream decision: audience need, worthwhile idea, verified sources, unique contribution, timeliness, existing coverage, actionability, risk, and opportunity cost. **Acceptance:** decision rubric and examples to commission, research further, combine, defer, redirect or decline a proposed artifact.
- WE-282. Develop a research-to-publication triage workflow that matches findings to potential genres and readers without assuming every research result deserves publication. **Acceptance:** verified Echelon findings produce differentiated candidate briefs and reasoned no-publish cases; source uncertainty and attribution preserved.
- WE-283. Study medium selection: when prose is appropriate versus a table, diagram, interactive demonstration, recording, live discussion, visual sequence, or structured reference. **Acceptance:** purpose-fit selection matrix, comparison fixtures and accessible equivalent; coordinate with existing Communication/Visual Engineering guidance.
- WE-284. Study multimodal storytelling and instructional composition: complementary roles of text, imagery, examples, charts, diagrams, captions, audio and demonstration; redundancy versus reinforcement. **Acceptance:** original rights-cleared concept examples, source/visual fidelity checks, clear captions and measures of comprehension or task success, not attractiveness alone.
- WE-285. Investigate sustainable content restraint: consolidation of duplicate articles, retirement of stale material, selective updates, and the costs of producing unnecessary content. **Acceptance:** editorial portfolio review method with benefit/evidence criteria and approval requirements; never silently delete or republish material.

## 7. Human skill development and AI augmentation (P1/P2)

- WE-286. Compare AI replacement, AI coaching, AI-assisted revision, human-first drafting, collaborative argument development and unaided writing practice. **Acceptance:** research plan measuring immediate writing quality and longer-term independent writing/argument performance, with author expertise and task controls.
- WE-287. Research potential skill acquisition, deskilling, cognitive offloading, overreliance, metacognitive calibration and independent editorial judgment in AI-assisted writing. **Acceptance:** balanced relevant literature, competing hypotheses, boundary conditions and a longitudinal validation design; do not assume decline or improvement without evidence.
- WE-288. Design coaching interactions that explain writing choices, ask useful questions, provide alternatives and let an author practice rather than merely replacing their work. **Acceptance:** original exercises by skill level, transparent rationale and user-selected level of assistance without unnecessarily adding ceremony.
- WE-289. Develop curriculum candidates for idea generation, argument, explanatory prose, rhetoric, sentence/paragraph craft, editing, source verification, marketing, technical documentation and social writing. **Acceptance:** learning objectives, practice tasks, rubric and transfer/retention assessments; completion and satisfaction are not learning evidence.
- WE-290. Investigate author control and agency: selecting intervention intensity, accepting/rejecting revisions, approving personal claims, preserving individual voice, and deciding when to write unaided. **Acceptance:** user-led workflow examples and safeguards against coerced standardization, overcorrection or dependence; compatible with WE-231–240 feedback processes.

## 8. Dialogue, consequential writing, editorial operations (P1/P2)

- WE-291. Research dialogue engineering across asynchronous email, collaborative drafts, customer conversations, interviews and technical question-answering: maintain shared state, resolve ambiguity, adapt to corrections and preserve commitments. **Acceptance:** multi-turn fixtures for misunderstanding, disagreement and missing information; measure repair effort and correct shared understanding.
- WE-292. Study crisis, outage, incident and urgent communications: verified current state, known unknowns, impact, actions, ownership, next update, accessibility and appropriate specialist escalation. **Acceptance:** time-sensitive synthetic cases with critical-error guardrails, accurate uncertainty, non-speculative language and stage-specific updates; no automatic real-world alerts or high-stakes authorizations.
- WE-293. Study difficult corrections, apologies, disputes, accountability, relationship repair, persuasion boundaries and disagreement. **Acceptance:** variants that distinguish acknowledgment from unverified admission, preserve facts and appropriate responsibility, avoid false reassurance and respect recipient autonomy; obtain specialist review for consequential real-world legal or regulated matters.
- WE-294. Design editorial operations at portfolio scale: intake, assignment, brief, source collection, drafting, expert review, line editing, claims/rights/accessibility review, approval, release, correction and archive. **Acceptance:** role and status model with approval gates tailored to stakes, low-friction path for simple drafts, explicit owner and recovery for unresolved items.
- WE-295. Investigate content operations integration with existing Echelon systems: research evidence, knowledge records, writing briefs, approval status, publishing artifacts and work tracking. **Acceptance:** verified domain ownership and minimal handoff interfaces, permissions and audit; no new orchestration platform by default and no external publishing operation without user authorization.

## 9. End-to-end application, validation and research closeout (P0/P1/P2)

- WE-296. Establish realistic Echelon reference assignments derived from authorized source materials: marketing page, descriptive manual, Aevor explanation, LinkedIn/X research transformation, longer thought-leadership argument, and a multi-interaction correction. **Acceptance:** frozen source facts, intended audiences and purpose outcomes; baseline ordinary-request drafts and held-out cases, with synthetic fixtures labeled.
- WE-297. Compare ordinary AI writing, static full-context guidance, selectively retrieved Communication Engineering guidance, explicit pattern selection and human/editor-assisted workflow under controlled model/settings and applicable context budgets. **Acceptance:** measure incremental outcome, claim fidelity, actual cost/time, rework and negative effects; quarantine confounded auto-routing and invalid comparisons.
- WE-298. Test independent agent application: given a brief and available research context, can an agent recognize relevant constraints, select an appropriate candidate pattern, explain its applicability/limits and produce a useful artifact without the evaluator naming the desired technique? **Acceptance:** blinded held-out evaluation of selection, writing output, abstention, unsupported assertions and scope preservation; compare against explicit instruction and ordinary baseline.
- WE-299. Define adoption and regression gates for any reusable guidance or prototype: replicated purpose-fit benefits, no critical fidelity/safety/accessibility failures, bounded evidence and cost, documented failure cases, maintainable context and user-controlled rollout/rollback. **Acceptance:** evidence-backed go/no-go decision by supported use case, not a universal claim that the methodology improves all writing.
- WE-300. Complete an adversarial coverage and execution-readiness review of WE-001–300 and turn the program toward research rather than further speculative requirements inflation. **Acceptance:** map every local label to a canonical requirement, research question, mission, work item, merged item or reasoned defer/reject disposition; rank dependencies and first empirical slices; include source rights, reader outcomes, author agency, fake authenticity, model confounds, data security, implementation costs, validation gates and durable handoff. New requirements should increasingly originate from observed research discoveries and blocking uncertainties, not target counts.

## 10. Supplemental deliverables

Incorporate the following into existing research packages, pattern catalog, handbooks, and Praxis work items rather than inventing parallel governance:

1. Expert Knowledge Elicitation Protocol and author interview fixtures.
2. Information Density and Faithful Compression Playbook plus detail-ladder tests.
3. Human/Agent Knowledge Representation and Retrieval Research Report with knowledge-store integration proposal.
4. Longitudinal Communication and Intellectual Reputation Playbook, including correction workflow.
5. Editorial Commissioning and Medium Selection Guide.
6. Human Writing Skills and AI Augmentation research protocol and practice curriculum.
7. Multi-turn, Crisis and Editorial Operations playbook.
8. End-to-end Echelon reference benchmark and independent technique selection evaluation.
9. A complete 300-item intake-to-canonical traceability crosswalk, research execution roadmap and scoped adoption criteria.

## 11. Dependency and sequencing guidance

- WE-261–265 extend WE-018, 040, 094, 161–170 and 231–239; gather authentic subject-matter input before claiming individual voice or original experience.
- WE-266–270 extend WE-025–040, 061–068, 177–189 and 192; treat compression as purpose-specific, not a universal brevity mandate.
- WE-271–275 extend WE-073, 106, 130–142, 228–230 and 257; coordinate with knowledge-store and existing typed/deterministic preflight boundaries.
- WE-276–280 extend WE-079–092, 228, 235–240 and 249; do not infer reputation or causality from reach or engagement metrics.
- WE-281–285 extend WE-040, 053–058, 069, 170 and 253; select relevance and appropriate medium before expensive drafting.
- WE-286–290 extend WE-098–107, 121–126, 227, 231–240 and 254; author consent and valid learning outcomes are required.
- WE-291–295 extend WE-067–073, 102–107, 144 and 204–209; consequential workflows need appropriate review and no fabricated authority.
- WE-296–300 extend WE-108–160, 221–230, 251–260 and the existing Communication Engineering evidence/participant gates. Experimental results should determine operational promotion.

P0 priorities are source/claim fidelity, named-reader outcomes, original-thought mechanisms, expert knowledge elicitation, information-density research, commissioning, benchmark prerequisites and the first evidence-generating slices. Parallelize evidence collection and applied investigations where supported, but do not let an expansive portfolio delay the most discriminating practical experiments.

## 12. Praxis and handoff

Claim all three input documents with the current Praxis inbox workflow. Read the current AGENTS.md, BOOTSTRAP.md, context, governance, fallback rules and REP specification. Review local/remote capabilities; do not invent official IDs or edit generated registries by hand. Record the mapping of WE-001–300 and all derivatives, evidence and acceptance outcomes. Use work-item, sync, telemetry, provenance, checkpoint, validation and completion commands as currently documented. Tests, observed commits, trial results and unrun studies must be reported honestly.

The 300 items are a deliberately broad initial research portfolio. They are not 300 independently validated techniques and are not all equally urgent. The next agent should organize the work around dependencies, tractable experiments and practical Echelon value, then pursue newly discovered gaps as evidence warrants. Do not publish copy, contact outside parties, access unauthorized data, or change unrelated repositories merely because the research scope is extensive.
