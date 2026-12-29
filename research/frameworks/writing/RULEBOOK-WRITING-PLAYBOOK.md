---
title: Rulebook writing playbook
status: draft
---

# Rulebook writing playbook

*Drafted by a language model from the cited records. No person has reviewed it yet.*

Spend your next hour of revision on what the rulebook does not say. Polishing unclear sentences comes second. In the one controlled study we found of people learning games from a rulebook alone, play stopped 50 times across 24 sessions. By our sum of its table, 21 of those stops came from a case the rules never covered, 14 from ambiguous wording, 9 from a missing component and 6 from a contradiction.[^1] That is 12 players and rulebooks drafted by AI, in a preprint by the makers of one of the systems, so treat the proportions as a lead. (`human-causal` for the gap between the two systems; `human-observational` for the mix of faults.)

The rest of this playbook uses a real text: Aevor, Playtest Edition 1, a tabletop roleplaying game set in Chicago in 1927. References such as `rules/rules.md:49` give file and line under `design/playtest/edition-1/` in the public Aevor repository, at commit `b3ec635`. No mechanics are invented here. Where the text leaves a question open, we say so and leave it for the game's owner.

## What kind of evidence the table reports are

**Every Aevor table test so far is a simulation.** AI sessions played the game master and each of the players. The project's own register says it plainly: "No person has played PE1" (`reports/testing-register.md:3`). The tests are good at finding gaps and contradictions. They are poor evidence about boredom or confusion, because the readers are the same kind of AI that wrote the text (`reports/readiness-report.md:61`). The present author is also an AI. Everything below that rests on the tables[^2] is `model-judged`.

## Five things the tables got wrong, and why

**They could not tell which bonuses add up.** At table C four players asked (`reports/blind-table-c.md:92`). Each bonus had its own rule. The question lived between the rules, where no sentence did. The edition now answers it at the point of use: a friend's help and a rope tied beforehand "are the same +3," while the World card's +3 is separate, "so the two together give +6" (`rules/rules.md:49`). The repair names a pair of real things and gives the total. When you own several rules that touch one number, write the sentence that combines them, and include a sum.

**They met one word doing two jobs.** The edition lets you hold a person, and keep holding without another roll (`rules/rules.md:116`). The first adventure lets you hold a chain. One simulated game master applied the first rule to the second thing, which switched off the adventure's main danger for the whole game (`reports/blind-table-e.md:94`). The adventure now says, "Unlike holding a person, holding it again takes another roll" (`adventure/warehouse-gm.md:223`). That works. A different verb might have needed no repair. The glossary still lists two meanings for Pressure (`glossary.md:48` and `:49`), and gives Threat and Harm a second meaning as card timings (`:61`, `:32`). When you cannot rename, contrast the two uses in the sentence where a reader will be tempted.

**They found a rule in one file and its opposite in another.** This is the most instructive case, and we rewrite it below.

**They asked whom the word "you" leaves out.** "If your total is short of the target, you may spend 1 Resolve to roll another die" (`rules/rules.md:56`). May a friend who is helping spend theirs? One player asked twice, and the game master ruled no (`reports/blind-table-j.md:96`). At another table a player was never told that her Resolve could not go on a friend's roll (`reports/blind-table-i.md:20`). In a game where friends can play cards on each other's rolls (`rules/rules.md:180`), the question is natural. We searched the rules, game master rules, glossary and FAQ and found no answer. **Question for the owner: may a helper spend Resolve on a friend's roll?** "You" is a friendly word that does not say who is excluded.

**They forgot rules that were perfectly clear.** You can hold three Agency cards (`rules/rules.md:178`). The simulated game master let players hold four at two tables (`reports/blind-table-e.md:18`, `reports/blind-table-h.md:21`). An opponent's right to cancel a player's Resolve was forgotten twice, once at a moment that could have changed the ending (`reports/blind-table-f.md:86`, `reports/blind-table-h.md:19`). Rewriting those sentences would be wasted work. Put the limit where the act happens: on the card back, beside the draw instruction, in the opponent's row. Before revising any rule that was broken, find out whether the reader misread it or never thought of it.

## Write the rule and its exception together

The Agency card called Buy Us Time reads (`cards/cards.json:570`):

> *Before.* Say what holds it back. One threat doesn't happen until the end of the next exchange. It is still coming, and whoever is behind it makes no new threat before then.

It is crisp, and it assumes that somebody is behind the threat. When the threat was a swinging chain, tables G, H and I each reported a clash or invented a ruling (`reports/blind-table-g.md:97`, `reports/blind-table-h.md:104`, `reports/blind-table-i.md:99`). The edition has since settled it, in the game master's file: a held swing comes back "as one of that exchange's swings, whatever the card says about new threats" (`gm/gm-rules.md:143`). The ruling is sound, but the player holds the card. They will plan around words that the game master has permission to overrule.

