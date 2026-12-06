namespace ImageClassifier.Core.Prediction;

/// <summary>Varsayılan model dosyasını (models/model.zip) çalışma klasöründen veya depo kökünden bulur.</summary>
public static class ModelLocator
{
    public const string DefaultRelativePath = "models/model.zip";

    /// <summary>Bulunamazsa <c>null</c> döner (hata fırlatmaz; çağıran kullanıcıya model seçtirebilir).</summary>
    public static string? FindDefaultModel()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string candidate = Path.Combine(dir.FullName, "models", "model.zip");
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        return null;
    }
}
