using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessHub.Models;

/// <summary>Membership plan offered by the gym (e.g. Basic, Premium).</summary>
public class MembershipPlan
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>Duration in months</summary>
    public int Duration { get; set; }
    public string Description { get; set; } = string.Empty;

    /// <summary>Pipe-separated list of included features, e.g. "Gym access|Group classes"</summary>
    public string Features { get; set; } = string.Empty;

    /// <summary>Pipe-separated list of excluded/limited features to show what's NOT in this tier</summary>
    public string Limitations { get; set; } = string.Empty;

    /// <summary>Short marketing badge shown on the plan card, e.g. "Most Popular"</summary>
    public string Badge { get; set; } = string.Empty;

    // Computed helpers — not persisted
    [NotMapped]
    public List<string> FeatureList =>
        Features.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    [NotMapped]
    public List<string> LimitationList =>
        Limitations.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    // Navigation
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
