using ImageClassifier.Core.Exceptions;

namespace ImageClassifier.Core.Data;

/// <summary>Görüntü dosyalarının varlığını, uzantısını ve içeriğini (imza baytları) doğrular.</summary>
public static class ImageFileValidator
{
    public static readonly IReadOnlySet<string> SupportedExtensions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

    /// <summary>Dosya diyalogları için filtre metni.</summary>
    public const string DialogFilter =
        "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar|*.*";

    public static bool HasSupportedExtension(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path));

    /// <summary>Geçerli bir görüntü değilse <see cref="InvalidImageException"/> fırlatır.</summary>
    public static void EnsureValid(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new InvalidImageException("Görüntü yolu boş olamaz.");

        if (!File.Exists(path))
            throw new InvalidImageException($"Görüntü dosyası bulunamadı: {path}");

        if (!HasSupportedExtension(path))
            throw new InvalidImageException(
                $"Desteklenmeyen dosya türü '{Path.GetExtension(path)}'. Desteklenenler: {string.Join(", ", SupportedExtensions)}");

        var info = new FileInfo(path);
        if (info.Length == 0)
            throw new InvalidImageException($"Görüntü dosyası boş: {path}");

        if (!HasImageSignature(path))
            throw new InvalidImageException($"Dosya geçerli bir görüntü değil veya bozuk: {path}");
    }

    /// <summary>JPEG, PNG, BMP ve GIF dosya imzalarını (magic bytes) kontrol eder.</summary>
    internal static bool HasImageSignature(string path)
    {
        try
        {
            Span<byte> h = stackalloc byte[8];
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            int read = fs.Read(h);
            if (read < 3) return false;

            bool jpeg = h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
            bool png = read >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47;
            bool bmp = h[0] == 0x42 && h[1] == 0x4D;
            bool gif = h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46;
            return jpeg || png || bmp || gif;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }
}
