namespace TextExtractor.Services;

public interface IImageOcrEngine
{
    Task<string> ReadAsync(Stream imageStream, CancellationToken cancellationToken);
}
