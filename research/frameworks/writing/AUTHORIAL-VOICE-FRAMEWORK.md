---
title: Authorial Voice Framework
status: draft
---

# Authorial Voice Framework

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Asking a model to keep your voice helps, and it is not enough. When three frontier models rewrote 300 personal narratives, an instruction to preserve the writer's voice cut the average style change by about a third. What remained still ran mostly the same way in every model: away from "I" and small function words, toward longer and more varied vocabulary {{H-14}}. The instruction held back embellishment better than it held back erasure.

That finding shapes this framework. A voice profile is useful as a list of things to protect and as a record of who agreed to what. It is not a machine for producing a person's prose. Whether a profile keeps a writer *recognizable to people who know them* is untested; we found studies with classifiers and with self-report, but none that asked acquaintances to pick the author out after an edit. The framework as a whole is therefore `conjecture`, with better-supported parts marked as we go.

## Five fields, because one label hides the conflict

"Our voice" usually blends five different things, each with a different owner. Keep them apart and most arguments about tone turn into questions somebody can answer.

**Organization** covers what every document from the house shares, such as spelling and how claims are qualified. The organization owns it. **Author** covers what a named person habitually does and wants kept; that person owns it. **Document** covers the stance of this one piece, for example apologetic, instructive or contentious, and belongs to whoever commissioned it. **Audience** covers what these readers know, need and may be excluded by. It adjusts vocabulary, order and explanation, and it should rest on the readers' task, never on guesses about their identity. **Genre** covers what the form itself expects: numbered steps in a procedure, a salutation in a letter.

Genre is the field people forget, and it corrupts the author field when they do. Stylometry has found the same thing at larger scale: genre, period and translation can overshadow an author's signal {{H-17}}. Our own repository shows it plainly. By a simple script's count, sentences in the operational briefing average 10 words, while those in the telemetry guide average 21. A profile built on either file alone would declare a house rhythm that the other breaks.

## What to record, and in what words

Describe behavior you can point at. "Warm" and "authentic" cannot be checked. "Names the person affected before the policy" can. Eleven dimensions are enough for most work: directness, warmth, formality, intellectual density, confidence, sentence rhythm, humor, register, narrative orientation, restraint and vocabulary. Give each a short range instead of a score, one quoted instance, and one exception. Leave blank what the sample does not show.

Here is the difference on two of them, for an invented author.

> **Too vague.** Confidence: high. Humor: dry.

> **Usable.** Confidence: states findings flatly, then says what would overturn them. "It failed twice. A third site might differ." Exception: hedges freely when discussing people. Humor: one understatement per piece at most, never about a customer's loss.

Never record traits of the person. No inferred nationality, age, class, health or temperament. If a regional usage matters, write it as a protected form ("keep *whilst*; do not Americanize quotations") and leave the reason out unless the author offers it. Protection of this kind matters, because defaults lean: when Indian and American participants wrote with AI suggestions, Indian writers moved toward Western styles, and the two groups' essays grew more alike {{H-18}}.

## Who wins when the fields disagree

Six levels, highest first. (1) Truth, law, consent and access. (2) What the reader needs to act correctly. (3) The author's explicit instruction for this piece. (4) Genre requirements. (5) The author's standing profile. (6) Organization defaults. A project or brand may add rules, and each rule enters at the level of whoever owns it. For an external user, level six is that user's house style. Echelon's preferences do not travel.

This order is a `house-preference`. It puts a named author above the organization on a bylined piece, because readers will take the words as that person's. On an unsigned document, swap levels five and six. Three fixtures test whether an implementation follows the order.

*Dashes.* An author's profile says "uses em dashes for interruption"; the house avoids them. Bylined article: keep the dashes. Unsigned manual: remove them. In neither case does the punctuation say anything about whether a machine wrote the text.

*Humor.* The author's standing profile allows one joke. The document is an outage notice. The reader's need sits above the profile, so the joke goes, and the editor tells the author why.

*Certainty.* The author asks for "this works" and the ledger says it was tested once. Level one governs. The editor may write the author's directness into a true sentence, "It worked the one time we tried it," but may not grant the claim.

Two rules at the same level, such as two co-authors who disagree, have no automatic winner. Stop and ask. A system that quietly averages two voices has produced a third that nobody approved.

## Consent, and the right to leave

A profile begins with permission from the person it describes. The record names who agreed, which pieces may be used, for what purpose, who may see the profile, and when permission lapses; we suggest twelve months. Employment is not consent. Publication is not consent either, because a public essay may be quoted without its author having agreed to be modeled.

This caution is not theoretical. Prompting with a few samples captured everyday writers only partly {{H-15}}. Yet when a model was fine-tuned on the complete works of well-known novelists, expert readers preferred its imitations to those of trained writers {{H-16}}. The capability exists, so the limits have to come from us. This framework forbids imitating named living authors, and it forbids training on anyone's writing without separate written permission for training.

