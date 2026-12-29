---
title: Marketing Copywriting Playbook
status: draft
---

# Marketing Copywriting Playbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

If you have a day to improve a page, spend the morning deciding who it is for and what you can prove. Spend what remains on sentences. Editing the headline first feels productive. We think it is the wrong place to start, although no study we found compares it with fixing the offer.

The clearest test comes from Upworthy, which ran thousands of randomized headline experiments. In a preregistered analysis, a model built from emotion, pronouns, length and readability picked the better of two headlines 54.42 percent of the time,[^1] and stayed under 60 even for the pairs with the widest gap in clicks. Some features had real average effects, such as a 2.3 percent relative gain for each negative word,[^2] but on a click rate near 1 percent that is a sliver, and a sliver of attention rather than of sales.

Wording can still move clicks. A small audio company tested two phrasings of one Facebook slogan and got 1.66 percent against 1.30.[^3] A model trained on a sender's own past experiments rewrote email subject lines that then drew 32 percent more clicks than unaided experts' lines, while a much larger general model gave no improvement.[^4] Money is harder. In one testing vendor's pooled store experiments, rewording calls to action changed revenue per visitor by an average of minus 0.3 percent, with an interval from minus 0.6 to zero.[^5] So wording sometimes matters a good deal for the click and usually little for the purchase. For long-term trust I found almost no direct measurement.

## The order of work

**Offer and proof come first.** In a choice experiment with 133 buyers of market research, reputation for expertise in the specific kind of work and personal relationship carried the decision, price counted against, and brand did not matter in the final choice (EV-PME-I-2026-0032). When Yelp gave restaurants free advertising at random, the better-rated ones gained more (EV-PME-B1-2026-0005). Grade: `human-observational` for services, since stated choices are not purchases.

**Audience and distribution come second.** eBay found that ads on its own brand name had no measurable short-term benefit, because the people clicking were already on their way.[^6] Before crediting a page for a good month, ask who arrived. Grade: `human-causal` for search advertising, `conjecture` for a little-known consulting firm, where being found may be worth much more.

**What you claim comes third, and how you phrase it comes last.** Fifty-nine experiments on political ads found small effects whatever the message,[^7] so do not expect a cleverer angle to rescue a weak offer. The exception is confusion. If readers cannot tell what you sell, fixing the wording moves to the front. Grade: `conjecture`; I found no experiment that varied offer, audience and wording together.

## Positioning before wording

Positioning decides which alternative the reader compares you with. Three are open to Echelon today.

| Position | Compared with | What a stranger can check now | What blocks it |
|---|---|---|---|
| Record-keeping and checks for teams using coding agents | Convention, prompt files, a custom CI script | Praxis is public and documents what its validation rejects | Commercial use needs a separate license; the tool is labeled as under evaluation; no outside user results in the sources read |
| Diagnosis of troubled systems | Consultancies, internal review | The method is public | Case studies withheld for lack of a source record |
| A complete engineering system around AI | Large platform vendors | Many public repositories | Nobody can evaluate ten products at once |

Lead with the first. It is narrow and a reader can inspect it this afternoon, although a company needs a commercial license before using it at work. Say so on the page. This is a `conjecture` until buyers are interviewed, and it fails if they feel no pain there.

## The claim ladder

Every important claim should answer four questions in order. What happens? How? Where can I see it? When does it not hold?

> **Claim.** Praxis fails your build when a research record is malformed, duplicated, or points at something that does not exist.
> **Mechanism.** It checks front matter, identifiers, references and generated registries, and installs a CI workflow that runs those checks.
> **Proof.** The rules are listed in the public README. Read them before you install anything.
> **Limit.** These are checks on the record. They cannot tell you whether the finding inside it is true. Praxis is source available for noncommercial use, and commercial use needs a separate license from Echelon Foundry. It is still under evaluation, so measure it against your current practice.

Compare "Praxis brings trust and accountability to AI-driven engineering." Nobody could disagree with that, or check it.

The ladder matters because concreteness persuades whether or not it is deserved. Statements with the same content were judged more likely to be true when worded concretely,[^8] and readers chose headlines with a digit more often than the same number spelled out.[^9] Be specific only with the proof in hand.

We are least sure of the limit rung. An analysis of 323 television ads found that an overly honest message can hurt sales, especially for pleasure goods.[^10] A buyer who will test the product finds the limit anyway, but treat the rung as `practitioner` advice, and drop limits that would change no one's decision.

## The homepage hero, honestly

