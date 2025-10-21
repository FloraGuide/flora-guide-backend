namespace FloraGuide.API.Models.Entities;

public class Favorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PlantIdentificationId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public PlantIdentification PlantIdentification { get; set; } = null!;
}
