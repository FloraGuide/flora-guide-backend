using Microsoft.EntityFrameworkCore;
using FloraGuide.API.Data;
using FloraGuide.API.Models.Entities;
using FloraGuide.API.Repositories.Interfaces;

namespace FloraGuide.API.Repositories.Implementations;

public class PlantIdentificationRepository : IPlantIdentificationRepository
{
    private readonly AppDbContext _context;

    public PlantIdentificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PlantIdentification> CreateAsync(PlantIdentification plantIdentification)
    {
        _context.PlantIdentifications.Add(plantIdentification);
        await _context.SaveChangesAsync();
        return plantIdentification;
    }

    public async Task<PlantIdentification?> GetByIdAsync(int id)
    {
        return await _context.PlantIdentifications
            .Include(p => p.Favorites)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<PlantIdentification>> GetByUserIdAsync(int userId)
    {
        return await _context.PlantIdentifications
            .Where(p => p.UserId == userId)
            .Include(p => p.Favorites)
            .OrderByDescending(p => p.IdentifiedAt)
            .ToListAsync();
    }

    public async Task<List<PlantIdentification>> GetUserHistoryAsync(int userId, int pageSize = 50, int skip = 0)
    {
        return await _context.PlantIdentifications
            .Where(p => p.UserId == userId)
            .Include(p => p.Favorites)
            .OrderByDescending(p => p.IdentifiedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var plant = await _context.PlantIdentifications
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (plant == null)
            return false;

        _context.PlantIdentifications.Remove(plant);
        await _context.SaveChangesAsync();
        return true;
    }
}
