using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _repository;
    private readonly ILogger<PostService> _logger;

    public PostService(IPostRepository repository, ILogger<PostService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<PostDto>> GetAllPostsAsync(Role userRole)
    {
        _logger.LogInformation("Fetching all posts for role {Role}", userRole);
        var posts = await _repository.GetAllAsync();
        return posts.Select(p => PostDto.FromEntity(p));
    }

    public async Task<PostDto?> GetPostByIdAsync(Guid id, Role userRole)
    {
        if (userRole == Role.Guest)
        {
            _logger.LogInformation("Guest viewing post {Id}", id);
        }
        var post = await _repository.GetByIdAsync(id);
        return post != null ? PostDto.FromEntity(post) : null;
    }

    public async Task<PostDto> CreatePostAsync(CreatePostDto dto, Role userRole)
    {
        if (userRole != Role.User && userRole != Role.Administrator)
            throw new UnauthorizedAccessException("Insufficient role for creating posts");

        _logger.LogInformation("Creating post for role {Role}: {Title}", userRole, dto.Title);
        var post = new Post { Title = dto.Title, Content = dto.Content, Author = dto.Author };
        var created = await _repository.AddAsync(post);
        return PostDto.FromEntity(created);
    }

    public async Task<PostDto?> UpdatePostAsync(UpdatePostDto dto, Role userRole)
    {
        if (userRole != Role.Administrator)
            throw new UnauthorizedAccessException("Admin role required for updates");

        _logger.LogInformation("Updating post {Id} for role {Role}", dto.Id, userRole);
        var post = await _repository.GetByIdAsync(dto.Id);
        if (post == null) return null;

        if (!string.IsNullOrEmpty(dto.Title)) post.Title = dto.Title;
        if (!string.IsNullOrEmpty(dto.Content)) post.Content = dto.Content;
        if (!string.IsNullOrEmpty(dto.Author)) post.Author = dto.Author;

        var updated = await _repository.UpdateAsync(post);
        return PostDto.FromEntity(updated);
    }

    public async Task<bool> DeletePostAsync(Guid id, Role userRole)
    {
        if (userRole != Role.Administrator)
            throw new UnauthorizedAccessException("Admin role required for deletes");

        _logger.LogInformation("Deleting post {Id} for role {Role}", id, userRole);
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<PostDto>> SearchPostsByTitleAsync(string title, Role userRole)
    {
        _logger.LogInformation("Searching posts by title '{Title}' for role {Role}", title, userRole);
        var posts = await _repository.GetByTitleAsync(title);
        return posts.Select(p => PostDto.FromEntity(p));
    }
}
