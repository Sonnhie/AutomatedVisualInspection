# Database and WinForms modules

## Logical entities

  -------------------------------------------------------------------------------------------------------------------------------------
  Entity                              Key fields
  ----------------------------------- -------------------------------------------------------------------------------------------------
  Product                             ProductId, PartNumber unique, Name, Material, IsActive

  DefectType                          DefectTypeId, Name

  ProductDefect                       ProductId, DefectTypeId, QA specification

  InspectionRecipe                    RecipeId, ProductId, Version, Status, ApprovedBy, ApprovedAt

  InspectionRegion                    RegionId, RecipeId, ViewId, ROI geometry, DetectorType, ParametersJson

  CameraProfile                       CameraProfileId, resolution, exposure, gain, calibration reference

  SampleImage                         SampleId, ProductId, PhysicalPartId, label, defect type, path, split

  Inspection                          InspectionId, ProductId, RecipeId, TriggerId, Result, InspectedAt, failure reason

  DetectedDefect                      DetectionId, InspectionId, RegionId, DefectTypeId, coordinates, measurement, units

  InspectionTiming                    InspectionId, CaptureMs, AlignmentMs, ProcessingMs, DecisionMs, DigitalTotalMs, PhysicalCycleMs

  InspectionImage                     ImageId, InspectionId, path, hash, view ID

  AuditLog                            AuditId, user, action, entity, timestamp, old/new values
  -------------------------------------------------------------------------------------------------------------------------------------

Use foreign keys, unique product/version and trigger constraints, UTC datetime2 timestamps, nonnegative durations, indexes on product/time/result. Preserve historical recipe versions. Store images in controlled filesystem storage with metadata in SQL; use retention, backup and reconciliation policies. Use idempotent writes by inspection ID.

## Forms

-   MainForm: navigation and system health.
-   InspectionForm: live preview, part selection, start/stop, manual capture, result and overlay, current cycle time, counts and recent results.
-   ProductForm / DefectForm: product and QA defect definitions.
-   DatasetForm: capture, label, physical sample ID and export.
-   RecipeEditorForm: ROI drawing, detector settings, preview, approval and versioning.
-   CameraSettingsForm: exposure, resolution, calibration and connection.
-   HistoryForm: filter by product, result, defect, time and recipe version; review evidence.
-   AnalyticsForm: throughput, yield, defect Pareto, cycle-time trend, P95 and false decisions from QA verification.
-   User/Audit forms: operator runs approved recipes; QA approves criteria; admin manages configuration.

## Failure handling

Camera disconnected, stale frame, missing recipe, timeout, invalid image, queue full and storage failure must be visible and logged. Hold product for review rather than accepting by default. Controller communication requires acknowledgement and a safe state on disconnect.
