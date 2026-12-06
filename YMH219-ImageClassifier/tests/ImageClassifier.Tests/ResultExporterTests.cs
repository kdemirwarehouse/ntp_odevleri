using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Export;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Tests;

public class ResultExporterTests
{
    private static PredictionResult Sample(string file = "a.jpg") => new(file,
        new[] { new ClassScore("gül", 0.1f), new ClassScore("lale", 0.9f) }, TimeSpan.FromMilliseconds(5));

    [Fact]
    public void PredictionResult_orders_scores_and_exposes_top()
    {
        var r = Sample();
        Assert.Equal("lale", r.PredictedLabel);
        Assert.Equal(0.9f, r.Confidence);
        Assert.Equal(new[] { "lale", "gül" }, r.Scores.Select(s => s.Label));
    }

    [Fact]
    public void Csv_contains_header_and_all_class_columns()
    {
        string csv = ResultExporter.ToCsv(new[] { Sample("x.jpg") });
        var lines = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("dosya;tahmin;guven;p_gül;p_lale", lines[0]);
        Assert.Equal("x.jpg;lale;0.9000;0.1000;0.9000", lines[1]);
    }

    [Fact]
    public void Csv_escapes_separator_in_path()
    {
        string csv = ResultExporter.ToCsv(new[] { Sample("a;b.jpg") });
        Assert.Contains("\"a;b.jpg\"", csv);
    }

    [Fact]
    public void Json_is_valid_and_has_scores()
    {
        string json = ResultExporter.ToJson(new[] { Sample() });
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var first = doc.RootElement[0];
        Assert.Equal("lale", first.GetProperty("prediction").GetString());
        Assert.Equal(0.1, first.GetProperty("scores").GetProperty("gül").GetDouble(), 3);
    }

    [Theory]
    [InlineData(".csv")]
    [InlineData(".json")]
    public void Save_writes_file(string ext)
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ext);
        try
        {
            ResultExporter.Save(path, new[] { Sample() });
            Assert.True(new FileInfo(path).Length > 0);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Save_rejects_empty_results() =>
        Assert.Throws<ImageClassifierException>(() => ResultExporter.Save("x.csv", Array.Empty<PredictionResult>()));

    [Fact]
    public void Save_to_missing_directory_throws_friendly_error() =>
        Assert.Throws<ImageClassifierException>(() =>
            ResultExporter.Save(Path.Combine(Path.GetTempPath(), "yok_" + Guid.NewGuid().ToString("N"), "r.csv"), new[] { Sample() }));
}
