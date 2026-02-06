using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces
{
    public interface IJwtTokenService
    {
        LoginResponseDto GenerateToken(string name, string email, string role);
    }
}
