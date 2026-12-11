# Optional AI integration

## Decision strategy

OpenCV is the baseline. Add specialized AI only when rule-based methods fail quality targets or are too brittle. Keep Ollama outside the normal inspection critical path. No AI result overrides QA rules or fail-safe behavior.

## YOLO --- specialized defect detection

Use lightweight YOLO Nano (e.g. YOLO11n) for localized scratches, dents and other defects where appropriate. Collect distinct good and defective samples; initial target 100 good + 100 per defect per product (1,200 total assuming three defects each). Annotate defect bounding boxes in CVAT; good images have empty labels. Split by physical part, e.g. 70/20/10; augment training only. Use Python/PyTorch and a suitable GPU or authorized cloud environment for training. Export best model to ONNX; validate preprocessing, output decoding, NMS, class mapping and parity in C# with Microsoft.ML.OnnxRuntime. Preload and warm up model. Benchmark CPU and optional OpenVINO acceleration. Review model/framework licenses, especially Ultralytics AGPL/enterprise terms, before proprietary deployment.

## Ollama --- local quality assistant

Existing text models such as qwen3:4b can summarize inspection statistics, explain trends and suggest troubleshooting based on verified data; they cannot inspect images directly. For optional image review use a compatible vision model, e.g. qwen2.5vl:3b, after verifying availability and hardware performance.

``` powershell
ollama pull qwen2.5vl:3b
```

Use local HTTP API /api/chat with image bytes encoded as base64, product context, strict structured output and timeout. Validate response schema and treat output as advisory. Do not trust model confidence as calibrated probability. Restrict API access to authorized local clients; never send confidential images to external services without approval.

## Customization versus training

A Modelfile can set permanent inspection instructions but does not train visual features. True fine-tuning uses external tools such as Hugging Face and LoRA/QLoRA, with QA-labeled image/response pairs and compatible export/import into Ollama. Verify multimodal runtime compatibility first. Fine-tuning does not inherently reduce inference latency. With 32 GB RAM and integrated graphics, local inference experiments are more practical than large VLM training.

## Integration contract

IDefectDetector implementations: OpenCvDetector, YoloDetector, optional OllamaReviewDetector. Select engine per approved recipe/ROI. Return defect candidates, location, measurement or score, duration, engine version and error state. C# decision engine applies QA rules. Background AI analytics receives aggregated results, not unrestricted database access. Keep model version and dataset provenance.

## Adoption gate

Compare accuracy, false acceptance/rejection, review rate, P95 latency, CPU/RAM and maintenance burden on the same held-out samples. Adopt AI only if it meets quality and cycle-time requirements. Roll back to approved recipe/model on regression.

## References

-   https://docs.ultralytics.com/
-   https://onnxruntime.ai/
-   https://docs.ollama.com/
-   https://docs.opencv.org/
-   https://github.com/shimat/opencvsharp
-   https://docs.cvat.ai/
