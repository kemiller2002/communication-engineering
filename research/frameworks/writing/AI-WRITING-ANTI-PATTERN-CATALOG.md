---
title: AI Writing Anti-Pattern Catalog
status: draft
---

# AI Writing Anti-Pattern Catalog

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Use this catalog to decide what to fix first in a draft, whoever or whatever wrote it. Entries are ranked by how good the evidence is that the fault harms a reader. How often models produce the fault does not count toward rank, because a habit can be common and harmless.

**No word, phrase or punctuation mark proves AI authorship.** Models learned every form below from people. Five experienced model users, voting together, misjudged only 1 of 300 articles, yet 31% of the explanations attached to such readers' false accusations cited vocabulary.[^1] Automated detectors once flagged an average of 61% of essays by non-native English writers as machine-made.[^2] Use an entry to repair a passage. Never use one to accuse a person, score an applicant or tune a text to escape a detector.

The ranking contradicts much popular advice. Content failures and hard-to-read prose sit at the top, and the famous tics sit at the bottom, because we found no experiment in which contrast formulas, triads or em dashes were isolated and shown to hurt readers. That is an absence of tests. Practiced readers do penalize clichéd AI fiction,[^3] so a writer whose audience is editors or novelists should move the middle group up.

## The fact sheet behind every example

All examples describe one invented library, and all use only these facts. A "before" may omit or blur a fact; neither version changes one.

> Hypothetical. Harlow Library let patrons renew by text message from March 3. In the first month 1,140 renewals came by text, and renewal calls fell from 610 to 240. Of the remaining callers, 62 were over 65 and could not find the text option. The service costs $900 a month and works only in English. Rosa, the director, decided to keep the phone line until September. Nobody has measured whether overdue returns changed.

## Group 1: disqualifying, or supported by reader evidence

### 1. The invented witness

**Symptom.** A customer, colleague or first-person memory appears that no source supplied. **Mechanism.** The genre expects a witness, so the drafter supplies one. **Harm.** The reader extends trust to someone who does not exist. This entry ranks first by rule; no experiment put it here. In US advertising, 16 CFR 465.2 prohibits testimonials that misrepresent that the person exists or had the experience.[^4]

**When the form is right.** A labeled composite or hypothetical, such as the library above.

**Before:** "As one grateful patron told us, 'Texting changed my life.'"
**After:** "In the first month, 1,140 renewals came by text. We have not asked patrons what they think of it."

**Maturity.** `house-preference` as a universal rule, with legal force in US advertising. **Test.** Trace each person, quotation and experience to a named source. One failure rejects the draft.

### 2. Dense, elevated wording

**Symptom.** Actions become nouns, people vanish and long words replace common ones. **Mechanism.** Instruction tuning favors the style: GPT-4o used nominalizations at 2.1 times the human rate.[^5] **Harm.** Lay readers understood science summaries better in simple wording,[^6] and verbose text with rare words drew more suspicion of AI use.[^7] In the comprehension study the simple version was written by a model and the dense one by scientists.

**When the form is right.** Exact terms for specialists. Policy readers preferred slightly more technical blogs.[^8]

**Before:** "Implementation of SMS-based renewal functionality facilitated a reduction in telephonic renewal volume from 610 to 240."
**After:** "After patrons could renew by text, renewal calls fell from 610 to 240 in a month."

**Maturity.** `human-causal` for lay science summaries; `conjecture` for other genres until tested. **Test.** Ask intended readers to restate the passage; have people who do not know which version was read score the answers.

### 3. The claim with nothing to check

**Symptom.** The sentence would fit any organization. **Mechanism.** The drafter was given a topic and no facts. **Harm.** Customers were more satisfied and bought more when employees spoke concretely, apparently because concreteness showed they were listening.[^9] In political persuasion, checkable claims accounted for about half of the explainable variation in effect.[^10]

**When the form is right.** A topic sentence whose particulars follow at once, or a fact withheld for privacy, with a note saying so.

**Before:** "The new service has transformed how patrons engage with the library."
**After:** "Renewal calls fell from 610 to 240 in the first month."

**Maturity.** `human-causal` for satisfaction in customer service experiments; `human-observational` for political persuasion, where the number of claims was measured and not assigned; `conjecture` elsewhere. **Test.** Swap in a competitor's name. If the sentence stays equally true, it is empty.

### 4. Care that nobody felt

**Symptom.** A message declares understanding and names nothing the recipient went through. **Mechanism.** Warmth is applied as a tone setting. **Harm.** People rated empathic responses lower when they were attributed to AI, and suspecting that AI had helped a human-labeled reply lowered ratings too.[^11] Those studies changed who the reader thought was speaking. They did not show that warm wording itself fails.

