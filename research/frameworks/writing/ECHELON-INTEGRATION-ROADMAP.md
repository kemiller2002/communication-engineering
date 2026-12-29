---
title: Echelon Integration Roadmap for Writing Engineering
status: draft
version: 0.1
---

# Echelon Integration Roadmap

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Integrate documents before software. The evidence supports a few narrow instructions and one evaluation method. It does not support a writing platform, a quality score, an authorship classifier or an automatic style selector. Nothing below has been changed in any other repository, and each proposal needs its owner's approval.

**One risk comes first.** Six sibling repositories carry an installed Communication Engineering manifest. An edit to `agent-context/` here may therefore reach them. This campaign left that directory alone. Its new instructions sit in `research/frameworks/writing/agent-instructions/` as candidates, and moving them is a release decision (step 2 below).

## Who owns what

| Domain | Owner | Writing Engineering supplies | It must not |
|---|---|---|---|
| Evidence about writing | communication-engineering | Evidence records, patterns, evaluation method | Copy marketing evidence that already has an EV-PME record |
| Positioning, distribution, offers | marketing-engineering | Page structures, claim ladder, sample copy with a ledger | Decide what Echelon sells |
| Storage and retrieval of knowledge | echelon-knowledge-store | A statement layer proposal and a card fix | Add a second store |
| Work, provenance, approvals | praxis | A tested quick start; a ledger attached as evidence | Add an orchestration layer |
| Screen and print presentation | Forma, Folio, visual-engineering | Structured text, alternatives for figures, microcopy | Set visual style |
| Diagnosis | echelon-diagnostic-framework | A reader study of whether its record helps people dispute a diagnosis | Imply that it improves accuracy |
| Game rules and canon | aevor, aevor-virtual | Rule explanations, an ambiguity list, two questions for the owner | Settle any rule |
| Website | echelon-foundry | Reviewed drafts with their limits | Publish |

## Steps

**1. Now, with no code.** Offer three findings to their owners as work items.
   - *Knowledge store:* its compact card shows the opening of a record's limitations for none of the 18 records tested.[^1] Proposed fix: add the first limitation to the card. Test: rerun the same probe.
   - *Website:* the homepage presents EDF without the null results that EDF's own README leads with. Proposed fix: use the limit sentence from sample FP-01 or FP-11.
   - *Aevor:* two rule questions need the owner's answer before human testing. May a helper spend Resolve on a friend's roll? That one came up at simulated tables. Does an attacking animal count as a person for *Buy Us Time*? That one came up while we rewrote the card. The Rulebook Writing Playbook also notes that nothing says which wins when a card and the game master's rules disagree.

**2. After an independent review.** Decide whether to release `WRITE.md` and `EDIT.md` through `agent-context/`. Our recommendation is not to release either now. `WRITE.md` did not pass its test (EX-COMM-2026-E267), and a plain second pass beat `EDIT.md` (EX-COMM-2026-1C52). The one line worth offering is the rule about conditions in headlines and single sentences. The gate is in the evaluation framework. Roll back by restoring the previous manifest version. Watch for more requests for clarification than writers can answer.

**3. After one human study.** Build the ledger checker described below, if the study shows that claims and limits are where drafts fail.

**4. Not planned.** A drafting application, hosted service, plug-in or subscription. The commercial report explains why.

## The one component worth prototyping

A **claim ledger checker** that runs locally on files. It answers four yes-or-no questions: does every ledger entry have a source, does every retained claim keep its limit, does each derived version cite the ledger entry it uses, and has a source changed since the draft was approved?

```fsharp
type Support = Sourced of SourceRef | AuthorStated of confirmedBy: string * on: DateOnly | Unknown | Disputed of SourceRef list
type Limit   = { Id: LimitId; Text: string; ChangesDecision: bool }
type Claim   = { Id: ClaimId; Text: string; Support: Support; Limits: Limit list }
type Use     = { Claim: ClaimId; Carries: LimitId list; Quote: string }
type Draft   = { Id: DraftId; Channel: Channel; LedgerVersion: Version; Uses: Use list; Approval: Approval }
type Finding = MissingSource of ClaimId | LimitDropped of ClaimId * LimitId | StaleLedger of DraftId | UnconfirmedExperience of ClaimId

val check : Ledger -> Draft -> Finding list
```

Everything here is computed. Whether a claim is important, a sentence is good or a limit is *material* stays with a person, and `ChangesDecision` records that person's answer. `Unknown` and `Disputed` are ordinary values, so a draft cannot turn a gap into an assertion without a finding. The checker reads files, writes a report and changes nothing. Marking which sentence uses which claim is manual, and that labor is the main reason it might not be worth having.

**Why not yet.** Models kept limits well when they had room, and one line of instruction fixed the case where they did not (EX-COMM-2026-2A09). Build the checker only if real drafts lose claims or limits that the instruction does not catch.

The writing lab in `research/prototypes/writing-lab-fsharp-v0.1/` already does related work for research use: it verifies citations, checks pattern records and proves that all 300 requirement labels are covered.

## Security, privacy and control

| Threat | Control before any product use |
|---|---|
| Source text contains instructions to the agent | Pass sources as data, give the writing step no tools, plant an injected instruction in the test set |
| One client's facts appear in another's draft | One ledger and one voice profile per project, no shared memory, a test with marked decoy facts |
| A voice profile is used without permission | Written consent, a named purpose, an expiry date, deletion on request, never a profile of a third person |
| Personal or secret data enters a prompt or log | Remove it before intake; keep raw prompts only for synthetic material |
| A draft is published by accident | No publishing permission. Approval names a person and a version, and any later edit cancels it |
| Medical, legal, financial or safety content | Stop and name the specialist who must approve it. Our instructions do not qualify an agent to write it |

An author can export the facts, drafts, ledger, edit record and approved text as plain files at any time, and nothing overwrites their original.

## Release and retirement

A release needs a version, the evidence behind each instruction, a passing regression set, a statement of supported genres and exclusions, and a rollback that has been tried. Review it when a judge or writing model changes, when an experiment contradicts it, or after six months. Retire an instruction when current models follow it unprompted. Several of ours may already be in that position.

## Cost

This campaign's experiments cost tens of dollars in model calls. The expensive parts of what comes next are readers' time and the owner's attention, and neither has been estimated with the people concerned.

## Sources

[^1]: Echelon Knowledge Store; probe run by workstream J, "Context.fs, function summary, run over research/evidence" (2026). [EV-COMM-2026-E788](../../evidence/EV-COMM-2026-E788--the-knowledge-store-s-compact-card-carried-no-record-s.md)
