---
name: project-docs-planning
description: Write, update, or review repository documentation, including roadmaps, implementation plans, technical designs, as-built descriptions, and validation records. Use when the requested deliverable is a project document or documentation review.
---

# Project documentation and planning

## Find the document and its sources

Read the repository instructions. Identify the audience, the decision or work the document supports, and whether each claim describes a proposal, current implementation, or measured results. Update the existing document that owns the topic when it fits the request. Link related documents when a decision or metric affects another area.

For AutomatedVisualInspection (AutoVision), use the [AutoVision source map](references/autovision-docs.md) to select relevant files in `Docs/`. In other repositories, use their own source documents and conventions.

## Verify claims

Read the relevant sources before drafting. For current behavior, verify paths, configuration, and the relevant code path in the repository. For validation claims, check the supplied logs, datasets, reports, or approval records. When sources disagree, identify the discrepancy and what it affects. Preserve the status of plans, assumptions, examples, proposed targets, approved criteria, and measurements. Mark missing information that affects a decision as an open question or `TBD`.

## Shape the deliverable

- **Roadmap or implementation plan.** Give the goal, scope, dependencies, phased deliverables, and verifiable exit conditions.
- **Technical design or as-built description.** Cover component boundaries, responsibilities, interfaces, data flow, and relevant failure handling. Label proposed behavior in mixed documents.
- **Validation plan or record.** Define metric scope, baseline, representative test cases, and acceptance criteria. For results, give sample counts, methods, and evidence that supports the conclusions.

Include assumptions, trade-offs, risks, owners, or unresolved decisions where they affect execution. Follow the repository's naming conventions, Markdown style, and terminology. Preserve meaningful sections in existing documents. Use headings and concise paragraphs, lists for actions, tables for repeated fields or comparisons, and Mermaid when a flow benefits from a diagram. Verify relative source links from the file being written.

Keep implementation, test runs, and operational work within the requested scope. For reviews, cite the document location, explain the impact, and suggest a focused correction. For edits, report changed files, verification performed, and material open questions.
