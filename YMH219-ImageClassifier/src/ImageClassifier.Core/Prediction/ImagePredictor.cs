using System.Diagnostics;
using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core.Prediction;

/// <summary>Eğitilmiş ML.NET modelini yükler ve görüntüler için sınıf olasılıklarını üretir.</summary>
public sealed class ImagePredictor : IImagePredictor
{
    private readonly MLContext _ml = new(seed: 42);
    private readonly object _lock = new();
    private PredictionEngine<ModelInput, ModelOutput>? _engine;
    private string[] _classes = Array.Empty<string>();

    public bool IsLoaded => _engine is not null;

    public IReadOnlyList<string> Classes => _classes;

    public string? ModelPath { get; private set; }

    /// <summary>Modeli diskten yükler. Dosya yoksa/bozuksa <see cref="ModelLoadException"/> fırlatır.</summary>
    public void LoadModel(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath))
            throw new ModelLoadException("Model dosyası yolu belirtilmedi.");
        if (!File.Exists(modelPath))
            throw new ModelLoadException($"Model dosyası bulunamadı: {modelPath}");

        try
        {
            var model = _ml.Model.Load(modelPath, out _);
            var engine = _ml.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
            var classes = ReadClassNames(engine.OutputSchema);

            lock (_lock)
            {
                _engine?.Dispose();
                _engine = engine;
                _classes = classes;
                ModelPath = modelPath;
            }
        }
        catch (ImageClassifierException) { throw; }
        catch (Exception ex)
        {
            throw new ModelLoadException($"Model yüklenemedi (dosya bozuk veya uyumsuz olabilir): {modelPath}", ex);
        }
    }

    public PredictionResult Predict(string imagePath)
    {
        if (_engine is null)
            throw new ModelLoadException("Model henüz yüklenmedi. Önce bir model dosyası yükleyin.");

        ImageFileValidator.EnsureValid(imagePath);

        var sw = Stopwatch.StartNew();
        ModelOutput output;
        try
        {
            lock (_lock)
                output = _engine.Predict(new ModelInput { ImagePath = imagePath });
        }
        catch (Exception ex)
        {
            throw new InvalidImageException($"Görüntü işlenemedi: {imagePath}", ex);
        }
        sw.Stop();

        if (output.Score.Length != _classes.Length)
            throw new ImageClassifierException("Model çıktısı sınıf sayısıyla uyuşmuyor.");

        var scores = _classes.Select((label, i) => new ClassScore(label, output.Score[i])).ToList();
        return new PredictionResult(imagePath, scores, sw.Elapsed);
    }

    private static string[] ReadClassNames(DataViewSchema schema)
    {
        var scoreColumn = schema["Score"];
        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        scoreColumn.Annotations.GetValue("SlotNames", ref slotNames);
        return slotNames.DenseValues().Select(v => v.ToString()).ToArray();
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _engine?.Dispose();
            _engine = null;
        }
    }
}
