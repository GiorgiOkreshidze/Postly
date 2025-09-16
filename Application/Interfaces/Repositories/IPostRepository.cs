using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPostRepository
{
    Task<IEnumerable<Post>> GetAllAsync();
    Task<Post?> GetByIdAsync(Guid id);
    Task<Post> AddAsync(Post post);
    Task<Post> UpdateAsync(Post post);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<Post>> GetByTitleAsync(string title);
}
