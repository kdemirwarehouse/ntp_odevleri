namespace ImageClassifier.Core.Models;

/// <summary>Bir görüntünün işlenememesi durumunda hata bilgisi.</summary>
public sealed record BatchFailure(string ImagePath, string Reason);

/// <summary>Klasör bazlı toplu tahmin sonucu: başarılı tahminler ve hatalar.</summary>
public sealed class BatchResult
{
    public BatchResult(string folder, IReadOnlyList<PredictionResult> predictions, IReadOnlyList<BatchFailure> failures, TimeSpan elapsed)
    {
        Folder = folder;
        Predictions = predictions;
        Failures = failures;
        Elapsed = elapsed;
    }

    public string Folder { get; }
    public IReadOnlyList<PredictionResult> Predictions { get; }
    public IReadOnlyList<BatchFailure> Failures { get; }
    public TimeSpan Elapsed { get; }

    public int TotalCount => Predictions.Count + Failures.Count;

    /// <summary>Etiket başına kaç görüntünün o etikete atandığı.</summary>
    public IReadOnlyDictionary<string, int> LabelCounts =>
        Predictions.GroupBy(p => p.PredictedLabel)
                   .OrderByDescending(g => g.Count())
                   .ToDictionary(g => g.Key, g => g.Count());
}