The current hero reads (`echelon-foundry/src/pages/index.html`, commit f468777):

> AI made software faster. We're engineering what makes it trustworthy.
>
> We got tired of asking AI to engineer software and hoping it did the right thing. So we started building the system around it. Echelon Foundry connects diagnosis, explicit state, governed execution, security, quality, browser architecture, verification, evidence, and communication into an engineering environment designed for serious work.

The headline has a real contrast, "we're engineering" admits that the work is unfinished, and the second paragraph opens with a believable irritation. Then the third sentence lists nine abstractions and the reader learns nothing from any of them. I still cannot say whether Echelon sells software, advice or both. "Trustworthy" promises the outcome the company is trying to reach, and the page offers no result that shows it.

The best line is buried near the bottom. Here is an alternative that leads with it, using facts already on the site:

> **"The agent said it was done" is not an engineering control.**
>
> Echelon Foundry builds the controls that sit around AI coding tools: what an agent is allowed to do, how its work gets checked, and what evidence is left for the person who has to approve it. They are still being built, for startups, nonprofit technology teams, financial platforms and internal engineering groups.
>
> **Book a working session**
> A short call about what is at stake. You will have clear next actions within 48 hours.

The details under the button come from `src/pages/contact.html`. The rewrite loses the original's sweep, and it still does not say whether this is a product or a service. No sentence can settle what the company has not decided. Grade: `house-preference`. Nothing here is approved for publication.

## Headlines

Write the headline after the page, as a prediction of it. Show it alone to a few intended readers and ask what they expect to find. If they are wrong, it misleads even when every word is accurate.

> **Before:** The surprising truth about AI and root cause analysis
>
> **After:** We tested our diagnostic framework on an AI model. It made no measurable difference.

Plain words are the best-supported stylistic choice, with field experiments at two publishers behind them.[^11] Professional writers in that study did not share the preference, so your own ear is a poor instrument here. Grade: `human-causal` for news clicks, `human-observational` at most for a B2B page.

Teasing headlines can win a test and lose the reader. Across more than 500 WeChat accounts, traffic rose with the number of clickbait headlines up to a point and then fell,[^12] and Google found that people learn to ignore ads after poor ones.[^13] Neither was a business like Echelon's.

## The landing page and its button

One page should serve one decision by one reader. Put the claim, the proof and the next step where someone who stops early will still meet all three.

A button should state a commitment, because the reader's real question is what the click will cost. "Start a diagnostic" and "Book a working session" now lead to the same contact page. Choose one name and state the duration, what to bring and what comes back. In online shops, rewording such as "contact us" to "get a quote" did not raise revenue.[^5] We do not know whether that holds for a consulting page. Stating the duration and what comes back is `conjecture`. It fails when the offer itself is vague.

Real scarcity and visible use by other customers averaged gains of 2.9 and 2.3 percent in the same vendor's data. Use them when they are true. A countdown on an offer that does not end is a deceptive pattern the Federal Trade Commission names,[^14] and invented reviews can cost up to $53,088 per violation.[^15]

## Pages for engineers and for the people who sign

An engineer wants to know what a tool does to the repository, what it refuses, and how to remove it. Show the command before the argument. An executive wants to know what risk falls, what the team must give up, and what happens if the vendor disappears. Write two pages.

> **Developer page, before:** Praxis empowers teams with seamless, evidence-driven governance.
>
> **After:** `praxis init` installs work tracking, research records and a CI check in your repository. `praxis verify` tells you whether the installation is intact, and `praxis doctor` names the fix if it is not. You do not need Node.js or a machine-wide .NET runtime. Praxis is source available for noncommercial use, and commercial use needs a separate license from Echelon Foundry. It is still under evaluation, so measure it against your current practice.

Visible sales technique is costly with this audience. Awareness of a persuasion attempt dampens it, more so when the product is unfamiliar and the reader is experienced.[^16] In a survey of 1,862 technology buyers, vendor collateral came last among resources consulted,[^17] but the publisher sells customer reviews, so discount it. Grade: `practitioner`.

## Case studies

Echelon has already done the hardest part. Its site repository holds four case studies that are not published, because no record in the repository documents the engagements, and the build stops if a published one names no source (`src/case-studies/README.md`). That gate says more for the company than the withheld pages would.

When a record exists, give the source, the situation, what was done, what changed and who measured it, what else could explain the change, and what did not work.

