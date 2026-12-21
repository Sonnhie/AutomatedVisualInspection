"""Crop full-camera PART-001 photos using the saved inspection recipe."""

import argparse
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory

import cv2
import numpy as np


IMAGE_TYPES = {".jpg", ".jpeg", ".png", ".bmp"}
CLASS_FOLDERS = {"good": ("good",), "full_lock_ng": ("full_lock_ng", "ng")}
DEFAULT_RECIPE = (
    Path(os.environ.get("LOCALAPPDATA") or Path.home() / "AppData" / "Local")
    / "VisionQuest" / "Recipes" / "recipe-PART-001.json"
)


def read_recipe(path: Path) -> tuple[tuple[int, int], tuple[int, int, int, int]]:
    if not path.is_file():
        raise ValueError(f"Recipe not found at {path}. Save PART-001 in Recipe Setup or pass --recipe.")
    recipe = json.loads(path.read_text(encoding="utf-8-sig"))
    if not isinstance(recipe, dict) or recipe.get("partNumber") != "PART-001":
        raise ValueError(f"Choose a saved PART-001 recipe. Found {path}.")

    width, height = recipe.get("frameWidth"), recipe.get("frameHeight")
    region = recipe.get("crop")
    if not isinstance(region, dict):
        raise ValueError("The PART-001 recipe has no inspection crop.")
    x, y, w, h = (region.get(field) for field in ("x", "y", "width", "height"))
    if any(type(value) is not int for value in (width, height, x, y, w, h)):
        raise ValueError("The recipe needs integer frame and crop dimensions.")
    if min(width, height, w, h) <= 0 or min(x, y) < 0 or x + w > width or y + h > height:
        raise ValueError(f"Recipe crop {x}, {y}, {w}, {h} does not fit the {width} x {height} frame.")
    return (width, height), (x, y, w, h)


def photo_groups(source: Path) -> list[tuple[Path, Path]]:
    """Return each input folder and its relative output folder."""
    if not source.is_dir():
        raise ValueError(f"Source folder not found: {source}")

    folders = {p.name.casefold(): p for p in source.iterdir() if p.is_dir()}
    if "train" in folders or "val" in folders:
        if "train" not in folders or "val" not in folders:
            raise ValueError("Keep both train and val, each with a good and full_lock_ng folder.")
        splits = [(folders[split], Path(split)) for split in ("train", "val")]
    else:
        splits = [(source, Path())]

    groups = []
    for directory, relative in splits:
        classes = [p for p in directory.iterdir() if p.is_dir()]
        for label, aliases in CLASS_FOLDERS.items():
            matches = [p for p in classes if p.name.casefold() in aliases]
            if len(matches) != 1:
                allowed = " or ".join(aliases)
                raise ValueError(f"{directory} needs exactly one folder named {allowed}.")
            groups.append((matches[0], relative / label))
    return groups


def crop_folder(source: Path, destination: Path, frame_size: tuple[int, int],
                region: tuple[int, int, int, int]) -> int:
    photos = sorted(p for p in source.rglob("*") if p.suffix.casefold() in IMAGE_TYPES and p.is_file())
    if not photos:
        raise ValueError(f"No JPG, JPEG, PNG or BMP photos found in {source}.")

    x, y, width, height = region
    for photo in photos:
        # Use imdecode to handle Windows paths and apply the same orientation as the inspector.
        frame = cv2.imdecode(np.fromfile(photo, dtype=np.uint8), cv2.IMREAD_COLOR)
        if frame is None:
            raise ValueError(f"Cannot decode photo: {photo}")

        actual_size = (frame.shape[1], frame.shape[0])
        if actual_size != frame_size:
            raise ValueError(
                f"{photo} is {actual_size[0]} x {actual_size[1]}. "
                f"The saved recipe expects {frame_size[0]} x {frame_size[1]}. "
                "Use full frames from that camera setup."
            )

        target = destination / photo.relative_to(source).with_suffix(".png")
        target.parent.mkdir(parents=True, exist_ok=True)
        ok, png = cv2.imencode(".png", frame[y:y + height, x:x + width])
        if not ok:
            raise OSError(f"Could not encode the crop from {photo}.")
        try:
            with target.open("xb") as output:
                output.write(png.tobytes())
        except FileExistsError as error:
            raise ValueError(f"Multiple source photos would produce {target.name}. Rename one source photo.") from error
    return len(photos)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, required=True,
                        help="Folder containing good and full_lock_ng, or train/val with those class folders")
    parser.add_argument("--output", type=Path, required=True, help="New folder for the cropped PNGs")
    parser.add_argument("--recipe", type=Path, default=DEFAULT_RECIPE,
                        help="Saved recipe-PART-001.json (defaults to the WinForms recipe for this Windows user)")
    args = parser.parse_args()

    try:
        recipe_path = args.recipe.resolve()
        frame_size, region = read_recipe(recipe_path)
        source, output = args.source.resolve(), args.output.resolve()
        if output.is_relative_to(source):
            raise ValueError("Choose an output folder outside the source dataset.")
        if output.exists():
            raise ValueError(f"Output already exists. Choose a new folder to preserve it: {output}")

        groups = photo_groups(source)
        print(f"Recipe  {recipe_path}")
        print(f"Frame  {frame_size[0]} x {frame_size[1]}    Crop X / Y / W / H  {' / '.join(map(str, region))}")
        output.parent.mkdir(parents=True, exist_ok=True)
        # Publish the complete set only after every source image passed validation.
        with TemporaryDirectory(prefix=".part001-crop-", dir=output.parent) as staging:
            dataset = Path(staging) / "dataset"
            counts = []
            for folder, label in groups:
                counts.append((label, crop_folder(folder, dataset / label, frame_size, region)))
            if output.exists():
                raise ValueError(f"Output appeared while cropping. Choose a new folder: {output}")
            dataset.rename(output)

        for label, count in counts:
            print(f"{label.as_posix()}  {count} photos")
        print(f"Saved {sum(count for _, count in counts)} cropped PNGs to {output}")
        if not (output / "train").is_dir():
            print("Split the cropped photos by physical part into train and val before importing.")
    except (OSError, ValueError, cv2.error) as error:
        parser.exit(1, f"Crop failed: {error}\n")


if __name__ == "__main__":
    main()
