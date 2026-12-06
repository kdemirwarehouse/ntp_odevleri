using Microsoft.ML.Data;

namespace ImageClassifier.Core.Models;

/// <summary>ML.NET boru hattına giren satır: görüntü dosya yolu ve (eğitimde) etiket.</summary>
public sealed class ModelInput
{
    [LoadColumn(0)] public string ImagePath { get; set; } = string.Empty;
    [LoadColumn(1)] public string Label { get; set; } = string.Empty;
}

/// <summary>ML.NET modelinin ürettiği çıktı satırı.</summary>
public sealed class ModelOutput
{
    [ColumnName("PredictedLabel")] public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her sınıf için olasılık (SdcaMaximumEntropy → softmax).</summary>
    [ColumnName("Score")] public float[] Score { get; set; } = Array.Empty<float>();
}
