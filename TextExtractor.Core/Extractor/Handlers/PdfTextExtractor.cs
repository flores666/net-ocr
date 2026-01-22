using System.Text;
using TextExtractor.Core.Extractor.Models;
using UglyToad.PdfPig;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class PdfTextExtractor : ITextExtractor
{
    private readonly IImageTextExtractor _imageTextExtractor;

    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf"
    };

    public PdfTextExtractor(IImageTextExtractor imageTextExtractor)
    {
        _imageTextExtractor = imageTextExtractor;
    }

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public async Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        using var pdf = PdfDocument.Open(document.StoredPath);
        var textBuilder = new StringBuilder();

        foreach (var page in pdf.GetPages())
        {
            textBuilder.Append(page.Text + Environment.NewLine);

            foreach (var pdfImage in page.GetImages())
            {
                var imageText = await _imageTextExtractor.ExtractAsync(pdfImage.RawBytes.ToArray(), cancellationToken);
                textBuilder.Append(imageText + Environment.NewLine);
            }
        }

        return textBuilder.ToString();
    }
}