using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessHub.Data;
using FitnessHub.Models;
using FitnessHub.Services;
using FitnessHub.ViewModels;

namespace FitnessHub.Controllers;

/// <summary>
/// Handles user registration, email/password login, Google OAuth login and logout.
/// On successful login a JWT is issued and stored in an HTTP-only cookie so all
/// subsequent requests carry the signed token claims.
/// </summary>
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly JwtService  _jwt;
    private readonly ILogger<AccountController> _logger;

    public AccountController(AppDbContext db, JwtService jwt, ILogger<AccountController> logger)
    {
        _db     = db;
        _jwt    = jwt;
        _logger = logger;
    }

    // ── Registration ──────────────────────────────────────────────────────

    // GET /Account/Register
    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    // POST /Account/Register
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);

        // Check if email is already registered
        if (await _db.Users.AnyAsync(u => u.Email == vm.Email.ToLower()))
        {
            ModelState.AddModelError("Email", "An account with this email already exists.");
            return View(vm);
        }

        var user = new User
        {
            Name         = vm.Name.Trim(),
            Email        = vm.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password),
            Role         = "Subscriber"  // new users are always Subscribers
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("New user registered: {Email}", user.Email);

        TempData["Success"] = $"Welcome to FitnessHub, {user.Name.Split(' ')[0]}! Let's personalise your experience.";
        await SignInUserAsync(user);
        return RedirectToAction("Onboarding", "Account");
    }

    // ── Login ─────────────────────────────────────────────────────────────

    // GET /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST /Account/Login
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == vm.Email.ToLower());

        if (user == null || !BCrypt.Net.BCrypt.Verify(vm.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(vm);
        }

        await SignInUserAsync(user);
        _logger.LogInformation("User logged in: {Email}", user.Email);
        return RedirectToLocal(vm.ReturnUrl);
    }

    // ── Google OAuth ──────────────────────────────────────────────────────

    // GET /Account/LoginGoogle
    [HttpGet]
    public IActionResult LoginGoogle(string? returnUrl = null)
    {
        // Redirect user to Google consent screen
        var properties = new AuthenticationProperties
        {
            RedirectUri = Url.Action("GoogleCallback", "Account", new { returnUrl })
        };
        return Challenge(properties, "Google");
    }

    // GET /Account/GoogleCallback
    [HttpGet]
    public async Task<IActionResult> GoogleCallback(string? returnUrl = null)
    {
        // Read the identity that Google returned
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded) return RedirectToAction("Login");

        var googleEmail = result.Principal?.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(googleEmail)) return RedirectToAction("Login");

        var googleName = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? googleEmail;
        var googleId   = result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        // Find or create the user
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == googleEmail.ToLower());
        if (user == null)
        {
            user = new User
            {
                Name         = googleName,
                Email        = googleEmail.ToLower(),
                PasswordHash = string.Empty, // Google users have no password
                Role         = "Subscriber",
                GoogleId     = googleId
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        await SignInUserAsync(user);
        return RedirectToLocal(returnUrl);
    }

    // ── Logout ────────────────────────────────────────────────────────────

    // POST /Account/Logout
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // GET /Account/AccessDenied
    public IActionResult AccessDenied() => View();

    // ── Onboarding ────────────────────────────────────────────────────────

    // GET /Account/Onboarding
    [HttpGet, Authorize]
    public IActionResult Onboarding() => View(new OnboardingViewModel());

    // POST /Account/Onboarding
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public IActionResult Onboarding(OnboardingViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        HttpContext.Session.SetString("FitnessGoal",        vm.FitnessGoal);
        HttpContext.Session.SetString("ExperienceLevel",    vm.ExperienceLevel);
        HttpContext.Session.SetString("WorkoutPreference",  vm.WorkoutPreference);
        HttpContext.Session.SetString("DietaryPreference",  vm.DietaryPreference);

        TempData["Success"] = "Your profile is set up! Your AI Coach is now personalised for you.";
        return RedirectToAction("Index", "Home");
    }

    // ── Profile ───────────────────────────────────────────────────────────

    // GET /Account/Profile
    [HttpGet, Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _db.Users.FindAsync(userId);
        if (user == null) return RedirectToAction("Logout");

        var activeRegs = await _db.Registrations
            .Include(r => r.MembershipPlan)
            .Where(r => r.UserId == userId && r.Status == "Active")
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var pastRegs = await _db.Registrations
            .Include(r => r.MembershipPlan)
            .Where(r => r.UserId == userId && r.Status != "Active")
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .ToListAsync();

        var recentPayments = await _db.Payments
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PaidAt)
            .Take(5)
            .ToListAsync();

        var allPlans = await _db.MembershipPlans.ToListAsync();

        var vm = new UserProfileViewModel
        {
            User               = user,
            ActiveRegistrations = activeRegs,
            PastRegistrations  = pastRegs,
            RecentPayments     = recentPayments,
            AllPlans           = allPlans
        };

        return View(vm);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    /// <summary>Builds cookie-based ClaimsPrincipal from a User entity and signs in.</summary>
    private async Task SignInUserAsync(User user)
    {
        // Generate JWT — stored as a claim so it can be forwarded to API calls if needed
        var token = _jwt.GenerateToken(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email,          user.Email),
            new(ClaimTypes.Name,           user.Name),
            new(ClaimTypes.Role,           user.Role),
            new("jwt_token",               token)        // carry token in cookie
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
