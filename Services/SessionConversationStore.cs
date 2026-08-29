using System.Text.Json;
using AiInterviewer.Models;

namespace AiInterviewer.Services;

public static class SessionConversationStore
{
    private const string SessionKey = "Conversation";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static ConversationState? Get(ISession session)
    {
        var json = session.GetString(SessionKey);
        return string.IsNullOrEmpty(json)
            ? null
            : JsonSerializer.Deserialize<ConversationState>(json, JsonOptions);
    }

    public static void Set(ISession session, ConversationState conversation)
    {
        session.SetString(SessionKey, JsonSerializer.Serialize(conversation, JsonOptions));
    }
}
