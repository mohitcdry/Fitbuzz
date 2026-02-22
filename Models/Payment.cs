namespace FitnessHub.Models;

/// <summary>Payment record for a membership registration (sandbox simulation).</summary>
public class Payment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RegistrationId { get; set; }
    public decimal Amount { get; set; }

    /// <summary>Khalti | eSewa | Card (sandbox)</summary>
    public string Method { get; set; } = "Khalti";

    /// <summary>Simulated transaction reference</summary>
    public string TransactionRef { get; set; } = string.Empty;

    /// <summary>Pending | Success | Failed</summary>
    public string Status { get; set; } = "Pending";

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Registration Registration { get; set; } = null!;
}
