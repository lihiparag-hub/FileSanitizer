namespace FileSanitizer.Api.Services;

public interface ISanitizer
{
    string FormatName { get; }
    bool IsSuitableFileFormat(byte[] fileBytes);

    byte[] Sanitize(byte[] fileBytes);
}
