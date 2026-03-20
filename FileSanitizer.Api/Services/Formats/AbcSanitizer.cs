namespace FileSanitizer.Api.Services.Formats;

public class AbcSanitizer : ISanitizer
{
    private static readonly byte[] Header = "123"u8.ToArray();
    private static readonly byte[] Footer = "789"u8.ToArray();
    private static readonly byte[] ReplacementBlock = "A255C"u8.ToArray();
    private const byte A = (byte)'A';
    private const byte C = (byte)'C';
    private const byte MinNum = (byte)'1';
    private const byte MaxNum = (byte)'9';
    private const int HeaderLength = 3;
    private const int FooterLength = 3;
    private const int BlockSize = 3;

    public string FormatName => "ABC";

    public bool IsSuitableFileFormat(byte[] fileBytes)
    {
        if (fileBytes.Length < HeaderLength + FooterLength)
            return false;

        return fileBytes.AsSpan(0, HeaderLength).SequenceEqual(Header)
            && fileBytes.AsSpan(fileBytes.Length - FooterLength, FooterLength).SequenceEqual(Footer);
    }

    public byte[] Sanitize(byte[] fileBytes)
    {
        ValidateStructure(fileBytes);

        int maliciousCount = CountMaliciousBlocks(fileBytes);

        if (maliciousCount == 0)
            return fileBytes;

        return BuildSanitizedCopy(fileBytes, maliciousCount);
    }

    private int CountMaliciousBlocks(byte[] fileBytes)
    {
        int count = 0;
        for (int i = HeaderLength; i < fileBytes.Length - FooterLength; i += BlockSize)
        {
            ValidateBlock(fileBytes, i);
            if (IsMalicious(fileBytes[i + 1]))
                count++;
        }
        return count;
    }
    private static void ValidateBlock(byte[] fileBytes, int offset)
    {
        if (fileBytes[offset] != A || fileBytes[offset + 2] != C)
            throw new InvalidOperationException(
                $"Invalid ABC file: block at position {offset} does not match 'A*C' pattern.");
    }
    private static bool IsMalicious(byte middle)
    {
        return middle < MinNum || middle > MaxNum;
    }

    private byte[] BuildSanitizedCopy(byte[] fileBytes, int maliciousCount)
    {
        int extraBytes = maliciousCount * (ReplacementBlock.Length - BlockSize); 
        var result = new byte[fileBytes.Length + extraBytes];

        Header.CopyTo(result, 0);

        int writePos = HeaderLength;
        for (int i = HeaderLength; i < fileBytes.Length - FooterLength; i += BlockSize)
        {
            byte middle = fileBytes[i + 1];
            if (IsMalicious(middle))
            {
                ReplacementBlock.CopyTo(result, writePos);
                writePos += ReplacementBlock.Length;
            }
            else
            {
                result[writePos] = fileBytes[i];
                result[writePos + 1] = middle;
                result[writePos + 2] = fileBytes[i + 2];
                writePos += BlockSize;
            }
        }

        Footer.CopyTo(result, writePos);
        return result;
    }

    private static void ValidateStructure(byte[] fileBytes)
    {
        int bodyLength = fileBytes.Length - HeaderLength - FooterLength;
        if (bodyLength % BlockSize != 0)
            throw new InvalidOperationException("Invalid ABC file: body is not composed of complete 3-byte blocks.");
    }
}
