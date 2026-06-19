using Chat.Domain.Entities;

namespace Chat.Domain.Interfaces{

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task AddAsync(User user);
}
}