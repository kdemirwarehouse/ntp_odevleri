using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Data;

/// <summary>
/// Klasör yapısından etiketli veri seti okur: <c>dataset/&lt;sınıf_adı&gt;/*.jpg</c>.
/// Klasör adı sınıf etiketi olur.
/// </summary>
public static class DatasetLoader
{
    /// <summary>En az iki sınıf ve her sınıfta en az bir görüntü bulunmalıdır.</summary>
    public static IReadOnlyList<ModelInput> Load(string datasetDirectory)
    {
        if (string.IsNullOrWhiteSpace(datasetDirectory) || !Directory.Exists(datasetDirectory))
            throw new DatasetException($"Veri seti klasörü bulunamadı: {datasetDirectory}");

        var rows = new List<ModelInput>();
        var classDirs = Directory.GetDirectories(datasetDirectory).OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

        foreach (var dir in classDirs)
        {
            string label = Path.GetFileName(dir);
            var files = Directory.EnumerateFiles(dir)
                                 .Where(ImageFileValidator.HasSupportedExtension)
                                 .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

            rows.AddRange(files.Select(f => new ModelInput { ImagePath = f, Label = label }));
        }

        int classCount = rows.Select(r => r.Label).Distinct().Count();
        if (classCount < 2)
            throw new DatasetException(
                $"Eğitim için en az 2 sınıf gerekir; '{datasetDirectory}' içinde {classCount} sınıf bulundu.");

        return rows;
    }

    /// <summary>Sınıf adı → görüntü sayısı özeti.</summary>
    public static IReadOnlyDictionary<string, int> CountByClass(IEnumerable<ModelInput> rows) =>
        rows.GroupBy(r => r.Label).OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count());
}
