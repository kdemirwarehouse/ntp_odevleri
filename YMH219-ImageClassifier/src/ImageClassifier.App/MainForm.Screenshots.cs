using System.Drawing.Imaging;
using ImageClassifier.Core.Prediction;

namespace ImageClassifier.App;

// Geliştirici aracı: README için gerçek uygulama penceresinin ekran görüntülerini üretir.
// Kullanım: ImageClassifier.App.exe --screenshots <çıktı_klasörü> <tek_görüntü> <toplu_klasör>
public partial class MainForm
{
    internal async Task CaptureDocumentationScreenshotsAsync(string outDir, string singleImage, string batchFolder)
    {
        Directory.CreateDirectory(outDir);
        await Task.Delay(1000); // ilk çizim bitsin

        // 1) Tek görüntü tahmini
        tabs.SelectedTab = tabSingle;
        ShowImage(singleImage);
        btnPredict.PerformClick();
        await WaitUntil(() => _lastResult is not null);
        await Task.Delay(500);
        SaveWindowShot(Path.Combine(outDir, "screenshot-single.png"));

        // 2) Toplu tahmin
        tabs.SelectedTab = tabBatch;
        txtFolder.Text = batchFolder;
        chkRecursive.Checked = true;
        UpdateButtons();
        btnRunBatch.PerformClick();
        await WaitUntil(() => _lastBatch is not null);
        await Task.Delay(300);
        if (gridBatch.Rows.Count > 3) gridBatch.Rows[3].Selected = true;
        await Task.Delay(600);
        SaveWindowShot(Path.Combine(outDir, "screenshot-batch.png"));

        Close();
    }

    private static async Task WaitUntil(Func<bool> condition, int timeoutMs = 60000)
    {
        int waited = 0;
        while (!condition() && waited < timeoutMs) { await Task.Delay(100); waited += 100; }
    }

    /// <summary>
    /// Pencereyi DrawToBitmap ile çizer: ekranın başka pencerelerle örtüşmesinden etkilenmez
    /// ve masaüstündeki diğer uygulamaların içeriğini yakalamaz.
    /// </summary>
    private void SaveWindowShot(string file)
    {
        UpdateButtons();
        Refresh();
        Application.DoEvents();
        using var bmp = new Bitmap(ClientSize.Width, ClientSize.Height);
        DrawToBitmap(bmp, new Rectangle(Point.Empty, ClientSize));
        bmp.Save(file, ImageFormat.Png);
    }
}
