using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;

namespace FitnessHub.Controllers;

/// <summary>Lists blog posts and shows individual post detail pages.</summary>
public class BlogController : Controller
{
    private readonly AppDbContext _db;
    public BlogController(AppDbContext db) => _db = db;

    // GET /Blog
    public async Task<IActionResult> Index()
    {
        var posts = await _db.BlogPosts.OrderByDescending(b => b.PublishedAt).ToListAsync();
        return View(posts);
    }

    // GET /Blog/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return NotFound();
        return View(post);
    }
}
