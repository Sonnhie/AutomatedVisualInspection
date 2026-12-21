# Import, train, and use a classifier in WinForms

This walkthrough follows the current WinForms code from the dataset folder to the red box on the inspection snapshot. Use it for PART-001 or for a new part with its own classes, inspection crop, and box positions.

## 1. Prepare the classification dataset

Choose one camera view and draw a crop that includes the visual features needed to tell all the classes apart. Use that same crop when preparing the training and validation photographs. Keep a few original full frames to test Recipe Setup and the camera workflow. Keep repeated photos of each physical part together in one split.

Use the class folder names to label the cropped photographs. Both `train` and `val` need the same class folders, with at least one image in each folder. The software recognizes one `good` class and counts every other class as NG. Use the same spelling and capitalization for each class across both splits. JPG, JPEG, PNG, and BMP files are supported.

```text
my-part-dataset/
  train/
    good/
    full_lock_ng/
    broken_tab_ng/
  val/
    good/
    full_lock_ng/
    broken_tab_ng/
```

To walk through the app with the existing two-class PART-001 data, select `Datasets/Part001-Tab-Classification`. It has 10 GOOD and 8 FullLock NG training crops and 2 GOOD and 2 FullLock NG validation crops. The classification workflow uses folder labels. The rectangles are configured later in the inspection recipe. [Prepared PART-001 dataset](../Datasets/Part001-Tab-Classification/)

### Crop a folder of full-frame PART-001 photos

Save the phone camera's crop in Recipe Setup. Place the full photos in `train/good`, `train/full_lock_ng`, `val/good`, and `val/full_lock_ng` under a source folder. If you have yet to split the photos, use `good` and `full_lock_ng` directly inside the source folder. The script keeps the groups it finds. It also accepts `ng` as the FullLock folder name.

Run this from the project root, changing the source and output paths to your folders.

```powershell
& .\AITraining\.venv\Scripts\python.exe .\AITraining\crop_part001_photos.py `
    --source "$env:USERPROFILE\Downloads\Part001-Phone-Full" `
    --output "$env:USERPROFILE\Downloads\Part001-Phone-Classification"
```

The script reads `%LOCALAPPDATA%\VisionQuest\Recipes\recipe-PART-001.json` by default. Use `--recipe` to select a saved copy explicitly. It uses the blue crop coordinates and checks the full frame size against the recipe. It writes cropped PNGs to a new folder and leaves the full views intact. The trainer applies padding and resizing later. If the output has `good` and `full_lock_ng` folders at the top level, split the photos into `train` and `val` by physical part before importing. [PART-001 cropping script](../AITraining/crop_part001_photos.py)

### Capture a dataset in WinForms

1. Connect the camera and open **Dataset Capture**. The form starts with the part selected on the main form. Edit **Part number** to collect images for a new part before it has an inspection recipe.
2. Choose **Classification** for one class per image. Type or select a **Defect name**, such as `Broken Tab`, and click **Capture NG** to save it under that class. This example becomes `broken_tab`. **Capture GOOD** always uses `good`. Each split has class folders with physical part IDs inside them, such as `train/broken_tab/sample-A01/`.
3. For images you plan to annotate in CVAT, choose **Images for Annotation**. **Capture Unlabeled** saves a raw PNG under `images/train/` or `images/val/`, in a subfolder for the physical part ID. **Capture GOOD** and **Capture NG** can add a hint to the filename. Upload the PNGs from each split to CVAT and draw the defect boxes or polygons there. Use the classifier **Train Model** screen for the Classification capture folders.
4. **Use Recommended** starts classification with the saved recipe crop if it matches the camera size. The app can also reuse the crop from the part's existing `Live-RecipeCrop` dataset when it matches. Otherwise it uses **Full View**. Annotation starts in **Full View** so you can include the whole part. To change the crop, click **Draw Crop** and drag on the paused preview. The preview resumes when you release the mouse. The blue guide stays out of the saved PNGs.
5. Confirm the destination under `D:\Datasets` or choose another folder with **Browse**. Keep one purpose and crop per dataset folder. To resume a custom crop, browse to its dataset and click **Load Folder Crop**. The preview shows the crop X, Y, width, and height, which you can reuse later in Recipe Setup.
6. Choose **Train** or **Validation** and enter the physical part ID. Keep the same ID for repeat captures of the same part and click **New ID** when you change parts. Capture every classification class in both splits before importing the dataset. Keep the same camera view and crop for each class.

