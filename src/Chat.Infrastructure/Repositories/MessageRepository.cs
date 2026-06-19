using Chat.Domain.Entities;
using Chat.Domain.Interfaces;
using Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories{

public class MessageRepository
    : IMessageRepository
{
    private readonly ApplicationDbContext _context;

    public MessageRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Message message)
    {
        await _context.Messages
            .AddAsync(message);
    }

    public async Task MarkAsReadAsync(
    Guid messageId)
{
    var message =
        await _context.Messages
            .FirstOrDefaultAsync(
                x => x.Id == messageId);

    if (message == null)
        return;

    message.IsRead = true;

    message.ReadAt =
        DateTime.UtcNow;
}

    public async Task<int> GetUnreadCountAsync(
    Guid userId)
{
    return await _context.Messages
        .CountAsync(x =>
            x.ReceiverId == userId &&
            !x.IsRead);
}

    public async Task<List<Message>>
        GetConversationMessagesAsync(
            Guid conversationId)
    {
        return await _context.Messages
            .Where(x =>
                x.ConversationId ==
                conversationId)
            .OrderBy(x => x.SentAt)
            .ToListAsync();
    }
}
}