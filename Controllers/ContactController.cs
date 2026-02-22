using Microsoft.AspNetCore.Mvc;
using FitnessHub.Data;
using FitnessHub.Models;
using FitnessHub.ViewModels;

namespace FitnessHub.Controllers;

/// <summary>
/// Displays the contact form (GET) and saves the submitted message to the
/// database (POST) so admin can review it.
/// </summary>
public class ContactController : Controller
{
    private readonly AppDbContext _db;
    public ContactController(AppDbContext db) => _db = db;

    // GET /Contact
    [HttpGet]
    public IActionResult Index() => View(new ContactViewModel());

    // POST /Contact
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var msg = new ContactMessage
        {
            Name    = vm.Name.Trim(),
            Email   = vm.Email.Trim(),
            Subject = vm.Subject,
            Message = vm.Message.Trim()
        };

        _db.ContactMessages.Add(msg);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Your message has been sent. We'll get back to you soon!";
        return RedirectToAction("Index");
    }
}