> *After.* Say what holds it back. One threat doesn't happen now. It happens at the end of the next exchange.
>
> **If a person is behind it,** they make no new threat before then.
>
> **If it isn't a person,** such as a swinging chain, you hold back one swing. It returns as one of the next exchange's swings. With a clock, such as a spreading fire, you hold back one tick.

The revision adds no mechanics. It moves the exception to the place where the decision is made, and gives a test, person or not, in place of a list. It more than doubles the text of a small card, which may not fit. If it doesn't, the card can say, "Some threats that aren't people work differently. Ask before you play it." Writing the test also exposed a new gap: is an attacking animal a person here? The text does not say, so that is another question for the owner.

Aevor already has a good model of the form. "Taking someone out stops their threat" is followed in the same paragraph by the threats "already under way," with two examples and what you can do instead (`rules/rules.md:104`): general rule, boundary with a name, consequence. Magic: The Gathering settles the larger question by ruling that a card beats the general rules when they conflict.[^3] State your own order of precedence once. PE1's rules do say that they win over other Aevor documents (`rules/rules.md:3`), but they do not say which wins between a card and the game master's rules.

This advice fails when exceptions multiply. If a rule needs a third, use a table, or ask whether the rule is wrong.

## Say how strongly you mean it

Ask 445 people in health services how binding a word is, and "must" lands at full obligation with little spread. "May" sits low. The words between scatter and overlap.[^4] (`human-observational`, and a different field.) Rules therefore need very few strengths. Say what happens, what someone must do, what they can't do and what they may do. Move "should" into advice.

You do not need capitals. The Internet standard that defines MUST and MAY says that plenty of binding text uses neither and is still binding.[^5] Aevor's core rules contain no "should" at all and "must" only twice, by our count, yet they bind perfectly well: "It never moves more than two" (`rules/rules.md:50`).

Watch "may," which means permission in one line and possibility in the next. "You may roll again" (`rules/rules.md:34`) is a right. "People may notice" (`rules/rules.md:241`) is a warning. Use "might" for the second.

Replace adverbs with sizes. When simulated game masters were told that an invented power works "only in a small way," they had to guess. Told "one person, or one thing you could hold in your hands, within arm's reach," four of four agreed on five different powers (`reports/magic-rulings-test.md:69` and `:73`).[^6] That is one model agreeing with itself, and another redraft in the same report made matters worse (`:89`). Retest each repair as if it were a new rule.

## Separate flavor from rules

Nobody has shown that players commonly mistake flavor for rules. The tables did not test it, and we found no study. They did show a neighboring problem that rulebooks rarely plan for: **players treat in-world writing as evidence.** An atmospheric detail in a scene and a phrase in a ledger led all four players at table A to a false theory (`reports/blind-table-a.md:43`). At table B, a note on an in-world card convinced all three that an object was missing when it was not (`reports/blind-table-b.md:103`). The writer meant mood, and the reader was solving a mystery.

So sort every sentence into one of four kinds, using a question for each.

1. **Binding.** If this sentence vanished, would any ruling change? "It does not come back after a fight" (`rules/rules.md:54`).
2. **Advice.** Would ignoring it make play worse but still legal? "Try to keep at least one" (`rules/rules.md:221`).
3. **Flavor.** Does it only shape how the thing feels? "It is your character's determination" (`rules/rules.md:54`).
4. **In-world evidence.** Will a player act on it as a fact about the world? Every handout, label and overheard line belongs here, and each needs a fact check against the adventure's truth.

Then give each kind a place and one visible signal, and state the convention once, near the front. Magic does this with italics below the rules text,[^3] though it also uses italics for other things, so choose a signal with a single job. Italics alone will not reach someone listening to a screen reader; use a label or a position. Signals of this sort help learning in other settings,[^7] but applying that here is `conjecture`.

Finally, look for sentences that fall into two kinds. "Practicing magic gets noticed. People may notice, and so may other things" (`rules/rules.md:241`) reads as atmosphere. It also announces a real procedure, in which the game master turns over a card after a new working (`gm/gm-rules.md:126`). In Aevor the vagueness may be intended, since players are supposed to be surprised. The method doesn't forbid that. It asks you to do it on purpose, and to make sure the player cannot later say, fairly, that nobody told them.

The sort fails in a light party game, where four labels on a page would feel like a contract. There, keep the first question and drop the rest.

## Teach first, settle disputes second

A rulebook is read once in order and then opened a hundred times in the middle of an argument. Beginners need a complete correct example;[^8] someone settling a dispute needs one sentence. Aevor separates a five-minute quick start, the rules and a glossary, and puts a worked roll directly after the rule. In that example (`rules/rules.md:77`), 9 + 5 = 14, and a Resolve die of 2 counts as 10, giving 24. The edition checks its published sums by script (`examples/check-examples.mjs`). Any rulebook with arithmetic in it should do the same, since a wrong example teaches a wrong rule convincingly.

