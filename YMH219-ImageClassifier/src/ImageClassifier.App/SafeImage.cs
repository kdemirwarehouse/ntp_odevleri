using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;

namespace ImageClassifier.App;

/// <summary>Görüntüyü dosyayı kilitlemeden yükler; geçersiz/bozuk dosyalarda anlaşılır hata verir.</summary>
internal static class SafeImage
{
    public static Image Load(string path)
    {
        ImageFileValidator.EnsureValid(path);
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var original = Image.FromStream(stream);
            return new Bitmap(original); // kopya: dosya serbest kalır
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or IOException)
        {
            throw new InvalidImageException($"Görüntü açılamadı (bozuk olabilir): {path}", ex);
        }
    }
}
