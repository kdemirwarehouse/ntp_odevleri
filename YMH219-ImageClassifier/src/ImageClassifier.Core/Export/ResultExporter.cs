using System.Globalization;
using System.Text;
using System.Text.Json;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Export;

/// <summary>Tahmin sonuçlarını CSV veya JSON dosyasına kaydeder (tüm sınıf skorlarıyla).</summary>
public static class ResultExporter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Save(string path, IReadOnlyList<PredictionResult> results)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ImageClassifierException("Kayıt dosyası yolu belirtilmedi.");
        if (results is null || results.Count == 0)
            throw new ImageClassifierException("Kaydedilecek tahmin sonucu yok.");

        try
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            string content = ext == ".json" ? ToJson(results) : ToCsv(results);
            // UTF-8 BOM: Excel'de Türkçe karakterlerin doğru açılması için.
            File.WriteAllText(path, content, new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException($"Sonuçlar kaydedilemedi: {ex.Message}", ex);
        }
    }

    /// <summary>Sütunlar: dosya, tahmin, güven, sonra her sınıf için olasılık.</summary>
    public static string ToCsv(IReadOnlyList<PredictionResult> results)
    {
        var classes = results[0].Scores.Select(s => s.Label).OrderBy(l => l, StringComparer.Ordinal).ToList();
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(';', new[] { "dosya", "tahmin", "guven" }.Concat(classes.Select(c => $"p_{c}"))));

        foreach (var r in results)
        {
            var byLabel = r.Scores.ToDictionary(s => s.Label, s => s.Probability);
            var cells = new List<string>
            {
                Escape(r.ImagePath), Escape(r.PredictedLabel), r.Confidence.ToString("0.0000", Inv),
            };
            cells.AddRange(classes.Select(c => byLabel.TryGetValue(c, out var p) ? p.ToString("0.0000", Inv) : "0"));
            sb.AppendLine(string.Join(';', cells));
        }
        return sb.ToString();
    }

    public static string ToJson(IReadOnlyList<PredictionResult> results)
    {
        var data = results.Select(r => new
        {
            file = r.ImagePath,
            prediction = r.PredictedLabel,
            confidence = Math.Round(r.Confidence, 4),
            scores = r.Scores.ToDictionary(s => s.Label, s => Math.Round(s.Probability, 4)),
        });
        return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
    }

    private static string Escape(string value) =>
        value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
