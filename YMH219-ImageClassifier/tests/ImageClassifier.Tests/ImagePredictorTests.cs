using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Prediction;

namespace ImageClassifier.Tests;

public class ImagePredictorTests : IClassFixture<ModelFixture>
{
    private readonly ModelFixture _fx;
    public ImagePredictorTests(ModelFixture fx) => _fx = fx;

    [Fact]
    public void Loading_missing_model_throws_ModelLoadException()
    {
        using var p = new ImagePredictor();
        Assert.Throws<ModelLoadException>(() => p.LoadModel(Path.Combine(TestPaths.RepoRoot, "yok.zip")));
        Assert.False(p.IsLoaded);
    }

    [Fact]
    public void Loading_corrupt_model_throws_ModelLoadException()
    {
        string bad = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".zip");
        File.WriteAllText(bad, "bozuk içerik");
        try
        {
            using var p = new ImagePredictor();
            Assert.Throws<ModelLoadException>(() => p.LoadModel(bad));
        }
        finally { File.Delete(bad); }
    }

    [Fact]
    public void Predict_before_loading_model_throws()
    {
        using var p = new ImagePredictor();
        Assert.Throws<ModelLoadException>(() => p.Predict(TestPaths.SampleImage("roses")));
    }

    [Fact]
    public void Predict_missing_image_throws_InvalidImageException() =>
        Assert.Throws<InvalidImageException>(() => _fx.Predictor.Predict(Path.Combine(TestPaths.RepoRoot, "yok.jpg")));

    [Fact]
    public void Model_exposes_five_class_names() =>
        Assert.Equal(new[] { "daisy", "dandelion", "roses", "sunflowers", "tulips" }, _fx.Predictor.Classes.OrderBy(c => c));

    [Theory]
    [InlineData("daisy")]
    [InlineData("dandelion")]
    [InlineData("roses")]
    [InlineData("sunflowers")]
    [InlineData("tulips")]
    public void Predict_returns_normalized_scores_for_all_classes(string cls)
    {
        var r = _fx.Predictor.Predict(TestPaths.SampleImage(cls));

        Assert.Equal(5, r.Scores.Count);
        Assert.InRange(r.Scores.Sum(s => s.Probability), 0.99f, 1.01f);
        Assert.InRange(r.Confidence, 0.2f, 1f);
        Assert.Equal(r.Scores.Max(s => s.Probability), r.Confidence);
    }

    [Fact]
    public void Majority_of_held_out_samples_are_classified_correctly()
    {
        int correct = 0, total = 0;
        foreach (var dir in Directory.GetDirectories(TestPaths.Samples))
            foreach (var file in Directory.GetFiles(dir, "*.jpg"))
            {
                total++;
                if (_fx.Predictor.Predict(file).PredictedLabel == Path.GetFileName(dir)) correct++;
            }

        Assert.Equal(50, total);
        Assert.True(correct / (double)total >= 0.8, $"Doğruluk düşük: {correct}/{total}");
    }
}

public sealed class ModelFixture : IDisposable
{
    public ImagePredictor Predictor { get; } = new();
    public ModelFixture() => Predictor.LoadModel(TestPaths.Model);
    public void Dispose() => Predictor.Dispose();
}
