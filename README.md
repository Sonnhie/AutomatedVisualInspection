# Automated Visual Inspection

Open `AutomatedVisualInspection.slnx` in Visual Studio and run the WinForms project for camera inspection.

Keep company datasets, validation previews, and training outputs in approved local storage. Git ignores the local `Datasets/` and `runs/` folders.

For the default PART-001 recipe, place your approved ONNX model at `AIModels/part001-tab-classifier.onnx` in the repository root before building. Git ignores that model. The build copies it into the app’s `AIModels` folder when it is available locally.

## Set up Python training on Windows

The training form uses `AITraining\.venv\Scripts\python.exe`. Keep an existing working environment and run the import check below to verify it. To create the environment on a new checkout, install 64-bit Python 3.12 and run this PowerShell block from the repository root.

```powershell
py -3.12 -m venv .\AITraining\.venv
if ($LASTEXITCODE -ne 0) { throw 'Python could not create the training environment.' }

$trainingPython = '.\AITraining\.venv\Scripts\python.exe'
& $trainingPython -m pip install torch torchvision --index-url https://download.pytorch.org/whl/cpu
if ($LASTEXITCODE -ne 0) { throw 'PyTorch installation failed.' }

& $trainingPython -m pip install 'ultralytics>=8.4.220' opencv-python numpy onnx onnxruntime
if ($LASTEXITCODE -ne 0) { throw 'Training package installation failed.' }
```

Check the environment from the repository root.

```powershell
& .\AITraining\.venv\Scripts\python.exe -B -c 'import cv2, numpy, onnx, onnxruntime, torch, torchvision, ultralytics; print("Training imports OK")'
```

The app looks for `yolo26n-cls.pt` for classification and `yolo26n.pt` for detection at the repository root. If you run the WinForms app from a separate installation, set `AVI_TRAINING_ROOT` to the folder containing those checkpoints and `AITraining`. [Dataset and training guide](Docs/11-Dataset-Training-and-Model-Setup.md) · [PyTorch installation options](https://pytorch.org/get-started/locally/)