## 2. Import and train in the app

1. In the main form, click **Train Model** to open **Dataset and Training**.
2. Select a saved part number or type a new one, such as `PART-002`.
3. Click **Browse** and select the parent folder that contains both `train` and `val`.
4. Click **Import Dataset**. The table shows GOOD, combined NG, and total counts for each split. The log gives the imported folder path and the individual class names.
5. Enter the number of **Epochs** and the **Training image size**. The form starts at 30 epochs and 320 px. The image size must be divisible by 32. One epoch is enough to check that the buttons, progress, and export work.
6. Click **Train Model**. The log streams Python output and the progress bar counts completed epochs. When export completes, the **Candidate Model** panel shows the path to `candidate.onnx`.
7. Click **Validate Model**. The program opens the exported ONNX file and runs it on the imported `val` crops. **False GOOD** counts NG images predicted as GOOD. **False NG** counts GOOD images predicted as NG. **Wrong defect class** counts NG images predicted as a different NG class. Use a separate set of representative full camera frames and physical parts to verify camera positioning, alignment, and verdicts before relying on the workflow.

`ClassifierTraining` looks for the project folder above the WinForms executable. On a separate training installation, set `AVI_TRAINING_ROOT` to the directory containing `AITraining` and `yolo26n-cls.pt`, then start the app. The training computer needs `AITraining/.venv/Scripts/python.exe` with Ultralytics, PyTorch, OpenCV, NumPy, and ONNX installed, plus the local classification checkpoint. WinForms inspection loads its saved ONNX model through .NET. [Classifier training code](../AutomatedVisualInspection.WinForms/ClassifierTraining.cs) · [Python trainer](../AITraining/train_classifier.py)

### Train a detector from CVAT exports

1. Export your two annotated CVAT tasks as **Ultralytics YOLO Detection**. Use the same class IDs for both tasks. Keep GOOD photos without defect boxes so the detector sees examples of passing parts.
2. Open **Dataset and Training**, select the part, and set **Training mode** to **Detection**. Browse for **Train export** and **Val export**, or paste the paths of extracted CVAT task folders. For annotation-only exports, select the matching original image folders under **Train photos** and **Val photos**.
3. Click **Import Dataset**. Review the image and box counts in the table and the class IDs in the log. The app creates a combined `data.yaml` and copies the paired images and labels to a new import folder for the selected part. A mismatched class ID or invalid box prevents the import.
4. Set **Epochs** and **Training image size**, then click **Train Model**. Detection starts at 30 epochs and 640 px using `yolo26n.pt`. The app streams training progress and saves `best.pt` and `best.onnx` in the detector run folder.
5. Click **Validate Model** to see precision, recall, and mAP and generate annotated validation previews. **Open Results** opens the run folder before validation and opens the preview folder after validation. The **Use Model** action belongs to the classifier workflow and opens the classifier Recipe Setup. [Detection workflow code](../AutomatedVisualInspection.WinForms/DetectorTraining.cs) · [Python detector trainer](../AITraining/train_yolo.py)

## 3. Load the model and set one red box per NG class

