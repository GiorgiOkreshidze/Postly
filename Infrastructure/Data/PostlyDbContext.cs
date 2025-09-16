using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class PostlyDbContext : DbContext
{
    public DbSet<Post> Posts { get; set; }
    public DbSet<User> Users { get; set; }

    public PostlyDbContext(DbContextOptions<PostlyDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed initial data
        modelBuilder.Entity<User>().HasData(
            new User { Id = Guid.Parse("a7f9d8b7-6c2e-4b41-9c8f-2a3b4c5d6e7f"), Username = "user", Password = "user", Role = Domain.Enums.Role.User },
            new User { Id = Guid.Parse("e1d4c2b9-5f8a-4c9d-8b6f-7a5c4e3f2b1a"), Username = "admin", Password = "admin", Role = Domain.Enums.Role.Administrator }
        );

        modelBuilder.Entity<Post>().HasData(
            new Post { Id = Guid.Parse("f3a5e8c2-4d6b-4a8f-9e7d-1c2a3b4c5d6e"), Title = "Sample Post", Content = "Hello World", Author = "Admin", PublishedDate = DateTime.Parse("2023-01-01T12:00:00Z") }
        );
    }
}
