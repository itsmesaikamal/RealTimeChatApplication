using Chat.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.API.Controllers{

[ApiController]
[Route("api/chat")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly
        IChatService _chatService;

    public ChatController(
        IChatService chatService)
    {
        _chatService =
            chatService;
    }

    [HttpGet("history/{userId}")]
    public async Task<IActionResult>
        GetHistory(Guid userId)
    {
        var currentUserId =
            Guid.Parse(
                User.FindFirst(
                    System.Security.Claims
                    .ClaimTypes.NameIdentifier)!
                .Value);

        var messages =
            await _chatService
                .GetConversationMessagesAsync(
                    currentUserId,
                    userId);

        return Ok(messages);
    }
}
}