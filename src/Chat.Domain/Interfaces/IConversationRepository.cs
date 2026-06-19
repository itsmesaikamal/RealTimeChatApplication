using Chat.Domain.Entities;

namespace Chat.Domain.Interfaces{

public interface IConversationRepository
{
    Task<Conversation?> GetConversationAsync(
        Guid user1Id,
        Guid user2Id);

    Task AddAsync(
        Conversation conversation);
}
}