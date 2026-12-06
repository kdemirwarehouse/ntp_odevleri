using System.Text;

namespace ImageClassifier.Core.Training;

/// <summary>Eğitim sonrası test kümesi ölçümleri.</summary>
public sealed class TrainingReport
{
    public required IReadOnlyList<string> Classes { get; init; }
    public required int TrainCount { get; init; }
    public required int TestCount { get; init; }
    public required double MicroAccuracy { get; init; }
    public required double MacroAccuracy { get; init; }
    public required double LogLoss { get; init; }
    public required double[][] ConfusionMatrix { get; init; }
    public required TimeSpan TrainingTime { get; init; }

    /// <summary>Markdown biçiminde insan-okur rapor (README ve models/training-report.md için).</summary>
    public string ToMarkdown(string environment)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Eğitim Raporu").AppendLine();
        sb.AppendLine($"- Ortam: {environment}");
        sb.AppendLine($"- Sınıflar ({Classes.Count}): {string.Join(", ", Classes)}");
        sb.AppendLine($"- Eğitim / test görüntü sayısı: {TrainCount} / {TestCount}");
        sb.AppendLine($"- Eğitim süresi: {TrainingTime.TotalSeconds:0.0} sn");
        sb.AppendLine($"- Doğruluk (micro): **{MicroAccuracy:P2}**");
        sb.AppendLine($"- Doğruluk (macro): {MacroAccuracy:P2}");
        sb.AppendLine($"- Log-loss: {LogLoss:0.000}").AppendLine();
        sb.AppendLine("## Karışıklık matrisi (satır: gerçek, sütun: tahmin)").AppendLine();
        sb.AppendLine("| gerçek \\ tahmin | " + string.Join(" | ", Classes) + " |");
        sb.AppendLine("|---|" + string.Concat(Classes.Select(_ => "---:|")));
        for (int i = 0; i < Classes.Count; i++)
            sb.AppendLine($"| **{Classes[i]}** | " + string.Join(" | ", ConfusionMatrix[i].Select(v => v.ToString("0"))) + " |");
        return sb.ToString();
    }
}
