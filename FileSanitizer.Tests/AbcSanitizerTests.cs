using System.Text;
using FileSanitizer.Api.Services.Formats;

namespace FileSanitizer.Tests;

public class AbcSanitizerTests
{
    private readonly AbcSanitizer _sanitizer = new();

    [Fact]
    public void CanHandle_ValidAbcFile_ReturnsTrue()
    {
        var bytes = Encoding.ASCII.GetBytes("123A1C789");
        Assert.True(_sanitizer.IsSuitableFileFormat(bytes));
    }

    [Fact]
    public void CanHandle_TooShort_ReturnsFalse()
    {
        var bytes = Encoding.ASCII.GetBytes("12");
        Assert.False(_sanitizer.IsSuitableFileFormat(bytes));
    }

    [Fact]
    public void Sanitize_BenignFile_ReturnsUnchanged()
    {
        var input = Encoding.ASCII.GetBytes("123A1CA3CA7C789");
        var result = _sanitizer.Sanitize(input);
        Assert.Equal("123A1CA3CA7C789", Encoding.ASCII.GetString(result));
    }

    [Fact]
    public void Sanitize_MaliciousFile_ReplacesBlock()
    {
        var maliciousFile = Encoding.ASCII.GetBytes("123A1CA3CAFC789");
        var result = _sanitizer.Sanitize(maliciousFile);
        Assert.Equal("123A1CA3CA255C789", Encoding.ASCII.GetString(result));
    }

    [Fact]
    public void Sanitize_MultipleMaliciousBlocks_ReplacesAll()
    {
        var input = Encoding.ASCII.GetBytes("123AFCAXC789");
        var result = _sanitizer.Sanitize(input);
        Assert.Equal("123A255CA255C789", Encoding.ASCII.GetString(result));
    }

    [Fact]
    public void Sanitize_EmptyBody_ReturnsHeaderAndFooter()
    {
        var input = Encoding.ASCII.GetBytes("123789");
        var result = _sanitizer.Sanitize(input);
        Assert.Equal("123789", Encoding.ASCII.GetString(result));
    }

    [Fact]
    public void IsSuitableFileFormat_InvalidHeader_ReturnsFalse()
    {
        var input = Encoding.ASCII.GetBytes("999A1C789");
        Assert.False(_sanitizer.IsSuitableFileFormat(input));
    }

    [Fact]
    public void IsSuitableFileFormat_InvalidFooter_ReturnsFalse()
    {
        var input = Encoding.ASCII.GetBytes("123A1C000");
        Assert.False(_sanitizer.IsSuitableFileFormat(input));
    }

    [Fact]
    public void Sanitize_InvalidBlockStructure_Throws()
    {
        var input = Encoding.ASCII.GetBytes("123B1C789");
        Assert.Throws<InvalidOperationException>(() => _sanitizer.Sanitize(input));
    }

    [Fact]
    public void Sanitize_BodyNotMultipleOf3_Throws()
    {
        var input = Encoding.ASCII.GetBytes("123A1789");
        Assert.Throws<InvalidOperationException>(() => _sanitizer.Sanitize(input));
    }

    [Fact]
    public void Sanitize_BlockWithZero_IsMalicious()
    {
        var input = Encoding.ASCII.GetBytes("123A0C789");
        var result = _sanitizer.Sanitize(input);
        Assert.Equal("123A255C789", Encoding.ASCII.GetString(result));
    }
}