**When the form is right.** When a real person means it. In grief, "I am so sorry" needs no supporting data.

**Before:** "We truly understand how frustrating this transition may be for our valued older patrons."
**After:** "Sixty-two of the patrons still calling are over 65 and could not find the text option. The phone line stays open until September."

**Maturity.** `human-causal` for attribution; `conjecture` for the rewrite. **Test.** Hold the remedy constant and compare declared feeling with stated action.

### 5. The confident error

**Symptom.** A figure or cause is stated smoothly and is wrong or unsupported. **Mechanism.** A slot in the sentence calls for a fact, and fluency fills it. **Harm.** Readers may not object, which is what makes this one dangerous. Raters scored answers containing factual errors above answers that were short or ungrammatical,[^12] and the prompt that made models most persuasive also made some of them markedly less accurate.[^10]

**When the form is right.** Never as fact. An estimate labeled as one is fine.

**Before:** "Text renewal cut calls to 240 a month and reduced overdue returns."
**After:** "Since text renewal began, renewal calls have fallen to 240 a month. Nobody has measured whether overdue returns changed."

**Maturity.** `human-observational`, since the errors were planted and the raters had no stake. **Test.** Check every claim against its source. Reader approval cannot stand in for this check.

## Group 2: supported by expert judgment, or by effects on writers

### 6. Borrowed imagery

**Symptom.** Familiar metaphors arrive where an observation should be. **Mechanism.** The likeliest phrase is the one used most often. **Harm.** Readers with MFA training strongly rejected prompted AI fiction, and cliché density accounted for 16.4% of the link between detectability and their choices. General readers in the same study favored the AI text for quality.[^3]

**When the form is right.** In speech, in dialogue, and where a worn phrase is the quickest signpost.

**Before:** "A wave of 1,140 renewals flooded in by text during the first month."
**After:** "Patrons sent 1,140 renewals by text in the first month."

**Maturity.** `human-observational`, for expert readers of fiction. **Test.** Blind pairs, scored separately for editors and general readers.

### 7. Telling the reader twice

**Symptom.** A paragraph closes by explaining itself, or a short piece ends with a conclusion that repeats it. **Mechanism.** School essays and helpful answers both end by summarizing. **Harm.** Redundant exposition drew 18% of professional writers' edits to AI paragraphs.[^13] Some knowledgeable readers learned more from text that left links to them.[^14] A later study found this only among less skilled readers who knew the subject, and skilled ones did better with the links in.[^15] For experts, cut definitions and keep connections.

**When the form is right.** Long documents, spoken instruction, safety steps and readers new to the subject.

**Before:** "Rosa will keep the phone line until September. In short, the library has chosen to retain telephone access for the time being."
**After:** "Rosa will keep the phone line until September."

**Maturity.** `human-observational`. **Test.** Delete the restatement and check recall among novices and experts.

### 8. Material that answers another question

**Symptom.** True sentences that do not help this reader. **Mechanism.** The topic was treated as the task. **Harm.** Relevance was the strongest predictor of copy editors' "slop" judgments, though only slightly ahead of density and tone, and only three editors took part.[^16]

**When the form is right.** Reference pages, where different readers need different lines.

**Before**, to a caller who asks whether the phone line is closing: "Text renewal began on March 3 and costs $900 a month. The phone line stays until September."
**After:** "Not yet. It stays open until September."

**Maturity.** `human-observational`. **Test.** Give each sentence to someone holding the reader's question and ask which ones they used.

### 9. The position that evaporates

**Symptom.** A recommendation becomes a survey of considerations. **Mechanism.** Models lean toward balance, and each revision softens the stance a little. **Harm.** Heavy model use came with nearly 70% more essays that took no side, and those writers reported no less satisfaction.[^17] The author loses a view without noticing. The effect on readers was not measured.

**When the form is right.** When the evidence really is divided, say so and name what would decide it.

**Before:** "There are several factors to weigh in considering the future of the phone line."
**After:** "Keep the phone line until September. Sixty-two of the people still calling could not find the text option."

**Maturity.** `human-observational`, for writers. **Test.** Ask a blind reader to state the author's position from the final text.

### 10. The voice polished away

**Symptom.** A signed piece loses its contractions, its "I" and its odd but exact words. **Mechanism.** Model revision pulls prose toward one polished register; asking it to preserve voice reduced the average change by 32% and left most of its direction intact.[^18] **Harm.** Heavy users felt less of their own voice in the result,[^17] and suggestions moved Indian writers toward Western styles.[^19] Whether readers mind is open.