> [Hypothetical] Release lead time fell from nine days to five in the quarter after the change. A hiring freeze ended in the same quarter, so we cannot say how much of the improvement was ours.

Published successes are selected, so study failures. The U.S. anti-drug campaign aimed at young people was evaluated from 1999 to 2004; most analyses found no effect, and at one round more exposure predicted weaker anti-drug norms.[^18] Counting impressions would have hidden that. Then there is accessiBe, which said its AI tool could make any website compliant with accessibility guidelines. Regulators alleged that the claim was false, misleading or unsubstantiated, and the company paid $1 million.[^19] Conversion data would not have caught the problem.

## Newsletters, outreach and proposals

A newsletter should teach one thing each time, including things that cost you something to admit. Echelon has such a story in public, here drawn from the `echelon-diagnostic-framework` README and comparative report (commit 2ec513e):

> We built a framework for diagnosing faults and asked whether it makes an AI model better at the job. We fixed the test in advance: 1,080 runs, comparing it with other methods and with none, on 24 cases held back until the end. The framework made no measurable difference. Raising the model's reasoning effort one step did more and cost less.
>
> The test used synthetic cases and one model family, and no human analysts took part. The framework may still help people state a diagnosis and argue with it. We have not tested that, so we do not claim it.

I expect that passage to help Echelon's credibility (`conjecture`). It also creates an obligation: the homepage says EDF is where the Echelon system starts, and a reader could infer an advantage for AI diagnosis that the company's own tests contradict.

For outreach, respond to what the person said. Concrete replies raised satisfaction and purchases in service conversations, apparently because they showed someone was listening.[^20] A first name in the subject line once raised opens and later did not.[^21] Tone did little: across 16,880 workplace emails, AI rewrites changed the tone and left reply rates flat (EV-PME-G-2026-0033). Write only to people with a reason to hear from you, and honor refusals (EV-PME-A-2026-0053).

A proposal should open with the client's problem in their own words, then the decision you need, the price, and what would make you stop. Use stories only as examples. Readers absorbed in one report fewer critical thoughts,[^22] and the client will start thinking again in month two.

## Sameness, names and taglines

In a randomized study, people working with an AI agent made 50 percent more ads per worker with better-rated text, and the ads resembled one another more; field results were similar to those of human teams.[^23] Whether B2B buyers now trust polished copy less remains a hypothesis (HY-PME-2026-0010). Demographic tailoring is no escape: LLM-personalized ads did not significantly beat plain ones on Meta.[^24]

Taglines involve a trade. The words that make a slogan likable, short and common and abstract, make it less memorable.[^3] An unknown company should probably choose memory. One candidate is "Praxis: evidence before done." It has not been tested or searched for trademark conflicts, and it is not cleared for use.

## The claim check

U.S. policy requires a reasonable basis before an objective claim is published, including what readers infer.[^25] So the editor lists every claim, stated or implied, and records for each one the source file, the commit or date, the exact scope, and the person who checked it. When the source changes, the claim expires. If the source cannot be opened, the sentence goes. These five should fail:

| Draft (hypothetical) | Fault | Ruling |
|---|---|---|
| "Our framework, tested in 1,080 runs" | Misleading headline: true, and hides a null result | State the result or drop the number |
| "Trusted by leading engineering teams" | Unverifiable: no teams named | Delete |
| "Cuts defects 40 percent" | Metric ambiguity: whose defects, against what, for how long? | Hold until baseline and period are given |
| "Only three places left this month" | Fake scarcity unless a calendar shows it | Delete, or cite the calendar |
| "The most rigorous AI governance system" | Unjustified superiority: no comparison made | Replace with one checkable behavior |

The workflow is `practitioner` grade and slow. It suits public claims and would strangle a quick email.

## What to measure

Do not split-test the button. Assuming 2 percent of visitors click, detecting a 10 percent relative improvement takes about 80,700 visitors in each version at the usual thresholds. Even at firms with that traffic, only about 10 to 20 percent of experiments commonly succeed,[^26] and advertising returns are harder still to pin down.[^27] Measure what a small firm can observe: whether ten qualified readers can say what you sell and what it will not do, and whether the people who call are people you can help.

The weakest claim in this playbook is that stating a limit raises qualified interest. The closest sales evidence we found leans the other way. To settle it, randomize engineering leaders to two Praxis pages that differ only in the limit rung. Measure whether they can state what the tool cannot do, would evaluate it, and believe a separate claim on the page. If comprehension stays flat, or willingness to evaluate falls without any gain in belief, take the rung out.

