namespace NetOcr.Services;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
