# Performance and validation

## Baseline

Measure 30--50 representative manual cycles per product initially. Include pickup, positioning, rotation, inspection, decision and sorting. Record operator/lot/view conditions and median/P95. Measure automated cycles over the same scope; include review and rework overhead.

## Illustrative digital latency budget

  Stage             Target ms
  --------------- -----------
  Capture                  50
  ROI crop                  5
  Alignment                30
  Preprocessing            15
  Detection                50
  Decision                  5
  Notification             10
  Total                   165

Not a benchmark or guarantee. Initial P95 target ≤500 ms; full physical cycle target ≤2 s pending baseline. Use Stopwatch timestamps from trigger through decision, and sensor/controller timestamps through physical completion. Measure warm and cold starts, each product, all views, sustained load and worst cases.

## Metrics

-   Cycle reduction = (manual cycle − automated cycle) / manual cycle × 100%.
-   Theoretical capacity = 3600 / full cycle seconds; actual output includes downtime and line bottlenecks.
-   Defect recall = detected defective parts / all QA-confirmed defective parts.
-   False acceptance = defective parts accepted / all defective parts.
-   False rejection = good parts rejected / all good parts.
-   Track REVIEW separately, including manual resolution time; do not count review as a successful automated detection.

## Test protocol

Freeze recipes, use independent QA-labeled samples, test all defect types and borderline cases, report confusion matrix by part/defect, sample counts and confidence intervals. Zero misses in 30 independent defective samples does not establish 99% recall. Approximately 299 independent representative defective samples with zero misses are needed for a one-sided 95% lower confidence bound of 99% recall; stratify critical defects as QA requires. Test lighting drift, rotation, vibration, wrong product, blur, camera loss, DB outage and queue saturation. Run an 8-hour endurance test and shadow-mode pilot.

## Optimization

Keep camera open, preload references, reuse buffers, crop relevant regions, avoid unnecessary conversions and disk I/O, use background logging, profile bottlenecks before optimizing. Preserve minimum defect visibility. Compare OpenCV, optional YOLO and optional Ollama on identical held-out data and hardware. QA sign-off is required before production use.
