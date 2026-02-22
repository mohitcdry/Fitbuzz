using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;

namespace FitnessHub.Controllers;

/// <summary>Displays upcoming and past gym events from the database.</summary>
public class EventsController : Controller
{
    private readonly AppDbContext _db;
    public EventsController(AppDbContext db) => _db = db;

    // GET /Events
    public async Task<IActionResult> Index()
    {
        var events = await _db.Events.OrderBy(e => e.Date).ToListAsync();
        return View(events);
    }
}
