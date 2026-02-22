using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Models;
using FitnessHub.ViewModels;

namespace FitnessHub.Controllers;

/// <summary>
/// Admin dashboard controller.
/// All actions require the Admin role.
/// Provides CRUD for Programs, Events, Gallery, MembershipPlans,
/// and read-only views for Users, Payments, ContactMessages, Registrations.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    // ── Dashboard ─────────────────────────────────────────────────────────
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalUsers    = await _db.Users.CountAsync();
        ViewBag.TotalPayments = await _db.Payments.CountAsync();
        ViewBag.TotalMessages = await _db.ContactMessages.CountAsync();
        ViewBag.ActiveMembers = await _db.Registrations.CountAsync(r => r.Status == "Active");
        return View();
    }

    // ── Programs ──────────────────────────────────────────────────────────
    public async Task<IActionResult> Programs()
        => View(await _db.FitnessPrograms.ToListAsync());

    [HttpGet] public IActionResult CreateProgram()
        => View(new AdminProgramViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProgram(AdminProgramViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        _db.FitnessPrograms.Add(new FitnessProgram
            { Title = vm.Title, Description = vm.Description, ImageUrl = vm.ImageUrl });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Program created.";
        return RedirectToAction("Programs");
    }

    [HttpGet] public async Task<IActionResult> EditProgram(int id)
    {
        var p = await _db.FitnessPrograms.FindAsync(id);
        if (p == null) return NotFound();
        return View(new AdminProgramViewModel
            { Id = p.Id, Title = p.Title, Description = p.Description, ImageUrl = p.ImageUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProgram(AdminProgramViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var p = await _db.FitnessPrograms.FindAsync(vm.Id);
        if (p == null) return NotFound();
        p.Title = vm.Title; p.Description = vm.Description; p.ImageUrl = vm.ImageUrl;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Program updated.";
        return RedirectToAction("Programs");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProgram(int id)
    {
        var p = await _db.FitnessPrograms.FindAsync(id);
        if (p != null) { _db.FitnessPrograms.Remove(p); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Program deleted.";
        return RedirectToAction("Programs");
    }

    // ── Events ────────────────────────────────────────────────────────────
    public async Task<IActionResult> Events()
        => View(await _db.Events.OrderBy(e => e.Date).ToListAsync());

    [HttpGet] public IActionResult CreateEvent()
        => View(new AdminEventViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(AdminEventViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        _db.Events.Add(new Event
        {
            Title = vm.Title, Date = vm.Date, Description = vm.Description,
            ImageUrl = vm.ImageUrl, Location = vm.Location
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event created.";
        return RedirectToAction("Events");
    }

    [HttpGet] public async Task<IActionResult> EditEvent(int id)
    {
        var e = await _db.Events.FindAsync(id);
        if (e == null) return NotFound();
        return View(new AdminEventViewModel
        {
            Id = e.Id, Title = e.Title, Date = e.Date, Description = e.Description,
            ImageUrl = e.ImageUrl, Location = e.Location
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEvent(AdminEventViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var e = await _db.Events.FindAsync(vm.Id);
        if (e == null) return NotFound();
        e.Title = vm.Title; e.Date = vm.Date; e.Description = vm.Description;
        e.ImageUrl = vm.ImageUrl; e.Location = vm.Location;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event updated.";
        return RedirectToAction("Events");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var e = await _db.Events.FindAsync(id);
        if (e != null) { _db.Events.Remove(e); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Event deleted.";
        return RedirectToAction("Events");
    }

    // ── Gallery ───────────────────────────────────────────────────────────
    public async Task<IActionResult> Gallery()
        => View(await _db.GalleryItems.ToListAsync());

    [HttpGet] public IActionResult CreateGallery()
        => View(new AdminGalleryViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGallery(AdminGalleryViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        _db.GalleryItems.Add(new GalleryItem
            { ImageUrl = vm.ImageUrl, Caption = vm.Caption, Category = vm.Category });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Gallery item added.";
        return RedirectToAction("Gallery");
    }

    [HttpGet] public async Task<IActionResult> EditGallery(int id)
    {
        var g = await _db.GalleryItems.FindAsync(id);
        if (g == null) return NotFound();
        return View(new AdminGalleryViewModel
            { Id = g.Id, ImageUrl = g.ImageUrl, Caption = g.Caption, Category = g.Category });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditGallery(AdminGalleryViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var g = await _db.GalleryItems.FindAsync(vm.Id);
        if (g == null) return NotFound();
        g.ImageUrl = vm.ImageUrl; g.Caption = vm.Caption; g.Category = vm.Category;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Gallery item updated.";
        return RedirectToAction("Gallery");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGallery(int id)
    {
        var g = await _db.GalleryItems.FindAsync(id);
        if (g != null) { _db.GalleryItems.Remove(g); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Gallery item deleted.";
        return RedirectToAction("Gallery");
    }

    // ── Membership Plans ──────────────────────────────────────────────────
    public async Task<IActionResult> MembershipPlans()
        => View(await _db.MembershipPlans.ToListAsync());

    [HttpGet] public IActionResult CreatePlan()
        => View(new AdminMembershipViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlan(AdminMembershipViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        _db.MembershipPlans.Add(new MembershipPlan
            { Title = vm.Title, Price = vm.Price, Duration = vm.Duration, Description = vm.Description });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Membership plan created.";
        return RedirectToAction("MembershipPlans");
    }

    [HttpGet] public async Task<IActionResult> EditPlan(int id)
    {
        var p = await _db.MembershipPlans.FindAsync(id);
        if (p == null) return NotFound();
        return View(new AdminMembershipViewModel
            { Id = p.Id, Title = p.Title, Price = p.Price, Duration = p.Duration, Description = p.Description });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlan(AdminMembershipViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var p = await _db.MembershipPlans.FindAsync(vm.Id);
        if (p == null) return NotFound();
        p.Title = vm.Title; p.Price = vm.Price; p.Duration = vm.Duration; p.Description = vm.Description;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Plan updated.";
        return RedirectToAction("MembershipPlans");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlan(int id)
    {
        var p = await _db.MembershipPlans.FindAsync(id);
        if (p != null) { _db.MembershipPlans.Remove(p); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Plan deleted.";
        return RedirectToAction("MembershipPlans");
    }

    // ── Read-only views + management ─────────────────────────────────────
    public async Task<IActionResult> Users()
        => View(await _db.Users.OrderBy(u => u.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeUserRole(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user != null)
        {
            user.Role = user.Role == "Admin" ? "Subscriber" : "Admin";
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Role updated: {user.Name} is now {user.Role}.";
        }
        return RedirectToAction("Users");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user != null)
        {
            // Remove related data first
            var regs = _db.Registrations.Where(r => r.UserId == id);
            _db.Registrations.RemoveRange(regs);
            var pays = _db.Payments.Where(p => p.UserId == id);
            _db.Payments.RemoveRange(pays);
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"User '{user.Name}' deleted.";
        }
        return RedirectToAction("Users");
    }

    public async Task<IActionResult> Payments()
        => View(await _db.Payments.Include(p => p.User)
            .OrderByDescending(p => p.PaidAt).ToListAsync());

    public async Task<IActionResult> Messages()
        => View(await _db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var msg = await _db.ContactMessages.FindAsync(id);
        if (msg != null) { _db.ContactMessages.Remove(msg); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Message deleted.";
        return RedirectToAction("Messages");
    }

    public async Task<IActionResult> Registrations()
        => View(await _db.Registrations.Include(r => r.User)
            .Include(r => r.MembershipPlan).OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRegistrationStatus(int id, string status)
    {
        var reg = await _db.Registrations.FindAsync(id);
        if (reg != null)
        {
            reg.Status = status;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Registration #{id} status set to {status}.";
        }
        return RedirectToAction("Registrations");
    }

    // ── Blog CRUD ─────────────────────────────────────────────────────────
    public async Task<IActionResult> Blog()
        => View(await _db.BlogPosts.OrderByDescending(b => b.PublishedAt).ToListAsync());

    [HttpGet] public IActionResult CreateBlog() => View(new AdminBlogViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBlog(AdminBlogViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        _db.BlogPosts.Add(new BlogPost
        {
            Title = vm.Title, Excerpt = vm.Excerpt, Content = vm.Content,
            ImageUrl = vm.ImageUrl, Tags = vm.Tags, ReadTimeMinutes = vm.ReadTimeMinutes,
            PublishedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Blog post published.";
        return RedirectToAction("Blog");
    }

    [HttpGet] public async Task<IActionResult> EditBlog(int id)
    {
        var b = await _db.BlogPosts.FindAsync(id);
        if (b == null) return NotFound();
        return View(new AdminBlogViewModel
        {
            Id = b.Id, Title = b.Title, Excerpt = b.Excerpt, Content = b.Content,
            ImageUrl = b.ImageUrl, Tags = b.Tags, ReadTimeMinutes = b.ReadTimeMinutes
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBlog(AdminBlogViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var b = await _db.BlogPosts.FindAsync(vm.Id);
        if (b == null) return NotFound();
        b.Title = vm.Title; b.Excerpt = vm.Excerpt; b.Content = vm.Content;
        b.ImageUrl = vm.ImageUrl; b.Tags = vm.Tags; b.ReadTimeMinutes = vm.ReadTimeMinutes;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Blog post updated.";
        return RedirectToAction("Blog");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBlog(int id)
    {
        var b = await _db.BlogPosts.FindAsync(id);
        if (b != null) { _db.BlogPosts.Remove(b); await _db.SaveChangesAsync(); }
        TempData["Success"] = "Blog post deleted.";
        return RedirectToAction("Blog");
    }
}
