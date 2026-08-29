using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.AI;

namespace AiInterviewer.Services;

public class AiBotService
{
    private readonly Client _client;
    private readonly IChatClient _chatClient;
    private readonly List<ChatMessage> _history = [];
    private readonly ChatOptions _chatOptions;

    public AiBotService()
    {
        var apiKey = System.Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        _client = new Client(apiKey: apiKey);
        _chatClient = _client.AsIChatClient(AppConstants.Model);
        _chatOptions = new ChatOptions
        {
            Instructions = AppConstants.SystemInstruction,
            RawRepresentationFactory = _ => new GenerateContentConfig
            {
                ThinkingConfig = new ThinkingConfig { ThinkingBudget = 1024 }
            }
        };
    }

    public async Task<string> ConverseAsync(string prompt, CancellationToken cancellationToken = default)
    {
        _history.Add(new ChatMessage(ChatRole.User, prompt));
        var response = await _chatClient.GetResponseAsync(_history, _chatOptions, cancellationToken);
        var text = response.Text ?? string.Empty;
        _history.Add(new ChatMessage(ChatRole.Assistant, text));
        return text;
    }

    public async Task<string> GetJobTitleAndCompanyAsync(string jobText, CancellationToken cancellationToken = default)
    {
        var contents =
            $"Provide the company name and job title in: {jobText}. If there is no company name then just provide the job title. Do not add any other comments. " +
            "If there is a company name provide it in the form: job title at company name. If there is no company name then just provide the job title";

        try
        {
            var response = await _client.Models.GenerateContentAsync(
                AppConstants.Model,
                contents,
                cancellationToken: cancellationToken);
            return response.Text ?? string.Empty;
        }
        catch (ServerError)
        {
            throw new InvalidOperationException("Google is reporting a server error. Please try again later.");
        }
    }

    public async Task<string> IsJobDescriptionAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var contents = $"Let me know if this is a job description. Simply return 'yes' or 'no' and nothing else: {prompt}";

        try
        {
            var response = await _client.Models.GenerateContentAsync(
                AppConstants.Model,
                contents,
                cancellationToken: cancellationToken);
            return response.Text ?? string.Empty;
        }
        catch (ServerError)
        {
            throw new InvalidOperationException("Google is reporting a server error. Please try again later.");
        }
    }
}
