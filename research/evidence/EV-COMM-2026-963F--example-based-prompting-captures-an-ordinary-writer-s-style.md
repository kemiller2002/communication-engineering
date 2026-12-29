---
id: EV-COMM-2026-963F
title: "Example-based prompting captures an ordinary writer's style only partly"
research_area: writing-engineering
evidence_type: secondary
source_title: "Catch Me If You Can? Not Yet: LLMs Still Struggle to Imitate the Implicit Writing Styles of Everyday Authors"
source_author: "Zhengxiang Wang; Nafis Irtiza Tripto; Solha Park; Zhenzhen Li; Jiawei Zhou"
source_uri: https://arxiv.org/pdf/2509.14543
source_date: "2025-09-18"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:00.373Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
derived_from: [INPUT-62c9cc73844870d6]
---

# Evidence Record

## Evidence summary

Models imitated everyday authors tolerably in news and email and poorly in blogs and forums, and adding more samples changed little.

## Exact claim supported or contradicted

Feeding a model a bigger archive is not the fix, so there is no quality argument for collecting one. Choose a small, varied, permitted set.

## Source provenance

model-evaluation; More than 400 real authors across news, email, forums and blogs; over 40,000 generations per model. Read at the source, by section where the source is long.

## Relevant excerpt or data

Five-sample prompting beat no samples across authors, but varying the number of examples affected the four metrics very little. Choosing topic-matched samples lowered attribution in email, forum and blog text.

## Limitations

Success is judged by classifiers trained on the authors, not by readers or the authors. Generation, not editing of the author's own draft.

## Counterevidence

EV-COMM-2026-DA5E shows that training on complete works can reverse the result for published novelists.

## Reproduction or verification notes

Identity check: page-reachable. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: H-15. Requirement labels: WE-094, WE-095, WE-234.
