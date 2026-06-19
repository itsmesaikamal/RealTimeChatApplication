using Chat.Application.DTOs;

namespace Chat.Application.Interfaces{

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);

    Task<LoginResponse> LoginAsync(
        LoginRequest request);
}
}