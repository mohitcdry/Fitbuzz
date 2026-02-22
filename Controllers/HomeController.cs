using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Models;

namespace FitnessHub.Controllers;

/// <summary>
/// Handles all public informational pages:
/// Home landing, About, FAQ, Testimonials, Terms, Privacy.
/// </summary>
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext db, ILogger<HomeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET /
    public async Task<IActionResult> Index()
    {
        // Pass a few programs and upcoming events to the landing page
        var programs = await _db.FitnessPrograms.Take(3).ToListAsync();
        var events   = await _db.Events.Where(e => e.Date >= DateTime.UtcNow)
                                       .OrderBy(e => e.Date).Take(3).ToListAsync();
        ViewBag.Programs = programs;
        ViewBag.Events   = events;
        return View();
    }

    // GET /Home/About
    public IActionResult About() => View();

    // GET /Home/Faq
    public IActionResult Faq() => View();

    // GET /Home/Testimonials
    public IActionResult Testimonials() => View();

    // GET /Home/Terms
    public IActionResult Terms() => View();

    // GET /Home/Privacy    (overrides default template Privacy action)
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

