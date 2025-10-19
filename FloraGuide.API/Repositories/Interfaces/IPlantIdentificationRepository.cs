using FloraGuide.API.Models.Entities;

namespace FloraGuide.API.Repositories.Interfaces;

public interface IPlantIdentificationRepository
{
    Task<PlantIdentification> CreateAsync(PlantIdentification plantIdentification);
    Task<PlantIdentification?> GetByIdAsync(int id);
    Task<List<PlantIdentification>> GetByUserIdAsync(int userId);
    Task<List<PlantIdentification>> GetUserHistoryAsync(int userId, int pageSize = 50, int skip = 0);
    Task<bool> DeleteAsync(int id, int userId);
}
