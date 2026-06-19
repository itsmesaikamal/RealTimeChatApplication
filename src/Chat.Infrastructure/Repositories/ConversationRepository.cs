using Chat.Domain.Entities;
using Chat.Domain.Interfaces;
using Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories{

public class ConversationRepository
    : IConversationRepository
{
    private readonly ApplicationDbContext _context;

    public ConversationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?>
        GetConversationAsync(
            Guid user1Id,
            Guid user2Id)
    {
        return await _context.Conversations
            .FirstOrDefaultAsync(x =>
                (x.User1Id == user1Id
                 && x.User2Id == user2Id)
                 ||
                (x.User1Id == user2Id
                 && x.User2Id == user1Id));
    }

    public async Task AddAsync(
        Conversation conversation)
    {
        await _context.Conversations
            .AddAsync(conversation);
    }
}
}