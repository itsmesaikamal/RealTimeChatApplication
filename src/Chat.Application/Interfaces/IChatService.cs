using Chat.Application.DTOs;

namespace Chat.Application.Interfaces{

public interface IChatService
{
    Task<ChatMessageDto> SendMessageAsync(
        Guid senderId,
        Guid receiverId,
        string message);

    Task<List<ChatMessageDto>>
        GetConversationMessagesAsync(
            Guid user1Id,
            Guid user2Id);

    Task MarkAsReadAsync(
    Guid messageId);

    Task<int> GetUnreadCountAsync(Guid userId);
}
}