using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Models;
using FitnessHub.Services;
using FitnessHub.ViewModels;

namespace FitnessHub.Controllers;

/// <summary>
/// Payment gateway controller — Stripe Checkout (sandbox/test mode).
/// </summary>
[Authorize]
public class PaymentController : Controller
{
    private readonly AppDbContext    _db;
    private readonly PaymentService  _paymentService;
    private readonly StripeService   _stripe;

    public PaymentController(
        AppDbContext db, PaymentService paymentService,
        StripeService stripe)
    {
        _db             = db;
        _paymentService = paymentService;
        _stripe         = stripe;
    }

    // ── Gateway selection page ─────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> Initiate(int registrationId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var registration = await _db.Registrations
            .Include(r => r.MembershipPlan)
            .FirstOrDefaultAsync(r => r.Id == registrationId && r.UserId == userId);

        if (registration == null) return NotFound();
        if (registration.Status == "Active")
        {
            TempData["Success"] = "This membership is already active.";
            return RedirectToAction("Index", "Membership");
        }

        var vm = new PaymentViewModel
        {
            RegistrationId = registration.Id,
            PlanTitle      = registration.MembershipPlan.Title,
            Amount         = registration.MembershipPlan.Price
        };

        ViewBag.StripePublishableKey = _stripe.PublishableKey;
        return View(vm);
    }

    // ── STRIPE ─────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> StripeCheckout(int registrationId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var reg    = await _db.Registrations.Include(r => r.MembershipPlan)
                              .FirstOrDefaultAsync(r => r.Id == registrationId && r.UserId == userId);
        if (reg == null) return NotFound();

        var baseUrl    = $"{Request.Scheme}://{Request.Host}";
        var successUrl = $"{baseUrl}/Payment/StripeSuccess?session_id={{CHECKOUT_SESSION_ID}}&registrationId={registrationId}";
        var cancelUrl  = $"{baseUrl}/Payment/Cancel?registrationId={registrationId}&gateway=Stripe";

        var session = _stripe.CreateCheckoutSession(
            reg.MembershipPlan.Price, reg.MembershipPlan.Title,
            registrationId, successUrl, cancelUrl);

        return Redirect(session.Url);
    }

    [HttpGet]
    public async Task<IActionResult> StripeSuccess(string session_id, int registrationId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var reg    = await _db.Registrations.Include(r => r.MembershipPlan)
                              .FirstOrDefaultAsync(r => r.Id == registrationId && r.UserId == userId);
        if (reg == null) return NotFound();

        // Verify with Stripe
        var session = _stripe.GetSession(session_id);
        if (session.PaymentStatus != "paid")
        {
            TempData["Error"] = "Payment not confirmed by Stripe.";
            return RedirectToAction("Initiate", new { registrationId });
        }

        await RecordPaymentAsync(userId, registrationId, reg.MembershipPlan.Price,
                                 "Stripe", session.PaymentIntentId ?? session_id);

        return RedirectToAction("Success");
    }

    // ── Cancel page ────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Cancel(int registrationId, string gateway = "")
    {
        ViewBag.RegistrationId = registrationId;
        ViewBag.Gateway        = gateway;
        return View();
    }

    // ── Success page ───────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Success()
    {
        ViewBag.TransactionRef = TempData["TransactionRef"] as string ?? "N/A";
        ViewBag.PlanTitle      = TempData["PlanTitle"]      as string ?? "Plan";
        ViewBag.Amount         = TempData["Amount"]         as string ?? "0.00";
        ViewBag.Method         = TempData["Method"]         as string ?? "";
        return View();
    }

    // ── Legacy sandbox Confirm (kept for backward compat) ──────────────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(PaymentViewModel vm)
    {
        if (!ModelState.IsValid) return View("Initiate", vm);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var reg    = await _db.Registrations.Include(r => r.MembershipPlan)
                              .FirstOrDefaultAsync(r => r.Id == vm.RegistrationId && r.UserId == userId);
        if (reg == null) return NotFound();
        var payment = await _paymentService.ProcessSandboxPaymentAsync(
            userId, vm.RegistrationId, reg.MembershipPlan.Price, vm.Method ?? "Sandbox");
        TempData["TransactionRef"] = payment.TransactionRef;
        TempData["PlanTitle"]      = reg.MembershipPlan.Title;
        TempData["Amount"]         = payment.Amount.ToString("F2");
        TempData["Method"]         = vm.Method ?? "Sandbox";
        return RedirectToAction("Success");
    }

    // ── Shared helper ──────────────────────────────────────────────────
    private async Task RecordPaymentAsync(
        int userId, int registrationId, decimal amount, string method, string txnRef)
    {
        var existing = await _db.Payments
            .FirstOrDefaultAsync(p => p.RegistrationId == registrationId && p.Status == "Success");
        if (existing != null)
        {
            TempData["TransactionRef"] = existing.TransactionRef;
            TempData["PlanTitle"] = (await _db.Registrations.Include(r => r.MembershipPlan)
                                       .FirstOrDefaultAsync(r => r.Id == registrationId))?.MembershipPlan.Title ?? "Plan";
            TempData["Amount"] = existing.Amount.ToString("F2");
            TempData["Method"] = existing.Method;
            return;
        }

        var payment = new Payment
        {
            UserId         = userId,
            RegistrationId = registrationId,
            Amount         = amount,
            Method         = method,
            TransactionRef = txnRef,
            Status         = "Success",
            PaidAt         = DateTime.UtcNow
        };
        _db.Payments.Add(payment);

        var reg = await _db.Registrations
                           .Include(r => r.MembershipPlan)
                           .FirstOrDefaultAsync(r => r.Id == registrationId);
        if (reg != null) reg.Status = "Active";

        await _db.SaveChangesAsync();

        TempData["TransactionRef"] = txnRef;
        TempData["PlanTitle"]      = reg?.MembershipPlan?.Title ?? "Plan";
        TempData["Amount"]         = amount.ToString("F2");
        TempData["Method"]         = method;
    }
}
