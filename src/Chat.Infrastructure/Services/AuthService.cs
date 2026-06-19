using BCrypt.Net;
using Chat.Application.DTOs;
using Chat.Application.Interfaces;
using Chat.Domain.Entities;
using Chat.Domain.Interfaces;

namespace Chat.Infrastructure.Services{

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    private readonly IUnitOfWork _unitOfWork;

    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task RegisterAsync(
        RegisterRequest request)
    {
        if (await _userRepository
            .EmailExistsAsync(request.Email))
        {
            throw new Exception(
                "Email already exists");
        }

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash =
                BCrypt.Net.BCrypt
                    .HashPassword(request.Password)
        };

        await _userRepository.AddAsync(user);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request)
    {
        var user =
            await _userRepository
                .GetByEmailAsync(request.Email);

        if (user == null)
            throw new Exception(
                "Invalid Credentials");

        var valid =
            BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

        if (!valid)
            throw new Exception(
                "Invalid Credentials");

        var token =
            _jwtService.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            UserId=user.Id,
            Name=user.Name,
            ExpiresAt =
                DateTime.UtcNow.AddHours(1)
        };
    }
}
}