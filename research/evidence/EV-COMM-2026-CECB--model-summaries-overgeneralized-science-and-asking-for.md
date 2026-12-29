---
id: EV-COMM-2026-CECB
title: "Model summaries overgeneralized science, and asking for accuracy made it worse"
research_area: writing-engineering
evidence_type: secondary
source_title: "Generalization bias in large language model summarization of scientific research"
source_author: "Uwe Peters; Benjamin Chin-Yee"
source_uri: https://doi.org/10.1098/rsos.241776
source_date: "2025-04"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: high
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, model-evaluation, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:25.555Z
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

Most of ten tested models produced broader generalizations than the source texts, and an accuracy-focused prompt was associated with more generalized conclusions than a simple prompt.

## Exact claim supported or contradicted

Scope is what compression loses first, and a generic request for accuracy is not a control. Naming the qualifiers to keep is a different intervention that this study did not test.

## Source provenance

model-evaluation; 4,900 LLM summaries from 10 models of scientific abstracts and articles; human comparison was NEJM Journal Watch summaries.. Read at the source, by section where the source is long.

## Relevant excerpt or data

LLM vs human-written summaries: OR 4.85, 95% CI 3.06 to 7.70. Overgeneralization in 26 to 73% of cases for DeepSeek, ChatGPT-4o and LLaMA 3.3 70B. Accuracy vs simple prompt: B = 0.640, p = .020. Systematic vs simple prompt: p = .587. Temperature 0 vs 0.7: generalized conclusions 76% less likely. Claude 2, 3.5 and 3.7 and GPT-3.5 Turbo did not differ significantly from the abstracts.

## Limitations

Read in the arXiv version (2504.00025), results sections. Models of 2023 to early 2025. Generalized wording is a proxy for error, and some generalization may be harmless. Prompt effects are pooled across models.

## Counterevidence

The effect was not universal: Claude models had the lowest rates (-1 to 20%), so it is a model property as well as a property of summarization.

## Reproduction or verification notes

Identity check: doi-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-07. Requirement labels: WE-268, WE-273, WE-274.
