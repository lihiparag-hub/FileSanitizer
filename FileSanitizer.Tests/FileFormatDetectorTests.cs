using System.Text;
using FileSanitizer.Api.Services;
using FileSanitizer.Api.Services.Formats;

namespace FileSanitizer.Tests;

public class FileFormatDetectorTests
{
    private readonly FileFormatDetector _detector;

    public FileFormatDetectorTests()
    {
        _detector = new FileFormatDetector(new ISanitizer[] { new AbcSanitizer() });
    }

    [Fact]
    public void DetectSanitizer_AbcFile_ReturnsAbcByContent()
    {
        var bytes = Encoding.ASCII.GetBytes("123A1C789");
        var sanitizer = _detector.DetectSanitizer(bytes);
        Assert.NotNull(sanitizer);
        Assert.Equal("ABC", sanitizer.FormatName);
    }

    [Fact]
    public void DetectSanitizer_UnknownFormat_ReturnsNull()
    {
        var bytes = Encoding.ASCII.GetBytes("UNKNOWN_FORMAT");
        var sanitizer = _detector.DetectSanitizer(bytes);
        Assert.Null(sanitizer);
    }
}
