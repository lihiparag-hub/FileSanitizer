namespace FileSanitizer.Api.Services;

public class FileFormatDetector : IFileFormatDetector
{
    private readonly IEnumerable<ISanitizer> _sanitizers;

    public FileFormatDetector(IEnumerable<ISanitizer> sanitizers)
    {
        _sanitizers = sanitizers;
    }

    public ISanitizer? DetectSanitizer(byte[] fileBytes)
    {
        return _sanitizers.FirstOrDefault(s => s.IsSuitableFileFormat(fileBytes));
    }
}
