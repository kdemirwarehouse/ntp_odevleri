using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Prediction;

/// <summary>Tek görüntü tahmini sözleşmesi; arayüz ve testler bu soyutlamaya bağlanır.</summary>
public interface IImagePredictor : IDisposable
{
    bool IsLoaded { get; }
    IReadOnlyList<string> Classes { get; }
    void LoadModel(string modelPath);
    PredictionResult Predict(string imagePath);
}
