namespace TextExtractor.Core.Extractor.Ocr;

public sealed class Options
{
    public string DataPath { get; init; } = "tessdata";
    public string Language { get; init; } = "eng";
}
