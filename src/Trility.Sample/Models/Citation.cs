using System.Text.Json.Serialization;
using Azure.AI.OpenAI.Chat;

namespace Trility.Sample.Models;

public class Citation
{
    public Citation()
    {
    }

#pragma warning disable AOAI001
    internal Citation(ChatCitation citation)
    {
        Url = citation.Url;
        Title = citation.Title;
        FilePath = citation.FilePath;
        Content = citation.Content;
        Score = citation.RerankScore;
    }
#pragma warning restore AOAI001

    [JsonPropertyName("url")] public string Url { get; set; }
    [JsonPropertyName("title")] public string Title { get; set; }
    [JsonPropertyName("content")] public string Content { get; set; }
    [JsonPropertyName("filePath")] public string FilePath { get; set; }
    [JsonPropertyName("score")] public double? Score { get; set; }
}