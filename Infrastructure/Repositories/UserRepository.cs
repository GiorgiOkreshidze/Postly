using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly PostlyDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(PostlyDbContext context, ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        _logger.LogInformation($"Retrieving user {username} from SQL Server");
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, ct);
    }
}
