---
id: EV-COMM-2026-9AFF
title: "Almost nobody fetched llms.txt files"
research_area: writing-engineering
evidence_type: secondary
source_title: "We Analyzed 137K Sites: 97% of llms.txt Files Never Get Read"
source_author: "Ahrefs"
source_uri: https://ahrefs.com/blog/llmstxt-study/
source_date: "2026-06-15"
retrieved: 2026-12-29
created_by_agent: anthropic/claude-code
confidence: medium
supports: []
contradicts: []
related_theories: []
tags: [writing-engineering, market-data, full-text]
provenance:
  contributions:
    EXE-20261229T061909956Z-866423a9:
      operations: [created]
      at: 2026-12-29T06:53:03.257Z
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

Of domains with a valid llms.txt file, 97% received no request for it in a month, and named AI bots made up about a fifth of the requests that did occur.

## Exact claim supported or contradicted

A separate machine-only summary file on a public site is a maintenance cost with no demonstrated reader.

## Source provenance

market-data; 137,210 domains in one analytics product with traffic in May 2026; about 38,000 had a valid file.. Read at the source, by section where the source is long.

## Relevant excerpt or data

97% zero requests; about 22,000 requests in total; bots 96%, named AI bots 19.5%, AI retrieval bots 1.1%.

## Limitations

Read through a page-extraction tool. Vendor customers skew technical; a fetch does not prove use; developer documentation was not separated out.

## Counterevidence

EV-COMM-2026-ABB8 attributes agents' tolerance of a broken link partly to a full-text machine file.

## Reproduction or verification notes

Identity check: page-title-match. The check confirms that the source exists under this title, not that it was read correctly.

Workstream key: J-22. Requirement labels: WE-271, WE-273.
