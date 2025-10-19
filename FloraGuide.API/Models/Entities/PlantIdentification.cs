namespace FloraGuide.API.Models.Entities;

public class PlantIdentification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? PlantName { get; set; }
    public string? SimilarImages { get; set; }
    public string ScientificName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double? Probability { get; set; }
    public string? Description { get; set; }
    public string? CareTips { get; set; }
    public double? MinTemp { get; set; }
    public double? MaxTemp { get; set; }
    public double? MinLightLux { get; set; }
    public double? MaxLightLux { get; set; }
    public double? MinEnvHumid { get; set; }
    public double? MaxEnvHumid { get; set; }
    public double? MinSoilMoist { get; set; }
    public double? MaxSoilMoist { get; set; }
    public string? AdditionalInfo { get; set; }
    public DateTime IdentifiedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
