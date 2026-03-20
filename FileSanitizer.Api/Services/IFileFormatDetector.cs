namespace FileSanitizer.Api.Services;

public interface IFileFormatDetector
{
    ISanitizer? DetectSanitizer(byte[] fileBytes);
}
