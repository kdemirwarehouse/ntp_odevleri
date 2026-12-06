using Microsoft.ML;
using Microsoft.ML.Transforms.Image;

namespace ImageClassifier.Core.Training;

/// <summary>
/// Transfer öğrenme boru hattı: görüntü → 224x224 → piksel tensörü → MobileNetV2 (ONNX, özellik çıkarıcı)
/// → 1280 boyutlu özellik vektörü → L-BFGS Maximum Entropy (çok sınıflı lojistik regresyon).
/// </summary>
public static class PipelineFactory
{
    public const int ImageSize = 224;
    public const string LabelKeyColumn = "LabelKey";
    public const string FeatureColumn = "features";

    // MobileNetV2 (ImageNet) girdisi: (piksel/255 - ortalama) / std. ExtractPixels (piksel - offset) * scale
    // uyguladığı için kanalların ortalama değerleriyle yaklaşık eşdeğer bir normalizasyon kullanılır.
    private const float PixelOffset = 114.8f;   // ≈ 0.45 * 255
    private const float PixelScale = 1f / 57.63f; // ≈ 1 / (0.226 * 255)

    /// <summary>Özellik çıkarıcı kısmı: eğitim ve tahmin için ortak adımlar.</summary>
    public static IEstimator<ITransformer> BuildFeaturizer(MLContext ml, string onnxModelPath) =>
        ml.Transforms.LoadImages("ImageObject", imageFolder: null, inputColumnName: "ImagePath")
          .Append(ml.Transforms.ResizeImages("ImageObject", ImageSize, ImageSize, inputColumnName: "ImageObject",
                  resizing: ImageResizingEstimator.ResizingKind.IsoCrop))
          .Append(ml.Transforms.ExtractPixels("input", "ImageObject",
                  interleavePixelColors: false, offsetImage: PixelOffset, scaleImage: PixelScale, outputAsFloatArray: true))
          .Append(ml.Transforms.ApplyOnnxModel(
                  outputColumnNames: new[] { FeatureColumn },
                  inputColumnNames: new[] { "input" },
                  modelFile: onnxModelPath));

    /// <summary>Tam eğitim boru hattı (etiket anahtarı + özellikler + sınıflandırıcı).</summary>
    public static IEstimator<ITransformer> BuildTrainingPipeline(MLContext ml, string onnxModelPath) =>
        ml.Transforms.Conversion.MapValueToKey(LabelKeyColumn, "Label")
          .Append(BuildFeaturizer(ml, onnxModelPath))
          .AppendCacheCheckpoint(ml)
          .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                  labelColumnName: LabelKeyColumn,
                  featureColumnName: FeatureColumn,
                  l2Regularization: 1f,
                  l1Regularization: 0f,
                  historySize: 20, optimizationTolerance: 1e-6f))
          .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
}
