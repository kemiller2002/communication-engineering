# Agent writing instructions (candidates)

Two short modules, tested against ordinary requests in EX-COMM-2026-E267. **Neither has earned a place as a default.** `WRITE.md` did not pass its test, and a plain second pass beat `EDIT.md`. Neither is released, and neither belongs in `agent-context/` until the owner decides (DF-COMM-2026-22D0).

| Module | Use it | Don't use it | Input it needs | Stop when |
|---|---|---|---|---|
| [WRITE.md](WRITE.md) | A person will read the piece to decide, act or understand | A routine notice where the facts say everything | A reader, a purpose, numbered facts, limits, prohibitions | A fact, decision or experience is missing: ask |
| [EDIT.md](EDIT.md) | A draft whose author's words matter | A draft that a model wrote. There, "Improve the draft below" beat this module 64 to 36 (EX-COMM-2026-1C52). Also skip it when there is no named defect: a polish for its own sake costs wording (EX-COMM-2026-8EF7 replaced 27 to 32 percent of the three-word sequences) | The draft and its fact sheet | Two rounds, or no change that alters what the reader does |

## One extra line for headlines and single sentences

> *Every finding you keep must keep its limiting condition in the same sentence or the next one. If there is no room for both, drop the finding, not the condition.*

In very short formats this raised the survival of conditions from about 70 to 99 percent (EX-COMM-2026-2A09). The smallest model gained most, from 32 percent; the largest rose from 92 to 100. With normal space it changed nothing (EX-COMM-2026-D032).

## Choosing a pattern

Give the agent the index table from the [pattern library](../WRITING-PATTERN-LIBRARY.md) and let it choose at most three, or none. The full library is too long to load.

## Never

Do not ask for a quality score. Do not ask the agent to guess who wrote something or to avoid detection. Do not let it supply a personal experience. Do not let it publish.
