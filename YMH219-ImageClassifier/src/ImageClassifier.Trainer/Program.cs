using System.Runtime.InteropServices;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Training;

// Kullanım: dotnet run --project src/ImageClassifier.Trainer -- [--dataset yol] [--base-model yol] [--output yol] [--test-fraction 0.2]
var options = ParseArgs(args);
string root = FindRepoRoot();

string dataset = options.GetValueOrDefault("dataset") ?? Path.Combine(root, "dataset");
string onnx = options.GetValueOrDefault("base-model") ?? Path.Combine(root, "pretrained", "mobilenetv2_features.onnx");
string output = options.GetValueOrDefault("output") ?? Path.Combine(root, "models", "model.zip");
double testFraction = double.Parse(options.GetValueOrDefault("test-fraction") ?? "0.2", System.Globalization.CultureInfo.InvariantCulture);

Console.WriteLine("=== YMH219 ImageClassifier - Model Eğitimi ===");
try
{
    var report = new ModelTrainer().Train(dataset, onnx, output, testFraction, Console.WriteLine);

    string env = $"CPU ({Environment.ProcessorCount} mantıksal çekirdek), {RuntimeInformation.OSDescription}, {RuntimeInformation.FrameworkDescription}";
    string markdown = report.ToMarkdown(env);
    string reportPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, "training-report.md");
    File.WriteAllText(reportPath, markdown);

    Console.WriteLine();
    Console.WriteLine(markdown);
    Console.WriteLine($"Rapor: {reportPath}");
    return 0;
}
catch (ImageClassifierException ex)
{
    Console.Error.WriteLine($"HATA: {ex.Message}");
    return 1;
}

static Dictionary<string, string> ParseArgs(string[] args)
{
    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    for (int i = 0; i < args.Length - 1; i += 2)
        if (args[i].StartsWith("--")) map[args[i][2..]] = args[i + 1];
    return map;
}

static string FindRepoRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ImageClassifier.slnx")))
        dir = dir.Parent;
    return dir?.FullName ?? Directory.GetCurrentDirectory();
}
