namespace Chat.Application.Interfaces{

public interface IPresenceService
{
    Task UserConnectedAsync(
        string userId,
        string connectionId);

    Task UserDisconnectedAsync(
        string userId);

    Task<bool> IsOnlineAsync(
        string userId);
}
}