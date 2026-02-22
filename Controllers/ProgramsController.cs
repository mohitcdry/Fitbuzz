using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;

namespace FitnessHub.Controllers;

/// <summary>Displays fitness programs stored in the database.</summary>
public class ProgramsController : Controller
{
    private readonly AppDbContext _db;
    public ProgramsController(AppDbContext db) => _db = db;

    // GET /Programs
    public async Task<IActionResult> Index()
    {
        var programs = await _db.FitnessPrograms.ToListAsync();
        return View(programs);
    }
}
