using System.ComponentModel.DataAnnotations;
using FitnessHub.Models;

namespace FitnessHub.ViewModels;

/// <summary>View model for the user registration form.</summary>
public class RegisterViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>View model for the login form.</summary>
public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

/// <summary>View model for the contact form.</summary>
public class ContactViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;
}

/// <summary>View model capturing user inputs for the AI coaching chat.</summary>
public class AIRequestViewModel
{
    [Required]
    public string PlanType { get; set; } = "Both"; // Workout | Diet | Both

    [Required, Range(10, 100)]
    public int Age { get; set; }

    [Required, Range(30, 300)]
    public double WeightKg { get; set; }

    [Required, Range(100, 250)]
    public double HeightCm { get; set; }

    [Required]
    public string Goal { get; set; } = "Build Muscle";

    public string? ExistingConditions { get; set; }

    public string ExperienceLevel { get; set; } = "Beginner"; // Beginner | Intermediate | Advanced

    public string DietaryPreference { get; set; } = "No restriction";
}

/// <summary>Collects user fitness preferences immediately after registration.</summary>
public class OnboardingViewModel
{
    [Required]
    public string FitnessGoal { get; set; } = "Build Muscle";

    [Required]
    public string ExperienceLevel { get; set; } = "Beginner";

    [Required]
    public string WorkoutPreference { get; set; } = "Mix of Both";

    [Required]
    public string DietaryPreference { get; set; } = "No Restriction";
}

/// <summary>View model for initiating a sandbox payment.</summary>
public class PaymentViewModel
{
    public int RegistrationId { get; set; }
    public string PlanTitle { get; set; } = string.Empty;
    public decimal Amount { get; set; }

    [Required]
    public string Method { get; set; } = "Stripe";
}

/// <summary>Admin view model for creating/editing a fitness program.</summary>
public class AdminProgramViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;
}

/// <summary>Admin view model for creating/editing an event.</summary>
public class AdminEventViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; } = DateTime.UtcNow.AddDays(7);

    [Required]
    public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(200)]
    public string Location { get; set; } = "APU Campus";
}

/// <summary>Admin view model for creating/editing a gallery item.</summary>
public class AdminGalleryViewModel
{
    public int Id { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(200)]
    public string Caption { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "gym";
}

/// <summary>Admin view model for managing membership plans.</summary>
public class AdminMembershipViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, Range(0, 10000)]
    public decimal Price { get; set; }

    [Required, Range(1, 60)]
    public int Duration { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    /// <summary>Pipe-separated included features.</summary>
    public string Features { get; set; } = string.Empty;

    /// <summary>Pipe-separated excluded/limited features.</summary>
    public string Limitations { get; set; } = string.Empty;

    /// <summary>Short badge label, e.g. "Most Popular".</summary>
    public string Badge { get; set; } = string.Empty;
}

public class AdminBlogViewModel
{
    public int Id { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    [Required] public string Excerpt { get; set; } = string.Empty;
    [Required] public string Content { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    [Range(1,60)] public int ReadTimeMinutes { get; set; } = 5;
}

/// <summary>View model for the authenticated user's profile page.</summary>
public class UserProfileViewModel
{
    public User                User                { get; set; } = null!;
    public List<Registration>  ActiveRegistrations { get; set; } = new();
    public List<Registration>  PastRegistrations   { get; set; } = new();
    public List<Payment>       RecentPayments      { get; set; } = new();
    public List<MembershipPlan> AllPlans            { get; set; } = new();
}
