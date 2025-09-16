using Application.DTOs;
using Domain.Enums;

namespace Application.Interfaces.Services;

public interface IPostService
{
    Task<IEnumerable<PostDto>> GetAllPostsAsync(Role userRole);
    Task<PostDto?> GetPostByIdAsync(Guid id, Role userRole);
    Task<PostDto> CreatePostAsync(CreatePostDto dto, Role userRole);
    Task<PostDto?> UpdatePostAsync(UpdatePostDto dto, Role userRole);
    Task<bool> DeletePostAsync(Guid id, Role userRole);
    Task<IEnumerable<PostDto>> SearchPostsByTitleAsync(string title, Role userRole);
}
