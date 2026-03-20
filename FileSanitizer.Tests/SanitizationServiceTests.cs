using System.Text;
using FileSanitizer.Api.Services;
using FileSanitizer.Api.Services.Formats;

namespace FileSanitizer.Tests;

public class SanitizationServiceTests
{
    private readonly SanitizationService _service;

    public SanitizationServiceTests()
    {
        var sanitizers = new ISanitizer[] { new AbcSanitizer() };
        var detector = new FileFormatDetector(sanitizers);
        _service = new SanitizationService(detector);
    }

    [Fact]
    public void Sanitize_UnsupportedFormat_Throws()
    {
        var bytes = Encoding.ASCII.GetBytes("NOT_VALID");
        Assert.Throws<NotSupportedException>(() => _service.Sanitize(bytes));
    }

    [Fact]
    public void Sanitize_ValidFile_DetectsByContent()
    {
        var bytes = Encoding.ASCII.GetBytes("123A1C789");
        var result = _service.Sanitize(bytes);
        Assert.Equal("123A1C789", Encoding.ASCII.GetString(result));
    }
}
