using AiInterviewer.Models;
using AiInterviewer.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiInterviewer.Controllers;

public class HomeController : Controller
{
    private readonly AiBotService _bot;

    public HomeController(AiBotService bot)
    {
        _bot = bot;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("/interview")]
    public async Task<IActionResult> Interview([FromForm] string userprompt, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userprompt))
        {
            return RedirectToAction(nameof(Index));
        }

        var conversation = SessionConversationStore.Get(HttpContext.Session);

        if (conversation is null && await _bot.IsJobDescriptionAsync(userprompt, cancellationToken) == "no")
        {
            return View("InterviewError", "The text you entered does not appear to be a job description. Please enter a valid job description to start the interview.");
        }

        if (conversation is null)
        {
            conversation = new ConversationState();
            try
            {
                conversation.Header = await _bot.GetJobTitleAndCompanyAsync(userprompt, cancellationToken);
                conversation.Introduction = await _bot.ConverseAsync(
                    $"Introduce yourself as the interviewer of this job: {userprompt}. Your name is Mr. Smith. Make up your job title. " +
                    "Do not mention a company name if one is not provided. Make sure to include the first question of the interview",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                return View("InterviewError", ex.Message);
            }

            SessionConversationStore.Set(HttpContext.Session, conversation);
        }
        else
        {
            try
            {
                conversation.Conversation.Prompts.Add(userprompt);
                conversation.Conversation.Answers.Add(await _bot.ConverseAsync(userprompt, cancellationToken));
                SessionConversationStore.Set(HttpContext.Session, conversation);
            }
            catch (Exception ex)
            {
                return View("InterviewError", ex.Message);
            }
        }

        return View("Conversation", conversation);
    }

    [HttpPost("/api/chat")]
    public async Task<IActionResult> ApiChat([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var prompt = request.Prompt?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(prompt))
        {
            return BadRequest(new { error = "Empty prompt" });
        }

        var conversation = SessionConversationStore.Get(HttpContext.Session);
        if (conversation is null)
        {
            return BadRequest(new { error = "No active conversation" });
        }

        try
        {
            var answer = await _bot.ConverseAsync(prompt, cancellationToken);
            conversation.Conversation.Prompts.Add(prompt);
            conversation.Conversation.Answers.Add(answer);
            SessionConversationStore.Set(HttpContext.Session, conversation);

            return Ok(new { answer });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
