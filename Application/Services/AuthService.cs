using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtUtil _jwtUtil;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, IJwtUtil jwtUtil, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtUtil = jwtUtil;
        _logger = logger;
    }

    public async Task<string?> Login(LoginDto dto)
    {
        _logger.LogInformation($"Attempting login for user {dto.Username}");
        var user = await _userRepository.GetByUsernameAsync(dto.Username);
        if (user == null || user.Password != dto.Password)
        {
            _logger.LogWarning($"Invalid login attempt for user {dto.Username}");
            return null;
        }

        var token = _jwtUtil.GenerateToken(user);
        _logger.LogInformation($"Login successful for user {dto.Username}");
        return token;
    }
}
