using System.Linq;
using System.Text.Json.Serialization;
using OpenAI.Chat;
using Trility.Sample.Services;

namespace Trility.Sample.Models;

public class Message
{
    public Message()
    {
    }

    internal Message(ChatMessage message, Citation[] citations)
    {
        if (message is SystemChatMessage)
            Role = ChatMessageRole.System;
        if (message is UserChatMessage)
            Role = ChatMessageRole.User;
        if (message is AssistantChatMessage)
            Role = ChatMessageRole.Assistant;

        Content = message.Content.FirstOrDefault()?.Text;
        Citations = citations;
    }

    [JsonPropertyName("role")] public ChatMessageRole Role { get; set; }

    [JsonPropertyName("content")] public string Content { get; set; }

    [JsonPropertyName("citations")] public Citation[] Citations { get; set; }

    public ChatMessage ToChatMessage()
    {
        return Role switch
        {
            ChatMessageRole.System => new SystemChatMessage(Content),
            ChatMessageRole.User => new UserChatMessage(Content),
            ChatMessageRole.Assistant => new AssistantChatMessage(Content),
            _ => throw new ChatIntegrationException("Unknown role")
        };
    }
}