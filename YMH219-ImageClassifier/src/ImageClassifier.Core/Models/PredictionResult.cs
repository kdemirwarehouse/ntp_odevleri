namespace ImageClassifier.Core.Models;

/// <summary>Tek bir görüntünün tahmin sonucu. Değişmez (immutable) bir veri nesnesidir.</summary>
public sealed class PredictionResult
{
    public PredictionResult(string imagePath, IReadOnlyList<ClassScore> scores, TimeSpan elapsed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagePath);
        ArgumentNullException.ThrowIfNull(scores);
        if (scores.Count == 0)
            throw new ArgumentException("En az bir sınıf skoru gereklidir.", nameof(scores));

        ImagePath = imagePath;
        Scores = scores.OrderByDescending(s => s.Probability).ToList();
        Elapsed = elapsed;
    }

    /// <summary>Tahmin yapılan görüntünün dosya yolu.</summary>
    public string ImagePath { get; }

    /// <summary>Tüm sınıfların skorları, olasılığa göre büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<ClassScore> Scores { get; }

    /// <summary>En yüksek olasılıklı sınıf.</summary>
    public ClassScore Top => Scores[0];

    /// <summary>Tahmin edilen etiket.</summary>
    public string PredictedLabel => Top.Label;

    /// <summary>Tahmin edilen etiketin güven skoru (0-1).</summary>
    public float Confidence => Top.Probability;

    /// <summary>Tahminin süresi.</summary>
    public TimeSpan Elapsed { get; }

    public string FileName => Path.GetFileName(ImagePath);
}
