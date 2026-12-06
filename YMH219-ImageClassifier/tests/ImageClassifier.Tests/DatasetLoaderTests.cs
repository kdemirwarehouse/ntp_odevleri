using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Training;

namespace ImageClassifier.Tests;

public class DatasetLoaderTests
{
    [Fact]
    public void Real_dataset_has_five_balanced_classes()
    {
        var rows = DatasetLoader.Load(TestPaths.Dataset);
        var counts = DatasetLoader.CountByClass(rows);

        Assert.Equal(5, counts.Count);
        Assert.All(counts.Values, c => Assert.Equal(150, c));
    }

    [Fact]
    public void Missing_directory_throws_DatasetException() =>
        Assert.Throws<DatasetException>(() => DatasetLoader.Load(Path.Combine(TestPaths.RepoRoot, "yok_klasor")));

    [Fact]
    public void Single_class_dataset_is_rejected()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ds_" + Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(dir, "tek"));
            File.WriteAllBytes(Path.Combine(dir, "tek", "a.jpg"), new byte[] { 0xFF, 0xD8, 0xFF });
            Assert.Throws<DatasetException>(() => DatasetLoader.Load(dir));
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void Stratified_split_keeps_every_class_in_both_sets()
    {
        var rows = DatasetLoader.Load(TestPaths.Dataset);
        var (train, test) = ModelTrainer.StratifiedSplit(rows, 0.2, new Random(1));

        Assert.Equal(rows.Count, train.Count + test.Count);
        Assert.Equal(5, train.Select(r => r.Label).Distinct().Count());
        Assert.Equal(5, test.Select(r => r.Label).Distinct().Count());
        Assert.Empty(train.Select(r => r.ImagePath).Intersect(test.Select(r => r.ImagePath)));
        Assert.All(test.GroupBy(r => r.Label), g => Assert.Equal(30, g.Count()));
    }
}
