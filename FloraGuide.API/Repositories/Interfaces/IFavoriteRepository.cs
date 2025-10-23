using FloraGuide.API.Models.Entities;

namespace FloraGuide.API.Repositories.Interfaces;

public interface IFavoriteRepository
{
    Task<Favorite> CreateAsync(Favorite favorite);
    Task<Favorite?> GetByIdAsync(int id);
    Task<List<Favorite>> GetByUserIdAsync(int userId);
    Task<Favorite?> GetByUserAndPlantAsync(int userId, int plantIdentificationId);
    Task<bool> DeleteAsync(int id, int userId);
    Task<bool> IsFavoriteAsync(int userId, int plantIdentificationId);
}
