namespace ImageClassifier.Tests;

internal static class TestPaths
{
    public static string RepoRoot { get; } = FindRoot();
    public static string Model => Path.Combine(RepoRoot, "models", "model.zip");
    public static string Samples => Path.Combine(RepoRoot, "samples");
    public static string Dataset => Path.Combine(RepoRoot, "dataset");

    public static string SampleImage(string cls, int n = 1) =>
        Path.Combine(Samples, cls, $"{cls}_{n:000}.jpg");

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ImageClassifier.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Depo kökü bulunamadı.");
    }
}
