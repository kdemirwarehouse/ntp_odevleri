using System.Diagnostics;
using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using Microsoft.ML;

namespace ImageClassifier.Core.Training;

/// <summary>Veri setinden modeli eğitir, test kümesinde değerlendirir ve .zip olarak kaydeder.</summary>
public sealed class ModelTrainer
{
    private readonly MLContext _ml;

    public ModelTrainer(int seed = 42) => _ml = new MLContext(seed);

    public TrainingReport Train(string datasetDirectory, string onnxModelPath, string outputModelPath,
                                double testFraction = 0.2, Action<string>? log = null)
    {
        if (!File.Exists(onnxModelPath))
            throw new ModelLoadException($"Önceden eğitilmiş ONNX modeli bulunamadı: {onnxModelPath}");
        if (testFraction is <= 0 or >= 0.5)
            throw new ArgumentOutOfRangeException(nameof(testFraction), "Test oranı 0 ile 0,5 arasında olmalıdır.");

        var rows = DatasetLoader.Load(datasetDirectory);
        var counts = DatasetLoader.CountByClass(rows);
        log?.Invoke($"Veri seti: {rows.Count} görüntü, {counts.Count} sınıf → " +
                    string.Join(", ", counts.Select(kv => $"{kv.Key}={kv.Value}")));

        var (train, test) = StratifiedSplit(rows, testFraction, new Random(42));
        log?.Invoke($"Bölme: eğitim={train.Count}, test={test.Count}");

        var trainData = _ml.Data.LoadFromEnumerable(train);
        var testData = _ml.Data.LoadFromEnumerable(test);

        var sw = Stopwatch.StartNew();
        log?.Invoke("Model eğitiliyor (özellik çıkarımı + L-BFGS)...");
        var model = PipelineFactory.BuildTrainingPipeline(_ml, onnxModelPath).Fit(trainData);
        sw.Stop();

        log?.Invoke("Test kümesi değerlendiriliyor...");
        var metrics = _ml.MulticlassClassification.Evaluate(model.Transform(testData),
                                                            labelColumnName: PipelineFactory.LabelKeyColumn);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputModelPath))!);
        _ml.Model.Save(model, trainData.Schema, outputModelPath);
        log?.Invoke($"Model kaydedildi: {outputModelPath}");

        return new TrainingReport
        {
            Classes = counts.Keys.ToList(),
            TrainCount = train.Count,
            TestCount = test.Count,
            MicroAccuracy = metrics.MicroAccuracy,
            MacroAccuracy = metrics.MacroAccuracy,
            LogLoss = metrics.LogLoss,
            ConfusionMatrix = metrics.ConfusionMatrix.Counts.Select(r => r.ToArray()).ToArray(),
            TrainingTime = sw.Elapsed,
        };
    }

    /// <summary>Her sınıftan aynı oranda test örneği ayırır (tabakalı bölme).</summary>
    internal static (List<ModelInput> Train, List<ModelInput> Test) StratifiedSplit(
        IEnumerable<ModelInput> rows, double testFraction, Random rng)
    {
        var train = new List<ModelInput>();
        var test = new List<ModelInput>();
        foreach (var group in rows.GroupBy(r => r.Label).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var shuffled = group.OrderBy(_ => rng.Next()).ToList();
            int testCount = Math.Max(1, (int)Math.Round(shuffled.Count * testFraction));
            test.AddRange(shuffled.Take(testCount));
            train.AddRange(shuffled.Skip(testCount));
        }
        return (train, test);
    }
}
