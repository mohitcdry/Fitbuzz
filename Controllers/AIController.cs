using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Services;
using FitnessHub.ViewModels;

namespace FitnessHub.Controllers;

/// <summary>
/// AI coaching chat controller.
/// Subscribers on a PAID plan get access to the conversational streaming AI.
/// Free-tier (Core) users are redirected to upgrade.
/// </summary>
[Authorize(Policy = "SubscriberOrAdmin")]
public class AIController : Controller
{
    private readonly AppDbContext _db;
    private readonly AIService    _ai;

    public AIController(AppDbContext db, AIService ai)
    {
        _db = db;
        _ai = ai;
    }

    // GET /AI — chat interface page
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!User.IsInRole("Admin"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var hasPaidPlan = await HasActivePaidPlanAsync(userId);
            if (!hasPaidPlan)
            {
                TempData["Info"] = "The AI Coach requires a Pro or Elite AI Coach plan. Upgrade below!";
                return RedirectToAction("Index", "Membership");
            }
        }

        // Pre-fill from onboarding session data
        var vm = new AIRequestViewModel
        {
            Goal              = HttpContext.Session.GetString("FitnessGoal")       ?? "Build Muscle",
            ExperienceLevel   = HttpContext.Session.GetString("ExperienceLevel")   ?? "Beginner",
            DietaryPreference = HttpContext.Session.GetString("DietaryPreference") ?? "No restriction"
        };

        return View(vm);
    }

    // POST /AI/StreamChat — Server-Sent Events streaming endpoint
    // Accepts form fields: message (string), history (JSON string, optional)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task StreamChat([FromForm] string message, [FromForm] string? history = null)
    {
        // Auth / subscription gate
        if (!User.IsInRole("Admin"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (!await HasActivePaidPlanAsync(userId))
            {
                Response.ContentType = "text/event-stream";
                await Response.WriteAsync("data: {\"error\":\"upgrade_required\"}\n\n");
                await Response.Body.FlushAsync();
                return;
            }
        }

        // Disable response buffering for true streaming
        var bufferingFeature = HttpContext.Features
            .Get<Microsoft.AspNetCore.Http.Features.IHttpResponseBodyFeature>();
        bufferingFeature?.DisableBuffering();

        Response.ContentType  = "text/event-stream; charset=utf-8";
        Response.Headers["Cache-Control"]     = "no-cache, no-store";
        Response.Headers["X-Accel-Buffering"] = "no";
        Response.Headers["Connection"]        = "keep-alive";

        var ct = HttpContext.RequestAborted;

        await foreach (var token in _ai.StreamAsync(message, history, ct))
        {
            if (ct.IsCancellationRequested) break;
            var escaped = JsonSerializer.Serialize(token);
            await Response.WriteAsync($"data: {escaped}\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }

        if (!ct.IsCancellationRequested)
        {
            await Response.WriteAsync("data: [DONE]\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }
    }

    // ── Helper ────────────────────────────────────────────────────────────
    private async Task<bool> HasActivePaidPlanAsync(int userId) =>
        await _db.Registrations
            .Include(r => r.MembershipPlan)
            .AnyAsync(r => r.UserId == userId
                        && r.Status == "Active"
                        && r.MembershipPlan.Price > 0);
}

