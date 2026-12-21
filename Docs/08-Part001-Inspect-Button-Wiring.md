# Wire the Inspect Part001 button

In your current layout, the left `Frame` PictureBox shows the live view. The new right PictureBox shows the image that was actually inspected. **Inspect Part001** captures one frame and sends it to the classifier. When the verdict is FullLock NG, OpenCV draws the red box on that snapshot.

## 1. Name the controls in the Designer

Open `MainForm.cs [Design]` and set these properties in the Properties window.

| Control on your form | Set its `(Name)` to | Set its starting appearance |
| --- | --- | --- |
| Left camera PictureBox | `Frame` | `SizeMode = Zoom` |
| Right PictureBox, currently `pictureBox1` | `LastInspectionBox` | `SizeMode = Zoom` |
| New button beside **Capture** | `InspectPart001Btn` | `Text = Inspect Part001` |
| Large GOOD label in the result card | `InspectionVerdictLbl` | `Text = Waiting` |
| Accepted label below the verdict | `InspectionDetailLbl` | Give it enough width for `FullLock · 73.4%` and room to wrap review messages |

Add **Live camera** and **Last inspection** labels above the pictures. Clear the placeholder **Scratch** text so the result card can describe the actual inspection. Save the Designer changes. The sample uses your existing `panel1` as the colored result card.

## 2. Add ONNX Runtime and copy the model at build time

Run this command from the project root in PowerShell. It adds the CPU ONNX Runtime package to the Vision project. [ONNX Runtime C# guide](https://onnxruntime.ai/docs/get-started/with-csharp.html) · [NuGet package](https://www.nuget.org/packages/Microsoft.ML.OnnxRuntime/1.32.0)

```powershell
dotnet add .\AutomatedVisualInspection.Vision\AutomatedVisualInspection.Vision.csproj package Microsoft.ML.OnnxRuntime --version 1.32.0
```

Place your approved model at `AIModels/part001-tab-classifier.onnx` locally. The following group in the WinForms project file copies the model when it is present. [WinForms project](../AutomatedVisualInspection.WinForms/AutomatedVisualInspection.WinForms.csproj)

```xml
<ItemGroup>
  <Content Include="../AIModels/part001-tab-classifier.onnx"
           Condition="Exists('$(MSBuildProjectDirectory)/../AIModels/part001-tab-classifier.onnx')">
    <Link>AIModels/part001-tab-classifier.onnx</Link>
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    <CopyToPublishDirectory>PreserveNewest</CopyToPublishDirectory>
  </Content>
</ItemGroup>
```

## 3. Add the inspection code

Copy [Part001Inspector.cs](Examples/Part001Inspector.cs) into `AutomatedVisualInspection.Vision/Detectors/Part001Inspector.cs`. Copy [MainForm.Part001.cs](Examples/MainForm.Part001.cs) into `AutomatedVisualInspection.WinForms/MainForm.Part001.cs`. Both projects include their C# files automatically.

```powershell
New-Item -ItemType Directory -Force .\AutomatedVisualInspection.Vision\Detectors
Copy-Item .\Docs\Examples\Part001Inspector.cs .\AutomatedVisualInspection.Vision\Detectors\Part001Inspector.cs
Copy-Item .\Docs\Examples\MainForm.Part001.cs .\AutomatedVisualInspection.WinForms\MainForm.Part001.cs
```

`Part001Inspector` decodes the camera bytes, checks the view, and crops the left edge. It adds the same gray padding used in training and sends RGB pixels to ONNX Runtime. The exported model handles resizing and normalization. For an NG verdict, the inspector locates the upright and shoulder with OpenCvSharp, aligns the red rectangle to them, and returns the annotated full frame with the score.

## 4. Wire the Click event in MainForm

Open [MainForm.cs](../AutomatedVisualInspection.WinForms/MainForm.cs). Add this line immediately after `InitializeComponent()` in the parameterless `MainForm()` constructor.

```csharp
InitializePart001Inspection();
```

The method subscribes to `InspectPart001Btn.Click` once. If the Designer already created a Click handler for your new button, clear that old event binding in the Properties window. The new partial class uses the existing `_cameraService` and `PreviewTimer` from `MainForm.cs`.

When you click the button, the inspection captures a fresh frame and runs the classifier on a background task. The camera service handles one camera read at a time. The left `Frame` displays fresh camera frames with the green part outline, and the right `LastInspectionBox` holds the captured result and its verdict until the next inspection. [WinForms UI-thread guidance](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls)

## 5. Test it

1. Build the solution. Confirm the WinForms build output contains `AIModels/part001-tab-classifier.onnx`.
2. Run the form. Choose the camera port, click **Connect**, and click **Start**. The live preview draws a green box when it finds a complete light-colored part on the green fixture.
3. Point the camera at the upright tab side of Part001 and click **Inspect Part001**. The right PictureBox should update once. Move the part and verify that the left feed continues moving while the right snapshot stays fixed.
4. Try a GOOD part, then an NG part. GOOD should show the snapshot and score. NG should display **FullLock** and a red rectangle over the flush left edge and shoulder.
5. If the result is **REVIEW** with a frame-size message, check the actual frame size and orientation from the camera. The sample uses the `1536 × 2048` upright view calibrated in the [Part001 inspection guide](07-Part001-Inspection-Guide.md). For a camera that delivers `1920 × 1080`, verify a new crop against recorded images from that setup before applying the classifier.

The button example uses the higher of the two model scores for the trial verdict. Use representative camera samples to set the review range before using it for automatic production decisions.

Once the single-part flow is working, [wire the part number dropdown to a recipe](09-Selected-Part-Inspection-Recipe.md).
