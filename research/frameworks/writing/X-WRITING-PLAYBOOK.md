---
title: X Writing Playbook
status: draft
---

# X Writing Playbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

The hard problem on X is keeping a claim true while making it small. Most advice treats brevity as the goal. For professional writing the goal is a sentence that is still accurate when someone screenshots it, and brevity is the constraint under which you reach it.

## Assume the post is all they will read

In a month of Twitter data, 59% of shared news links were never clicked by anyone {{F-14}}. On Facebook, about three quarters of forwarded links had not been opened by the person forwarding them {{F-15}}. Neither study concerns professional posts, but the consequence is easy to accept: a caveat that lives only behind the link does not exist for most readers. The post must carry its own limit.

That rules out a familiar move, in which the post makes the large claim and the article takes it back. *Maturity: human-observational for the reading behavior; conjecture that professionals behave the same way.*

## How much to cut

In a controlled experiment, people shortened 250-character tweets while keeping the essential information, and others judged which version would be shared more. Shorter versions won up to a cut of 30% to 40%, and the best were only 10% to 20% shorter {{F-13}}. Yet when the same author posted two versions of the same link, the longer and more informative one tended to be shared more {{F-02}}. The two findings measure different things, a guess in one case and actual retweets in the other, and they agree on something practical. Remove words that carry nothing, then stop.

So cut in this order: throat-clearing, intensifiers, a second example, background the reader has. Never cut the population, the comparison, the word "not" or the fact that you are describing your own product. If the claim will not fit without losing one of these, it is too large for a post. *Maturity: human-causal for predicted sharing of general tweets; house preference for the protected items.*

A number is often the cheapest qualification. In experiments with 5,780 people, stating uncertainty reduced trust only slightly, and the loss came mostly from verbal hedges {{F-16}}. A review of 48 experiments found no negative effects for quantified ranges {{F-17}}. "In 3 of 40 repositories" is shorter than "in some cases, although results may vary," and it tells the reader more. The same review found that presenting a matter as a dispute among experts never helped, so do not call a measured limit a controversy.

## A finding, compressed three ways

The source says that the Echelon Diagnostic Framework (EDF) did not improve diagnoses made by language models in three preregistered benchmarks, and that its value to people is untested.

The promotional version, 153 characters:

> We put our diagnostic framework through rigorous preregistered testing. The results surprised even us. Here is what every engineering leader should know.

It withholds the result to earn a click. The blunt version, 61 characters:

> We benchmarked our own diagnostic framework. It doesn't work.

This one sounds honest and is false, since the tests did not involve people. Compression in the direction of modesty is still distortion. The third version uses 197 of 280 characters, counting the link:

> We ran three preregistered benchmarks of our own diagnostic framework, EDF, on synthetic cases with one model family. It did not improve the diagnoses. Whether it helps people is still untested. [link]

It names what was tested, on what, with what result, and the inference the reader must not draw. "Our own" does the work of a disclosure. It has room for the two limits that matter, synthetic cases and one model family, and our first draft left them out.

The same discipline applies to other people's research. "Longer LinkedIn posts get 24% more engagement" takes 46 characters and invites a false conclusion. This takes 219:

> Within the same author's posts, a LinkedIn post twice as long drew 24% more reactions and comments. Observational preprint, June 2025 to Feb 2026; nobody measured whether readers understood more. [link]

## Single post, thread or article

Ordinary posts hold 280 weighted characters. Any link counts as 23, an emoji as 2, and a Chinese, Japanese or Korean character as 2 {{F-08}}. Longer posts of up to 25,000 characters have been available on paid tiers, and press reports say long-form Articles opened to all users on December 25, 2026 {{F-26}}. X's own help pages refused access when we checked on December 29, so confirm the longer limits in the composer.

Because length is now mostly a choice, a thread needs a better reason than running out of room. Use a **single post** for one claim with its limit. Use a **thread** when the argument has steps that a reader could accept or reject separately, such as a method, a result and a consequence. Use an **article** when the steps make sense only together. Use a **running thread** for research in progress, where each addition is dated and later posts correct earlier ones by name. *Maturity: conjecture.*

Whatever the form, write each post in a thread so that it is true alone. People meet the third post first, through a reply or a repost. That means repeating the subject where an essay would say "it," and never ending a post on a setup. Here is a thread built from the EDF finding. The first post is the version above. The rest follow:

> EDF asks for observations, competing hypotheses, evidence, contradictions and unknowns, each recorded separately. In our three preregistered benchmarks, language models diagnosed no better with it.

> The benchmarks tested models from one family on synthetic cases. We have not yet tested whether EDF helps a person diagnose better, so they are no evidence for that and none against it.

> Until someone does, we should describe EDF by what it makes an analyst write down, and link the negative result wherever we describe it: [link]

The posts use between 158 and 197 characters. The third post answers the objection a supporter would raise, and the fourth says what changes. It is worded as a proposal because this is an example, and the owner has not approved it.

An **argument** in this form should put its strongest objection in the thread and answer it, instead of waiting for a reply to raise it. An **evidence** post needs the source and what you read of it. A **concise explanation** should define one term and use it once.

## What the published ranking code does and does not say

X publishes code for its For You feed, with notable updates as recent as October 26, 2026. It predicts, for each viewer, how likely that person is to like, reply, share, linger, mute or report, and adds the weighted predictions {{F-09}}. Later steps reduce the score of an author's repeated posts and of posts from accounts the viewer does not follow. Posts older than 48 hours are filtered out before scoring.

Many guides turn the weights into recipes, such as "a reply is worth seven likes." The code comments say this reading is wrong, because the weights multiply predicted probabilities for one viewer and not counts. Some rules and prompts are withheld, and production settings may differ. The defensible conclusion is modest: the same words will be shown differently to different people for reasons outside the words. Treat reach as information about distribution. *Maturity: official description of the system; the conclusion is ours.*

## Tone under pressure

Moral and emotional words go with more sharing. The pooled estimate is 13% more shares for each such word in political posts {{F-11}}. An independent group had shown that, in several datasets, counting the letters X, Y and Z predicted sharing about as well {{F-12}}. The newer analysis disputes that. Either way, the result concerns political messages and shares. It is no reason to call a colleague's design choice a disgrace. In an audit of Twitter, engagement ranking amplified anger while readers said they valued its political posts less than those in a plain chronological feed {{F-10}}.

Addressing the reader as "you" and writing as "I" showed no reliable effect on sharing in same-author comparisons {{F-02}}. Use "I" for what the named author did and believes, with their approval, and "we" only when an organization stands behind the claim.

Quote sparingly and exactly. A quotation shortened to fit must keep its meaning, must mark the cut, and must be checked against the original. If you cannot fit the sentence that qualifies the quotation, paraphrase and link.

## When this advice fails

It fails for live conversation, where a bounded claim in every reply reads like a legal notice. It fails for jokes. It fails when speed matters more than completeness, as in an incident notice, where the right post says what is known, what to do and when the next update comes. And a perfectly bounded post on an account nobody follows will still go unread.

## The weakest claim here

The weakest claim is that whole posts, each true alone, make a better thread. Repetition has a price, and a reader who takes the thread in order may understand less because the connections have been cut. To settle it, write ten findings as both kinds of thread. Show one group a single random post and ask whether it is accurate and what it means. Show another group the full thread and test what they understood. If the self-contained version does not reduce misreading in the first group, or lowers understanding in the second, the rule should go.
