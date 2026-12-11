# Add a PART-002 inspection recipe

Use the existing **Selected Part Number** dropdown and **Inspect** button. This example is for a repeatable camera view where one feature determines GOOD or NG and the operator should see a box at that feature. If PART-002 needs the model to locate a defect that can appear anywhere, use an object detector for its recipe. The form can display that detector's annotated image through the same result panel. [Part001 detection workflow](07-Part001-Inspection-Guide.md)

## 1. Confirm the dropdown can select recipes

Complete [the dropdown wiring](09-Selected-Part-Inspection-Recipe.md) first if the form still calls `InitializePart001Inspection()`. The recipe-enabled form calls `InitializeRecipeInspection()` and has a dictionary named `_inspectionRecipes`. Verify that selecting `PART-001` still enables Inspect.

## 2. Capture PART-002 and measure its two rectangles

1. Fix the camera and part position for the intended PART-002 view. Save original images from that setup. Include QA-confirmed GOOD and NG parts and use different physical parts in the training and validation splits.
2. Open a representative original NG photo and record its pixel width and height.
3. Draw a **square crop** around the feature that distinguishes GOOD from NG. Record its top-left `x, y` and its side length. The origin is the top-left corner of the original photo. Include enough of the part to see the feature and its surrounding edge.
4. Open the cropped image and draw a **tight rectangle** around the expected defect location. Record `x, y, width, height` relative to the crop's top-left. Keep the box entirely inside the crop.
5. Check these two regions against several PART-002 photos taken with the same fixture. Confirm the feature stays in the crop and the NG box still points to the right place.

For example, if the crop starts at `(620, 250)` on an original frame and the NG box starts at `(800, 370)` on that frame, enter `(180, 120)` for the box's crop-relative origin. The width and height are the original box's width and height in pixels. These numbers illustrate the translation. Measure your own rectangles before using the recipe.

## 3. Fill in the recipe file

Copy [part002.template.json](Examples/part002.template.json) to `Recipes/part002.json`. Replace the `null` values using your measurements.

| Field | What to enter |
| --- | --- |
| `frameWidth`, `frameHeight` | Dimensions of the actual calibrated camera frame |
| `crop.x`, `crop.y`, `crop.size` | Position and side length of the square crop in original-frame pixels |
| `ngBox.x`, `ngBox.y`, `ngBox.width`, `ngBox.height` | Location and size of the highlight in unresized crop pixels |
| `inputSize` | Keep `320` for the commands in this guide |
| `defectName` | The defect name you want the operator to see |

## 4. Prepare training images and export the model

