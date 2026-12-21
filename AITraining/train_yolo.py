
"""Train a YOLO defect detector or preview a trained detector on a combined CVAT dataset."""

from argparse import ArgumentParser
import json
import math
import os
from pathlib import Path
import sys

from combine_cvat_yolo_exports import IMAGE_TYPES


def report_epoch(trainer) -> None:
    done = trainer.epoch + 1
    if done <= trainer.epochs:
        print(f"AVI_EPOCH|{done}|{trainer.epochs}", flush=True)


def train(model, dataset: Path, args, run: Path | None) -> None:
    if run is not None:
        model.add_callback("on_fit_epoch_end", report_epoch)
    output = {} if run is None else {"project": str(run), "name": "training", "patience": 0,
                                     "plots": False, "verbose": False}
    model.train(
        data=str(dataset), epochs=args.epochs, imgsz=args.imgsz, batch=2,
        fliplr=0.0, workers=0, device=args.device, **output,
    )
    if run is None:
        return

    import onnx
    from ultralytics import YOLO

    checkpoint = Path(model.trainer.best)
    print(f"Best checkpoint: {checkpoint}", flush=True)
    best = YOLO(str(checkpoint))
    exported = Path(best.export(format="onnx", imgsz=args.imgsz, batch=1, device="cpu",
                                dynamic=False, simplify=False, opset=17))
    onnx.checker.check_model(str(exported))
    print(f"AVI_EXPORT|{exported}", flush=True)


def validate(model, dataset: Path, args, run: Path) -> None:
    import cv2

    images = dataset.parent / "images" / "val"
    photos = sorted(path for path in images.rglob("*") if path.is_file() and path.suffix.lower() in IMAGE_TYPES)
    if not photos:
        raise ValueError(f"No validation images found in {images}.")
    metrics = model.val(data=str(dataset), imgsz=args.imgsz, device=args.device, workers=0,
                        project=str(run), name="metrics", plots=False, verbose=False)

    # A file list lets Ultralytics process nested sample folders without loading every image at once.
    manifest = run / "validation-images.txt"
    manifest.write_text("\n".join(path.as_posix() for path in photos), encoding="utf-8")
    previews = run / "previews"
    for result in model.predict(source=str(manifest), imgsz=args.imgsz, conf=0.25, device=args.device,
                                stream=True, verbose=False, project=str(run)):
        target = previews / Path(result.path).relative_to(images).with_suffix(".png")
        target.parent.mkdir(parents=True, exist_ok=True)
        ok, encoded = cv2.imencode(".png", result.plot())
        if not ok:
            raise OSError(f"Could not encode the preview for {result.path}.")
        encoded.tofile(target)

    values = {"precision": metrics.box.mp, "recall": metrics.box.mr,
              "map50": metrics.box.map50, "map50_95": metrics.box.map}
    report = {key: float(value) if math.isfinite(value) else None for key, value in values.items()}
    print("AVI_VALIDATION|" + json.dumps(report), flush=True)


def main() -> None:
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("dataset", type=Path, help="Path to data.yaml")
    parser.add_argument("--run-dir", type=Path, help="New results folder for the WinForms job")
    parser.add_argument("--weights", type=Path, default=Path("yolo26n.pt"), help="Pretrained detection checkpoint")
    parser.add_argument("--validate-model", type=Path, help="Trained checkpoint to validate and preview")
    parser.add_argument("--epochs", type=int, default=30)
    parser.add_argument("--imgsz", type=int, default=640)
    parser.add_argument("--device", default="cpu")
    args = parser.parse_args()

    dataset = args.dataset.resolve()
    if not dataset.is_file():
        parser.error(f"Dataset file not found: {dataset}")
    if args.epochs < 1 or args.imgsz < 32 or args.imgsz % 32:
        parser.error("Use positive epochs and an image size divisible by 32.")
    run = args.run_dir.resolve() if args.run_dir else None
    if args.validate_model is not None and run is None:
        parser.error("Use --run-dir to save validation results.")
    if run is not None:
        if run.is_relative_to(dataset.parent):
            parser.error("Choose a run folder outside the dataset.")
        run.mkdir(parents=True, exist_ok=False)
        os.environ["YOLO_CONFIG_DIR"] = str(run / "ultralytics")
        os.environ["YOLO_OFFLINE"] = "true"
        os.environ["YOLO_AUTOINSTALL"] = "false"
        os.environ["YOLO_VERBOSE"] = "false"

    from ultralytics import YOLO

    model = YOLO(str(args.validate_model or args.weights))
    if model.task != "detect":
        raise ValueError("Choose a YOLO detection checkpoint such as yolo26n.pt.")
    if args.validate_model is None:
        train(model, dataset, args, run)
    else:
        validate(model, dataset, args, run)


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"Detection job failed: {error}", file=sys.stderr, flush=True)
        sys.exit(1)
