using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Models;

namespace FitnessHub.Controllers;

/// <summary>
/// Shows available membership plans and lets authenticated users join, switch, or deactivate them.
/// </summary>
public class MembershipController : Controller
{
    private readonly AppDbContext _db;
    public MembershipController(AppDbContext db) => _db = db;

    // GET /Membership
    public async Task<IActionResult> Index()
    {
        var plans = await _db.MembershipPlans.ToListAsync();

        // Pass the user's active plan IDs so the view can show "Current Plan" state
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            ViewBag.ActivePlanIds = await _db.Registrations
                .Where(r => r.UserId == userId && r.Status == "Active")
                .Select(r => r.MembershipPlanId)
                .ToListAsync();
        }
        else
        {
            ViewBag.ActivePlanIds = new List<int>();
        }

        return View(plans);
    }

    // POST /Membership/Join/2   (requires login)
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int planId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var plan   = await _db.MembershipPlans.FindAsync(planId);

        if (plan == null) return NotFound();

        // Check if user already has an active or pending registration for this plan
        var existing = await _db.Registrations
            .Where(r => r.UserId == userId && r.MembershipPlanId == planId && r.Status != "Expired")
            .FirstOrDefaultAsync();

        if (existing != null)
        {
            TempData["Info"] = "You already have a registration for this plan.";
            return RedirectToAction("Index");
        }

        // Create pending registration
        var registration = new Registration
        {
            UserId           = userId,
            MembershipPlanId = planId,
            Status           = plan.Price == 0 ? "Active" : "Pending"
        };

        _db.Registrations.Add(registration);
        await _db.SaveChangesAsync();

        // Free plans activate immediately; paid plans go through payment
        if (plan.Price == 0)
        {
            TempData["Success"] = $"Your {plan.Title} membership is now active! Explore our programs to get started.";
            return RedirectToAction("Index", "Programs");
        }

        return RedirectToAction("Initiate", "Payment", new { registrationId = registration.Id });
    }

    // POST /Membership/Deactivate
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int registrationId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var reg = await _db.Registrations
            .Include(r => r.MembershipPlan)
            .FirstOrDefaultAsync(r => r.Id == registrationId && r.UserId == userId);

        if (reg == null) return NotFound();

        reg.Status = "Expired";
        await _db.SaveChangesAsync();

        TempData["Info"] = $"Your {reg.MembershipPlan.Title} membership has been deactivated. We hope to see you back soon!";
        return RedirectToAction("Profile", "Account");
    }

    // POST /Membership/Switch  — expires current plan and enrolls user in new one
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Switch(int fromRegistrationId, int toPlanId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Expire current plan
        var current = await _db.Registrations
            .Include(r => r.MembershipPlan)
            .FirstOrDefaultAsync(r => r.Id == fromRegistrationId && r.UserId == userId && r.Status == "Active");

        if (current == null)
        {
            TempData["Error"] = "Could not find your current active membership.";
            return RedirectToAction("Profile", "Account");
        }

        var newPlan = await _db.MembershipPlans.FindAsync(toPlanId);
        if (newPlan == null) return NotFound();

        // Mark old registration as expired
        current.Status = "Expired";

        // Create new registration
        var newReg = new Registration
        {
            UserId           = userId,
            MembershipPlanId = toPlanId,
            Status           = newPlan.Price == 0 ? "Active" : "Pending"
        };

        _db.Registrations.Add(newReg);
        await _db.SaveChangesAsync();

        if (newPlan.Price == 0)
        {
            TempData["Success"] = $"Switched to {newPlan.Title}. Your membership is now active.";
            return RedirectToAction("Profile", "Account");
        }

        TempData["Info"] = $"Complete payment to activate your new {newPlan.Title} plan.";
        return RedirectToAction("Initiate", "Payment", new { registrationId = newReg.Id });
    }
}
