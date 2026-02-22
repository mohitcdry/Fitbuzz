namespace FitnessHub.Models;

/// <summary>A fitness program offered by the gym (managed by admin).</summary>
public class FitnessProgram
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
