using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TextExtractor.Core.Extractor;
using TextExtractor.Core.Extractor.Handlers;
using TextExtractor.Core.Extractor.Ocr;
using TextExtractor.Core.Store;

namespace TextExtractor.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterExtractor(this IServiceCollection collection, IConfigurationSection ocrConfigurationSection)
    {
        collection.AddSingleton<IImageOcrEngine, TesseractOcrEngine>();

        collection.AddSingleton<ITextExtractor, TextFileExtractor>();
        collection.AddSingleton<ITextExtractor, DocTextExtractor>();
        collection.AddSingleton<ITextExtractor, DocxTextExtractor>();
        collection.AddSingleton<ITextExtractor, OdtTextExtractor>();
        collection.AddSingleton<ITextExtractor, PdfTextExtractor>();
        collection.AddSingleton<ITextExtractor, ImageOcrExtractor>();

        collection.AddSingleton<IDocumentTextExtractor, CompositeTextExtractor>();

        collection.AddSingleton<IImageTextExtractor, ImageOcrExtractor>();
        
        collection.AddOptions<Options>().Bind(ocrConfigurationSection);
        
        return collection;
    }
    
    public static IServiceCollection RegisterStore(this IServiceCollection collection, IConfigurationSection storeConfigurationSection)
    {
        collection.AddSingleton<IDocumentStore, FileDocumentLocalStore>();

        collection.AddOptions<StorageOptions>().Bind(storeConfigurationSection);
        
        return collection;
 
    }
}
