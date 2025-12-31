using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace AgentFrameworkSample;

public class MyBusinessAgent : AIAgent
{
    private readonly ILlmClient _llmClient;

    public MyBusinessAgent(ILlmClient llmClient)
    {
        _llmClient = llmClient;
    }

    public override AgentThread GetNewThread()
    {
        throw new NotImplementedException();
    }

    public override AgentThread DeserializeThread(JsonElement serializedThread, JsonSerializerOptions? jsonSerializerOptions = null)
    {
        throw new NotImplementedException();
    }

    public override async Task<AgentRunResponse> RunAsync(
        IEnumerable<ChatMessage> messages,
        AgentThread? thread,
        AgentRunOptions? options,
        CancellationToken cancellationToken)
    {
        var userMessage = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;
        
        var prompt = $"Réponds de manière concise et claire à la question suivante : {userMessage}";
        var response = await _llmClient.CompleteAsync(prompt, cancellationToken);
        
        var responseMessage = new ChatMessage(ChatRole.Assistant, response);
        return new AgentRunResponse([responseMessage]);
    }

    public override async IAsyncEnumerable<AgentRunResponseUpdate> RunStreamingAsync(
        IEnumerable<ChatMessage> messages,
        AgentThread? thread,
        AgentRunOptions? options,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var response = await RunAsync(messages, thread, options, cancellationToken);
        foreach (var message in response.Messages)
        {
            yield return new AgentRunResponseUpdate(message.Role, message.Text);
        }
    }
}

