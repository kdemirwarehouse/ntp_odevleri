using ImageClassifier.Core.Data;
using ImageClassifier.Core.Exceptions;

namespace ImageClassifier.Tests;

public class ImageFileValidatorTests : IDisposable
{
    private readonly string _dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "imgtest_" + Guid.NewGuid().ToString("N"))).FullName;

    public void Dispose() => Directory.Delete(_dir, true);

    [Fact]
    public void Null_or_empty_path_is_rejected()
    {
        Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid(null));
        Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid("  "));
    }

    [Fact]
    public void Missing_file_is_rejected()
    {
        var ex = Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid(Path.Combine(_dir, "yok.jpg")));
        Assert.Contains("bulunamadı", ex.Message);
    }

    [Fact]
    public void Unsupported_extension_is_rejected()
    {
        string f = Path.Combine(_dir, "not.txt");
        File.WriteAllText(f, "merhaba");
        Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid(f));
    }

    [Fact]
    public void Empty_file_is_rejected()
    {
        string f = Path.Combine(_dir, "empty.jpg");
        File.WriteAllBytes(f, Array.Empty<byte>());
        Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid(f));
    }

    [Fact]
    public void Fake_image_with_valid_extension_is_rejected()
    {
        string f = Path.Combine(_dir, "fake.png");
        File.WriteAllText(f, "bu bir resim değil");
        Assert.Throws<InvalidImageException>(() => ImageFileValidator.EnsureValid(f));
    }

    [Fact]
    public void Real_sample_image_is_accepted()
    {
        ImageFileValidator.EnsureValid(TestPaths.SampleImage("roses"));
    }

    [Theory]
    [InlineData("a.JPG", true)]
    [InlineData("a.jpeg", true)]
    [InlineData("a.png", true)]
    [InlineData("a.pdf", false)]
    [InlineData("a", false)]
    public void Extension_check_is_case_insensitive(string name, bool expected) =>
        Assert.Equal(expected, ImageFileValidator.HasSupportedExtension(name));
}
