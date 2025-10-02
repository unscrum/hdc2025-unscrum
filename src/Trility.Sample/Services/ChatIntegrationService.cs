#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using Azure.AI.OpenAI.Chat;
using Azure.Identity;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;
using Trility.Sample.Models;

namespace Trility.Sample.Services;

public interface IChatIntegrationService
{
    Task<(bool success, ConversationModel? conversation)> Converse(ConversationRequestModel conversation);
    Task<ConversationModel?> StartConversation();
    
    Task<(bool success, ConversationModel[]? conversation)> HydrateCoversation(Guid id);
}
internal class ChatIntegrationService(
    IChatBlobService chatBlobService,
    ILogger<ChatIntegrationService> logger) : IChatIntegrationService
{
    private static ChatCompletionOptions ChatCompletionOptions()
    {
        var options = new ChatCompletionOptions
        {
            Temperature = (float)0.7,
            MaxOutputTokenCount = 800,
            TopP = (float)0.95,
            FrequencyPenalty = (float)0,
            PresencePenalty = (float)0,
            ToolChoice = ChatToolChoice.CreateNoneChoice(),
        };
        return options;
    }

    private async Task<ChatCompletion?> CompleteChat(List<ChatMessage> messages)
    {
        try
        {
            // Get chat client
            var chatClient = GetChatClient();
            
            // Create the chat completion request
            var completion = await chatClient.CompleteChatAsync(messages, new ChatCompletionOptions());

            // Print the response
            if (completion?.Value != null)
            {
                return completion.Value;
            }
        }
        catch (Exception e)
        {
            logger.LogCritical(e, "An error occurred during chat stating {ErrMessage}", e.ToString());
            throw;
        }
        
        return null;
    }

    private static string? GetText(ChatCompletion
        
        
        
        completion)
    {
        if (completion == null) throw new ArgumentNullException(nameof(completion));
        if (completion == null) throw new ArgumentNullException(nameof(completion));
        return completion?.Content.FirstOrDefault()?.Text;
    }

#pragma warning disable AOAI001
    private static Message ToSerializableMessage(ChatMessage message, ChatMessageContext? context)
    {
        Citation[]? citations = null;
        if (context is { Citations: not null })
            citations = context.Citations.Select(p => new Citation(p)).ToArray();

        return new Message(message, citations);
    }

#pragma warning restore AOAI001
    
    private static List<Message> ToSerializableMessages(List<ChatMessage> messages)
    {
        return messages.Select(p => new Message(p, null)).ToList();
    }

    private static List<ChatMessage>? FromSerializableMessages(List<Message>? messages)
    {
        return messages?.Select(p => p.ToChatMessage()).ToList();
    }

    private ChatClient GetChatClient()
    {
        // Use DefaultAzureCredential for Entra ID authentication
        var credential = new DefaultAzureCredential();

        // Initialize the AzureOpenAIClient
        var azureClient = new AzureOpenAIClient(new Uri($"https://{ChatServiceConstants.AiName}.openai.azure.com/"), credential);

        // Initialize the ChatClient with the specified deployment name
        var chatClient = azureClient.GetChatClient(ChatServiceConstants.ModelName);

        return chatClient;
    }


    public async Task<ConversationModel?> StartConversation()
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(ChatServiceConstants.Prompt),
            new UserChatMessage("What can you do?")
        };


        var completion = await CompleteChat(messages);
        if (completion == null)
            return null;

        var token = Guid.NewGuid();
        var response = GetText(completion);
        messages.Add(new AssistantChatMessage(response));

        await chatBlobService.Upload(token, ToSerializableMessages(messages));

        return new ConversationModel { Id = token, Message = response };
    }

    public async Task<(bool success, ConversationModel[]? conversation)> HydrateCoversation(Guid id)
    {
        if (id == Guid.Empty)
            return (false, null);

        var serializedMessages = await chatBlobService.Download(id);
        if (serializedMessages == null)
            return (false, null);

        var model = serializedMessages.Where(p=>p.Role != ChatMessageRole.System).Select(p => new ConversationModel
        {
            Id = id, Message = p.Content, Citations = p.Citations, Role = p.Role.ToString()
        }).ToArray();

        return (true, model);
    }


    public async Task<(bool success, ConversationModel? conversation)> Converse(ConversationRequestModel conversation)
    {
        if (conversation.Message == null)
            return (false, null);
        if (conversation.Id == Guid.Empty)
            return (false, null);

        var serializedMessages = await chatBlobService.Download(conversation.Id);
        if (serializedMessages == null)
            return (false, null);
        var messages = FromSerializableMessages(serializedMessages);

        if (messages == null)
            return (false, null);

        var userMessage = new UserChatMessage(conversation.Message);
        messages.Add(userMessage);

        var completion = await CompleteChat(messages);
        if (completion == null)
            return (false, null);

#pragma warning disable AOAI001
        var context = completion.GetMessageContext();
#pragma warning restore AOAI001
        var response = GetText(completion);

        var lastMessage = ToSerializableMessage(new AssistantChatMessage(response), context);
        
        //Add to stored state
        serializedMessages.Add(ToSerializableMessage(userMessage, null));
        serializedMessages.Add(lastMessage);

        await chatBlobService.Upload(conversation.Id, serializedMessages);

        return (true,
            new ConversationModel { Id = conversation.Id, Message = response, Citations = lastMessage.Citations, Role = lastMessage.Role.ToString() });
    }
}