namespace FitnessHub.Models;

/// <summary>A user's membership registration linking them to a plan.</summary>
public class Registration
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MembershipPlanId { get; set; }

    /// <summary>Pending | Active | Expired</summary>
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public MembershipPlan MembershipPlan { get; set; } = null!;
    public Payment? Payment { get; set; }
}
