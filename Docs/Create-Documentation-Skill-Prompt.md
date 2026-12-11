# Prompt to create a documentation and planning skill

Use `$skill-creator` to create a reusable Codex skill named `project-docs-planning`. Build it in `.agents/skills/project-docs-planning/` from the root of the AutomatedVisualInspection repository. The skill should help write, update, or review project documentation, roadmaps, implementation plans, technical designs, and validation records. Use AutoVision’s `Docs/` folder as the local reference and make the shared workflow reusable in other repositories with their own source documents.

## Source documents

Read these six documents before designing the skill. Use their structure and terminology to decide which references apply to each kind of request. The links are relative to this prompt in `Docs/`.

| Source | Use it for |
| --- | --- |
| [01 Project Plan](01-Project-Plan.md) | Purpose, scope, proposed acceptance targets, phased deliverables, exit conditions, and QA approval. |
| [02 Architecture and Stack](02-Architecture-and-Stack.md) | Technology choices, component boundaries, interfaces, data flow, and reliability constraints. |
| [03 Vision and Dataset](03-Vision-and-Dataset.md) | Data collection, QA labeling, physical-part splits, optics, recipes, and detector experiments. |
| [04 Database and UI](04-Database-and-UI.md) | Entities and constraints, UI workflows, roles, audit history, and failure handling. |
| [05 Performance and Validation](05-Performance-and-Validation.md) | Manual and automated baselines, timing scope, metric definitions, test protocols, and evidence needed for release. |
| [06 Optional AI](06-Optional-AI.md) | AI experiment rationale, integration boundaries, benchmark design, adoption criteria, and rollback. |

## Workflow the skill should teach

- Identify the requested document, its audience, and whether it describes a proposal, the current implementation, or measured results. Find an existing document that owns the topic and update it when it is the natural home. Link related documents when a decision or metric affects more than one area.
- Read the repository instructions and relevant source documents first. For claims about current behavior, verify paths, implemented behavior, and configuration against repository artifacts. For claims about validation, verify against the supplied logs, data, or reports. If sources disagree, name the discrepancy and its effect. Preserve the status of plans, assumptions, examples, targets, approved criteria, and measured results. Record missing information as an open question or `TBD` where it affects a decision.
- Match the document to the work. For a plan, give the goal, scope, dependencies, phased deliverables, and verifiable exit conditions. For a design, describe boundaries, responsibilities, data flow, and relevant failure handling. For validation, define metric scope, baseline, representative test cases, and acceptance criteria. When reporting results, include sample counts, methods, and evidence for the conclusions. Add assumptions, trade-offs, risks, owners, or unresolved decisions when they affect execution.
- Match the surrounding documentation style. Use clear Markdown headings, concise paragraphs, lists for actions, tables for repeated fields or comparisons, and Mermaid for flows when a diagram clarifies the design. Use relative links to the source documents and verify that the paths resolve from the file being written. Apply the repository’s naming conventions to new documents and preserve meaningful sections and terminology in existing ones.
- Keep implementation, test runs, and operational work within the requested scope. When reviewing docs, cite the issue and suggest a focused correction. When editing, report the files changed, what you verified, and any material unresolved questions.

## AutoVision guidance for the skill’s reference

- Treat the documented solution names and dataset paths as design examples until verified. The workspace contains `AutomatedVisualInspection.slnx`, an `AutomatedVisualInspection.Test/` project directory, and a `Datasets/` directory. Distinguish the project’s intended structure from the files and solution configuration present at the time of writing.
- Preserve the offline inspection baseline, the OpenCV-first approach, and the `OK` / `NG` / `REVIEW` decision model where relevant. Ambiguous or failed inspections require review or a hold. Preserve traceability and the QA sign-off required for production acceptance, with a shadow-mode pilot as described in the plan.
- Preserve the distinction between QA acceptance limits and detector tuning thresholds. Keep calibration and independent test samples separate by physical part ID. Report digital trigger-to-decision latency separately from the full physical cycle, and track `REVIEW` separately. Carry forward proposed numerical targets with their original qualifications until measurement or QA records support a different status.
- Treat optional AI as an evidence-gated change. Use OpenCV as the baseline and compare candidates on the same held-out samples and hardware. Keep Ollama outside the normal inspection critical path and keep QA rules authoritative.

## Skill files and validation

- Create a concise `SKILL.md` with `name` and `description` in the YAML frontmatter. Describe when the skill applies and keep the shared workflow in the entry point.
- Put the six-file source map and AutoVision-specific guidance in `references/autovision-docs.md`. Resolve and verify the links from that reference file. Route AutoVision work to it from `SKILL.md`. In other repositories, use the repository’s own instructions, source documents, and conventions.
- Run the skill creator’s validator and verify the reference links. Check that the skill would route a recipe-approval plan, an as-built inspection flow description, and a validation summary with missing results to the appropriate sources and evidence. Report the skill’s location, how to invoke `$project-docs-planning`, and the checks performed.
