namespace ImageClassifier.Core.Exceptions;

/// <summary>Kütüphanenin tüm özel hatalarının tabanı. Arayüz bu tipi yakalayıp kullanıcıya gösterir.</summary>
public class ImageClassifierException : Exception
{
    public ImageClassifierException(string message) : base(message) { }
    public ImageClassifierException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Model dosyası bulunamadığında veya okunamadığında fırlatılır.</summary>
public sealed class ModelLoadException : ImageClassifierException
{
    public ModelLoadException(string message) : base(message) { }
    public ModelLoadException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Görüntü dosyası yoksa, desteklenmiyorsa veya bozuksa fırlatılır.</summary>
public sealed class InvalidImageException : ImageClassifierException
{
    public InvalidImageException(string message) : base(message) { }
    public InvalidImageException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Veri seti yapısı geçersizse (ör. tek sınıf) fırlatılır.</summary>
public sealed class DatasetException : ImageClassifierException
{
    public DatasetException(string message) : base(message) { }
}
