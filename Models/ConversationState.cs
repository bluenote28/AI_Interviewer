namespace AiInterviewer.Models;

public class ConversationState
{
    public string Header { get; set; } = string.Empty;
    public string Introduction { get; set; } = string.Empty;
    public ConversationData Conversation { get; set; } = new();
}

public class ConversationData
{
    public List<string> Prompts { get; set; } = [];
    public List<string> Answers { get; set; } = [];
}
