using System.Diagnostics;
using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Prediction;

/// <summary>Bir klasördeki tüm görüntüler için toplu tahmin yapar; hatalı dosyaları atlayıp raporlar.</summary>
public sealed class BatchPredictor
{
    private readonly IImagePredictor _predictor;

    public BatchPredictor(IImagePredictor predictor) =>
        _predictor = predictor ?? throw new ArgumentNullException(nameof(predictor));

    /// <param name="folder">Taranacak klasör.</param>
    /// <param name="recursive">Alt klasörlere de bakılsın mı?</param>
    /// <param name="progress">(işlenen, toplam) ilerleme bildirimi.</param>
    public BatchResult PredictFolder(string folder, bool recursive = false,
                                     IProgress<(int Done, int Total)>? progress = null,
                                     CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            throw new InvalidImageException($"Klasör bulunamadı: {folder}");

        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var files = Directory.EnumerateFiles(folder, "*", option)
                             .Where(ImageFileValidator.HasSupportedExtension)
                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                             .ToList();

        if (files.Count == 0)
            throw new InvalidImageException($"Klasörde desteklenen görüntü bulunamadı: {folder}");

        var sw = Stopwatch.StartNew();
        var predictions = new List<PredictionResult>(files.Count);
        var failures = new List<BatchFailure>();

        for (int i = 0; i < files.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                predictions.Add(_predictor.Predict(files[i]));
            }
            catch (InvalidImageException ex)
            {
                failures.Add(new BatchFailure(files[i], ex.Message));
            }
            progress?.Report((i + 1, files.Count));
        }

        sw.Stop();
        return new BatchResult(folder, predictions, failures, sw.Elapsed);
    }
}
