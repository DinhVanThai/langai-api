using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;



namespace LangAI.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly MessageRepository _msgRepo;
    private readonly CharacterRepository _charRepo;
    private readonly AIService _ai;
    private readonly ChatService _chatService;
    public ChatController(
    AIService ai,
    CharacterRepository charRepo,
    MessageRepository msgRepo, ChatService chatService)
    {
        _ai = ai;
        _charRepo = charRepo;
        _msgRepo = msgRepo;
         _chatService = chatService;
    }

   

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest req)
    {
        var result = await _chatService.Ask(req);

        return Ok(new { reply = result });
    }
}