using System.Drawing.Drawing2D;
using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.WinForms.Forms;

internal sealed class RecipeSetupForm : Form
{
    private readonly InspectionRecipeStore _store;
    private readonly Func<byte[]?> _capture;
    private readonly string? _originalPart;
    private readonly TextBox _partNumber = new() { Dock = DockStyle.Fill, MaxLength = 64 };
    private readonly TextBox _modelPath = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly TextBox _defect = new() { Dock = DockStyle.Fill };
    private readonly ComboBox _preprocessing = Choice("Gray padding · RGB 0–255", "Resize · RGB 0–1",
        "Pad to square and resize · RGB 0–1");
    private readonly TextBox _goodOutput = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly ComboBox _ngOutputs = Choice();
    private readonly TableLayoutPanel _layout = new() { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(12) };
    private readonly InspectionRecipe? _originalRecipe;
    private ClassifierInfo? _classifier;
    private NgClassRule[] _rules = [];
    private int _activeRule = -1;
    private readonly ComboBox _alignment = Choice("Fixed", "Left edge and shoulder");
    private readonly NumericUpDown[] _frameSize = Numbers(2);
    private readonly NumericUpDown[] _crop = Numbers(4);
    private readonly NumericUpDown[] _box = Numbers(4);
    private readonly NumericUpDown[] _landmarks = Numbers(2);
    private readonly PictureBox _preview = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = SystemColors.ControlDarkDark,
        BorderStyle = BorderStyle.FixedSingle
    };
    private readonly Label _status = new() { AutoSize = true, Dock = DockStyle.Fill };
    private readonly Button _save = new() { Text = "Save Recipe", AutoSize = true };
    private readonly Button _test = new() { Text = "Test Recipe", AutoSize = true };
    private byte[]? _reference;
    private Point? _dragStart;
    private Point _dragEnd;
    private bool _drawBox;
    private bool _showingTest;
    private bool _busy;

    public string? SavedPartNumber { get; private set; }

    public RecipeSetupForm(InspectionRecipeStore store, InspectionRecipe? recipe, Func<byte[]?> capture,
        string? candidateModelPath = null, string? partNumber = null)
    {
        _store = store;
        _capture = capture;
        _originalPart = recipe?.PartNumber;
        _originalRecipe = recipe;
        Text = "Recipe Setup";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1100, 640);
        MinimumSize = new Size(840, 485);
        AutoScaleMode = AutoScaleMode.Font;
        ShowInTaskbar = false;

        var fields = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
        fields.ColumnStyles.Add(new(SizeType.Absolute, 130));
        fields.ColumnStyles.Add(new(SizeType.Percent, 100));
        AddRow(fields, "Part number", _partNumber);
        var model = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoSize = true };
        model.ColumnStyles.Add(new(SizeType.Percent, 100));
        model.ColumnStyles.Add(new(SizeType.AutoSize));
        model.Controls.Add(_modelPath, 0, 0);
        if (candidateModelPath is null)
            model.Controls.Add(Button("Browse…", BrowseModel), 1, 0);
        AddRow(fields, "ONNX model", model);
        AddRow(fields, "Frame W / H", Actions(_frameSize));
        AddRow(fields, "Crop X / Y / W / H", Actions(_crop));
        AddRow(fields, "Preprocessing", _preprocessing);
        AddRow(fields, "GOOD class", _goodOutput);
        AddRow(fields, "NG class to edit", _ngOutputs);
        AddRow(fields, "Defect name", _defect);
        AddRow(fields, "NG box X / Y / W / H", Actions(_box));
        AddRow(fields, "Box placement", _alignment);
        AddRow(fields, "Ref. edge X / shoulder Y", Actions(_landmarks));
        var settings = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 0, 8, 0) };
        settings.Controls.Add(fields);

        var reference = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        reference.RowStyles.Add(new(SizeType.AutoSize));
        reference.RowStyles.Add(new(SizeType.Percent, 100));
        reference.Controls.Add(Actions(Button("Open Photo…", OpenPhoto),
            Button("Capture Reference", () => ReadReference(_capture)),
            Button("Draw Crop", () => PrepareDrawing(false)),
            Button("Draw NG Box", () => PrepareDrawing(true))), 0, 0);
        reference.Controls.Add(_preview, 0, 1);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        body.ColumnStyles.Add(new(SizeType.Absolute, 470));
        body.ColumnStyles.Add(new(SizeType.Percent, 100));
        body.Controls.Add(settings, 0, 0);
        body.Controls.Add(reference, 1, 0);
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        CancelButton = cancel;
        var layout = _layout;
        layout.RowStyles.Add(new(SizeType.Percent, 100));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.Controls.Add(body, 0, 0);
        layout.Controls.Add(_status, 0, 1);
        var commands = recipe is null || candidateModelPath is not null
            ? Actions(_save, _test, cancel)
            : Actions(_save, _test, Button("New Recipe", () => DialogResult = DialogResult.Retry), cancel);
        layout.Controls.Add(commands, 0, 2);
        Controls.Add(layout);

        _preview.Paint += PaintOverlay;
        _preview.MouseDown += BeginDraw;
        _preview.MouseMove += (_, e) => { if (_dragStart.HasValue) { _dragEnd = ImagePoint(e.Location); _preview.Invalidate(); } };
        _preview.MouseUp += EndDraw;
        _ngOutputs.SelectedIndexChanged += (_, _) => SelectNgOutput();
        _alignment.SelectedIndexChanged += (_, _) =>
        {
            foreach (var field in _landmarks)
                field.Enabled = _alignment.SelectedIndex == 1;
        };
        foreach (var field in _crop.Concat(_box).Concat(_landmarks).Concat(_frameSize))
            field.ValueChanged += (_, _) => RestoreOverlay();
        _defect.TextChanged += (_, _) => RestoreOverlay();
        _preprocessing.SelectedIndexChanged += (_, _) => RestoreOverlay();
        _alignment.SelectedIndexChanged += (_, _) => RestoreOverlay();
        _save.Click += async (_, _) => await UseRecipeAsync(save: true);
        _test.Click += async (_, _) => await UseRecipeAsync(save: false);

        _partNumber.Text = recipe?.PartNumber ?? partNumber ?? "";
        _partNumber.ReadOnly = recipe is not null || candidateModelPath is not null;
        _save.Enabled = _test.Enabled = false;
        _modelPath.Text = candidateModelPath ?? recipe?.ModelPath ?? "";
        _preprocessing.SelectedIndex = 1;
        _alignment.SelectedIndex = 0;
        SetValues(_frameSize, recipe?.FrameWidth ?? 0, recipe?.FrameHeight ?? 0);
        SetRegion(_crop, recipe?.Crop ?? default);
        ShowStatus("Choose a classifier, then draw a crop and a red box for each NG class.");
        if (_modelPath.Text.Length > 0)
            Shown += async (_, _) => await LoadModelClassesAsync(_modelPath.Text, allowLegacy: candidateModelPath is null);
    }

    private async Task LoadModelClassesAsync(string path, bool allowLegacy = false)
    {
        _busy = true;
        _layout.Enabled = false;
        ShowStatus("Reading ONNX classes…");
        try
        {
            var previous = _classifier is null ? _originalRecipe : ReadDraft();
            var (info, rules) = await Task.Run(() =>
            {
                var model = ClassifierInfo.Read(Path.GetFullPath(path, AppContext.BaseDirectory),
                    allowLegacy ? previous : null);
                return (model, model.CreateNgRules(previous).ToArray());
            });
            if (IsDisposed)
                return;

            _classifier = info;
            _modelPath.Text = path;
            _modelPath.SelectionStart = path.Length;
            _modelPath.ScrollToCaret();
            _goodOutput.Text = $"Output {info.GoodClassIndex} · {info.Labels[info.GoodClassIndex]}";
            bool sameModel = previous is not null && string.Equals(previous.GetModelPath(),
                Path.GetFullPath(path, AppContext.BaseDirectory), StringComparison.OrdinalIgnoreCase);
            var method = info.PadBeforeResize ? RecipePreprocessing.PadResizeNormalizedRgb
                : sameModel ? previous!.Preprocessing
                : Path.GetFileName(path).Equals(Path.GetFileName(InspectionRecipe.Part001.ModelPath),
                    StringComparison.OrdinalIgnoreCase) ? RecipePreprocessing.PadRgbBytes
                : RecipePreprocessing.ResizeNormalizedRgb;
            _preprocessing.SelectedIndex = (int)method - 1;
            _preprocessing.Enabled = !info.PadBeforeResize;

            // The dropdown position skips GOOD, so it can differ from the ONNX output index.
            _activeRule = -1;
            _ngOutputs.Items.Clear();
            _rules = rules;
            foreach (var rule in rules)
                _ngOutputs.Items.Add($"Output {rule.OutputIndex} · {rule.ModelLabel ?? rule.DefectName}");
            _ngOutputs.SelectedIndex = 0;
            _save.Enabled = _test.Enabled = true;
            ShowStatus($"{info.InputSize} × {info.InputSize} input · {rules.Length} NG class(es). " +
                "Check the crop and each red box before saving.");
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                ShowStatus($"Could not load {Path.GetFileName(path)}. {ex.Message}", error: true);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed)
                _layout.Enabled = true;
        }
    }

    private void RememberActiveNgClass()
    {
        if (_activeRule < 0)
            return;
        _rules[_activeRule] = _rules[_activeRule] with
        {
            DefectName = _defect.Text.Trim(),
            Box = ReadRegion(_box),
            Alignment = _alignment.SelectedIndex == 1 ? new(Value(_landmarks[0]), Value(_landmarks[1])) : null
        };
    }

    private void SelectNgOutput()
    {
        RememberActiveNgClass();
        _activeRule = _ngOutputs.SelectedIndex;
        if (_activeRule < 0)
            return;
        var rule = _rules[_activeRule];
        _defect.Text = rule.DefectName;
        SetRegion(_box, rule.Box);
        _alignment.SelectedIndex = rule.Alignment is null ? 0 : 1;
        SetValues(_landmarks, rule.Alignment?.UprightX ?? 0, rule.Alignment?.ShoulderY ?? 0);
        RestoreOverlay();
        ShowStatus($"Editing {rule.ModelLabel ?? rule.DefectName}. Box coordinates are relative to the crop.");
    }

    private void RestoreOverlay()
    {
        if (_showingTest && _reference is not null)
            ShowImage(_reference);
        _preview.Invalidate();
    }

    private InspectionRecipe ReadDraft()
    {
        RememberActiveNgClass();
        var first = _rules[0];
        // Keep the original binary fields populated for older saved recipes.
        return new InspectionRecipe(_partNumber.Text, _modelPath.Text,
            Value(_frameSize[0]), Value(_frameSize[1]), ReadRegion(_crop), first.Box,
            (RecipePreprocessing)(_preprocessing.SelectedIndex + 1),
            _classifier!.GoodClassIndex, first.DefectName, first.Alignment)
        {
            NgClasses = _classifier.HasClassNames ? _rules.ToArray() : null
        };
    }

    private async Task UseRecipeAsync(bool save)
    {
        try
        {
            var recipe = ReadDraft() with { PartNumber = InspectionRecipeStore.NormalizePartNumber(_partNumber.Text) };
            if (recipe.GetValidationError() is { } error)
            {
                ShowStatus(error, error: true);
                return;
            }

            var reference = _reference;
            if (save && _originalPart is null && _store.PartNumbers().Contains(recipe.PartNumber))
                throw new InvalidDataException("This part number already exists. Select it in the main form to edit it.");
            if (!save && reference is null)
                throw new InvalidDataException("Open a photo or capture a reference first.");

            _busy = true;
            _layout.Enabled = false;
            ShowStatus(save ? "Checking model and saving…" : "Inspecting reference…");
            var result = await Task.Run(() =>
            {
                using var inspector = new PartsInspector(recipe);
                if (inspector.CropSizeError is { } cropSizeError)
                    return new InspectionResult(InspectionVerdict.Review, Detail: cropSizeError);
                if (!save)
                    return inspector.Inspect(reference!);
                _store.Save(recipe);
                return null;
            });
            if (IsDisposed)
                return;
            if (result is null)
            {
                SavedPartNumber = recipe.PartNumber;
                _busy = false;
                DialogResult = DialogResult.OK;
                return;
            }

            if (result.Preview is { } preview)
            {
                ShowImage(preview);
                _showingTest = true;
            }
            ShowStatus(result.Verdict switch
            {
                InspectionVerdict.Good => $"GOOD · {result.Score:P1}",
                InspectionVerdict.Ng => $"NG · {result.DefectName} · {result.Score:P1}",
                _ => $"REVIEW · {result.Detail}"
            }, result.Verdict == InspectionVerdict.Review);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                ShowStatus(ex.Message, error: true);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed)
                _layout.Enabled = true;
        }
    }

    private async void BrowseModel()
    {
        using var picker = new OpenFileDialog { Filter = "ONNX models (*.onnx)|*.onnx", Title = "Choose classifier" };
        if (picker.ShowDialog(this) == DialogResult.OK)
            await LoadModelClassesAsync(picker.FileName);
    }

    private void OpenPhoto()
    {
        using var picker = new OpenFileDialog { Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" };
        if (picker.ShowDialog(this) == DialogResult.OK)
            ReadReference(() => File.ReadAllBytes(picker.FileName));
    }

    private void ReadReference(Func<byte[]?> read)
    {
        try
        {
            if (read() is not { Length: > 0 } bytes)
                throw new InvalidDataException("Connect and start the camera, or open a reference photo.");
            ShowImage(bytes);
            _reference = bytes;
            int width = _preview.Image!.Width;
            int height = _preview.Image.Height;
            SetValues(_frameSize, width, height);
            var crop = ReadRegion(_crop);
            if (crop.Width > 0 && crop.Height > 0 &&
                InspectionRecipe.GetCropValidationError(width, height, crop) is { } cropError)
                ShowStatus(cropError, error: true);
            else
                ShowStatus($"Reference ready at {width} × {height} px. Check the crop and the box for each NG class.");
        }
        catch (Exception ex)
        {
            ShowStatus(ex.Message, error: true);
        }
    }

    private void ShowImage(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var decoded = Image.FromStream(stream);
        var next = new Bitmap(decoded);
        _preview.Image?.Dispose();
        _preview.Image = next;
        _showingTest = false;
        _dragStart = null;
    }

    private void PrepareDrawing(bool drawBox)
    {
        if (drawBox && _activeRule < 0)
        {
            ShowStatus("Choose a classifier and NG class first.", error: true);
            return;
        }
        if (_reference is null)
        {
            ShowStatus("Open a photo or capture a reference first.", error: true);
            return;
        }
        if (_showingTest)
            ShowImage(_reference);
        _drawBox = drawBox;
        if (drawBox)
            ShowStatus("Drag the NG box inside the crop.");
        else if (_preprocessing.SelectedIndex == 0)
            ShowStatus("Drag the crop, then set Crop H to the model's input height for gray padding.");
        else
            ShowStatus("Drag the inspection crop on the photo.");
    }

    private Rectangle ImageBounds() => PreviewGeometry.ImageBounds(_preview);

    private Point ImagePoint(Point point) => PreviewGeometry.ImagePoint(_preview, point);

    private void BeginDraw(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || _preview.Image is null || _showingTest || !ImageBounds().Contains(e.Location))
            return;
        _dragStart = _dragEnd = ImagePoint(e.Location);
    }

    private void EndDraw(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || _dragStart is not { } start)
            return;
        var region = DragRegion(start, ImagePoint(e.Location));
        _dragStart = null;
        _preview.Invalidate();
        if (region.Width == 0 || region.Height == 0)
            return;
        if (!_drawBox)
        {
            SetRegion(_crop, region);
            return;
        }
        var crop = ReadRegion(_crop);
        region = region with { X = region.X - crop.X, Y = region.Y - crop.Y };
        if (region.Fits(crop.Width, crop.Height))
        {
            SetRegion(_box, region);
            RememberActiveNgClass();
            var rule = _rules[_activeRule];
            ShowStatus($"Box set for {rule.ModelLabel ?? rule.DefectName}. Select another NG class or test the recipe.");
        }
        else
            ShowStatus("The NG box must fit inside the crop.", error: true);
    }

    private void PaintOverlay(object? sender, PaintEventArgs e)
    {
        if (_preview.Image is null || _showingTest)
            return;
        var crop = ReadRegion(_crop);
        var box = ReadRegion(_box);
        Draw(crop, Color.DeepSkyBlue, DashStyle.Dash);
        Draw(box with { X = box.X + crop.X, Y = box.Y + crop.Y }, Color.Red, DashStyle.Solid);
        if (_dragStart is { } start)
            Draw(DragRegion(start, _dragEnd), _drawBox ? Color.Red : Color.DeepSkyBlue, DashStyle.Dot);

        void Draw(PixelRegion region, Color color, DashStyle style)
        {
            if (region.Width <= 0 || region.Height <= 0)
                return;
            var bounds = ImageBounds();
            float x = (float)bounds.Width / _preview.Image.Width;
            float y = (float)bounds.Height / _preview.Image.Height;
            using var pen = new Pen(color, 2) { DashStyle = style };
            e.Graphics.DrawRectangle(pen, bounds.X + region.X * x, bounds.Y + region.Y * y,
                region.Width * x, region.Height * y);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_busy && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            var image = _preview.Image;
            _preview.Image = null;
            image?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void ShowStatus(string message, bool error = false)
    {
        _status.Text = message;
        _status.ForeColor = error ? Color.DarkRed : SystemColors.ControlText;
    }

    private static PixelRegion DragRegion(Point a, Point b) => PreviewGeometry.DragRegion(a, b);
    private static int Value(NumericUpDown input) => decimal.ToInt32(input.Value);
    private static PixelRegion ReadRegion(NumericUpDown[] input) =>
        new(Value(input[0]), Value(input[1]), Value(input[2]), Value(input[3]));
    private static void SetRegion(NumericUpDown[] input, PixelRegion region) =>
        SetValues(input, region.X, region.Y, region.Width, region.Height);
    private static void SetValues(NumericUpDown[] inputs, params int[] values)
    {
        for (int i = 0; i < inputs.Length; i++)
            inputs[i].Value = values[i];
    }

    private static NumericUpDown[] Numbers(int count) =>
        Enumerable.Range(0, count).Select(_ => new NumericUpDown { Maximum = 32768, Width = 64 }).ToArray();

    private static ComboBox Choice(params string[] items)
    {
        var field = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        field.Items.AddRange(items);
        return field;
    }

    private static Button Button(string text, Action click)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => click();
        return button;
    }

    private static Control Actions(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        row.Controls.AddRange(controls);
        return row;
    }

    private static void AddRow(TableLayoutPanel table, string title, Control control)
    {
        int row = table.RowCount++;
        table.RowStyles.Add(new(SizeType.AutoSize));
        table.Controls.Add(new Label { AutoSize = true, Text = title, Anchor = AnchorStyles.Left }, 0, row);
        table.Controls.Add(control, 1, row);
    }
}