1. Click **Use Model**. Recipe Setup opens for the part you trained. The ONNX path, GOOD output index, and entries in **NG class to edit** load automatically. For a part with a saved recipe, the existing frame size and crop carry over. Defect names, boxes, and alignment settings carry over when the model has the same class label, even when its output index changes.
2. Click **Open Photo** to use an original full camera frame, or start the live feed in the main form and use **Capture Reference**. Recipe Setup fills in the reference image width and height.
3. Use **Draw Crop** and drag around the inspection region. This region should cover the same field of view as the dataset crops. For the existing upright 1536 × 2048 PART-001 example, the crop is `X=500, Y=650, W=310, H=450`.
4. Choose an item in **NG class to edit**. The display name is editable. For example, change `full_lock_ng` to `FullLock`. The ONNX label remains `full_lock_ng`.
5. Click **Draw NG Box** and drag the red rectangle inside the blue crop. For `full_lock_ng`, enclose the left upright edge where a GOOD tab would protrude. Include enough of the surrounding region to make the location clear. For the calibrated PART-001 setup, the existing base rectangle is `X=146, Y=182, W=49, H=107` inside the crop.
6. Repeat for each NG class. Choose **Fixed** for a box tied to the crop. **Left edge and shoulder** uses the existing PART-001-style silhouette alignment. Use that setting only for a part with suitable landmarks and verify it on actual images. For the original PART-001 recipe its crop-relative landmark values are edge `176` and shoulder `275`.
7. Click **Test Recipe** on example full frames and verify the result names and rectangle positions. Click **Save Recipe** to make the current model and settings active for that part. The main dropdown refreshes and selects the saved part. Clicking **Cancel** exits without activating the candidate.

The classifier predicts one class per cropped image. On an NG prediction, the app draws the rectangle from that class's recipe. Use a detector or other localization method if a defect can appear anywhere and you need a box around its measured position. [Recipe Setup code](../AutomatedVisualInspection.WinForms/Forms/RecipeSetupForm.cs) · [PART-001 localization examples](07-Part001-Inspection-Guide.md)

## 4. Follow the code

```mermaid
flowchart TD
    A[Dataset and Training] --> B[Versioned import by part number]
    B --> C[Python trains and exports ONNX]
    C --> D[Validate ONNX on validation crops]
    C --> E[Use Model opens Recipe Setup]
    D --> E
    E --> F[Save crop and red box for each NG class]
    F --> G[Inspect selected part from a fresh camera frame]
    G --> H[Show verdict and inspection snapshot]
```

| Code | Responsibility |
| --- | --- |
| [DatasetTrainingForm.cs](../AutomatedVisualInspection.WinForms/DatasetTrainingForm.cs) | Connects Browse, Import, Train, Validate, and Use Model to their handlers. Tracks the imported dataset and successful candidate for each part while the form is open. Disables part changes while a job uses the selection. |
| [DatasetImporter.cs](../AutomatedVisualInspection.Vision/Training/DatasetImporter.cs) | Compares the train and val class sets. Copies supported files into a staging directory and renames the complete copy to the next version. Separately counts GOOD and all NG images in each split. |
| [ClassifierTraining.cs](../AutomatedVisualInspection.WinForms/ClassifierTraining.cs) | Passes the imported folder, output directory, weights, epochs, and image size to Python. Reads stdout and stderr concurrently. Converts each AVI_EPOCH message into a progress update, then checks the exported ONNX before publishing its path to the form. |
| [train_classifier.py](../AITraining/train_classifier.py) | Creates a temporary dataset with gray-padded and resized copies. Trains a YOLO classifier on the train split and evaluates on val. Exports the best checkpoint and embeds class names and preprocessing metadata in ONNX. |
| [CandidateValidator.cs](../AutomatedVisualInspection.Vision/Training/CandidateValidator.cs) | Checks that class names match the imported data and runs the same C# classifier code used by inspection. It treats each prepared validation photo as the entire crop. |
| [MainForm.Recipes.cs](../AutomatedVisualInspection.WinForms/MainForm.Recipes.cs) | Opens Recipe Setup for the part supplied by Use Model, refreshes the dropdown after saving, and reloads the inspector when the selected recipe's settings change. |
| [ClassifierInfo.cs](../AutomatedVisualInspection.Vision/Detectors/ClassifierInfo.cs) | Reads tensor dimensions and the ONNX names metadata, checks one label per output index, and finds the index for good. Uses the original model label to carry boxes across model updates. |
| [RecipeSetupForm.cs](../AutomatedVisualInspection.WinForms/Forms/RecipeSetupForm.cs) | Commits the current NG class fields before switching classes. Converts mouse coordinates from the zoomed PictureBox to full-frame pixels, then stores red-box coordinates relative to the crop. |
| [InspectionRecipeStore.cs](../AutomatedVisualInspection.Vision/Detectors/InspectionRecipeStore.cs) | Saves the selected part's model path, frame dimensions, crop, preprocessing, and per-class settings in one JSON recipe. Loads older two-class recipes through the same inspection path. |
| [PartsInspector.cs](../AutomatedVisualInspection.Vision/Detectors/PartsInspector.cs) | Crops the snapshot, matches the model preprocessing, compares class scores, and draws the NG rectangle in the full snapshot. Returns REVIEW for conditions such as an incompatible frame size or a required alignment it cannot find. |

