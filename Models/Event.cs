namespace FitnessHub.Models;

/// <summary>A gym or fitness event (managed by admin).</summary>
public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Location { get; set; } = "APU Campus";
}
