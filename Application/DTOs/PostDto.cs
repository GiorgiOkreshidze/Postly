using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.DTOs;

public class PostDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }

    public static PostDto FromEntity(Post post) => new()
    {
        Id = post.Id,
        Title = post.Title,
        Content = post.Content,
        Author = post.Author,
        PublishedDate = post.PublishedDate
    };
}
