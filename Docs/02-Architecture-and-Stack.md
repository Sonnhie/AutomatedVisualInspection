# Architecture and technology stack

  -----------------------------------------------------------------------------------------------------------------------------
  Layer                               Technology
  ----------------------------------- -----------------------------------------------------------------------------------------
  Desktop                             C# WinForms, .NET 10 LTS (compatible IDE/SDK required)

  Vision                              OpenCvSharp4, native Windows runtime, Extensions

  Data                                SQL Server Developer for development; Express or licensed edition for deployment

  ORM                                 EF Core SQL Server, matching .NET version

  Charts                              LiveCharts2 WinForms

  Logging                             Serilog

  Concurrency                         Task, CancellationToken, bounded Channels

  Timing                              Stopwatch

  Hardware                            VideoCapture initially; vendor SDK for industrial camera; SerialPort/TCP for controller

  Optional AI                         YOLO + ONNX Runtime; Ollama local API

  Tests                               xUnit or MSTest
  -----------------------------------------------------------------------------------------------------------------------------

## Solution structure

``` text
AutoVision.sln
  AutoVision.WinForms/       Forms, UserControls, composition root
  AutoVision.Core/           Entities, DTOs, interfaces, enums
  AutoVision.Vision/         Cameras, alignment, processing, detectors
  AutoVision.Infrastructure/ EF Core, storage, logging, workers
  AutoVision.Tests/          Unit and integration tests
```

Core should not depend on UI or infrastructure. Keep OpenCV types inside Vision where practical. WinForms wires dependencies via DI. Use interfaces ICameraService, IDefectDetector, IInspectionService, IRecipeService, IInspectionRepository and IResultSink. Use typed results with status, defects, measurements, stage durations and failure reason.

## Execution flow

``` mermaid
flowchart TD
 A[Trigger and part ID] --> B[Fresh frame]
 B --> C[Image quality and alignment]
 C --> D[Recipe ROIs and detectors]
 D --> E[QA decision rules]
 E --> F[OK / NG / REVIEW and controller output]
 E --> G[Durable result queue]
 G --> H[SQL Server and image storage]
 G --> I[Dashboard and optional AI analytics]
```

Load recipe and reference images at product change, not each cycle. Keep camera open. Associate every trigger, frame and decision with a unique inspection ID. UI updates use InvokeAsync; dispose Mat and replaced Bitmap instances. Preview may drop stale frames; inspection results must never silently drop. Use bounded queues, backpressure, durable spool and retry; stop or hold when traceability cannot be guaranteed. Keep AI reporting off the critical path.

## Initial setup

Install .NET SDK and compatible Visual Studio with .NET desktop development workload. Create WinForms and class library projects, target x64 and add project references. In the Vision project install matching versions of:

``` powershell
 dotnet add package OpenCvSharp4
 dotnet add package OpenCvSharp4.runtime.win
 dotnet add package OpenCvSharp4.Extensions
```

Verify native runtime compatibility and camera enumeration. Build a live preview, manual snapshot and FPS counter before adding database or AI.
