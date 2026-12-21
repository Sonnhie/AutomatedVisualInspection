"""Train a crop classifier for the WinForms inspection station."""

import json
import os
import sys
from argparse import ArgumentParser
from pathlib import Path
from tempfile import TemporaryDirectory

import cv2
import numpy as np
import onnx


IMAGE_TYPES = {".jpg", ".jpeg", ".png", ".bmp"}


def prepare_image(source: Path, destination: Path, size: int) -> None:
    """Mirror PadResizeNormalizedRgb in PartsInspector. YOLO handles RGB and /255."""
    image = cv2.imdecode(np.fromfile(source, dtype=np.uint8), cv2.IMREAD_COLOR)
    if image is None:
        raise ValueError(f"Cannot decode {source}")
    height, width = image.shape[:2]
    side = max(height, width)
    left, top = (side - width) // 2, (side - height) // 2
    padded = cv2.copyMakeBorder(
        image, top, side - height - top, left, side - width - left,
        cv2.BORDER_CONSTANT, value=(114, 114, 114),
    )
    resized = cv2.resize(padded, (size, size), interpolation=cv2.INTER_AREA)
    ok, encoded = cv2.imencode(".png", resized)
    if not ok:
        raise OSError(f"Cannot encode {source}")
    encoded.tofile(destination)


def prepare_dataset(data: Path, prepared: Path, size: int) -> list[str]:
    """Keep train and validation separate. YOLO can write caches in this scratch copy."""
    train = sorted(p.name for p in (data / "train").iterdir() if p.is_dir())
    val = sorted(p.name for p in (data / "val").iterdir() if p.is_dir())
    if train != val:
        raise ValueError("train and val must have exactly the same class folders.")
    labels = {name.casefold() for name in train}
    if len(labels) != len(train) or len(labels) < 2 or "good" not in labels:
        raise ValueError("Expected one good folder and one or more distinct defect folders.")

    for split in ("train", "val"):
        for label in train:
            source = data / split / label
            output = prepared / split / label
            output.mkdir(parents=True)
            photos = sorted(p for p in source.rglob("*") if p.suffix.lower() in IMAGE_TYPES and p.is_file())
            if not photos:
                raise ValueError(f"No images in {source}")
            for index, photo in enumerate(photos):
                # A numeric filename avoids collisions between nested folders and file types.
                prepare_image(photo, output / f"{index:08d}.png", size)
            print(f"{split}/{label}: {len(photos)} images", flush=True)
    return train


def report_epoch(trainer) -> None:
    # Ultralytics also calls this hook once after evaluating the best checkpoint.
    done = trainer.epoch + 1
    if done <= trainer.epochs:
        print(f"AVI_EPOCH|{done}|{trainer.epochs}", flush=True)


def train(args) -> None:
    run = args.run_dir.resolve()
    candidate = run / "candidate.onnx"
    if candidate.exists() or (run / "training").exists():
        raise FileExistsError("Choose a new run folder to preserve the existing model.")
    if run.is_relative_to(args.data.resolve()):
        raise ValueError("The run folder must be outside the imported dataset.")
    run.mkdir(parents=True, exist_ok=True)

    # Keep the trainer's settings and cache in the run folder.
    os.environ["YOLO_CONFIG_DIR"] = str(run / "ultralytics")
    os.environ["YOLO_OFFLINE"] = "true"
    os.environ["YOLO_AUTOINSTALL"] = "false"
    os.environ["YOLO_VERBOSE"] = "false"
    from ultralytics import YOLO

    model = YOLO(str(args.weights.resolve()))
    if model.task != "classify":
        raise ValueError("Choose a classification checkpoint such as yolo26n-cls.pt.")

    with TemporaryDirectory(prefix="prepared-", dir=run) as scratch:
        labels = prepare_dataset(args.data, Path(scratch), args.imgsz)
        model.add_callback("on_fit_epoch_end", report_epoch)
        # Full-area crops of square images keep the tab at its calibrated location.
        model.train(
            data=scratch, project=str(run), name="training",
            epochs=args.epochs, imgsz=args.imgsz, batch=2, device=args.device,
            workers=0, plots=False, verbose=False, patience=0,
            scale=0.0, fliplr=0.0, flipud=0.0, auto_augment=None, erasing=0.0,
        )

    print("Exporting the best checkpoint to ONNX...", flush=True)
    best = YOLO(str(model.trainer.best))
    if sorted(best.names.values()) != labels:
        raise ValueError("The trained labels do not match the dataset folders.")
    exported = best.export(
        format="onnx", imgsz=args.imgsz, batch=1, device="cpu",
        dynamic=False, simplify=False, opset=17,
    )
    graph = onnx.load(exported)
    metadata = {item.key: item.value for item in graph.metadata_props}
    metadata["names"] = json.dumps(best.names, ensure_ascii=False)
    metadata["avi_preprocessing"] = "pad_resize_rgb"
    onnx.helper.set_model_props(graph, metadata)
    onnx.checker.check_model(graph)
    with candidate.open("xb") as output:
        onnx.save(graph, output)
    print(f"Classes: {metadata['names']}", flush=True)
    print(f"AVI_EXPORT|{candidate}", flush=True)


def main() -> None:
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--data", type=Path, required=True, help="Folder with train and val subfolders")
    parser.add_argument("--run-dir", type=Path, required=True, help="Unique folder for the candidate")
    parser.add_argument("--weights", type=Path, required=True, help="Local pretrained classification checkpoint")
    parser.add_argument("--epochs", type=int, default=30)
    parser.add_argument("--imgsz", type=int, default=320)
    parser.add_argument("--device", default="cpu")
    args = parser.parse_args()
    if not args.weights.is_file():
        parser.error(f"Missing local checkpoint: {args.weights}")
    if args.epochs < 1 or args.imgsz < 32 or args.imgsz % 32:
        parser.error("Use positive epochs and a positive image size divisible by 32.")
    train(args)


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"Training failed: {error}", file=sys.stderr, flush=True)
        sys.exit(1)