### How model output becomes a defect box

An ONNX classifier exported here takes one RGB image with shape `[1, 3, S, S]` and returns one score per class in `[1, N]`. `ClassifierInfo` gets the label for each position from the model. For example, the bundled PART-001 model uses output `0` for `full_lock_ng` and output `1` for `good`. A new model can order the labels differently.

During inspection, `PartsInspector` finds the highest probability and uses its output index to look up the configured NG rule. When a rule uses alignment, the inspector shifts the base rectangle by the measured landmark offsets. Finally it adds the crop origin to the adjusted rectangle. For the original PART-001 geometry, the base rectangle starts at `(500 + 146, 650 + 182)`, or `(646, 832)`, on the full image before alignment. The right PictureBox shows the resulting inspection snapshot. The left PictureBox continues to display the camera preview.

Models exported by the new training flow use gray padding to square, area resize, and RGB values divided by 255. The bundled PART-001 model uses the older **Gray padding · RGB 0–255** setting and performs its normalization internally. Recipe Setup selects the new preprocessing automatically when the candidate's metadata identifies it.

## 5. Know where the files go

| File or folder | Default location |
| --- | --- |
| Imported image versions | `%ProgramData%\VisionQuest\Datasets\Imported\<part>\v001`, `v002`, and later versions |
| Training output | `%LOCALAPPDATA%\VisionQuest\Training\<part>\<run>\candidate.onnx` and `training\weights\best.pt` in the same run |
| Active recipe for a part | `%LOCALAPPDATA%\VisionQuest\Recipes\recipe-<part>.json` |

The training form's candidate selection is scoped to the open form. To reuse a prior export, open Recipe Setup and browse to its saved `candidate.onnx`. Keep the model file at the path stored in the active recipe. Use a saved recipe whenever you want the operator's **Inspect** button to load that model.

## 6. Troubleshoot the workflow

| What you see | What to check |
| --- | --- |
| Import reports a missing split or mismatched classes | Select the parent of `train` and `val`, then compare the class folders by name and confirm each contains photos. |
| Import reports access denied | The Windows account running the app needs write access to the shared `VisionQuest\Datasets` folder. |
| Train Model reports missing Python or weights | Check the Python environment and `yolo26n-cls.pt` at the training root. If the form runs outside the checkout, check `AVI_TRAINING_ROOT`. |
| Validation scores poorly | Check labels, the crop coverage, and whether training and validation contain enough distinct examples of each class. |
| Recipe Setup asks for an NG box | Select the named NG class and draw a rectangle completely inside the blue crop. |
| Recipe Setup says the crop does not fit the frame | Use an original full-frame photo or capture a reference. The current PART-001 crop `500 / 650 / 310 / 450` fits the upright `1536 × 2048` source photo. Its `450 × 450` training and validation images are prepared crops. |
| Inspect returns REVIEW for the frame size | Open a reference from the actual camera. Verify orientation and dimensions, then recalibrate the crop if the view changed. |

See the project's independent validation protocol for per-class recall, false acceptance, and REVIEW handling. [Performance and validation](05-Performance-and-Validation.md)

## 7. Integration checks

- The solution built successfully and all 10 automated tests passed. The new tests cover multiple NG folders, class mismatches, exact defect names and red-box placement, and retention of saved boxes after output indexes change.
- An off-screen WinForms run imported the 22 PART-001 crops, trained for one CPU epoch at 64 px, validated the exported ONNX, loaded its classes through **Use Model**, and saved a test part recipe. **Inspect** updated both PictureBoxes with a recorded camera frame.
- The one-epoch candidate got 2 of 4 validation crops correct and produced two false GOOD results. The bundled PART-001 model separately got all four of the original validation photos correct. The test recipe used separate storage. Live-camera performance and independent accuracy still need measurement with the station's physical parts.

