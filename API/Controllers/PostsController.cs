using Application.DTOs;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Postly.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _service;

    public PostsController(IPostService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostDto>>> GetAll()
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Guest");
        var posts = await _service.GetAllPostsAsync(role);
        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PostDto>> Get(Guid id)
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Guest");
        var post = await _service.GetPostByIdAsync(id, role);
        if (post == null) return NotFound();
        return Ok(post);
    }

    [HttpPost]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<PostDto>> Create(CreatePostDto dto)
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value!);
        var post = await _service.CreatePostAsync(dto, role);
        return CreatedAtAction(nameof(Get), new { id = post.Id }, post);
    }

    [HttpPut]
    [Authorize(Policy = "AdminPolicy")]
    public async Task<ActionResult<PostDto>> Update(UpdatePostDto dto)
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value!);
        var post = await _service.UpdatePostAsync(dto, role);
        if (post == null) return NotFound();
        return Ok(post);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminPolicy")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value!);
        var result = await _service.DeletePostAsync(id, role);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PostDto>>> Search(string title)
    {
        var role = (Role)Enum.Parse(typeof(Role), User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Guest");
        var posts = await _service.SearchPostsByTitleAsync(title, role);
        return Ok(posts);
    }
}
