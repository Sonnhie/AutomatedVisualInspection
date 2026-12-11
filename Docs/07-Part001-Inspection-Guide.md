# Part001 inspection guide

Use this guide to reproduce the GOOD/NG classifier, mark the expected tab location on an NG result, or train a detector that predicts the location itself.

| What the operator needs | Method | Training labels |
| --- | --- | --- |
| One GOOD or FullLock NG verdict for a part | Classify the left-edge crop | One class per image, set by its folder |
| A verdict and a highlight at the known tab location | Classify the crop, then draw the inspection region on an NG result | The same class folders |
| A box located by the model on each image | Train a detector on left-edge crops | One CVAT rectangle per NG image. GOOD images stay unboxed. |

Start with the classifier and inspection-region highlight if the part is aligned consistently. Train the detector when the box needs to follow the feature as its location changes within the crop.

## 1. Prepare the photos

1. Capture one upright Part001 per photo with the tab side on the left. Use the same view, camera distance, and lighting for GOOD and NG parts.
2. Confirm each label from the left silhouette just above the shoulder. **GOOD** has a protruding tab and an extra step. **FullLock NG** has a flush upright edge at that location.
3. Keep the original photos and record the physical part ID. Put repeat shots of the same physical part in the same split. Keep both classes in training and validation, and reserve fresh parts for the final comparison. See the [vision and dataset plan](03-Vision-and-Dataset.md).
4. On the upright `1536 × 2048` photos used here, crop `310 × 450` pixels starting at `x=500, y=650`. In Python the slice is `frame[650:1100, 500:810]`. Check that the crop includes green space left of the tab, the white upright, and the shoulder below it.
5. For classification, add `70` pixels of gray padding on both sides of the crop. The result is `450 × 450`. Use the same crop and padding at prediction time. For the detector in this guide, use the unpadded `310 × 450` crop for CVAT, training, and prediction.

The crop coordinates are for this camera view. For a different view or fixture, align the part and verify the crop before using it.

### Make one crop with OpenCV

```python
import cv2

frame = cv2.imread("original_part001.jpg")
if frame is None or frame.shape[:2] != (2048, 1536):
    raise ValueError("Expected an upright 1536 x 2048 Part001 photo")

left_crop = frame[650:1100, 500:810]
classifier_crop = cv2.copyMakeBorder(
    left_crop, 0, 0, 70, 70, cv2.BORDER_CONSTANT, value=(114, 114, 114)
)

cv2.imwrite("part001-left-crop.png", left_crop)
cv2.imwrite("part001-classifier-crop.png", classifier_crop)
```

## 2. Train and run the GOOD/NG classifier

### Organize the classification dataset

