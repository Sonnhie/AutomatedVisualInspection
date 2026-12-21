# Wire the part number dropdown to the Inspect button

The current form already has `PartNumbercmb`, `InspectPart001Btn`, and `LastInspectionBox`. The dropdown selects a recipe. The same Inspect button captures one frame, runs that recipe, and sends its verdict and optional NG overlay to the right PictureBox.

## 1. Configure the Designer controls

1. Select **Selected Part Number**. Keep its `(Name)` as `PartNumbercmb` and its `DropDownStyle` as `DropDownList`.
2. Select the button with `(Name)` `InspectPart001Btn`. Change its visible `Text` from `button2` to `Inspect`. The existing field name can stay as it is.
3. Keep `LastInspectionBox` set to `Zoom`. Give `InspectionDetailLbl` room for a part number, defect name, and score.

The code adds registered part numbers to the dropdown at startup. It starts with a blank selection so the operator chooses the part being inspected.

## 2. Replace the earlier form hookup

Copy the contents of [MainForm.PartRecipes.cs](Examples/MainForm.PartRecipes.cs) into the existing `AutomatedVisualInspection.WinForms/MainForm.Part001.cs` file, replacing its previous contents. This gives the form one Click handler and one set of form-close handlers. The [historical Part001Inspector example](Examples/Part001Inspector.cs) shows how the original wiring set Part001's crop, classifier, and NG box alignment. The current app uses [PartsInspector](../AutomatedVisualInspection.Vision/Detectors/PartsInspector.cs) with a recipe for the selected part.

In [MainForm.cs](../AutomatedVisualInspection.WinForms/MainForm.cs), replace `InitializePart001Inspection();` with this call immediately after `InitializeComponent();`.

```csharp
InitializeRecipeInspection();
```

`InitializeRecipeInspection` wires `PartNumbercmb.SelectedIndexChanged` and the Inspect button's Click event. Clear any extra Designer event bindings for those same actions before running the example. [Microsoft WinForms ComboBox event reference](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox.selectedindexchanged?view=windowsdesktop-10.0)

## 3. Check that the model ships with the app

Your Vision project already references ONNX Runtime. Add the model copy rule to the WinForms project file so the executable can find `AIModels/part001-tab-classifier.onnx` in its build output.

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

Place the approved model at `AIModels/part001-tab-classifier.onnx` locally, then build and check the `AIModels` subfolder beside the WinForms executable. The model expects the calibrated upright tab-side view. [Inspect button guide](08-Part001-Inspect-Button-Wiring.md)

## 4. Follow one selection through the program

The registry in the example maps the exact part number to an inspection recipe.

```csharp
private readonly Dictionary<string, IInspectionRecipe> _inspectionRecipes =
    new(StringComparer.OrdinalIgnoreCase)
    {
        ["PART-001"] = new Part001Recipe()
    };
```

1. Selecting `PART-001` enables **Inspect**. The form shows **Ready to inspect PART-001** and clears the previous inspected image.
2. Clicking **Inspect** records that selection and captures one camera frame. The form temporarily disables the dropdown while the inspection runs.
3. `Part001Recipe` loads its ONNX model when first used and reuses the session for later Part001 inspections.
4. The recipe returns a common result with a verdict, score, image, and optional defect name. The form displays that result with the inspected part number. The Part001 NG image already contains the red FullLock box.

An empty selection leaves Inspect disabled. A displayed part number with no registered recipe shows **REVIEW** and keeps Inspect disabled.

## 5. Add a second part when its recipe is ready

For a worked example with its own model, crop, and NG box, follow [Add a PART-002 inspection recipe](10-Part002-Inspection-Recipe.md).

1. Define the required camera view and calibrate the crop for the new part. Choose its own detector, classifier, or OpenCV measurement.
2. Implement a recipe using the same `IInspectionRecipe` contract in the example. Its `Inspect(byte[] snapshot)` method returns an `InspectionResult`. For NG, supply the defect name and the annotated snapshot.
3. Register the recipe with the new part number. After implementing `Part002Recipe`, add its entry alongside Part001.

   ```csharp
   ["PART-001"] = new Part001Recipe(),
   ["PART-002"] = new Part002Recipe(),
   ```

4. Include that recipe's model in the app output if it uses one. Test the new part on its own labeled GOOD and NG photos and check that any box appears on the correct feature.

The dropdown and Inspect handler already use the registry for every selection. The existing **New Sample** code currently assigns `PART-001` when saving dataset photos. Review that separate capture flow when you begin collecting data for another part number.

## 6. Verify the dropdown

| Action | Expected result |
| --- | --- |
| Open the form | The dropdown is blank and Inspect is disabled |
| Select `PART-001` | Inspect is enabled and the result card identifies the selected part |
| Connect and start the camera, then inspect a Part001 NG frame | The right PictureBox shows the inspected frame with the red FullLock box |
| Select an unconfigured part number, if your dropdown lists one | The previous inspection image clears. The form shows REVIEW with the missing recipe and disables Inspect. |
| Switch back to `PART-001` | Inspect is available and the form waits for a new frame |

A WinForms test harness replayed the four Part001 validation photos through the .NET ONNX Runtime. It verified the four verdicts, the two aligned NG boxes, and the disabled Inspect state for blank and unconfigured selections.
