using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Postly.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Postly.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public HomeController(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);

        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var res = await client.GetAsync("api/posts");
        if (!res.IsSuccessStatusCode)
        {
            if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new List<PostViewModel>());
        }

        var stream = await res.Content.ReadAsStreamAsync();
        var posts = await JsonSerializer.DeserializeAsync<List<PostViewModel>>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return View(posts);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(PostViewModel model)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);

        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync("api/posts", model);
        if (response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        ModelState.AddModelError("", "Failed to create post");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);
        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"api/posts/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        var stream = await response.Content.ReadAsStreamAsync();
        var post = await JsonSerializer.DeserializeAsync<PostViewModel>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return View(post);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);
        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"api/posts/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        var stream = await response.Content.ReadAsStreamAsync();
        var post = await JsonSerializer.DeserializeAsync<PostViewModel>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return View(post);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(PostViewModel model)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);
        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PutAsJsonAsync($"api/posts/{model.Id}", model);
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError("", "Failed to update post");
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_config["ApiBaseUrl"]!);
        var token = HttpContext.Session.GetString("Jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.DeleteAsync($"api/posts/{id}");
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(Index));
    }
}
