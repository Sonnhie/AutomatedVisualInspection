
from argparse import ArgumentParser
from pathlib import Path

from ultralytics import YOLO


def main() -> None:
    parser = ArgumentParser(description="Train the wrong-assembly detector.")
    parser.add_argument("dataset", type=Path, help="Path to data.yaml")
    args = parser.parse_args()

    dataset = args.dataset.resolve()
    if not dataset.is_file():
        parser.error(f"Dataset file not found: {dataset}")

    model = YOLO("yolo26n.pt")
    model.train(
        data=str(dataset),
        epochs=30,
        batch=2,
        fliplr=0.0,
        workers=0,
        device="cpu",
    )


if __name__ == "__main__":
    main()