# AutoVision documentation sources

Choose the source that owns the topic and read the related rows when the work crosses areas. These documents describe the project plan and intended design. Verify current behavior, measurements, and approvals against their own evidence.

| Source | What it covers |
| --- | --- |
| [01 Project Plan](../../../../Docs/01-Project-Plan.md) | Offline prototype purpose and scope, proposed acceptance targets, roadmap and phase exits, shadow-mode pilot, and QA sign-off for production acceptance. |
| [02 Architecture and Stack](../../../../Docs/02-Architecture-and-Stack.md) | Technology choices, solution and component boundaries, interfaces, trigger-to-decision and persistence flow, and reliability requirements. |
| [03 Vision and Dataset](../../../../Docs/03-Vision-and-Dataset.md) | Product registration, sample collection and QA labeling, physical-part splits, optics and calibration, recipe fields, and OpenCV detector experiments. |
| [04 Database and UI](../../../../Docs/04-Database-and-UI.md) | Logical entities and constraints, recipe approval and version history, forms and roles, audit trail, and visible failure handling. |
| [05 Performance and Validation](../../../../Docs/05-Performance-and-Validation.md) | Manual and automated timing scope, metric definitions, illustrative latency budget, representative test protocol, and release evidence. |
| [06 Optional AI](../../../../Docs/06-Optional-AI.md) | AI experiment rationale, detector and advisory integration boundaries, benchmark and adoption criteria, and rollback to the approved recipe or model. |

## Apply the sources

- **Recipe approval plan.** Start with 03 for recipe inputs, approved references, QA limits, detector tuning, and sample separation. Use 04 for version, approval metadata, operator and QA roles, and audit history. Use 05 for independent validation evidence and 01 for phase exits, shadow mode, and production sign-off. Check actual QA specifications, recipe versions, and approval records when the plan relies on them.
- **As-built inspection flow.** Use 02 for the intended component flow, 03 for image processing and decisions, and 04 for persistence, UI, and failure handling. Trace the current entry points, project references, camera and recipe configuration, and result handling in code. Cite implemented steps and identify any gaps against the design that affect the description.
- **Validation summary.** Use 05 for metric definitions, baseline, and protocol, 01 for proposed targets and release gates, and 03 for sample provenance and splits. Use 06 if the summary compares AI candidates. Look for run logs, sample counts and outcomes, baseline data, and QA records. If results are missing, mark the affected metrics and release criteria as pending evidence and name what is needed to assess them.

## Preserve project constraints

- The `AutoVision.sln`, `AutoVision.*`, and `Dataset/PART-001/...` layouts in the design docs are examples. Check `AutomatedVisualInspection.slnx`, its project entries, `AutomatedVisualInspection.Test/`, and `Datasets/` against the current checkout. Check project files and dataset contents or manifests before describing solution membership, dependencies, or collected samples.
- Preserve the offline, OpenCV-first baseline and the `OK` / `NG` / `REVIEW` decisions. Route ambiguous or failed inspections to review or hold. Preserve traceability from trigger and frame through the decision, recipe version, and stored evidence. Begin the pilot in shadow mode alongside manual inspection and require QA sign-off before automatic production acceptance.
- Keep QA acceptance limits distinct from detector tuning thresholds. Keep all images of a physical part together within calibration or independent test data. Report digital trigger-to-decision latency separately from the full physical cycle. Report `REVIEW` and its resolution time separately from automated detections. Carry forward numerical targets with their original qualifications until measurement or QA records support a status change.
- Gate optional AI on evidence. Compare candidates against OpenCV on the same held-out samples and hardware. Keep Ollama outside the normal inspection critical path, keep QA rules authoritative, and record adoption and rollback criteria.
