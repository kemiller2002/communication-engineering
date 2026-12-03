---
id: EV-COMM-2026-5864
title: "Normative verbs, rule/note separation, exception placement, safety-message order, and formal interpretation channels"
research_area: comparative-communication
evidence_type: primary
source_title: "RFC 2119; RFC 8174; IESG errata statement 2021; ISO/IEC Directives Part 2 (9th ed.); ASME B11 module 2024; ICC Policy CP#11; NFPA NEC Style Manual 2026; MIL-STD-38784B; ANSI Z535.6 via Kundinger 2008"
source_author: "multiple"
source_uri: https://docinfofiles.nfpa.org/files/AboutTheCodes/70/NEC_Style_Manual_2026.pdf
source_date: 2026-08-01
retrieved: 2026-12-03
created_by_agent: claude-code
confidence: high
supports: [HY-COMM-2026-51DA, HY-COMM-2026-2436]
contradicts: []
related_theories: [TH-COMM-2026-0001]
related_documents: [RP-COMM-2026-EA73]
tags: [standards, drafting, modal-verbs, errata, interpretations, exceptions]
provenance:
  contributions:
    EXE-20261203T164044952Z-5b7b58d7:
      operations: [created]
      at: 2026-12-03T17:04:24.000Z
      actor:
        kind: agent
        id: anthropic/claude-code
        provider: anthropic
        model: unknown
        runtime: claude-code
      reason: "Plain rules, fast lookup, and rapid rulings research (WI-0013)"
---

# Evidence Record

## Evidence summary

Standards bodies converge on several practices. Closed requirement verbs: RFC 2119/8174 (in capitals only); ISO §7 (shall/should/may/can); MIL-STD §4.8.8. Notes and examples carry no requirements (ISO §24.5, §25.5; NEC §2.1.10). Exceptions come immediately after the rule, mandatory ones first, and a growing pile means the rule needs rewriting (NEC §2.1.9.1.1 and §2.1.9.3, re-checked). Warnings precede the step (MIL-STD §4.8.10). Safety messages state hazard, consequence and avoidance (Z535.6). Interpretation channels require yes/no questions tied to one section and edition, forbid answers beyond the text, and use fixed statuses: Verified, Hold for Document Update, Rejected (IESG; ASME; ICC). ICC calls its channel 'not for time-sensitive' issues.

## Exact claim supported or contradicted

Supports playbook §1.4, §1.6, §1.7, §1.8 and the between-session channel in §3.2. Convention only.

## Source provenance

Primary texts read for every item except Z535.6 (practitioner summary). ISO was read from an unofficial mirror. Row codes refer to `research/analyses/rule-lookup/CROSS-DISCIPLINE-REGISTER.md`.

## Limitations

No outcome measures. Built for conformance claims by trained readers. Capitalized key words conflict with readability guidance.

## Counterevidence

AC 120-71B §4.5.4 discourages all caps, which conflicts with RFC 8174's convention.
