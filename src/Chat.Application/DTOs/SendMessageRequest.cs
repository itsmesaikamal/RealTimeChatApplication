namespace Chat.Application.DTOs{

public class SendMessageRequest
{
    public Guid ReceiverId { get; set; }

    public string Message { get; set; } = string.Empty;
}
}