## Sources

[^1]: Kristina Gligorić; George Lifchits; Robert West; Ashton Anderson, "Linguistic effects on news headline success: Evidence from thousands of online field experiments (Registered Report)" (2023). [EV-COMM-2026-7A79](../../evidence/EV-COMM-2026-7A79--linguistic-features-barely-predict-which-headline-wins.md)
[^2]: Claire Robertson; Nicolas Pröllochs; Kaoru Schwarzenegger; Philip Pärnamets; Jay Van Bavel; Stefan Feuerriegel, "Negativity drives online news consumption" (2023). Abstract only. [EV-COMM-2026-F0DE](../../evidence/EV-COMM-2026-F0DE--negative-words-raise-headline-clicks-by-about-two-percent.md)
[^3]: Brady T. Hodges; Zachary Estes; Caleb Warren, "Intel Inside: The Linguistic Properties of Effective Slogans" (2023). [EV-COMM-2026-EEBF](../../evidence/EV-COMM-2026-EEBF--slogans-people-like-and-slogans-people-remember-use.md)
[^4]: Panagiotis Angelopoulos; Kevin Lee; Sanjog Misra, "Causal Alignment: Augmenting Language Models with A/B Tests" (2026). Abstract only. [EV-COMM-2026-BDAA](../../evidence/EV-COMM-2026-BDAA--a-model-trained-on-a-firm-s-own-tests-beat-unaided-experts.md)
[^5]: Will Browne; Mike Swarbrick Jones (Qubit Digital), "What works in e-commerce - a meta-analysis of 6700 online experiments" (2017). [EV-COMM-2026-AFE7](../../evidence/EV-COMM-2026-AFE7--rewording-calls-to-action-did-not-raise-revenue-on-average.md)
[^6]: Thomas Blake; Chris Nosko; Steven Tadelis, "Consumer Heterogeneity and Paid Search Effectiveness: A Large-Scale Field Experiment" (2015). Abstract only. [EV-COMM-2026-3880](../../evidence/EV-COMM-2026-3880--paid-search-looked-effective-because-buyers-were-already.md)
[^7]: Alexander Coppock; Seth J. Hill; Lynn Vavreck, "The small effects of political advertising are small regardless of context, message, sender, or receiver: Evidence from 59 real-time randomized experiments" (2020). Abstract only. [EV-COMM-2026-EF67](../../evidence/EV-COMM-2026-EF67--persuasive-message-effects-stayed-small-whatever-the-message.md)
[^8]: Jochim Hansen; Michaela Wänke, "Truth From Language and Truth From Fit: The Impact of Linguistic Concreteness and Level of Construal on Subjective Truth" (2010). Abstract only. [EV-COMM-2026-4422](../../evidence/EV-COMM-2026-4422--the-same-statement-seems-truer-when-phrased-concretely.md)
[^9]: Ellen M. Peters; David M. Markowitz; Brittany L. Shoots-Reinhard; Maxwell Ely, "Numerals in news headlines act as an information-gateway signal, increasing engagement, perceived informativeness, and memory" (2026). Abstract only. [EV-COMM-2026-B479](../../evidence/EV-COMM-2026-B479--a-numeral-in-a-headline-raises-clicks-and-recall.md)
[^10]: Maren Becker; Nico Wiegand; Werner J. Reinartz, "Does It Pay to Be Real? Understanding Authenticity in TV Advertising" (2018). Abstract only. [EV-COMM-2026-E352](../../evidence/EV-COMM-2026-E352--overly-honest-advertising-can-hurt-sales.md)
[^11]: Hillary C. Shulman; David M. Markowitz; Todd Rogers, "Reading dies in complexity: Online news consumers prefer simple writing" (2024). Abstract only. [EV-COMM-2026-9A64](../../evidence/EV-COMM-2026-9A64--general-readers-prefer-simpler-headlines-professional.md)
[^12]: Wenping Zhang; Wei Du; Yiyang Bian; Chih-Hung Peng, "Seeing is not always believing: an exploratory study of clickbait in WeChat" (2020). Abstract only. [EV-COMM-2026-CAA1](../../evidence/EV-COMM-2026-CAA1--clickbait-buys-traffic-then-costs-it.md)
[^13]: Henning Hohnhold; Deirdre O'Brien; Diane Tang, "Focusing on the Long-term: It's Good for Users and Business" (2015). Abstract only. [EV-COMM-2026-DF5B](../../evidence/EV-COMM-2026-DF5B--landing-page-quality-shapes-whether-people-keep-clicking.md)
[^14]: U.S. Federal Trade Commission, "FTC Report Shows Rise in Sophisticated Dark Patterns Designed to Trick and Trap Consumers" (2022). [EV-COMM-2026-F387](../../evidence/EV-COMM-2026-F387--false-urgency-is-a-named-deceptive-pattern.md)
[^15]: U.S. Federal Trade Commission, "FTC Warns 10 Companies About Possible Violations of the Agency's New Consumer Review Rule" (2025). [EV-COMM-2026-BEAC](../../evidence/EV-COMM-2026-BEAC--fabricated-testimonials-carry-civil-penalties.md)
[^16]: Martin Eisend; Farid Tarrahi, "Persuasion Knowledge in the Marketplace: A Meta-Analysis" (2021). Abstract only. [EV-COMM-2026-689B](../../evidence/EV-COMM-2026-689B--noticing-the-sales-attempt-dampens-persuasion-but-does-not.md)
[^17]: TrustRadius; HG Insights, "2026 B2B Buying Disconnect Report, as summarized by its publisher" (2026). metadata-only. [EV-COMM-2026-2358](../../evidence/EV-COMM-2026-2358--buyers-report-consulting-vendor-collateral-last.md)
[^18]: Robert Hornik; Lela Jacobsohn; Robert Orwin; Andrea Piesse; Graham Kalton, "Effects of the National Youth Anti-Drug Media Campaign on Youths" (2008). Abstract only. [EV-COMM-2026-3742](../../evidence/EV-COMM-2026-3742--a-large-national-campaign-can-miss-or-backfire.md)
[^19]: U.S. Federal Trade Commission, "FTC Approves Final Order Requiring accessiBe to pay $1 Million" (2025). [EV-COMM-2026-AF64](../../evidence/EV-COMM-2026-AF64--accessibe-an-absolute-product-claim-became-a-one-million.md)
[^20]: Grant Packard; Jonah Berger, "How Concrete Language Shapes Customer Satisfaction" (2020). Abstract only. [EV-COMM-2026-3C5E](../../evidence/EV-COMM-2026-3C5E--concrete-replies-raise-customer-satisfaction-and-purchases.md)
[^21]: Laurens Defau; Alexander Zauner, "Personalized subject lines in email marketing" (2023). Abstract only. [EV-COMM-2026-A605](../../evidence/EV-COMM-2026-A605--first-name-personalization-stopped-working.md)
[^22]: Tom van Laer; Ko de Ruyter; Luca M. Visconti; Martin Wetzels, "The Extended Transportation-Imagery Model: A Meta-Analysis of the Antecedents and Consequences of Consumers' Narrative Transportation" (2014). [EV-COMM-2026-84BA](../../evidence/EV-COMM-2026-84BA--being-absorbed-in-a-story-goes-with-changed-attitudes-and.md)
[^23]: Harang Ju; Sinan Aral, "Collaborating with AI Agents: A Field Experiment on Teamwork, Productivity, and Performance" (2026). [EV-COMM-2026-3D45](../../evidence/EV-COMM-2026-3D45--ai-assisted-ads-had-better-text-more-sameness-and-similar.md)
[^24]: Asmaa El fraihi; Nardjes Amieur; Béatrice Roussillon; Oana Goga, "How Persuasive Are LLMs in the Wild? Assessing Personalized Ads in Real-World Delivery" (2026). Abstract only. [EV-COMM-2026-04E1](../../evidence/EV-COMM-2026-04E1--personalized-llm-ads-did-not-beat-plain-ones-in-live.md)
[^25]: U.S. Federal Trade Commission, "FTC Policy Statement Regarding Advertising Substantiation" (1984). [EV-COMM-2026-A4DC](../../evidence/EV-COMM-2026-A4DC--u-s-law-treats-an-objective-claim-as-a-promise-that-proof.md)
[^26]: Ron Kohavi; Nanyu Chen, "False Positives in A/B Tests" (2024). Abstract only. [EV-COMM-2026-E403](../../evidence/EV-COMM-2026-E403--most-a-b-tests-fail-so-many-reported-wins-are-false.md)
[^27]: Randall A. Lewis; Justin M. Rao, "The Unfavorable Economics of Measuring the Returns to Advertising" (2015). Abstract only. [EV-COMM-2026-26E0](../../evidence/EV-COMM-2026-26E0--even-huge-experiments-struggle-to-measure-advertising.md)
