using Chat.Domain.Interfaces;
using Chat.Infrastructure.Persistence;

namespace Chat.Infrastructure.Repositories{

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
}