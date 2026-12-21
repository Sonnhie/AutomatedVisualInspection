"""Combine two CVAT Ultralytics YOLO Detection task exports into one dataset."""

import argparse
from collections import Counter
from contextlib import ExitStack
from dataclasses import asdict, dataclass
import json
from pathlib import Path, PurePosixPath, PureWindowsPath
import re
import shutil
from tempfile import TemporaryDirectory
from zipfile import BadZipFile, Path as ZipPath, ZipFile

IMAGE_TYPES = {".bmp", ".dng", ".heic", ".jpeg", ".jpg", ".mpo", ".png", ".tif", ".tiff", ".webp"}
IMAGES = PurePosixPath("images")
LABELS = PurePosixPath("labels")
ExportFiles = dict[PurePosixPath, Path | ZipPath]


@dataclass
class SplitSummary:
    images: int
    backgrounds: int
    boxes: int
    class_boxes: dict[int, int]


def relative_path(value: str) -> PurePosixPath:
    path = PurePosixPath(value.replace("\\", "/"))
    if not path.parts or path.is_absolute() or any(
        part == ".." or PureWindowsPath(part).is_reserved() or part.endswith((" ", "."))
        or re.search(r'[<>:"|?*\x00-\x1f]', part) for part in path.parts
    ):
        raise ValueError(f"Invalid relative file path in export: {value!r}")
    return path


def export_files(source: Path, resources: ExitStack) -> ExportFiles:
    if source.is_dir():
        entries = ((file.relative_to(source).as_posix(), file) for file in source.rglob("*")
                   if file.is_file() and file.resolve().is_relative_to(source))
    else:
        archive = resources.enter_context(ZipFile(source))
        entries = ((member.filename, ZipPath(archive, at=member.filename))
                   for member in archive.infolist() if not member.is_dir())

    files: ExportFiles = {}
    seen = set()
    for name, entry in entries:
        path = relative_path(name)
        key = path.as_posix().casefold()
        if key in seen:
            raise ValueError(f"{source} has multiple files named {path}.")
        seen.add(key)
        files[path] = entry

    configs = [path for path in files if path.name == "data.yaml"]
    if len(configs) != 1:
        raise ValueError(f"{source} must contain one data.yaml. Export a single CVAT task as Ultralytics YOLO Detection.")
    root = configs[0].parent
    return {path.relative_to(root): entry for path, entry in files.items() if path.is_relative_to(root)}


def class_ids(config: dict) -> dict[int, str]:
    names = config.get("names")
    if isinstance(names, list):
        names = dict(enumerate(names))
    if not isinstance(names, dict) or not names:
        raise ValueError("data.yaml needs a nonempty names mapping.")

    classes = {}
    for raw_id, name in names.items():
        if not re.fullmatch(r"0|[1-9][0-9]*", str(raw_id)) or not isinstance(name, str) or not name.strip():
            raise ValueError(f"Invalid class ID or name in data.yaml: {raw_id!r} = {name!r}")
        class_id = int(raw_id)
        if class_id in classes:
            raise ValueError(f"Duplicate class ID in data.yaml: {class_id}")
        classes[class_id] = name
    if set(classes) != set(range(len(classes))) or len(set(classes.values())) != len(classes):
        raise ValueError("Class IDs must start at 0, have no gaps, and have unique names.")
    return classes


def image_paths(files: ExportFiles, config: dict) -> tuple[list[PurePosixPath], PurePosixPath]:
    subsets = [config[key] for key in ("train", "val", "validation", "test") if config.get(key)]
    if len(subsets) != 1 or not isinstance(subsets[0], str):
        raise ValueError("Expected one image subset in each CVAT task export.")

    source = relative_path(subsets[0])
    if source.suffix.lower() == ".txt" and source in files:
        contents = files[source].read_text(encoding="utf-8-sig")
        paths = [relative_path(line.strip()) for line in contents.splitlines() if line.strip()]
        prefix = IMAGES / source.stem
    else:
        paths = sorted(path for path in files if path.is_relative_to(source) and path.suffix.lower() in IMAGE_TYPES)
        prefix = source

    if not paths or any(not p.is_relative_to(IMAGES) or p.suffix.lower() not in IMAGE_TYPES for p in paths):
        raise ValueError(f"Could not find the image paths under images/ for {source}. Check the CVAT export.")
    if not all(path.is_relative_to(prefix) for path in paths):
        prefix = IMAGES
    return paths, prefix


def read_boxes(label: str, text: str, classes: dict[int, str]) -> Counter[int]:
    counts = Counter()
    for number, line in enumerate(text.splitlines(), start=1):
        fields = line.split()
        if not fields:
            continue
        try:
            class_id = int(fields[0])
            x, y, width, height = map(float, fields[1:])
        except ValueError as error:
            raise ValueError(f"{label}:{number} needs one class ID and four box coordinates.") from error
        if class_id not in classes:
            raise ValueError(f"{label}:{number} uses class ID {class_id}, which is missing from data.yaml.")
        if not (0 <= x <= 1 and 0 <= y <= 1 and 0 < width <= 1 and 0 < height <= 1):
            raise ValueError(f"{label}:{number} has invalid normalized box coordinates.")
        counts[class_id] += 1
    return counts