Put each padded crop in the folder for its split and state. Ultralytics reads the class from the folder name. [Ultralytics classification dataset format](https://docs.ultralytics.com/datasets/classify/)

```text
Datasets/Part001-Tab-Classification/
├── train/
│   ├── full_lock_ng/   8 images
│   └── good/           10 images
└── val/
    ├── full_lock_ng/   2 images
    └── good/           2 images
```

The [prepared classification dataset](../Datasets/Part001-Tab-Classification/) already has this structure. Add new samples to the correct split and class folder using unique filenames.

### Train from the project root

Run in PowerShell. The flip, random crop scale, erasing, and automatic augmentation settings help keep the small left-side feature visible in this experiment.

```powershell
./AITraining/.venv/Scripts/yolo.exe classify train model=yolo26n-cls.pt data=Datasets/Part001-Tab-Classification epochs=30 imgsz=320 batch=2 device=cpu workers=0 fliplr=0.0 flipud=0.0 scale=0.0 auto_augment=None erasing=0.0
```

Use `weights/best.pt` from the output directory printed by YOLO. The existing experiment saved its checkpoint at [runs/classify/train/weights/best.pt](../runs/classify/train/weights/best.pt). [Ultralytics classification training](https://docs.ultralytics.com/tasks/classify/)

### Preview the predictions

```powershell
./AITraining/.venv/Scripts/yolo.exe classify predict model=runs/classify/train/weights/best.pt "source=Datasets/Part001-Tab-Classification/val/*/*.png" imgsz=320 device=cpu save=True project=runs/classify name=part001-preview
```

Open the images in the output directory printed by YOLO. Each crop gets a predicted class and score. The current [validation preview](../runs/classify/train/val_batch0_pred.jpg) shows the four held-out images from the training experiment. All four were classified correctly in a separate run of `best.pt`. `FullLock-10` scored about `0.515` for NG and was close to the two-class boundary.

If you work in Python, read `result.probs.top1` and `result.probs.top1conf` for the predicted class ID and score. Resolve the ID through `result.names`. [Ultralytics prediction results](https://docs.ultralytics.com/modes/predict/)

## 3. Show a box with the existing classifier

Use an **inspection-region highlight** when the tab location is known after alignment. The classifier decides the state. The inspection recipe supplies the rectangle coordinates.

Run [predict_yolo.py](../AITraining/predict_yolo.py) from the project root to process the four original validation photos. It applies the training crop and padding, aligns the rectangle to the upright and shoulder, and draws it on NG predictions. The previews go to `runs/classify/part001-inspection-preview`. Use `--source` to point to another folder of original Part001 photos.

```powershell
./AITraining/.venv/Scripts/python.exe ./AITraining/predict_yolo.py
```

1. Open a representative aligned NG crop and mark the green strip where the tab should be, the adjoining white upright, and the top of the shoulder.
2. Save that rectangle as the inspection region in crop coordinates. For example, the [FullLock-01 crop](../Datasets/Part001-LeftCrop/images/train/Part001-LeftCrop-FullLock-01.png) has an exported box running approximately from `(146, 182)` to `(194, 288)` in the unpadded crop. Set your highlight using the aligned view you plan to inspect.
3. Run the classifier on the padded crop. Once your inspection logic accepts the NG result, draw the highlight on a copy of the displayed photo. On an original frame, add the crop origin to both corners. The example maps to approximately `(646, 832)` and `(694, 938)`.
4. If alignment fails or the score falls in your review band, show `REVIEW` and let the operator check the part. The highlight indicates the region to inspect. Its position comes from the recipe.

### Try the highlight on an example photo

Run this Python example from the project root. It uses the fixed rectangle for a preview at the current camera angle.

```python
from pathlib import Path

import cv2
from ultralytics import YOLO

photo = Path.home() / "Downloads/Part001 - Full/images/val/Part001-val-FullLock-09.jpg"
frame = cv2.imread(str(photo))
if frame is None or frame.shape[:2] != (2048, 1536):
    raise ValueError("Expected an upright 1536 x 2048 Part001 photo")

crop_x, crop_y = 500, 650
left_crop = frame[crop_y:crop_y + 450, crop_x:crop_x + 310]
classifier_crop = cv2.copyMakeBorder(
    left_crop, 0, 0, 70, 70, cv2.BORDER_CONSTANT, value=(114, 114, 114)
)
model = YOLO("runs/classify/train/weights/best.pt")
result = model.predict(classifier_crop, imgsz=320, device="cpu", verbose=False)[0]
state = result.names[result.probs.top1]
score = result.probs.top1conf.item()

preview = frame.copy()
if state == "full_lock_ng":
    x1, y1, x2, y2 = 146, 182, 194, 288
    top_left = (crop_x + x1, crop_y + y1)
    bottom_right = (crop_x + x2, crop_y + y2)
    cv2.rectangle(preview, top_left, bottom_right, (0, 0, 255), 4)
    caption_position = (top_left[0], top_left[1] - 12)
    cv2.putText(
        preview, "Inspect tab", caption_position,
        cv2.FONT_HERSHEY_SIMPLEX, 0.8, (0, 0, 255), 2,
    )

output = Path("runs/classify/part001-highlight") / photo.name
output.parent.mkdir(parents=True, exist_ok=True)
if not cv2.imwrite(str(output), preview):
    raise OSError(f"Could not save {output}")
print(f"{state} {score:.3f} -> {output}")
```

For a WinForms preview, keep the rectangle in original-frame coordinates and apply the same scale and centering offsets as the displayed image.

## 4. Train a detector that predicts where the NG is

### Create the CVAT tasks

1. Use the unpadded images in [Datasets/Part001-LeftCrop/images](../Datasets/Part001-LeftCrop/images/). Prepare new images with the same crop.
2. In CVAT, open **Tasks → + → Create new task**. Create a task named `Part001 - Left Edge - Train`. Add one rectangle label named `Full_Lock`. Upload the training crops, including the GOOD images.
3. Create `Part001 - Left Edge - Val` with the same label and upload the validation crops. If you already have those tasks with corresponding crop files, continue annotating there. [CVAT task setup](https://docs.cvat.ai/docs/workspace/tasks-page/)

### Draw the NG rectangle

![GOOD crop with a protruding tab and an NG crop with one orange box around the flush left edge and shoulder](Assets/Part001-CVAT-Box-Example.png)

1. Open the job. On a flush-edge NG image, choose **Rectangle → Full_Lock → Shape** with the two-point method.
2. Place the first corner slightly to the left of the white upright, above the junction where the tab would protrude.
3. Place the opposite corner inside the white upright, just below the shoulder. The box should capture the expected tab area in green, a narrow white strip, and the shoulder junction.
4. Draw one rectangle around that region per NG photo. Use the two corners from the FullLock-01 example in section 3 as a reference and follow the junction in each photo.
5. Leave GOOD photos in the task without a rectangle. Save and review both tasks before exporting. [CVAT rectangle drawing](https://docs.cvat.ai/docs/manual/basics/shape-mode-basics/)

### Export and check the labels

1. In each task, use **Actions → Export task dataset → Ultralytics YOLO Detection**. Download and extract the ZIP. The local crop files can supply the images when you export annotations only. [CVAT dataset export](https://docs.cvat.ai/docs/dataset_management/export-datasets/)
2. Copy each label `.txt` file beside the matching split in the structure below. Match the image and annotation by their exact filename stem. A separate CVAT validation task may export files under `labels/train`. Place those files in your local `labels/val` directory according to the original split. [CVAT YOLO export format](https://docs.cvat.ai/docs/manual/advanced/formats/format-yolo-ultralytics/)
3. Check that every NG crop has one row starting with class ID `0`. GOOD crops can have an empty or absent label file. The existing [data.yaml](../Datasets/Part001-LeftCrop/data.yaml) sets class `0` to `Full_Lock`. Update its `path` if you move the dataset. [Ultralytics detection dataset format](https://docs.ultralytics.com/datasets/detect/)

```text
Datasets/Part001-LeftCrop/
├── data.yaml
├── images/
│   ├── train/
│   └── val/
└── labels/
    ├── train/
    └── val/
```

**Current label check.** The workspace copy contains 19 training crops and four validation crops. It still needs the three labels below before you train this detector.

| Split | NG crop missing a label |
| --- | --- |
| Train | `Part001-LeftCrop-FullLock-11.png` |
| Validation | `Part001-LeftCrop-FullLock-08.png` |
| Validation | `Part001-LeftCrop-FullLock-09.png` |

### Train and preview the detector

After the labels are in place, run from the project root.

```powershell
./AITraining/.venv/Scripts/yolo.exe detect train model=yolo26n.pt data=Datasets/Part001-LeftCrop/data.yaml epochs=30 imgsz=640 batch=2 device=cpu workers=0 fliplr=0.0 project=runs/detect name=part001-left-edge
```

Use the detector's `best.pt` from its printed run directory. Substitute that actual path below if YOLO increments the run name.

```powershell
./AITraining/.venv/Scripts/yolo.exe detect predict model=runs/detect/part001-left-edge/weights/best.pt source=Datasets/Part001-LeftCrop/images/val imgsz=640 conf=0.01 device=cpu save=True project=runs/detect name=part001-left-edge-preview
```

1. Open the previews. Each NG box should land on the flush edge where the tab would stick out. Each GOOD crop should stay clear at the cutoff you intend to test.
2. Use `conf=0.01` to inspect weak guesses. For a trial cutoff, compare the highest false box score on GOOD photos with the lowest correctly located box score on NG photos. If those scores overlap, a single cutoff will miss at least one NG or falsely flag at least one GOOD in that set.
3. Read `result.boxes.xyxy` for the predicted corners on the detector's input crop. Add `500` to both x coordinates and `650` to both y coordinates to draw the same box on the original frame. Ultralytics returns these coordinates at the original crop size after inference resizing. [Ultralytics prediction results](https://docs.ultralytics.com/modes/predict/)

## 5. Validate the workflow you plan to use

1. Use a fresh set of QA-labeled physical parts with both statuses. When comparing the classifier, detector, and OpenCV edge measurement, run all three on the same fresh set.
2. Record the verdict, score or edge measurement, and whether an NG box or highlight points to the tab region. Count false rejections, missed NGs, and reviews separately.
3. For the WinForms trial, verify the crop and the rendered box against the Python result on identical frames. Try shifts and lighting variation within your intended operating setup.
4. Run the selected workflow alongside manual inspection and use the project validation and QA sign-off process before automatic pass/fail. [Performance and validation plan](05-Performance-and-Validation.md) · [Optional AI integration](06-Optional-AI.md)

## 6. Connect the model to the WinForms operator screen

For exact Designer settings, copyable C# files, and the button hookup, follow [Wire the Inspect Part001 button](08-Part001-Inspect-Button-Wiring.md).

The existing [MainForm](../AutomatedVisualInspection.WinForms/MainForm.cs) already has a live camera path. The operator selects a camera index, clicks **Connect**, and clicks **Start**. `PreviewTimer_Tick` calls `TryShowFrame`, and `ShowFrame` updates the `Frame` PictureBox. `Manual Capture` saves the current sample's required views for dataset collection.

### Add a manual inspection first

1. Keep `Frame` as the live preview. Add an **Inspect Part001** button, a result label, and a second PictureBox labeled **Last inspection**. Initialize the result label to `Waiting for inspection`.
2. In `TryShowFrame`, retain the last successfully captured PNG bytes and capture time when the live preview updates. Clear both when preview stops or the camera disconnects.
3. On **Inspect Part001**, take a snapshot of those bytes and pass them to a `Part001Inspector` in `AutomatedVisualInspection.Vision`. Disable the button while one inspection is running. Send the classification work to a background task, then update the WinForms controls after the click handler's `await` resumes on the UI thread. [Microsoft guide to WinForms UI-thread access](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls)
4. Display the verdict and score beside the inspected snapshot. For NG, draw the aligned red rectangle on a copy of that snapshot. Keep the box with that frame as the live feed continues updating.
5. Show `REVIEW` if the camera frame is missing or stale, the expected view cannot be aligned, or the decision falls in the review range set for the inspection. Validate with the four saved photos before testing new parts from the live camera.

### Load the exported model once

Install the CPU ONNX Runtime package in the Vision project. Load the model once per inspector instance and dispose the session when the inspector is released. [ONNX Runtime C# guide](https://onnxruntime.ai/docs/get-started/with-csharp.html)

```powershell
dotnet add ./AutomatedVisualInspection.Vision/AutomatedVisualInspection.Vision.csproj package Microsoft.ML.OnnxRuntime
```

The [exported Part001 model](../AIModels/part001-tab-classifier.onnx) is ready for the connection. In the WinForms project file, include it in the build output so the app can load it with `Path.Combine(AppContext.BaseDirectory, "AIModels", "part001-tab-classifier.onnx")`.

```xml
<ItemGroup>
  <Content Include="../AIModels/part001-tab-classifier.onnx">
    <Link>AIModels/part001-tab-classifier.onnx</Link>
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </Content>
</ItemGroup>
```

### Match the model input and output

| Field | This ONNX export |
| --- | --- |
| Source view | Upright `1536 × 2048` photo, with the tab on the left |
| Crop | `x=500`, `y=650`, `width=310`, `height=450` |
| Padding | `70` pixels on each side, fill RGB `(114, 114, 114)` |
| Input tensor | `rgb_pixels`, float32, shape `[1, 3, 450, 450]`, planar RGB values `0–255` |
| Output tensor | `output0`, float32, shape `[1, 2]`, probabilities in class order |
| Class order | `0 = full_lock_ng`, `1 = good` |

The export performs the resize to `320 × 320` and division by `255` internally. ONNX Runtime matched the Python verdicts on all four validation crops with a maximum score difference below `0.0001`. The compiled C# crop and padding example produced identical input tensors from the four original photos. A separate OpenCV area-resize trial flipped the borderline `FullLock-10` verdict, which is why the model carries its own resize. [Ultralytics ONNX export](https://docs.ultralytics.com/modes/export/) · [ONNX antialiased resize](https://onnx.ai/onnx/operators/onnx__Resize.html)

### Run one inspection in the Vision project

Decode the captured PNG using OpenCvSharp. Import `OpenCvSharp` and `Microsoft.ML.OnnxRuntime`. The example assumes `frame` is the decoded BGR image and `session` is the reused `InferenceSession`. Run this after checking the camera view and frame dimensions.

```csharp
const int size = 450;
int plane = size * size;
using var crop = new Mat(frame, new Rect(500, 650, 310, 450));
using var padded = new Mat();
Cv2.CopyMakeBorder(crop, padded, 0, 0, 70, 70, BorderTypes.Constant | BorderTypes.Isolated,
    new Scalar(114, 114, 114));

float[] rgb = new float[3 * plane];
for (int y = 0; y < size; y++)
{
    for (int x = 0; x < size; x++)
    {
        Vec3b pixel = padded.At<Vec3b>(y, x);
        int offset = y * size + x;
        rgb[offset] = pixel.Item2;
        rgb[plane + offset] = pixel.Item1;
        rgb[2 * plane + offset] = pixel.Item0;
    }
}

using var input = OrtValue.CreateTensorValueFromMemory(rgb, new long[] { 1, 3, 450, 450 });
using var options = new RunOptions();
using var outputs = session.Run(
    options,
    new Dictionary<string, OrtValue> { ["rgb_pixels"] = input },
    new[] { "output0" });
var scores = outputs.First().GetTensorDataAsSpan<float>();
float fullLockScore = scores[0];
float goodScore = scores[1];
```

Use those scores to build an inspection result with the display verdict, score, optional NG rectangle, and review reason. For the rectangle, port `locate_tab_box` from [predict_yolo.py](../AITraining/predict_yolo.py#L21) using OpenCvSharp. It aligns the reference box to the upright and shoulder, then adds the crop origin to return original-frame coordinates. Draw on the inspected image with `Cv2.Rectangle` before displaying it in **Last inspection**.

The [current camera service](../AutomatedVisualInspection.Vision/Cameras/CameraService.cs) uses the resolution negotiated by the device. Check an actual camera snapshot before applying the crop. If the live camera frames use a different orientation, distance, or field of view, verify the crop and classifier with photos from that setup before using it for part decisions.
