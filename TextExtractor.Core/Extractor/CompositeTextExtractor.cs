using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor;

public sealed class CompositeTextExtractor : IDocumentTextExtractor
{
    private readonly IReadOnlyCollection<ITextExtractor> _extractors;

    public CompositeTextExtractor(IEnumerable<ITextExtractor> extractors)
    {
        _extractors = extractors.ToArray();
    }

    public async Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        var extractor = _extractors.FirstOrDefault(candidate => candidate.CanHandle(document));

        if (extractor is null)
        {
            throw new NotSupportedException($"Unsupported document type: {document.Extension}");
        }

        return await extractor.ExtractAsync(document, cancellationToken);
    }
}
