using Microsoft.EntityFrameworkCore;
using FloraGuide.API.Data;
using FloraGuide.API.Models.Entities;
using FloraGuide.API.Repositories.Interfaces;

namespace FloraGuide.API.Repositories.Implementations;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Favorite> CreateAsync(Favorite favorite)
    {
        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return favorite;
    }

    public async Task<Favorite?> GetByIdAsync(int id)
    {
        return await _context.Favorites
            .Include(f => f.PlantIdentification)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<List<Favorite>> GetByUserIdAsync(int userId)
    {
        return await _context.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.PlantIdentification)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<Favorite?> GetByUserAndPlantAsync(int userId, int plantIdentificationId)
    {
        return await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.PlantIdentificationId == plantIdentificationId);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);

        if (favorite == null)
            return false;

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFavoriteAsync(int userId, int plantIdentificationId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.PlantIdentificationId == plantIdentificationId);
    }
}
