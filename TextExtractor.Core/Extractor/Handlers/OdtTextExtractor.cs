using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class OdtTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".odt"
    };

    private static readonly Regex TagRegex = new("<[^>]+>", RegexOptions.Compiled);

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public async Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        using var archive = ZipFile.OpenRead(document.StoredPath);
        var entry = archive.GetEntry("content.xml");
        if (entry is null)
        {
            return string.Empty;
        }

        await using var entryStream = entry.Open();
        using var reader = new StreamReader(entryStream, Encoding.UTF8);
        var xml = await reader.ReadToEndAsync(cancellationToken);

        var withoutTags = TagRegex.Replace(xml, " ");
        return WebUtility.HtmlDecode(withoutTags);
    }
}
