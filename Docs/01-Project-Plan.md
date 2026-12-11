# AutoVision --- Project plan

## Purpose

Build an offline Windows Forms prototype that detects appearance defects on three manufactured part numbers, improves inspection cycle time, and maintains QA-approved quality. Start with OpenCV; add AI only where evidence supports it.

## Scope and requirements

-   Three product-specific inspection recipes; actual part numbers, materials, defect categories and acceptance limits to be confirmed with QA.
-   Temporary USB webcam or smartphone camera; replace with industrial camera and recalibrate later.
-   Manual capture initially, then sensor-triggered inspection and optional automated sorting.
-   Live preview, annotated defect locations, OK/NG/REVIEW, inspection history, recipe editor, dataset collection, performance analytics and audit trail.
-   Offline operation; no cloud dependency during inspection. Use authorized or synthetic data for public portfolio work.

## Proposed acceptance targets (not measured results)

  Metric                   Initial target
  ------------------------ ----------------------------------
  Digital inspection P95   ≤500 ms
  Full physical cycle      ≤2 s, subject to manual baseline
  Cycle time reduction     ≥50%
  Defect recall            ≥99%, subject to QA requirements
  False rejection rate     ≤2%
  Traceability             100%
  Endurance                8-hour test

Critical defect limits require QA approval and statistically adequate independent samples. Never treat a camera failure or timeout as OK.

## Roadmap

  Phase   Deliverable / exit condition
  ------- ------------------------------------------------------------------
  1       Create solution, install packages, measure manual baseline
  2       Camera preview, capture, FPS and latency measurement
  3       Register three products and collect labeled images
  4       Golden references, ROI editor, calibration and recipe versioning
  5       Implement and tune defect detectors on calibration data
  6       Trigger-to-decision pipeline, OK/NG/REVIEW and overlays
  7       Independent accuracy and cycle-time validation
  8       SQL Server history, audit, durable image storage
  9       Analytics and operator/QA/admin permissions
  10      Industrial camera, revalidation and controlled pilot
  11      Optional sensor/PLC integration and safe reject handling
  12      Optional YOLO and Ollama experiments

Do not enable automatic production acceptance until QA signs off. Begin in shadow mode alongside manual inspection.
