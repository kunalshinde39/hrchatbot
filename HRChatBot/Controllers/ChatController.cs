using HRChatBot.Models;
using HRChatBot.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HRChatBot.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChatController : ControllerBase
{

    private readonly OpenAIService _openAIService;
    private readonly IWebHostEnvironment _env;

    public ChatController(OpenAIService openAIService, IWebHostEnvironment env)
    {
        _openAIService = openAIService;
        _env = env;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ChatRequest request)
    {
        var faqPath = Path.Combine(_env.WebRootPath, "data", "faqs.json");
        //var faqData = JsonSerializer.Deserialize<List<Faq>>(System.IO.File.ReadAllText(faqPath));
        var faqData = JsonSerializer.Deserialize<List<Faq>>(System.IO.File.ReadAllText(faqPath),new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        var match = faqData?.FirstOrDefault(f => request.Message.Contains(f.Question, StringComparison.OrdinalIgnoreCase));
        if (match != null)
        {
            return Ok(new ChatResponse { Response = match.Answer });
        }

        var aiResponse = await _openAIService.GetChatResponseAsync(request.Message);
        return Ok(new ChatResponse { Response = aiResponse });
    }
}

public class Faq
{
    public string Question { get; set; }
    public string Answer { get; set; }
}

