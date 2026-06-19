using Chat.Application.DTOs;
using Chat.Application.Interfaces;
using Chat.Domain.Entities;
using Chat.Domain.Interfaces;

namespace Chat.Infrastructure.Services{

public class ChatService
    : IChatService
{
    private readonly
        IMessageRepository _messageRepository;

    private readonly
        IConversationRepository _conversationRepository;

    private readonly
        IUnitOfWork _unitOfWork;

    public ChatService(
        IMessageRepository messageRepository,
        IConversationRepository conversationRepository,
        IUnitOfWork unitOfWork)
    {
        _messageRepository =
            messageRepository;

        _conversationRepository =
            conversationRepository;

        _unitOfWork =
            unitOfWork;
    }

    public async Task MarkAsReadAsync(
    Guid messageId)
{
    await _messageRepository
        .MarkAsReadAsync(
            messageId);

    await _unitOfWork
        .SaveChangesAsync();
}

   public async Task<ChatMessageDto>
    SendMessageAsync(
        Guid senderId,
        Guid receiverId,
        string messageText)
{
    Console.WriteLine($"SendMessageAsync START");
    Console.WriteLine($"Sender: {senderId}");
    Console.WriteLine($"Receiver: {receiverId}");
    Console.WriteLine($"Message: {messageText}");

    var conversation =
        await _conversationRepository
            .GetConversationAsync(
                senderId,
                receiverId);

    Console.WriteLine($"Conversation Found: {conversation != null}");

    if (conversation == null)
    {
        Console.WriteLine("Creating new conversation");

        conversation =
            new Conversation
            {
                Id = Guid.NewGuid(),
                User1Id = senderId,
                User2Id = receiverId,
                CreatedAt = DateTime.UtcNow
            };

        await _conversationRepository
            .AddAsync(conversation);

        await _unitOfWork
            .SaveChangesAsync();

        Console.WriteLine($"Conversation Created: {conversation.Id}");
    }

    var message = new Message
    {
        Id = Guid.NewGuid(),
        ConversationId = conversation.Id,
        SenderId = senderId,
        ReceiverId = receiverId,
        MessageText = messageText,
        IsRead = false,
        SentAt = DateTime.UtcNow
    };

    Console.WriteLine("Saving message");

    await _messageRepository
        .AddAsync(message);

    await _unitOfWork
        .SaveChangesAsync();

    Console.WriteLine("Message saved successfully");

    return new ChatMessageDto
    {
        SenderId = senderId,
        ReceiverId = receiverId,
        Message = messageText,
        SentAt = message.SentAt
    };
}
public async Task<int> GetUnreadCountAsync(
    Guid userId)
{
    return await _messageRepository
        .GetUnreadCountAsync(userId);
}

    public async Task<List<ChatMessageDto>>
        GetConversationMessagesAsync(
            Guid user1Id,
            Guid user2Id)
    {
        var conversation =
            await _conversationRepository
                .GetConversationAsync(
                    user1Id,
                    user2Id);

        if (conversation == null)
            return new();

        var messages =
            await _messageRepository
                .GetConversationMessagesAsync(
                    conversation.Id);

        return messages
            .Select(x =>
                new ChatMessageDto
                {
                    SenderId = x.SenderId,
                    Message = x.MessageText,
                    SentAt = x.SentAt
                })
            .ToList();
    }
}
}