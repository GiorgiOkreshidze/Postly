using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly PostlyDbContext _context;
    private readonly ILogger<PostRepository> _logger;

    public PostRepository(PostlyDbContext context, ILogger<PostRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Post>> GetAllAsync()
    {
        _logger.LogInformation("Retrieving all posts from SQL Server");
        return await _context.Posts.AsNoTracking().ToListAsync();
    }

    public async Task<Post?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving post {Id} from SQL Server", id);
        return await _context.Posts.FindAsync(id);
    }

    public async Task<Post> AddAsync(Post post)
    {
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added post {Id} to SQL Server", post.Id);
        return post;
    }

    public async Task<Post> UpdateAsync(Post post)
    {
        var existing = await _context.Posts.FindAsync(post.Id);
        if (existing == null)
        {
            _logger.LogWarning("Post {Id} not found for update", post.Id);
            throw new InvalidOperationException("Post not found");
        }

        existing.Title = post.Title;
        existing.Content = post.Content;
        existing.Author = post.Author;
        existing.PublishedDate = post.PublishedDate;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated post {Id} in SQL Server", post.Id);
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            _logger.LogWarning("Post {Id} not found for deletion", id);
            return false;
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted post {Id} from SQL Server", id);
        return true;
    }

    public async Task<IEnumerable<Post>> GetByTitleAsync(string title)
    {
        _logger.LogInformation("Retrieving all posts with {Title} from SQL Server", title);
        return await _context.Posts.Where(p => p.Title == title).ToListAsync();
    }
}
