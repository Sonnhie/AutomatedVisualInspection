# OpenCV inspection and dataset plan

## Product registration

  Product    Material   Defects   QA limits   Views
  ---------- ---------- --------- ----------- -------
  PART-001   TBD        TBD       TBD         TBD
  PART-002   TBD        TBD       TBD         TBD
  PART-003   TBD        TBD       TBD         TBD

## Dataset target

Assuming three defect categories per product: 10 golden references, 50 OK images and 30 images per defect per product = 150 per product, 450 total. This is a feasibility dataset, not proof of production accuracy. Collect distinct physical parts, acceptable variations, borderline and severe defects. Separate calibration and independent test samples by physical part ID; keep repeated photos together. QA labels ground truth. Record camera, exposure, lighting, orientation, lot, sample ID, defect type, severity and view. Recollect representative data after camera changes.

``` text
Dataset/PART-001/GoldenSamples/
Dataset/PART-001/OK/
Dataset/PART-001/NG/Scratch/
Dataset/PART-001/NG/OtherDefect/
Dataset/PART-002/...
Dataset/PART-003/...
```

## Optics and fixture

Rigid camera mount, repeatable fixture, fixed focus/exposure/white balance where supported. Use diffuse lighting for color, low-angle lighting for scratches and burrs, backlight for silhouette. Dents may require directional lighting or 3D methods. Determine minimum defect size and required pixels across it; calibrate pixel-to-mm using a target at the inspection plane. A single camera cannot inspect hidden surfaces.

## Algorithm selection

  --------------------------------------------------------------------------------------------------
  Defect                              Candidate method
  ----------------------------------- --------------------------------------------------------------
  Scratch/crack                       Black-hat, directional filters, edges; validate fine defects

  Dent                                Directional illumination and difference analysis

  Burr/deformation                    Contours, silhouette and calibrated geometry

  Discoloration                       LAB/HSV color comparison under controlled light

  Contamination                       Thresholding, connected components

  Missing feature                     Template matching, contours
  --------------------------------------------------------------------------------------------------

## Recipe schema

Part number, version, approved reference set, camera settings, view ID, ROI geometry, alignment method, detector type, threshold, min/max area or length, calibrated units, QA limits and approval metadata. Example thresholds are tuning parameters, not QA limits.

## Pipeline

Capture fresh frame; validate sharpness/exposure and product presence; align using stable features; crop ROI; normalize illumination if appropriate; execute detector; filter noise; measure candidate regions; apply QA criteria; return annotated image and decision. Alignment failure or ambiguous result goes to REVIEW. A golden image difference is only a baseline: normal texture and reflections can create false detections.

## First experiment

Use aligned grayscale reference and test images; Cv2.Absdiff, Cv2.Threshold, Cv2.FindContours, Cv2.ContourArea. Tune on calibration samples, then freeze parameters and test independently. Cache references and avoid repeated disk reads during inspection.
