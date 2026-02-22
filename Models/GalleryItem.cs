namespace FitnessHub.Models;

/// <summary>A gallery image with its category for filtering.</summary>
public class GalleryItem
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;

    /// <summary>all | gym | yoga | events</summary>
    public string Category { get; set; } = "all";
}
