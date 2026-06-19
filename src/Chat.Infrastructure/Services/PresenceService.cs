using Chat.Application.Interfaces;
using StackExchange.Redis;

namespace Chat.Infrastructure.Services{

public class PresenceService
    : IPresenceService
{
    private readonly
        IDatabase _redis;

    public PresenceService(
        IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    public async Task UserConnectedAsync(
        string userId,
        string connectionId)
    {
        await _redis.StringSetAsync(
            $"online:{userId}",
            connectionId,
            TimeSpan.FromHours(24));
    }

    public async Task UserDisconnectedAsync(
        string userId)
    {
        await _redis.KeyDeleteAsync(
            $"online:{userId}");
    }

    public async Task<bool> IsOnlineAsync(
        string userId)
    {
        return await _redis.KeyExistsAsync(
            $"online:{userId}");
    }
}
}