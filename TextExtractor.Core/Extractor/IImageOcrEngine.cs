namespace TextExtractor.Core.Extractor;

public interface IImageOcrEngine
{
    Task<string> ExtractAsync(Stream imageStream, CancellationToken cancellationToken);
}