Create the layout below and put your original photos in the four class folders. Keep the two class folder names `good` and `ng`. Ultralytics uses the folder names as classification labels. Use PNG outputs for the prepared crops so they preserve the pixel values from preprocessing. [Ultralytics classification dataset format](https://docs.ultralytics.com/datasets/classify/)

```text
Datasets/Part002-Raw/
├── train/
│   ├── good/
│   └── ng/
└── val/
    ├── good/
    └── ng/
```

Save this example as `prepare_part002.py` in the project root and run it with `./AITraining/.venv/Scripts/python.exe ./prepare_part002.py`. It creates `Datasets/Part002-Classification` using the same crop and OpenCV resize used by the C# recipe.

```python
import json
from pathlib import Path

import cv2

recipe = json.loads(Path("Recipes/part002.json").read_text(encoding="utf-8"))
camera_size = (recipe["frameHeight"], recipe["frameWidth"])
x, y, side = (recipe["crop"][key] for key in ("x", "y", "size"))
size = recipe["inputSize"]
source = Path("Datasets/Part002-Raw")
output = Path("Datasets/Part002-Classification")

if x < 0 or y < 0 or side <= 0 or x + side > camera_size[1] or y + side > camera_size[0]:
    raise ValueError("The square crop must fit inside the calibrated camera frame.")

for split in ("train", "val"):
    for label in ("good", "ng"):
        folder = source / split / label
        photos = sorted(p for p in folder.iterdir() if p.suffix.lower() in {".jpg", ".jpeg", ".png"})
        if not photos:
            raise ValueError(f"Add photos to {folder}")
        destination = output / split / label
        destination.mkdir(parents=True, exist_ok=True)
        for photo in photos:
            frame = cv2.imread(str(photo))
            if frame is None or frame.shape[:2] != camera_size:
                raise ValueError(f"{photo} does not match the calibrated view")
            patch = frame[y:y + side, x:x + side]
            image = cv2.resize(patch, (size, size), interpolation=cv2.INTER_AREA)
            target = destination / photo.with_suffix(".png").name
            if not cv2.imwrite(str(target), image):
                raise OSError(f"Could not save {target}")
```

Use unique filename stems within each split and class. Open the prepared crops and confirm the feature is visible before training. Run these commands from the project root in PowerShell. If Ultralytics adds a suffix to the run name, use the printed directory for the export command. [Ultralytics classification training](https://docs.ultralytics.com/tasks/classify/) · [ONNX export](https://docs.ultralytics.com/modes/export/)

```powershell
./AITraining/.venv/Scripts/yolo.exe classify train model=yolo26n-cls.pt data=Datasets/Part002-Classification imgsz=320 epochs=30 batch=2 device=cpu workers=0 scale=0.0 fliplr=0.0 flipud=0.0 auto_augment=None erasing=0.0 project=runs/classify name=part002
./AITraining/.venv/Scripts/yolo.exe export model=runs/classify/part002/weights/best.pt format=onnx imgsz=320 batch=1 dynamic=False simplify=False opset=17 device=cpu
Copy-Item runs/classify/part002/weights/best.onnx AIModels/part002-classifier.onnx
```

The recipe expects `[1, 3, 320, 320]` normalized RGB input and two class probabilities, `0 = good` and `1 = ng`. The C# recipe checks those shapes and class names when it opens the model. Train and export PART-002 separately using its prepared crops.

## 5. Add the recipe code and package its files

1. Copy [FixedRegionClassifier.cs](Examples/FixedRegionClassifier.cs) into `AutomatedVisualInspection.Vision/Detectors/FixedRegionClassifier.cs`.
2. Copy [MainForm.Part002Recipe.cs](Examples/MainForm.Part002Recipe.cs) into `AutomatedVisualInspection.WinForms/MainForm.Part002Recipe.cs`. This partial form file implements `IInspectionRecipe` from the existing dropdown hookup.
3. In [AutomatedVisualInspection.WinForms.csproj](../AutomatedVisualInspection.WinForms/AutomatedVisualInspection.WinForms.csproj), add content entries for the new model and recipe alongside the existing Part001 model entry.

```xml
<ItemGroup>
  <Content Include="../AIModels/part002-classifier.onnx">
    <Link>AIModels/part002-classifier.onnx</Link>
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    <CopyToPublishDirectory>PreserveNewest</CopyToPublishDirectory>
  </Content>
  <Content Include="../Recipes/part002.json">
    <Link>Recipes/part002.json</Link>
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    <CopyToPublishDirectory>PreserveNewest</CopyToPublishDirectory>
  </Content>
</ItemGroup>
```

The adapter loads both files on the first PART-002 inspection and reuses its ONNX session. After replacing the recipe or model, rebuild and restart the app to load the new version. On NG, OpenCvSharp adds the crop origin to the recipe box and draws it on the original inspected frame. [ONNX Runtime C# guide](https://onnxruntime.ai/docs/get-started/with-csharp.html)

## 6. Register PART-002 in the dropdown

In the form partial that contains `_inspectionRecipes`, put PART-002 below the existing entry. Register it after the completed recipe and model are in place.

```csharp
["PART-001"] = new Part001Recipe(),
["PART-002"] = new Part002Recipe(),
```

The dropdown gets `PART-002` from that entry. **Inspect** uses the selected recipe, captures one frame, and updates the existing **Last inspection** PictureBox. Keep the same button and its existing Click handler.

## 7. Check both recipes

1. Build and check that `AIModels/part002-classifier.onnx` and `Recipes/part002.json` appear beside the executable in their respective subfolders.
2. Replay your held-out PART-002 images. Confirm GOOD stays clear and NG shows the defect name and box at the calibrated location. A frame with a different size should show **REVIEW**.
3. Select PART-001 and repeat one GOOD and one NG inspection. Confirm the result name, camera view, and box follow the Part001 recipe.
4. Test both parts using the live camera and the intended fixtures. Compare the verdicts and box positions with the QA labels before using either recipe for automatic decisions.

The WinForms wiring check used synthetic PART-002 frames and an ONNX test model. The same Inspect handler showed GOOD, drew the NG box at the expected coordinates, and sent a wrong-size frame to REVIEW. Switching the dropdown back to PART-001 processed a real Part001 NG photo with its existing model.