For the case you did not foresee, give the referee a procedure. Aevor's is one line: pick the closest rule, say it aloud, use it for the rest of the night and write it down (`gm/gm-rules.md:149`). The last clause turns each silence into a bug report.

Advice from experienced players is worth collecting too. One dissertation gathered 92 features of a comprehensible rulebook from 21 experts and 541 forum users.[^9] It records what people recommend (`practitioner`). It did not watch anyone read.

## The test that comes next

Run two groups of people who have never met the designer, with nobody answering questions, as Aevor's own guide describes (`feedback/how-to-run-the-test.md:20`). Log every stop and ask one question about it: was the rule silent, ambiguous, contradictory, or clear and forgotten? The four call for different repairs. The same stop in two groups is a fault in the text.

One result of our own belongs here. We rewrote the explanation of how to make a roll, following this playbook, and against ordinary drafts it won only 8 percent of model judgments (EX-COMM-2026-0F93, one passage). The ordinary draft we read afterward gave the player numbered steps; ours used paragraphs. Model judges are not players, but steps are the safer choice whenever a player must act in order.

The weakest claim in this playbook is its first. "Silence before polish" rests on one preprint about AI-drafted rulebooks and on simulated tables, and both methods notice a stop more easily than a mistake. People who confidently play a rule wrong never stop. To settle it, record sessions with human-written rulebooks and have someone who knows the game count unnoticed errors as well as stops. If silent misplays from clear-looking sentences outnumber the gaps, reverse the order and polish first.

## Sources

[^1]: Zizhen Li; Jianwen Sun; Yukang Feng; Chuanhao Li; Yibin Wang; Fanrui Zhang; Yifei Huang; Mingzhu Sun; Kaipeng Zhang, "CoBG: Learning from Player Reviews to Design, Critique, and Revise Board Game Rulebooks" (2026). [EV-COMM-2026-4932](../../evidence/EV-COMM-2026-4932--when-people-learned-games-from-a-rulebook-alone-play.md)
[^2]: Echelon Foundry (Aevor project), "Aevor Playtest Edition 1 reports: blind tables A, B, C, E, F, G, H, I and J, and the testing register" (2026). [EV-COMM-2026-2AAB](../../evidence/EV-COMM-2026-2AAB--simulated-tables-found-silences-and-cross-file.md)
[^3]: Wizards of the Coast, "Magic: The Gathering Comprehensive Rules, effective June 19, 2026 (rules 101, 207.2 and glossary)" (2026). [EV-COMM-2026-0357](../../evidence/EV-COMM-2026-0357--magic-defines-flavor-text-once-and-gives-it-a-fixed-look.md)
[^4]: Edwin A. Lomotan; George Michel; Zhenqiu Lin; Richard N. Shiffman, "How "should" we write guideline recommendations? Interpretation of deontic terminology in clinical practice guidelines: survey of the health services community" (2010). Abstract only. [EV-COMM-2026-51FE](../../evidence/EV-COMM-2026-51FE--must-is-read-consistently-should-is-not.md)
[^5]: Barry Leiba; Scott Bradner, "RFC 8174: Ambiguity of Uppercase vs Lowercase in RFC 2119 Key Words (with RFC 2119)" (2017). [EV-COMM-2026-15FA](../../evidence/EV-COMM-2026-15FA--internet-standards-bind-the-key-words-only-in-capitals-and.md)
[^6]: Echelon Foundry (Aevor project), "Do GMs rule alike on magic? (Aevor Playtest Edition 1 report)" (2026). [EV-COMM-2026-FCAB](../../evidence/EV-COMM-2026-FCAB--four-simulated-game-masters-agreed-once-an-adverb-was.md)
[^7]: David Alpizar; Olusola O. Adesope; Rachel M. Wong, "A meta-analysis of signaling principle in multimedia learning environments" (2020). Abstract only. [EV-COMM-2026-B690](../../evidence/EV-COMM-2026-B690--signals-that-point-to-the-important-part-help-learning.md)
[^8]: Christina Areizaga Barbieri; Dana Miller-Cotto; Sarah N. Clerjuste; Kamal Chawla, "A Meta-analysis of the Worked Examples Effect on Mathematics Performance" (2023). Abstract only. [EV-COMM-2026-2D96](../../evidence/EV-COMM-2026-2D96--worked-examples-have-a-medium-benefit-in-mathematics-and.md)
[^9]: David Matthew Niecikowski, "Comprehensibility of Game Rulebooks: Perspectives from a Community of Practice" (2020). Abstract only. [EV-COMM-2026-AA53](../../evidence/EV-COMM-2026-AA53--rulebook-advice-from-experts-and-forum-users-exists-but-it.md)
