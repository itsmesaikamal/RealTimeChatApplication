using System.Security.Claims;
using Chat.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chat.API.Controllers{

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var currentUserId =
            Guid.Parse(
                User.FindFirst(
                    ClaimTypes.NameIdentifier)!
                .Value);

        var users =
            await _context.Users
                .Where(x => x.Id != currentUserId)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.IsOnline
                })
                .ToListAsync();

        return Ok(users);
    }
}
}