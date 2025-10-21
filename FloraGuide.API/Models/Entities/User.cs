namespace FloraGuide.API.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirebaseUid { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PlantIdentification> PlantIdentifications { get; set; } = new List<PlantIdentification>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}