Revocation must work in practice. On request, delete the samples, the quoted instances, the profile and any derived copies; stop using the profile in drafts under way; and keep only a line saying that a profile existed and was removed, with the date. Work already published stays as it was unless the author asks for more. If samples were used to fine-tune a model, deleting the files does not undo it. Say so before the author signs.

Collect little. In the study of everyday authors, adding more examples changed results very little {{H-15}}, and in novels the text needed to identify an author ranged from under 2,000 words to no reliable amount {{H-17}}. We therefore ask for three to five pieces in at least two genres, chosen by the author, and we exclude anything a model has already edited. Those counts are a `house-preference`.

## The Echelon house profile, version 0.1

These are preferences. No reader study here supports them as better, any project may override them, and none is a test for machine writing.

| Field | Default |
| --- | --- |
| Spelling | American, outside quotations and names |
| Punctuation | No em dashes |
| Paragraphs | Developed where the reasoning needs it; lists for true lists |
| Priority | Clarity before ornament |
| Claims | Substantive, not promotional; uncertainty stated where it matters |
| Adaptation | Shift register to the reader and genre without announcing it |

## A filled example, from our own documents

The sample is seven public documents in this repository: three research packages, the foundations briefing, the telemetry guide, the work protocol and the README. The script counted running prose and set aside headings, bullets and tables, leaving about 11,650 words. We do not know how much of it was drafted by a model, so it can describe the house as it now writes and cannot stand for any person.

**Rhythm.** Average sentence length runs from 10 words in the briefing to 21 in the telemetry guide, and all three research packages fall between 15 and 16. Status: genre effect. Do not set a target.

**Person and formality.** No contractions, no exclamation marks, and no "I" or "we" in any of the seven. Status: stable in the sample, but all seven are institutional documents. Ask before applying it to a letter.

**Restraint.** The prose defines by exclusion: "Preference is not comprehension" is the family pattern, and one package calls its construct "not prose quality, memorization, speed, or liking." The words *not, no, never* and *only* appear 15 to 48 times per thousand. Status: a real habit and a mixed blessing. It protects claims. In quantity it tells readers what to avoid and leaves them guessing what to do.

**Conflict found.** The house avoids em dashes, yet the first research package contains nine. The preference is newer or weaker than the habit. Record that; do not claim a consistency the sample lacks.

**What an edit should protect.** Named limits, stated beside the claim. **What it may change.** Runs of three or more negations, broken by saying what to do instead. For example, "Do not treat readability as proof of comprehension" can become "Test comprehension directly; a readability score measures the text." The limit survives and the reader gains an instruction.

## Learning from edits without letting the profile drift

An author's corrections are the best evidence a profile will get, and the easiest to misread. Collection is opt-in. Each correction gets a label, sometimes two: fact, argument, style preference, context, access, policy, voice, platform fit, or accident. If someone changes "users" to "patients," that may be a fact, a courtesy or a clinic's policy. Ask when the label would change what happens next.

A correction can then travel a short distance. One instance stays with its document. The same change in three pieces, with no counterexample in the same genre, becomes a *question to the author*: "You have cut the opening summary three times. Shall I stop writing one?" Only a yes changes the profile, and the change is dated, versioned and reversible. The number three is a `house-preference`. Silence is not a yes, and neither is satisfaction. In one study, people who had let a model write most of their essay said it was less in their own voice and were about as satisfied as everyone else {{H-13}}. So ask about voice as its own question.

One person's preference stays in that person's profile. To become general advice, it must go through a hypothesis, a comparison with readers, review and a named approver. Trend reports across authors may count kinds of correction but must not quote private drafts or report on groups so small that a person can be recognized.

The boundary for an agent is firm. It may propose changes to a profile, a pattern or its own instructions. It may not apply them, publish, widen its access, or train on private material without a person's recorded approval. A model upgrade reopens every profile, because the drift being corrected belongs to the old model. Re-run the fixtures above and compare a few approved pieces before trusting the pairing again.

## When to leave the profile in the drawer

For routine messages a profile costs more than it returns; edit lightly and send. It also fails when an author wants to change, since a description of past habits argues against growth. And it cannot make the text the author's. People tended not to declare AI help even on text they did not feel they had written, and personalizing that text made no difference {{H-30}}. If the byline is a person's, that person supplies the thesis and the particulars, and approves the final words.

## The weakest claim

The weakest claim is the central one: that a protected-feature profile preserves recognizable individuality better than simply changing less. A light edit under a cap might do as well with no profile and no personal data. One small study even found that readers could not tell assisted work from a writer's own {{H-31}}, so the loss may matter chiefly to authors. The test would take 20 consenting authors, one unpublished draft each, and three edits: capped edit, capped edit plus profile, and free edit. Five people who know each author pick the version that sounds most like them, blind, and the author rates each separately. If the profile does not beat the cap, delete the profiles and keep the cap.
