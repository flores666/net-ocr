namespace TextExtractor.Core.Store;

public class UploadFile
{
    public Stream Content { get; set; }
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public long Length { get; set; }

    public UploadFile(Stream content, string fileName, string contentType, long length)
    {
        Content = content;
        FileName = fileName;
        ContentType = contentType;
        Length = length;
    }
}