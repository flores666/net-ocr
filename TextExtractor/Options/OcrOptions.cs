namespace TextExtractor.Options;

public sealed class OcrOptions
{
    public string DataPath { get; init; } = "tessdata";
    public string Language { get; init; } = "eng";
}
