namespace Chat.Domain.Entities{

public class Message
{
    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string MessageText { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime? ReadAt { get; set; }
    public DateTime SentAt { get; set; }

    public Guid ReceiverId { get; set; }
}
}