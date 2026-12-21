using System.Drawing.Drawing2D;
using AutomatedVisualInspection.Core.Interfaces;
using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Vision.Training;

namespace AutomatedVisualInspection.WinForms;

public partial class Dataset : Form
{
    private const string DatasetRoot = @"D:\Datasets";
    private readonly ICameraService? _camera;
    private readonly InspectionRecipeStore? _recipes;
    private string _partNumber;
    private readonly System.Windows.Forms.Timer _previewTimer = new() { Interval = 100 };
    private readonly TextBox _part = new() { Width = 105, MaxLength = 64 };
    private readonly TextBox _folder = new() { Dock = DockStyle.Fill };
    private readonly TextBox _sample = new() { Width = 115, MaxLength = 64 };
    private readonly ComboBox _purpose = Choice("Classification", "Images for Annotation");
    private readonly ComboBox _view = Choice("Full View", "Crop");
    private readonly ComboBox _defect = new() { Width = 155, MaxLength = 64, DropDownStyle = ComboBoxStyle.DropDown };
    private readonly ComboBox _split = Choice("Train", "Validation");
    private readonly Button _good = new() { Text = "Capture GOOD", AutoSize = true };
    private readonly Button _ng = new() { Text = "Capture NG", AutoSize = true };
    private readonly Button _unlabeled = new() { Text = "Capture Unlabeled", AutoSize = true };
    private readonly Button _draw = new() { Text = "Draw Crop", AutoSize = true };
    private readonly PictureBox _live = Preview();
    private readonly PictureBox _saved = Preview();
    private readonly Label _cameraSize = Caption("Waiting for live frame");
    private readonly Label _savedSize = Caption("No capture saved yet");
    private readonly Label _status = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Height = 32 };
    private readonly ToolTip _details = new();
    private readonly TableLayoutPanel _settings = new()
    {
        Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 4
    };
    private CaptureCrop? _recipeCrop;
    private CaptureCrop? _previousCrop;
    private CaptureCrop? _crop;
    private string? _suggestedFolder;
    private bool _selectDefaultOnFirstFrame = true;
    private bool _reading;
    private bool _saving;
    private bool _drawing;
    private Point? _dragStart;
    private Point _dragEnd;

    private CapturePurpose Purpose => (CapturePurpose)_purpose.SelectedIndex;
    private bool UseCrop => _view.SelectedIndex == 1;

    public Dataset() : this(null, null, InspectionRecipe.Part001.PartNumber) { }

    internal Dataset(ICameraService? camera, InspectionRecipeStore? recipes, string partNumber)
    {
        _camera = camera;
        _recipes = recipes;
        _partNumber = partNumber;
        InitializeComponent();
        components?.Add(_previewTimer);
        components?.Add(_details);
        BuildForm();

        _previewTimer.Tick += async (_, _) => await UpdatePreviewAsync();
        _good.Click += async (_, _) => await SaveAsync("good");
        _ng.Click += async (_, _) => await SaveDefectAsync();
        _unlabeled.Click += async (_, _) => await SaveAsync(null);
        _draw.Click += (_, _) => ToggleDrawing();
        _part.Text = partNumber;
        _split.SelectedIndex = 0;
        _purpose.SelectedIndex = 0;
        _view.SelectedIndex = 0;
        _part.Leave += (_, _) => ApplyPartNumber();
        _purpose.SelectionChangeCommitted += (_, _) => UseRecommendedView();
        _view.SelectionChangeCommitted += (_, _) =>
        {
            _selectDefaultOnFirstFrame = false;
            StopDrawing();
            ChangeView();
            ShowViewStatus();
        };
        _defect.TextChanged += (_, _) => UpdateButtons();
        _defect.DropDown += (_, _) => LoadCapturedDefects();
        _live.Paint += PaintCrop;
        _live.MouseDown += BeginCrop;
        _live.MouseMove += MoveCrop;
        _live.MouseUp += EndCrop;
        _live.MouseCaptureChanged += (_, _) =>
        {
            if (_dragStart is not null && !_live.Capture)
            {
                _dragStart = null;
                _live.Invalidate();
            }
        };
        LoadPartDefaults();
        NewSampleId();
    }

    private void BuildForm()
    {
        Text = $"Dataset Capture · {_partNumber}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1050, 690);
        MinimumSize = new Size(820, 605);
        ShowInTaskbar = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        layout.ColumnStyles.Add(new(SizeType.Percent, 100));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.Percent, 100));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        _settings.ColumnStyles.Add(new(SizeType.Absolute, 105));
        _settings.ColumnStyles.Add(new(SizeType.Percent, 100));
        _purpose.Width = 157;
        _settings.Controls.Add(Caption("Capture setup"), 0, 0);
        _settings.Controls.Add(Row(Caption("Part number"), _part, Caption("Purpose"), _purpose,
            Caption("Defect name"), _defect), 1, 0);
        var folderPicker = new TableLayoutPanel
        {
            ColumnCount = 2, RowCount = 1, Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        folderPicker.ColumnStyles.Add(new(SizeType.Percent, 100));
        folderPicker.ColumnStyles.Add(new(SizeType.AutoSize));
        folderPicker.Controls.Add(_folder, 0, 0);
        folderPicker.Controls.Add(ActionButton("Browse…", BrowseFolder), 1, 0);
        _settings.Controls.Add(Caption("Dataset folder"), 0, 1);
        _settings.Controls.Add(folderPicker, 1, 1);
        _settings.Controls.Add(Caption("Sample settings"), 0, 2);
        _settings.Controls.Add(Row(Caption("Split"), _split,
            Caption("Physical part ID"), _sample, ActionButton("New ID", NewSampleId)), 1, 2);
        _settings.Controls.Add(Caption("Framing"), 0, 3);
        _settings.Controls.Add(Row(Caption("Image"), _view, _draw,
            ActionButton("Use Recommended", UseRecommendedView), ActionButton("Load Folder Crop", LoadFolderCrop)), 1, 3);
        layout.Controls.Add(_settings, 0, 0);

        var previews = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        previews.ColumnStyles.Add(new(SizeType.Percent, 50));
        previews.ColumnStyles.Add(new(SizeType.Percent, 50));
        previews.RowStyles.Add(new(SizeType.Percent, 100));
        previews.Controls.Add(ImagePanel("Live camera", _live, _cameraSize), 0, 0);
        previews.Controls.Add(ImagePanel("Last saved image", _saved, _savedSize), 1, 0);
        layout.Controls.Add(previews, 0, 1);
        layout.Controls.Add(_status, 0, 2);
        var close = ActionButton("Close", Close);
        CancelButton = close;
        _good.ForeColor = Color.DarkGreen;
        _ng.ForeColor = Color.DarkRed;
        layout.Controls.Add(Row(_good, _ng, _unlabeled, close), 0, 3);
        Controls.Add(layout);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_camera?.IsConnected == true)
            _previewTimer.Start();
    }

    private async Task UpdatePreviewAsync()
    {
        if (_reading || _saving || _drawing || IsDisposed || Disposing || _camera is null)
            return;

        _reading = true;
        Image? next = null;
        try
        {
            next = await Task.Run(() =>
                _camera.CaptureFrame() is { Length: > 0 } bytes ? Decode(bytes) : null);
            if (IsDisposed || Disposing || _saving || _drawing)
                return;

            ReplaceImage(_live, next);
            if (next is not null && _selectDefaultOnFirstFrame)
                UseRecommendedView();
            UpdatePreviewStatus();
            next = null;
            UpdateButtons();
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                ReplaceImage(_live, null);
                _cameraSize.Text = "Camera preview unavailable";
                ShowStatus(ex.Message, error: true);
                UpdateButtons();
            }
        }
        finally
        {
            next?.Dispose();
            _reading = false;
        }
    }

    private bool ApplyPartNumber()
    {
        try
        {
            string part = InspectionRecipeStore.NormalizePartNumber(_part.Text);
            _part.Text = part;
            if (_partNumber == part)
                return true;
            _partNumber = part;
            Text = $"Dataset Capture · {_partNumber}";
            NewSampleId();
            ReplaceImage(_saved, null);
            _savedSize.Text = "No capture saved yet";
            LoadPartDefaults();
            return true;
        }
        catch (InvalidDataException ex)
        {
            ShowStatus(ex.Message, error: true);
            return false;
        }
    }

    private void LoadPartDefaults()
    {
        InspectionRecipe? recipe = null;
        try { recipe = _recipes?.Load(_partNumber); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            // A part can be captured before it has a valid inspection recipe.
        }
        _recipeCrop = recipe is null ? null : new(recipe.FrameWidth, recipe.FrameHeight, recipe.Crop);
        _previousCrop = null;
        try
        {
            _previousCrop = ClassificationCapture.LoadCrop(Path.Combine(DatasetRoot, $"{_partNumber}-Live-RecipeCrop"),
                _partNumber, CapturePurpose.Classification);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            // A recorded crop from an earlier capture is optional.
        }

        _defect.Items.Clear();
        if (_partNumber == InspectionRecipe.Part001.PartNumber)
            RememberDefect("full_lock_ng");
        foreach (var rule in recipe?.GetNgRules() ?? [])
        {
            if (rule.ModelLabel is { } label)
                RememberDefect(label);
            else if (_partNumber != InspectionRecipe.Part001.PartNumber)
                RememberDefect(rule.DefectName);
        }
        _defect.SelectedIndex = _defect.Items.Count > 0 ? 0 : -1;
        _defect.Text = _defect.SelectedItem?.ToString() ?? "";
        UseRecommendedView();
    }

    private void UseRecommendedView()
    {
        StopDrawing();
        bool classification = Purpose == CapturePurpose.Classification;
        _selectDefaultOnFirstFrame = _live.Image is null && classification;
        _crop = classification && CropMatchesFrame(_recipeCrop) ? _recipeCrop :
            classification && CropMatchesFrame(_previousCrop) ? _previousCrop : null;
        _view.SelectedIndex = _crop is null ? 0 : 1;
        ChangeView();
        ShowViewStatus();
    }

    private void ChangeView()
    {
        bool annotation = Purpose == CapturePurpose.Annotation;
        bool knownCrop = _crop is not null && _crop == (_previousCrop ?? _recipeCrop);
        string framing = !UseCrop ? "FullView" : !annotation && knownCrop ? "RecipeCrop" : "Crop";
        string workflow = annotation ? "Annotation" : "Live";
        string folder = Path.Combine(DatasetRoot, $"{_partNumber}-{workflow}-{framing}");
        if (string.IsNullOrWhiteSpace(_folder.Text) ||
            string.Equals(_folder.Text, _suggestedFolder, StringComparison.OrdinalIgnoreCase))
            _folder.Text = folder;
        _suggestedFolder = folder;
        _unlabeled.Visible = annotation;
        UpdatePreviewStatus();
        UpdateButtons();
        _live.Invalidate();
    }

    private void ShowViewStatus()
    {
        if (_camera?.IsConnected != true)
            ShowStatus("Connect the camera in the main form to capture photos.");
        else if (UseCrop && !CropMatchesFrame(_crop))
            ShowStatus("Draw a crop for this camera frame, load a compatible folder crop, or select Full View.", error: true);
        else if (Purpose == CapturePurpose.Annotation)
            ShowStatus("Save raw images for annotation. GOOD and NG add filename hints. Use Capture Unlabeled to skip the hint.");
        else if (UseCrop)
            ShowStatus("Use this same crop for every class in this dataset. Check that it includes each feature you want to classify.");
        else
            ShowStatus("Full View saves the entire frame. Use Draw Crop to capture just the inspection area.");
    }

    private void LoadCapturedDefects()
    {
        if (Purpose != CapturePurpose.Classification)
            return;
        try
        {
            foreach (string split in new[] { "train", "val" })
            {
                string folder = Path.Combine(_folder.Text.Trim(), split);
                if (!Directory.Exists(folder))
                    continue;
                foreach (string classFolder in Directory.EnumerateDirectories(folder))
                    RememberDefect(Path.GetFileName(classFolder));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            ShowStatus(ex.Message, error: true);
        }
    }

    private void RememberDefect(string name)
    {
        try
        {
            string label = ClassificationCapture.NormalizeDefectName(name);
            if (!_defect.Items.Contains(label))
                _defect.Items.Add(label);
        }
        catch (InvalidDataException)
        {
            // Folder names and legacy recipe labels may not be usable as new capture labels.
        }
    }

    private async Task SaveDefectAsync()
    {
        try
        {
            await SaveAsync(ClassificationCapture.NormalizeDefectName(_defect.Text));
        }
        catch (InvalidDataException ex)
        {
            ShowStatus(ex.Message, error: true);
        }
    }

    private async Task SaveAsync(string? label)
    {
        if (_saving || _drawing || _camera?.IsConnected != true || !ApplyPartNumber())
            return;

        CapturePurpose purpose = Purpose;
        string partNumber = _partNumber;

        string folder = _folder.Text.Trim();
        string sample = _sample.Text;
        var split = (CaptureSplit)_split.SelectedIndex;
        var crop = UseCrop ? _crop : null;
        if (UseCrop && !CropMatchesFrame(crop))
        {
            ShowViewStatus();
            return;
        }

        _saving = true;
        UpdateButtons();
        ShowStatus("Capturing and saving…");
        try
        {
            var result = await Task.Run(() =>
            {
                if (_camera.CaptureFrame() is not { Length: > 0 } bytes)
                    throw new InvalidDataException("The camera returned no frame. Check the connection and retry.");
                return ClassificationCapture.Save(folder, partNumber, sample, split, purpose, label, bytes, crop);
            });
            if (IsDisposed || Disposing)
                return;

            ReplaceImage(_saved, Decode(result.Png));
            _savedSize.Text = $"{(label == "good" ? "GOOD" : label ?? "Unlabeled")} · " +
                $"{(split == CaptureSplit.Train ? "train" : "val")} · {result.Width} × {result.Height}";
            if (label is not null and not "good")
                RememberDefect(label);
            ShowStatus($"Saved {Path.GetRelativePath(folder, result.Path)}");
            _details.SetToolTip(_status, result.Path);
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                ShowStatus(ex.Message, error: true);
        }
        finally
        {
            _saving = false;
            if (!IsDisposed && !Disposing)
                UpdateButtons();
        }
    }

    private void BrowseFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Choose the dataset root for the selected capture purpose.",
            ShowNewFolderButton = true,
            SelectedPath = Directory.Exists(_folder.Text) ? _folder.Text : DatasetRoot
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            _folder.Text = dialog.SelectedPath;
    }

    private void LoadFolderCrop()
    {
        if (!ApplyPartNumber())
            return;
        string folder = _folder.Text.Trim();
        try
        {
            if (!Path.IsPathFullyQualified(folder))
                throw new InvalidDataException("Choose the full path of an existing capture folder first.");
            var crop = ClassificationCapture.LoadCrop(folder, _partNumber, Purpose);
            StopDrawing();
            _selectDefaultOnFirstFrame = false;
            _crop = crop;
            _view.SelectedIndex = crop is null ? 0 : 1;
            ChangeView();
            _folder.Text = folder;
            ShowViewStatus();
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            ShowStatus("This folder has no saved capture settings. Draw a crop or use the recommended view.", error: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException or ArgumentException)
        {
            ShowStatus(ex.Message, error: true);
        }
    }

    private bool CropMatchesFrame(CaptureCrop? crop) =>
        crop is not null && _live.Image is { } frame && crop.FrameWidth == frame.Width && crop.FrameHeight == frame.Height;

    private void ToggleDrawing()
    {
        if (_drawing)
        {
            StopDrawing();
            UpdateButtons();
            ShowViewStatus();
            return;
        }
        if (_live.Image is null || !ApplyPartNumber())
            return;
        _selectDefaultOnFirstFrame = false;
        _drawing = true;
        _live.Cursor = Cursors.Cross;
        _draw.Text = "Cancel Draw";
        UpdateButtons();
        ShowStatus("Drag around the required area in the paused camera preview. Release to use the crop.");
    }

    private void StopDrawing()
    {
        _drawing = false;
        _dragStart = null;
        _live.Capture = false;
        _live.Cursor = Cursors.Default;
        _draw.Text = "Draw Crop";
        _live.Invalidate();
    }

    private void BeginCrop(object? sender, MouseEventArgs e)
    {
        if (!_drawing || e.Button != MouseButtons.Left || !PreviewGeometry.ImageBounds(_live).Contains(e.Location))
            return;
        _live.Capture = true;
        _dragStart = _dragEnd = PreviewGeometry.ImagePoint(_live, e.Location);
    }

    private void MoveCrop(object? sender, MouseEventArgs e)
    {
        if (_dragStart is null)
            return;
        _dragEnd = PreviewGeometry.ImagePoint(_live, e.Location);
        _live.Invalidate();
    }

    private void EndCrop(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || _dragStart is not { } start || _live.Image is not { } frame)
            return;
        var region = PreviewGeometry.DragRegion(start, PreviewGeometry.ImagePoint(_live, e.Location));
        _dragStart = null;
        _live.Capture = false;
        _live.Invalidate();
        if (InspectionRecipe.GetCropValidationError(frame.Width, frame.Height, region) is { } error)
        {
            ShowStatus(error, error: true);
            return;
        }
        _crop = new(frame.Width, frame.Height, region);
        _view.SelectedIndex = 1;
        StopDrawing();
        ChangeView();
        ShowViewStatus();
    }

    private void UpdatePreviewStatus()
    {
        if (_live.Image is not { } frame)
        {
            _cameraSize.Text = "Waiting for live frame";
            return;
        }
        string size = $"Frame {frame.Width} × {frame.Height}";
        if (UseCrop && _crop is { } crop)
        {
            var r = crop.Region;
            size += CropMatchesFrame(crop)
                ? $" · Crop X={r.X}, Y={r.Y}, W={r.Width}, H={r.Height}"
                : $" · Crop needs {crop.FrameWidth} × {crop.FrameHeight}";
        }
        _cameraSize.Text = size;
    }

    private void PaintCrop(object? sender, PaintEventArgs e)
    {
        if (_live.Image is not { } image)
            return;

        var bounds = PreviewGeometry.ImageBounds(_live);
        float scaleX = (float)bounds.Width / image.Width;
        float scaleY = (float)bounds.Height / image.Height;
        if (_dragStart is { } start)
            Draw(PreviewGeometry.DragRegion(start, _dragEnd), DashStyle.Dot);
        else if (UseCrop && CropMatchesFrame(_crop))
            Draw(_crop!.Region, DashStyle.Dash);

        void Draw(PixelRegion region, DashStyle dash)
        {
            using var pen = new Pen(Color.DeepSkyBlue, 2) { DashStyle = dash };
            e.Graphics.DrawRectangle(pen, bounds.X + region.X * scaleX, bounds.Y + region.Y * scaleY,
                region.Width * scaleX, region.Height * scaleY);
        }
    }

    private void UpdateButtons()
    {
        _settings.Enabled = !_saving;
        _draw.Enabled = _live.Image is not null && !_saving;
        bool ready = !_saving && !_drawing && _camera?.IsConnected == true && _live.Image is not null &&
            (!UseCrop || CropMatchesFrame(_crop));
        _good.Enabled = _unlabeled.Enabled = ready;
        _ng.Enabled = ready && !string.IsNullOrWhiteSpace(_defect.Text);
    }

    private void NewSampleId() => _sample.Text = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();

    private void ShowStatus(string message, bool error = false)
    {
        _status.Text = message;
        _status.ForeColor = error ? Color.DarkRed : SystemColors.ControlText;
        _details.SetToolTip(_status, message);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_saving && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _previewTimer.Stop();
        ReplaceImage(_live, null);
        ReplaceImage(_saved, null);
        base.OnFormClosed(e);
    }

    private static Bitmap Decode(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var decoded = Image.FromStream(stream);
        return new Bitmap(decoded);
    }

    private static void ReplaceImage(PictureBox picture, Image? next)
    {
        var previous = picture.Image;
        picture.Image = next;
        previous?.Dispose();
    }

    private static PictureBox Preview() => new()
    {
        Dock = DockStyle.Fill, BackColor = SystemColors.ControlDarkDark, SizeMode = PictureBoxSizeMode.Zoom
    };

    private static Label Caption(string text) => new()
    {
        Text = text, AutoSize = true, Margin = new Padding(3, 7, 6, 4)
    };

    private static ComboBox Choice(params string[] options)
    {
        var control = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
        control.Items.AddRange(options);
        return control;
    }

    private static Button ActionButton(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => action();
        return button;
    }

    private static FlowLayoutPanel Row(params Control[] controls)
    {
        // The form fits these rows at minimum width. Wrapping distorts the parent table's height calculation.
        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false
        };
        row.Controls.AddRange(controls);
        return row;
    }

    private static Control ImagePanel(string title, PictureBox image, Label detail)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        panel.ColumnStyles.Add(new(SizeType.Percent, 100));
        panel.RowStyles.Add(new(SizeType.AutoSize));
        panel.RowStyles.Add(new(SizeType.Percent, 100));
        panel.RowStyles.Add(new(SizeType.AutoSize));
        panel.Controls.Add(Caption(title), 0, 0);
        panel.Controls.Add(image, 0, 1);
        panel.Controls.Add(detail, 0, 2);
        return panel;
    }
}
