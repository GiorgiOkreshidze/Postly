using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<string?> Login(LoginDto dto);
}
