namespace TextExtractor.Core.Extractor;

public interface IImageTextExtractor
{
    public Task<string> ExtractAsync(byte[] image, CancellationToken cancellationToken);
}