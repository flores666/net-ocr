using System.Text.Json.Serialization;

namespace TextExtractor.Api.Models;

public class ApiResponse
{
    public string Message { get; set; } = "Error";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ExtractedTextResponse? Data { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public bool IsSuccess { get; set; }

    public static ApiResponse WithMessage(string message, ExtractedTextResponse? data = null, bool isSuccess = false)
    {
        return new ApiResponse
        {
            Message = message,
            Data = data,
            IsSuccess = isSuccess
        };
    }
}