**When the form is right.** Unsigned notices, shared manuals, or an author who wants the change.

**Before:** "It was determined that telephone service would be retained through September."
**After**, restoring Rosa's hypothetical original: "I'm keeping the phone line until September."

**Maturity.** `human-observational`, for writers. **Test.** Show the author both versions without labels and ask which one they would sign.

### 11. Inflated significance

**Symptom.** An ordinary event becomes pivotal or a testament to something. **Mechanism.** Promotional prose is plentiful, and importance is easier to assert than to show. **Harm.** Tone problems predicted "slop" judgments about as well as low density did.[^16] We found no test of inflation alone.

**When the form is right.** When the consequence is large and the next sentence proves it.

**Before:** "March 3 marked a pivotal moment in the library's journey toward digital inclusion."
**After:** "Text renewal began on March 3. It works only in English."

**Maturity.** `human-observational` for tone; `conjecture` for inflation. **Test.** Delete the claim of importance and see whether readers rank the event any lower.

## Group 3: common or notorious, with no reader harm shown

### 12. Performed hesitancy

**Symptom.** Hedges that name no source of doubt. **Mechanism.** Caution is applied evenly instead of where the evidence is thin. One study found performed hesitancy at twice the human density in model text.[^20] **Harm.** Probably, it hides the real uncertainty among decorative ones.

**When the form is right.** When the hedge says what is unknown.

**Before:** "It may be worth noting that overdue returns could potentially have been affected."
**After:** "We do not know whether overdue returns changed, because nobody measured them."

**Maturity.** `conjecture`. **Test.** Ask readers which statements they would rely on, then compare with the evidence.

### 13. Stock vocabulary

**Symptom.** "Delve," "crucial," "seamless," "tapestry." **Mechanism.** Raters probably taught it: people preferred summaries containing more of the overused words, 52.4% to 47.6%.[^21] **Harm.** Mostly suspicion among readers who know the list. "Nuanced" already seemed to repel raters in that study. The larger risk is swapping the word and leaving an empty sentence.

**When the form is right.** When it is the exact word. A crucial experiment decides between theories.

**Before:** "Text messaging has played a crucial role in renewals, with 1,140 in the first month."
**After:** "Patrons renewed 1,140 times by text in the first month."

**Maturity.** `conjecture` for harm. **Test.** Swap only the listed words and compare ratings among frequent and infrequent AI users.

### 14. Correcting a belief nobody holds

**Symptom.** "This isn't X. It's Y," where nobody proposed X. **Mechanism.** The figure lends emphasis without evidence. In one model family it ran at about twice the human rate in oratory, at the human rate in argument and journalism, and below it in informal answers.[^22] **Harm.** Plausibly, the reader has to process a denied idea for no gain.

**When the form is right.** When readers really do hold the first belief.

**Before:** "This isn't just a new way to renew. It's a new relationship with your library."
**After:** "You can now renew by text. You can also still call; the phone line stays until September."

**Maturity.** `conjecture`. **Test.** Compare versions among readers who do and do not hold the denied belief.

### 15. The reflex triad

**Symptom.** Three items appear whether or not there are three things to say. **Mechanism.** Rhythm sets the count. Models used the figure at nearly twice the expert rate.[^20] **Harm.** An unsupported third term dilutes the others, though no study we found shows it.

**When the form is right.** Often. When readers knew they were being sold to, impressions peaked at three positive claims.[^23]

**Before:** "Text renewal is popular, efficient and inclusive."
**After:** "Text renewal is popular: 1,140 renewals came in the first month. It works only in English."

**Maturity.** `conjecture`. **Test.** Demand a fact for each term, then compare supported pairs with padded triads.

### 16. Connectors and symmetry on autopilot

**Symptom.** "Moreover" opens a paragraph that adds nothing to the last one; every section has the same length, shape and bold label. **Mechanism.** A template replaces the argument's own order. **Harm.** The apparent structure tells the reader nothing about what matters most. The evidence is thin, and explicit links clearly help readers who know little.[^14]

**When the form is right.** Novice readers, and catalogs like this one, whose entries are meant to be looked up and compared.

**Before:** "The service costs $900 a month. Moreover, calls fell from 610 to 240. Additionally, 62 callers over 65 could not find the text option."
**After:** "The service costs $900 a month. Since it began, calls have fallen from 610 to 240. But 62 of the remaining callers, all over 65, could not find the text option."

**Maturity.** `conjecture`. **Test.** Remove the links and ask readers how the two facts relate.

### 17. Policing punctuation

