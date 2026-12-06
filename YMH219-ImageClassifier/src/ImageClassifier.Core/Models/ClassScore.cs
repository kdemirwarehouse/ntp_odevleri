namespace ImageClassifier.Core.Models;

/// <summary>Bir sınıfın (kategorinin) tek bir görüntü için aldığı olasılık değeri.</summary>
/// <param name="Label">Sınıf etiketi (ör. "roses").</param>
/// <param name="Probability">0 ile 1 arasında olasılık.</param>
public sealed record ClassScore(string Label, float Probability)
{
    /// <summary>Yüzde olarak gösterim (ör. "87,4 %").</summary>
    public string Percent => $"{Probability * 100:0.0} %";
}
