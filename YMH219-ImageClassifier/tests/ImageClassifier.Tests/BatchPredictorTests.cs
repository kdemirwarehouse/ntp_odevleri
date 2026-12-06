using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Prediction;

namespace ImageClassifier.Tests;

public class BatchPredictorTests : IClassFixture<ModelFixture>
{
    private readonly ModelFixture _fx;
    public BatchPredictorTests(ModelFixture fx) => _fx = fx;

    [Fact]
    public void Folder_prediction_processes_every_image_and_reports_progress()
    {
        var reports = new List<(int, int)>();
        var progress = new SyncProgress(reports);

        var result = new BatchPredictor(_fx.Predictor).PredictFolder(Path.Combine(TestPaths.Samples, "roses"), progress: progress);

        Assert.Equal(10, result.Predictions.Count);
        Assert.Empty(result.Failures);
        Assert.Equal((10, 10), reports[^1]);
        Assert.True(result.LabelCounts["roses"] >= 8);
    }

    [Fact]
    public void Recursive_scan_finds_all_sample_images()
    {
        var result = new BatchPredictor(_fx.Predictor).PredictFolder(TestPaths.Samples, recursive: true);
        Assert.Equal(50, result.TotalCount);
    }

    [Fact]
    public void Corrupt_files_are_reported_not_fatal()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "batch_" + Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            File.Copy(TestPaths.SampleImage("tulips"), Path.Combine(dir, "ok.jpg"));
            File.WriteAllText(Path.Combine(dir, "bozuk.jpg"), "resim değil");

            var result = new BatchPredictor(_fx.Predictor).PredictFolder(dir);

            Assert.Single(result.Predictions);
            Assert.Single(result.Failures);
            Assert.EndsWith("bozuk.jpg", result.Failures[0].ImagePath);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void Missing_or_empty_folder_throws()
    {
        var batch = new BatchPredictor(_fx.Predictor);
        Assert.Throws<InvalidImageException>(() => batch.PredictFolder(Path.Combine(TestPaths.RepoRoot, "yok")));

        string empty = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "empty_" + Guid.NewGuid().ToString("N"))).FullName;
        try { Assert.Throws<InvalidImageException>(() => batch.PredictFolder(empty)); }
        finally { Directory.Delete(empty, true); }
    }

    [Fact]
    public void Cancellation_is_honoured()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.Throws<OperationCanceledException>(() =>
            new BatchPredictor(_fx.Predictor).PredictFolder(TestPaths.Samples, true, null, cts.Token));
    }

    private sealed class SyncProgress : IProgress<(int Done, int Total)>
    {
        private readonly List<(int, int)> _list;
        public SyncProgress(List<(int, int)> list) => _list = list;
        public void Report((int Done, int Total) value) => _list.Add(value);
    }
}