def copy_split(files: ExportFiles, config: dict, classes: dict[int, str], originals: Path | None,
               split: str, output: Path) -> SplitSummary:
    paths, prefix = image_paths(files, config)
    originals_by_name: dict[str, list[Path]] = {}
    if originals is not None:
        for photo in originals.rglob("*"):
            if photo.suffix.lower() in IMAGE_TYPES and photo.is_file() and photo.resolve().is_relative_to(originals):
                originals_by_name.setdefault(photo.name.casefold(), []).append(photo)

    image_root = output / "images" / split
    label_root = output / "labels" / split
    image_root.mkdir(parents=True)
    label_root.mkdir(parents=True)
    counts = Counter()
    matched_labels = set()
    stems = set()
    backgrounds = 0
    for path in paths:
        relative = path.relative_to(prefix)
        key = relative.with_suffix("").as_posix().casefold()
        if key in stems:
            raise ValueError(f"{split} contains more than one image for the same label filename: {path}")
        stems.add(key)

        source = files.get(path)
        if source is None:
            candidates = originals_by_name.get(path.name.casefold(), [])
            if len(candidates) > 1 and originals is not None:
                candidates = [file for file in candidates if file.relative_to(originals).as_posix().casefold()
                              == relative.as_posix().casefold()]
            if len(candidates) != 1:
                raise ValueError(f"{split} needs exactly one original image named {path.name}. "
                                 f"Re-export with Save images or pass --{split}-images with the original photos.")
            source = candidates[0]

        image = image_root.joinpath(*relative.parts)
        image.parent.mkdir(parents=True, exist_ok=True)
        with source.open("rb") as input_file, image.open("xb") as output_file:
            shutil.copyfileobj(input_file, output_file)

        label_path = (LABELS / path.relative_to(IMAGES)).with_suffix(".txt")
        label = files.get(label_path)
        boxes = Counter()
        if label is not None:
            matched_labels.add(label_path)
            contents = label.read_text(encoding="utf-8-sig")
            boxes = read_boxes(f"{split}/{label_path}", contents, classes)
            target = label_root.joinpath(*relative.with_suffix(".txt").parts)
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(contents, encoding="utf-8")
        backgrounds += not boxes
        counts.update(boxes)

    orphan = next((path for path in files if path.is_relative_to(LABELS) and path.suffix.lower() == ".txt"
                   and path not in matched_labels), None)
    if orphan is not None:
        raise ValueError(f"{split} label {orphan} has no matching image in the CVAT image list.")
    if split == "train" and not counts:
        raise ValueError("The training export contains no defect boxes. Save the annotations in CVAT and export again.")

    summary = SplitSummary(len(paths), backgrounds, sum(counts.values()), dict(counts))
    print(f"{split}: {summary.images} images, {summary.backgrounds} without boxes, {summary.boxes} defect boxes")
    return summary


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--train", type=Path, required=True, help="Training task ZIP or extracted CVAT folder")
    parser.add_argument("--val", type=Path, required=True, help="Validation task ZIP or extracted CVAT folder")
    parser.add_argument("--output", type=Path, required=True, help="New folder for the combined YOLO dataset")
    parser.add_argument("--train-images", type=Path, help="Original training photos for an annotation-only export")
    parser.add_argument("--val-images", type=Path, help="Original validation photos for an annotation-only export")
    parser.add_argument("--report-json", action="store_true", help="Emit a structured import summary for WinForms")
    args = parser.parse_args()

    from ultralytics.utils import YAML

    try:
        train, val, output = (path.resolve() for path in (args.train, args.val, args.output))
        train_images = args.train_images.resolve() if args.train_images else None
        val_images = args.val_images.resolve() if args.val_images else None
        if train == val:
            raise ValueError("Choose different CVAT exports for train and val.")
        for folder in (train_images, val_images):
            if folder is not None and not folder.is_dir():
                raise ValueError(f"Original image folder not found: {folder}")
        if output.exists() or any(path is not None and path.is_dir() and output.is_relative_to(path)
                                  for path in (train, val, train_images, val_images)):
            raise ValueError(f"Choose a new output folder outside the input folders: {output}")

        with ExitStack() as resources:
            train_files, val_files = (export_files(path, resources) for path in (train, val))
            scratch = Path(resources.enter_context(TemporaryDirectory(prefix="cvat-yolo-config-")))
            configs = []
            for split, files in (("train", train_files), ("val", val_files)):
                config_path = scratch / f"{split}.yaml"
                config_path.write_bytes(files[PurePosixPath("data.yaml")].read_bytes())
                configs.append(YAML.load(config_path))

            train_names, val_names = (class_ids(config) for config in configs)
            if train_names != val_names:
                raise ValueError(f"Defect class IDs differ. Train: {train_names}. Val: {val_names}. "
                                 "Use matching labels and class IDs in CVAT and export both tasks again.")

            output.parent.mkdir(parents=True, exist_ok=True)
            staging = Path(resources.enter_context(TemporaryDirectory(prefix=".cvat-yolo-", dir=output.parent))) / "dataset"
            train_summary = copy_split(train_files, configs[0], train_names, train_images, "train", staging)
            val_summary = copy_split(val_files, configs[1], train_names, val_images, "val", staging)
            names = dict(sorted(train_names.items()))
            YAML.save(staging / "data.yaml", data={"path": output.as_posix(), "train": "images/train",
                                                   "val": "images/val", "names": names})
            if output.exists():
                raise ValueError(f"Output appeared while combining. Choose a new folder: {output}")
            staging.rename(output)

        for class_id, name in names.items():
            print(f"{class_id} = {name}: {train_summary.class_boxes.get(class_id, 0)} train boxes, "
                  f"{val_summary.class_boxes.get(class_id, 0)} val boxes")
        print(f"YOLO configuration: {output / 'data.yaml'}")
        if args.report_json:
            print("AVI_DATASET|" + json.dumps({"classes": names, "train": asdict(train_summary),
                                               "val": asdict(val_summary)}, ensure_ascii=False))
    except (OSError, ValueError, BadZipFile) as error:
        parser.exit(1, f"Combine failed: {error}\n")


if __name__ == "__main__":
    main()
