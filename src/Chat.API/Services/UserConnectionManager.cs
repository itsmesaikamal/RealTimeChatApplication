using System.Collections.Concurrent;

namespace Chat.API.Services{

public class UserConnectionManager
{
    private static readonly
        ConcurrentDictionary<string,string>
            _connections = new();

    public void AddConnection(
        string userId,
        string connectionId)
    {
        _connections[userId] = connectionId;
    }

    public void RemoveConnection(
        string userId)
    {
        _connections.TryRemove(
            userId,
            out _);
    }

    public string? GetConnectionId(
        string userId)
    {
        _connections.TryGetValue(
            userId,
            out var connectionId);

        return connectionId;
    }

    public IEnumerable<string> OnlineUsers()
    {
        return _connections.Keys;
    }
}
}