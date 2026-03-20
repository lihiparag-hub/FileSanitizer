
namespace FileSanitizer.Api.Services;

public class SanitizationService
{
    private readonly IFileFormatDetector _detector;

    public SanitizationService(IFileFormatDetector detector)
    {
        _detector = detector;
    }

    public byte[] Sanitize(byte[] fileBytes)
    {
        var sanitizer = _detector.DetectSanitizer(fileBytes);
        if (sanitizer is null)
            throw new NotSupportedException("Unsupported file format.");

        var sanitizedBytes = sanitizer.Sanitize(fileBytes);

        return sanitizedBytes;
    }
}
