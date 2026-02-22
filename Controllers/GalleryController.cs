using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;

namespace FitnessHub.Controllers;

/// <summary>Displays gallery images with category filtering support.</summary>
public class GalleryController : Controller
{
    private readonly AppDbContext _db;
    public GalleryController(AppDbContext db) => _db = db;

    // GET /Gallery
    public async Task<IActionResult> Index(string? category)
    {
        var query = _db.GalleryItems.AsQueryable();

        if (!string.IsNullOrEmpty(category) && category != "all")
            query = query.Where(g => g.Category == category);

        var items      = await query.ToListAsync();
        var categories = await _db.GalleryItems.Select(g => g.Category).Distinct().ToListAsync();

        ViewBag.SelectedCategory = category ?? "all";
        ViewBag.Categories       = categories;
        return View(items);
    }
}
