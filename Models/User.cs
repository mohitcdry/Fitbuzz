namespace FitnessHub.Models;

/// <summary>User account — stores both Admin and Subscriber roles.</summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Admin or Subscriber</summary>
    public string Role { get; set; } = "Subscriber";

    // OAuth — null when user registered via email/password
    public string? GoogleId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
