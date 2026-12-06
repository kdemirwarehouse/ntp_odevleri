using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Export;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Prediction;

namespace ImageClassifier.App;

public partial class MainForm : Form
{
    private readonly ImagePredictor _predictor = new();
    private string? _selectedImagePath;
    private PredictionResult? _lastResult;
    private BatchResult? _lastBatch;
    private CancellationTokenSource? _batchCts;

    public MainForm()
    {
        InitializeComponent();
    }

    // ---------- Başlangıç / model ----------

    private void MainForm_Load(object? sender, EventArgs e)
    {
        string? modelPath = ModelLocator.FindDefaultModel();
        if (modelPath is null)
        {
            SetStatus("Model dosyası bulunamadı. \"Model Yükle...\" ile bir .zip modeli seçin.");
            return;
        }
        TryLoadModel(modelPath);
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _batchCts?.Cancel();
        picImage.Image?.Dispose();
        picBatchPreview.Image?.Dispose();
        _predictor.Dispose();
    }

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Model dosyası seç",
            Filter = "ML.NET modeli (*.zip)|*.zip|Tüm dosyalar|*.*",
        };
        if (dlg.ShowDialog(this) == DialogResult.OK) TryLoadModel(dlg.FileName);
    }

    private bool TryLoadModel(string path)
    {
        try
        {
            UseWaitCursor = true;
            _predictor.LoadModel(path);
            lblModel.Text = $"Model: {Path.GetFileName(path)}  •  {_predictor.Classes.Count} sınıf ({string.Join(", ", _predictor.Classes)})";
            SetStatus($"Model yüklendi: {path}");
            UpdateButtons();
            return true;
        }
        catch (ImageClassifierException ex)
        {
            lblModel.Text = "Model: yüklenmedi";
            ShowError("Model yüklenemedi", ex.Message);
            UpdateButtons();
            return false;
        }
        finally { UseWaitCursor = false; }
    }

    // ---------- Tek görüntü ----------

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Title = "Görüntü seç", Filter = ImageFileValidator.DialogFilter };
        if (dlg.ShowDialog(this) == DialogResult.OK) ShowImage(dlg.FileName);
    }

    private void picImage_DragEnter(object? sender, DragEventArgs e) =>
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

    private void picImage_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
            ShowImage(files[0]);
    }

    /// <summary>Görüntüyü PictureBox'ta gösterir; geçersizse hatayı kullanıcıya bildirir.</summary>
    private void ShowImage(string path)
    {
        try
        {
            var image = SafeImage.Load(path);
            var old = picImage.Image;
            picImage.Image = image;
            old?.Dispose();

            _selectedImagePath = path;
            ClearResult("Görüntü hazır. \"Tahmin Et\" düğmesine basın.");
            SetStatus($"Seçildi: {path}  ({image.Width}×{image.Height})");
        }
        catch (ImageClassifierException ex)
        {
            ShowError("Görüntü açılamadı", ex.Message);
        }
        UpdateButtons();
    }

    private async void btnPredict_Click(object? sender, EventArgs e)
    {
        if (_selectedImagePath is null) return;

        string path = _selectedImagePath;
        SetBusy(true, "Tahmin ediliyor...");
        try
        {
            var result = await Task.Run(() => _predictor.Predict(path));
            _lastResult = result;
            ShowResult(result);
            SetStatus($"Tahmin tamamlandı ({result.Elapsed.TotalMilliseconds:0} ms)");
        }
        catch (ImageClassifierException ex)
        {
            ClearResult("Tahmin yapılamadı.");
            ShowError("Tahmin hatası", ex.Message);
        }
        finally { SetBusy(false); }
    }

    private void ShowResult(PredictionResult r)
    {
        lblPredicted.Text = r.PredictedLabel;
        lblPredicted.ForeColor = ConfidenceColor(r.Confidence);
        lblConfidence.Text = $"Güven skoru: {r.Confidence * 100:0.0} %";
        barConfidence.Value = Math.Clamp((int)(r.Confidence * 1000), 0, 1000);
        lblNote.Text = r.Confidence < 0.5f
            ? "Düşük güven: model bu görüntüden emin değil."
            : "Sonuç yüksek güvenle tahmin edildi.";

        gridScores.Rows.Clear();
        foreach (var s in r.Scores)
            gridScores.Rows.Add(s.Label, s.Percent, s.Probability);
        gridScores.ClearSelection();
        btnSaveSingle.Enabled = true;
    }

    private void ClearResult(string note)
    {
        _lastResult = null;
        lblPredicted.Text = "—";
        lblPredicted.ForeColor = SystemColors.ControlText;
        lblConfidence.Text = "Güven skoru: —";
        barConfidence.Value = 0;
        lblNote.Text = note;
        gridScores.Rows.Clear();
        btnSaveSingle.Enabled = false;
    }

    private void btnSaveSingle_Click(object? sender, EventArgs e)
    {
        if (_lastResult is null) return;
        SaveResults(new[] { _lastResult }, "tahmin");
    }

    /// <summary>"Dağılım" sütununa olasılık çubuğu çizer.</summary>
    private void gridScores_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colScoreBar.Index || e.Graphics is null) return;

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
        if (e.Value is float p)
        {
            var bar = Rectangle.Inflate(e.CellBounds, -6, -8);
            bar.Width = Math.Max(2, (int)(bar.Width * p));
            using var brush = new SolidBrush(e.RowIndex == 0 ? Color.FromArgb(46, 125, 50) : Color.FromArgb(120, 144, 190));
            e.Graphics.FillRectangle(brush, bar);
        }
        e.Handled = true;
    }

    // ---------- Toplu tahmin ----------

    private void btnBrowseFolder_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin",
            UseDescriptionForTitle = true,
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        txtFolder.Text = dlg.SelectedPath;
        UpdateButtons();
    }

    private async void btnRunBatch_Click(object? sender, EventArgs e)
    {
        string folder = txtFolder.Text;
        bool recursive = chkRecursive.Checked;

        _batchCts = new CancellationTokenSource();
        var token = _batchCts.Token;
        var progress = new Progress<(int Done, int Total)>(p =>
        {
            barBatch.Maximum = p.Total;
            barBatch.Value = p.Done;
            lblBatchSummary.Text = $"İşleniyor: {p.Done} / {p.Total}";
        });

        SetBatchRunning(true);
        gridBatch.Rows.Clear();
        ClearBatchPreview();
        SetStatus("Toplu tahmin çalışıyor...");

        try
        {
            var batch = new BatchPredictor(_predictor);
            var result = await Task.Run(() => batch.PredictFolder(folder, recursive, progress, token), token);
            ShowBatchResult(result);
        }
        catch (OperationCanceledException)
        {
            lblBatchSummary.Text = "İptal edildi.";
            SetStatus("Toplu tahmin iptal edildi.");
        }
        catch (ImageClassifierException ex)
        {
            lblBatchSummary.Text = "Toplu tahmin yapılamadı.";
            ShowError("Toplu tahmin hatası", ex.Message);
        }
        finally
        {
            _batchCts.Dispose();
            _batchCts = null;
            SetBatchRunning(false);
        }
    }

    private void btnCancelBatch_Click(object? sender, EventArgs e) => _batchCts?.Cancel();

    private void ShowBatchResult(BatchResult result)
    {
        _lastBatch = result;
        gridBatch.Rows.Clear();
        foreach (var p in result.Predictions)
        {
            var second = p.Scores.Count > 1 ? $"{p.Scores[1].Label} ({p.Scores[1].Percent})" : "—";
            int row = gridBatch.Rows.Add(Path.GetRelativePath(result.Folder, p.ImagePath), p.PredictedLabel, $"{p.Confidence * 100:0.0} %", second);
            gridBatch.Rows[row].Tag = p;
            if (p.Confidence < 0.5f) gridBatch.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(192, 57, 43);
        }
        foreach (var f in result.Failures)
        {
            int row = gridBatch.Rows.Add(Path.GetRelativePath(result.Folder, f.ImagePath), "HATA", "—", f.Reason);
            gridBatch.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(253, 236, 234);
        }

        string counts = string.Join(", ", result.LabelCounts.Select(kv => $"{kv.Key}: {kv.Value}"));
        lblBatchSummary.Text = $"{result.TotalCount} görüntü işlendi ({result.Elapsed.TotalSeconds:0.0} sn)  •  {counts}" +
                               (result.Failures.Count > 0 ? $"  •  {result.Failures.Count} hatalı dosya" : string.Empty);
        SetStatus($"Toplu tahmin tamamlandı: {result.Predictions.Count} başarılı, {result.Failures.Count} hatalı.");
        gridBatch.ClearSelection();
    }

    private void btnSaveBatch_Click(object? sender, EventArgs e)
    {
        if (_lastBatch is { Predictions.Count: > 0 } batch)
            SaveResults(batch.Predictions, "toplu_tahmin");
    }

    private void gridBatch_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridBatch.SelectedRows.Count == 0 || gridBatch.SelectedRows[0].Tag is not PredictionResult p)
        {
            ClearBatchPreview();
            return;
        }
        try
        {
            var image = SafeImage.Load(p.ImagePath);
            var old = picBatchPreview.Image;
            picBatchPreview.Image = image;
            old?.Dispose();
        }
        catch (ImageClassifierException)
        {
            ClearBatchPreview();
        }
    }

    private void ClearBatchPreview()
    {
        var old = picBatchPreview.Image;
        picBatchPreview.Image = null;
        old?.Dispose();
    }

    private void SetBatchRunning(bool running)
    {
        UseWaitCursor = running;
        btnCancelBatch.Enabled = running;
        btnBrowseFolder.Enabled = btnLoadModel.Enabled = !running;
        chkRecursive.Enabled = !running;
        tabSingle.Enabled = !running;
        if (running) { btnRunBatch.Enabled = false; btnSaveBatch.Enabled = false; }
        else UpdateButtons();
    }

    // ---------- Ortak yardımcılar ----------

    private void SaveResults(IReadOnlyList<PredictionResult> results, string defaultName)
    {
        using var dlg = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv|JSON dosyası (*.json)|*.json",
            FileName = defaultName,
            AddExtension = true,
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ResultExporter.Save(dlg.FileName, results);
            SetStatus($"{results.Count} sonuç kaydedildi: {dlg.FileName}");
            MessageBox.Show(this, $"{results.Count} sonuç kaydedildi:\n{dlg.FileName}", "Kaydedildi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ImageClassifierException ex)
        {
            ShowError("Kaydedilemedi", ex.Message);
        }
    }

    private static Color ConfidenceColor(float c) =>
        c >= 0.7f ? Color.FromArgb(46, 125, 50) : c >= 0.5f ? Color.FromArgb(230, 126, 34) : Color.FromArgb(192, 57, 43);

    private void SetStatus(string text) => lblStatus.Text = text;

    private void ShowError(string title, string message)
    {
        SetStatus($"Hata: {message}");
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void SetBusy(bool busy, string? message = null)
    {
        UseWaitCursor = busy;
        if (message is not null) SetStatus(message);
        if (busy)
        {
            btnPredict.Enabled = btnSelectImage.Enabled = btnLoadModel.Enabled = false;
        }
        else
        {
            btnSelectImage.Enabled = btnLoadModel.Enabled = true;
            UpdateButtons();
        }
    }

    private void UpdateButtons()
    {
        btnPredict.Enabled = _predictor.IsLoaded && _selectedImagePath is not null;
        btnRunBatch.Enabled = _predictor.IsLoaded && Directory.Exists(txtFolder.Text);
        btnSaveBatch.Enabled = _lastBatch is { Predictions.Count: > 0 };
    }
}
