
from argparse import ArgumentParser
from pathlib import Path
from shutil import copyfile

import cv2
import numpy as np
from ultralytics import YOLO

PROJECT_ROOT = Path(__file__).resolve().parents[1]
FRAME_SIZE = (2048, 1536)  # Height, width after applying the photo's orientation.
CROP_X, CROP_Y = 500, 650
CROP_WIDTH, CROP_HEIGHT = 310, 450

# Box and landmarks measured on the FullLock-01 reference crop.
REFERENCE_BOX = (146, 182, 194, 288)
REFERENCE_UPRIGHT_X = 176
REFERENCE_SHOULDER_Y = 275


def locate_tab_box(crop: np.ndarray) -> tuple[tuple[int, int], tuple[int, int]]:
    blue, green, red = cv2.split(crop.astype(np.int16))
    white = ((red > 135) & (blue > 120) & (green - red < 25)).astype(np.uint8)
    count, labels, stats, _ = cv2.connectedComponentsWithStats(white, connectivity=8)
    if count < 2:
        raise ValueError("could not find the white silhouette")

    part = labels == (1 + np.argmax(stats[1:, cv2.CC_STAT_AREA]))
    occupied_rows = part.any(axis=1)
    top = int(np.flatnonzero(occupied_rows)[0])
    left_edge = np.where(occupied_rows, part.argmax(axis=1), CROP_WIDTH)
    left_edge = cv2.medianBlur(left_edge.astype(np.uint16).reshape(-1, 1), 5).ravel().astype(int)

    # Locate the large outward step at the shoulder below the tab.
    steps = left_edge[:-7] - left_edge[7:]
    search_start = top + 155
    shoulder_steps = steps[search_start:]
    if shoulder_steps.size == 0 or shoulder_steps.max() <= 0:
        raise ValueError("could not locate the shoulder")
    shoulder_y = search_start + int(shoulder_steps.argmax()) + 3

    upright_height = shoulder_y - top
    start = top + round(upright_height * 0.30)
    end = top + round(upright_height * 0.47)
    upright_x = int(np.median(left_edge[start:end]))

    x1, y1, x2, y2 = REFERENCE_BOX
    dx = upright_x - REFERENCE_UPRIGHT_X
    dy = shoulder_y - REFERENCE_SHOULDER_Y
    x1, x2 = x1 + dx, x2 + dx
    y1, y2 = y1 + dy, y2 + dy
    if not (0 <= x1 < x2 < CROP_WIDTH and 0 <= y1 < y2 < CROP_HEIGHT):
        raise ValueError("aligned tab box is outside the inspection crop")
    return (CROP_X + x1, CROP_Y + y1), (CROP_X + x2, CROP_Y + y2)


def inspect_photo(model: YOLO, photo: Path, output: Path) -> None:
    frame = cv2.imread(str(photo))
    if frame is None:
        print(f"{photo.name}: REVIEW (image could not be read)")
        return
    if frame.shape[:2] != FRAME_SIZE:
        copyfile(photo, output)
        print(f"{photo.name}: REVIEW (expected an upright 1536 × 2048 photo)")
        return

    crop = frame[CROP_Y:CROP_Y + CROP_HEIGHT, CROP_X:CROP_X + CROP_WIDTH]
    try:
        top_left, bottom_right = locate_tab_box(crop)
    except ValueError as error:
        copyfile(photo, output)
        print(f"{photo.name}: REVIEW ({error})")
        return

    # Match the square input used by the classifier during training.
    classifier_crop = cv2.copyMakeBorder(
        crop, 0, 0, 70, 70, cv2.BORDER_CONSTANT, value=(114, 114, 114)
    )
    prediction = model.predict(
        classifier_crop, imgsz=320, device="cpu", verbose=False, save=False
    )[0]
    label = prediction.names[prediction.probs.top1]
    score = prediction.probs.top1conf.item()

    if label == "full_lock_ng":
        cv2.rectangle(frame, top_left, bottom_right, (0, 0, 255), 3)
        if not cv2.imwrite(str(output), frame):
            raise OSError(f"Could not save {output}")
        print(f"{photo.name}: FullLock NG ({score:.1%})")
    else:
        copyfile(photo, output)
        print(f"{photo.name}: GOOD ({score:.1%})")


def main() -> None:
    parser = ArgumentParser(description="Classify Part001 photos and highlight the NG tab area.")
    parser.add_argument(
        "--source", type=Path,
        default=Path.home() / "Downloads/Part001 - Full/images/val",
        help="Folder containing the original camera photos",
    )
    parser.add_argument(
        "--output", type=Path,
        default=PROJECT_ROOT / "runs/classify/part001-inspection-preview",
        help="Folder for preview images",
    )
    args = parser.parse_args()
    if not args.source.is_dir():
        parser.error(f"Photo folder does not exist: {args.source}")
    if args.source.resolve() == args.output.resolve():
        parser.error("Choose a separate output folder to preserve the original photos")
    photos = sorted(
        photo for photo in args.source.iterdir()
        if photo.is_file() and photo.suffix.lower() in {".jpg", ".jpeg", ".png"}
    )
    if not photos:
        parser.error(f"No JPG or PNG photos found in {args.source}")

    weights = PROJECT_ROOT / "runs/classify/train/weights/best.pt"
    if not weights.is_file():
        parser.error(f"Classifier checkpoint does not exist: {weights}")
    model = YOLO(str(weights))
    if model.task != "classify" or set(model.names.values()) != {"good", "full_lock_ng"}:
        parser.error("Expected the Part001 classifier with good and full_lock_ng classes")

    args.output.mkdir(parents=True, exist_ok=True)
    for photo in photos:
        inspect_photo(model, photo, args.output / photo.name)
    print(f"Previews saved to {args.output.resolve()}")


if __name__ == "__main__":
    main()
