using Chat.Domain.Entities;

namespace Chat.Domain.Interfaces{

public interface IMessageRepository
{
    Task AddAsync(Message message);

    Task<List<Message>> GetConversationMessagesAsync(
        Guid conversationId);
    
    Task MarkAsReadAsync(
    Guid messageId);
    Task<int> GetUnreadCountAsync(Guid userId);
    
}
}