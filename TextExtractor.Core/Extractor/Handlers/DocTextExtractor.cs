using b2xtranslator.DocFileFormat;
using b2xtranslator.OpenXmlLib;
using b2xtranslator.OpenXmlLib.WordprocessingML;
using b2xtranslator.StructuredStorage.Reader;
using TextExtractor.Core.Extractor.Models;
using OpenXmlWordprocessing = DocumentFormat.OpenXml.Packaging.WordprocessingDocument;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class DocTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".doc"
    };

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        b2xtranslator.WordprocessingMLMapping.Converter.Convert(
            new WordDocument(new StructuredStorageReader(document.StoredPath)),
            WordprocessingDocument.Create(document.StoredPath + "x", OpenXmlPackage.DocumentType.Document));
        
        using var wordDoc = OpenXmlWordprocessing.Open(document.StoredPath + "x", false);
        var body = wordDoc.MainDocumentPart?.Document.Body;

        if (body is null)
        {
            return Task.FromResult(string.Empty);
        }

        var text = string.Join(Environment.NewLine, body.Descendants<OpenXmlText>().Select(node => node.Text));
        return Task.FromResult(text);
    }
}