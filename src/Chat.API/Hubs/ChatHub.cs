using Chat.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace Chat.API.Hubs{

public class ChatHub : Hub
{
    private readonly IPresenceService _presenceService;
    private readonly IChatService _chatService;

    public ChatHub(
        IPresenceService presenceService,
        IChatService chatService)
    {
        _presenceService = presenceService;
        _chatService = chatService;
    }

public override async Task OnConnectedAsync()
{
    try
    {
        Console.WriteLine("=== OnConnectedAsync START ===");

        var userId = Context.UserIdentifier;

        Console.WriteLine($"UserIdentifier: {userId}");
        Console.WriteLine($"ConnectionId: {Context.ConnectionId}");

        if (string.IsNullOrEmpty(userId))
        {
            Console.WriteLine("UserIdentifier is NULL");
            throw new HubException("User identifier not found.");
        }

        Console.WriteLine("Calling PresenceService.UserConnectedAsync");

        await _presenceService.UserConnectedAsync(
            userId,
            Context.ConnectionId);

        Console.WriteLine("PresenceService.UserConnectedAsync SUCCESS");

        await base.OnConnectedAsync();

        Console.WriteLine("=== OnConnectedAsync SUCCESS ===");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ONCONNECTED ERROR: {ex}");
        throw;
    }
}

public override async Task OnDisconnectedAsync(
    Exception? exception)
{
    try
    {
        Console.WriteLine("=== OnDisconnectedAsync START ===");

        var userId = Context.UserIdentifier;

        Console.WriteLine($"UserIdentifier: {userId}");

        if (!string.IsNullOrEmpty(userId))
        {
            Console.WriteLine("Calling PresenceService.UserDisconnectedAsync");

            await _presenceService
                .UserDisconnectedAsync(userId);

            Console.WriteLine("PresenceService.UserDisconnectedAsync SUCCESS");
        }

        if (exception != null)
        {
            Console.WriteLine($"Disconnect Exception: {exception}");
        }

        await base.OnDisconnectedAsync(exception);

        Console.WriteLine("=== OnDisconnectedAsync SUCCESS ===");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ONDISCONNECTED ERROR: {ex}");
        throw;
    }
}

public async Task SendMessage(
    string receiverId,
    string message)
{
    try
    {
        Console.WriteLine("=== SendMessage START ===");
        Console.WriteLine($"ReceiverId: {receiverId}");
        Console.WriteLine($"Message: {message}");

        if (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Message is empty");
            throw new HubException("Message cannot be empty.");
        }

        if (!Guid.TryParse(receiverId, out var receiverGuid))
        {
            Console.WriteLine("ReceiverId is invalid");
            throw new HubException("Invalid receiver id.");
        }

        Console.WriteLine($"Context.UserIdentifier: {Context.UserIdentifier}");

        var senderId =
            Guid.Parse(Context.UserIdentifier!);

        Console.WriteLine($"SenderId: {senderId}");

        Console.WriteLine("Calling ChatService.SendMessageAsync");

        var result =
            await _chatService.SendMessageAsync(
                senderId,
                receiverGuid,
                message);

        Console.WriteLine("ChatService.SendMessageAsync SUCCESS");

        Console.WriteLine("Sending ReceiveMessage");

        await Clients.User(receiverId)
            .SendAsync("ReceiveMessage", result);

        Console.WriteLine("ReceiveMessage SUCCESS");

        Console.WriteLine("Sending MessageSent");

        await Clients.Caller
            .SendAsync("MessageSent", result);

        Console.WriteLine("MessageSent SUCCESS");

        Console.WriteLine("=== SendMessage SUCCESS ===");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"SENDMESSAGE ERROR: {ex}");
        throw;
    }
}

    public async Task Typing(
        string receiverId)
    {
        await Clients.User(receiverId)
            .SendAsync(
                "UserTyping",
                Context.UserIdentifier);
    }

    public async Task MarkMessageRead(
        Guid messageId,
        string senderId)
    {
        await _chatService
            .MarkAsReadAsync(messageId);

        await Clients.User(senderId)
            .SendAsync(
                "MessageRead",
                messageId);
    }
}
}