**Symptom.** An editor strips dashes, adds errors or roughens rhythm so that a text will seem human. **Mechanism.** A population trend is mistaken for a fingerprint. **Harm.** Time goes to marks while higher entries go unfixed, and careful writers come under suspicion. General readers already lean on misleading cues such as contractions.[^24]

**When the form is right.** As declared house style. Echelon avoids em dashes, and that choice claims nothing about readers or authorship.

**Before:** "Their gonna keep the phone line til September, no joke."
**After:** "They will keep the phone line until September."

**Maturity.** `house-preference`. **Test.** Change only the punctuation and measure suspicion and quality separately.

## Using the ranking

Work from the top. Check people and facts, then ask what this reader needs to know, then make the wording plain, and only then look at rhythm and stock phrases. A draft that passes Group 1 and still sounds slightly formulaic will probably serve its reader. A draft scrubbed of every phrase in Group 3 can still be false.

The weakest claim here is the low rank of Group 3, which rests on missing studies. One experiment would settle much of it: take texts with identical propositions, vary the density of contrasts, triads and stock words, and measure comprehension, preference and trust among both frequent AI users and other readers. If tic-dense versions lose clearly with the facts held constant, this ranking should change.

## Sources

[^1]: Jenna Russell; Marzena Karpinska; Mohit Iyyer, "People who frequently use ChatGPT for writing tasks are accurate and robust detectors of AI-generated text" (2025). [EV-COMM-2026-AE58](../../evidence/EV-COMM-2026-AE58--frequent-ai-users-detect-ai-articles-very-accurately-other.md)
[^2]: Weixin Liang; Mert Yuksekgonul; Yining Mao; Eric Wu; James Zou, "GPT detectors are biased against non-native English writers" (2023). [EV-COMM-2026-EC9E](../../evidence/EV-COMM-2026-EC9E--detectors-misclassified-most-essays-by-non-native-english.md)
[^3]: Tuhin Chakrabarty; Jane C. Ginsburg; Paramveer Dhillon, "Readers Prefer Outputs of AI Trained on Copyrighted Books over Expert Human Writers" (2026). [EV-COMM-2026-7B66](../../evidence/EV-COMM-2026-7B66--expert-and-general-readers-disagree-about-prompted-ai.md)
[^4]: US Federal Trade Commission, "16 CFR Part 465: Rule on the Use of Consumer Reviews and Testimonials" (2026). [EV-COMM-2026-4FFF](../../evidence/EV-COMM-2026-4FFF--us-rule-bars-testimonials-from-people-who-do-not-exist-or.md)
[^5]: Alex Reinhart; Ben Markey; Michael Laudenbach; and others, "Do LLMs write like humans? Variation in grammatical and rhetorical styles" (2025). [EV-COMM-2026-6F1E](../../evidence/EV-COMM-2026-6F1E--instruction-tuning-pushes-models-toward-a-dense-noun-heavy.md)
[^6]: David M. Markowitz, "From complexity to clarity: How AI enhances perceptions of scientists and the public's understanding of science" (2024). [EV-COMM-2026-446E](../../evidence/EV-COMM-2026-446E--simpler-ai-written-science-summaries-improved-comprehension.md)
[^7]: Kowe Kadoma; Danaë Metaxa; Mor Naaman, "Generative AI and Perceptual Harms: Who's Suspected of using LLMs?" (2025). [EV-COMM-2026-0A4D](../../evidence/EV-COMM-2026-0A4D--suspicion-of-ai-use-tracks-lower-quality-ratings-and-hiring.md)
[^8]: M. Keenan; N. Karachiwalla; J. Koo; C. Mwangi; C. Breisinger; M. Kim, "Man vs. machine: Multi-country experimental evidence on the quality and perceptions of AI-generated research blog content" (2026). Abstract only. [EV-COMM-2026-4000](../../evidence/EV-COMM-2026-4000--for-research-blogs-ai-authorship-cost-little-and-disclosure.md)
[^9]: Grant Packard; Jonah Berger, "How Concrete Language Shapes Customer Satisfaction" (2020). Abstract only. [EV-COMM-2026-3C5E](../../evidence/EV-COMM-2026-3C5E--concrete-replies-raise-customer-satisfaction-and-purchases.md)
[^10]: Kobi Hackenburg; Ben M. Tappin; Luke Hewitt; and others, "The levers of political persuasion with conversational artificial intelligence" (2025). [EV-COMM-2026-2195](../../evidence/EV-COMM-2026-2195--checkable-information-predicts-persuasion-better-than.md)
[^11]: Matan Rubin; Joanna Z. Li; Federico Zimmerman; Desmond C. Ong; Amit Goldenberg; Anat Perry, "Comparing the value of perceived human versus AI-generated empathy" (2025). Abstract only. [EV-COMM-2026-32E5](../../evidence/EV-COMM-2026-32E5--the-same-empathic-words-are-worth-less-when-readers-think-a.md)
[^12]: Minghao Wu; Alham Fikri Aji, "Style Over Substance: Evaluation Biases for Large Language Models" (2023). [EV-COMM-2026-28A0](../../evidence/EV-COMM-2026-28A0--raters-forgave-factual-errors-more-readily-than-brevity-or.md)
[^13]: Tuhin Chakrabarty; Philippe Laban; Chien-Sheng Wu, "Can AI writing be salvaged? Mitigating Idiosyncrasies and Improving Human-AI Alignment in the Writing Process through Edits" (2024). [EV-COMM-2026-5BDB](../../evidence/EV-COMM-2026-5BDB--professional-writers-mostly-repair-phrasing-structure.md)
[^14]: Danielle S. McNamara; Eileen Kintsch; Nancy Butler Songer; Walter Kintsch, "Are Good Texts Always Better? Interactions of Text Coherence, Background Knowledge, and Levels of Understanding in Learning From Text" (1996). Abstract only. [EV-COMM-2026-F95E](../../evidence/EV-COMM-2026-F95E--explicit-connections-help-novices-and-can-cost-experts.md)
[^15]: Tenaha O'Reilly, Danielle S. McNamara, "Reversing the Reverse Cohesion Effect: Good Texts Can Be Better for Strategic, High-Knowledge Readers" (2007). Abstract only. [EV-COMM-2026-4DC8](../../evidence/EV-COMM-2026-4DC8--skilled-expert-readers-also-did-better-with-the-cohesive.md)
[^16]: Chantal Shaib; Tuhin Chakrabarty; Diego Garcia-Olano; Byron C. Wallace, "Measuring AI "Slop" in Text" (2026). [EV-COMM-2026-AC5E](../../evidence/EV-COMM-2026-AC5E--copy-editors-slop-judgments-track-relevance-density-and.md)
[^17]: Marwa Abdulhai; Isadora White; Yanming Wan; and others, "How LLMs Distort Our Written Language" (2026). [EV-COMM-2026-D35E](../../evidence/EV-COMM-2026-D35E--heavy-model-use-neutralizes-the-writer-s-stance-and-voice.md)
[^18]: Tom van Nuenen, "Voice Under Revision: Large Language Models and the Normalization of Personal Narrative" (2026). [EV-COMM-2026-C5DF](../../evidence/EV-COMM-2026-C5DF--model-rewriting-normalizes-personal-narrative-even-when.md)
[^19]: Dhruv Agarwal; Mor Naaman; Aditya Vashistha, "AI Suggestions Homogenize Writing Toward Western Styles and Diminish Cultural Nuances" (2025). Abstract only. [EV-COMM-2026-57C6](../../evidence/EV-COMM-2026-57C6--ai-suggestions-moved-indian-writers-toward-western-styles.md)
[^20]: Asim D. Bakhshi, "Saying More Than They Know: A Framework for Quantifying Epistemic-Rhetorical Miscalibration in Large Language Models" (2026). Abstract only. [EV-COMM-2026-3557](../../evidence/EV-COMM-2026-3557--models-use-tricolon-and-performed-hesitancy-more-than.md)
[^21]: Tom S. Juzek; Zina B. Ward, "Word Overuse and Alignment in Large Language Models: The Influence of Learning from Human Feedback" (2025). [EV-COMM-2026-9630](../../evidence/EV-COMM-2026-9630--raters-slightly-prefer-the-words-that-models-overuse.md)
[^22]: Federico Boggia, "Artificial Epanorthosis: Why large language models overuse a classical rhetorical figure, and how to mitigate it" (2026). Abstract only. [EV-COMM-2026-068C](../../evidence/EV-COMM-2026-068C--contrast-by-correction-is-miscalibrated-by-genre-overused.md)
[^23]: Suzanne B. Shu; Kurt A. Carlson, "When Three Charms but Four Alarms: Identifying the Optimal Number of Claims in Persuasion Settings" (2014). Abstract only. [EV-COMM-2026-9DFF](../../evidence/EV-COMM-2026-9DFF--three-positive-claims-can-be-the-best-number-when-the.md)
[^24]: Maurice Jakesch; Jeffrey T. Hancock; Mor Naaman, "Human heuristics for AI-generated language are flawed" (2023). Abstract only. [EV-COMM-2026-8417](../../evidence/EV-COMM-2026-8417--general-readers-use-flawed-cues-for-ai-authorship.md)
