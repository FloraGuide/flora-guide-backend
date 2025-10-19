using Microsoft.AspNetCore.Mvc;
using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Models.Entities;
using FloraGuide.API.Repositories.Interfaces;
using FloraGuide.API.Extensions;

namespace FloraGuide.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IPlantIdentificationRepository _plantIdentificationRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(
        IFavoriteRepository favoriteRepository,
        IPlantIdentificationRepository plantIdentificationRepository,
        IUserRepository userRepository,
        ILogger<FavoritesController> logger)
    {
        _favoriteRepository = favoriteRepository;
        _plantIdentificationRepository = plantIdentificationRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetFavorites(
        [FromHeader(Name = "X-Firebase-UID")] string? firebaseUid)
    {
        try
        {
            var userId = await this.GetUserIdFromFirebaseUidAsync(_userRepository, firebaseUid);

            if (userId == null)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var favorites = await _favoriteRepository.GetByUserIdAsync(userId.Value);

            var favoriteDtos = favorites.Select(f => new FavoriteDto(
                Id: f.Id,
                PlantIdentificationId: f.PlantIdentificationId,
                PlantInfo: new PlantIdentificationDto(
                    Id: f.PlantIdentification.Id,
                    UserId: f.PlantIdentification.UserId,
                    PlantName: f.PlantIdentification.PlantName,
                    ScientificName: f.PlantIdentification.ScientificName,
                    SimilarImages: f.PlantIdentification.SimilarImages,
                    Category: f.PlantIdentification.Category,
                    Probability: f.PlantIdentification.Probability,
                    Description: f.PlantIdentification.Description,
                    CareTips: f.PlantIdentification.CareTips,
                    MinTemp: f.PlantIdentification.MinTemp,
                    MaxTemp: f.PlantIdentification.MaxTemp,
                    MinLightLux: f.PlantIdentification.MinLightLux,
                    MaxLightLux: f.PlantIdentification.MaxLightLux,
                    MinEnvHumid: f.PlantIdentification.MinEnvHumid,
                    MaxEnvHumid: f.PlantIdentification.MaxEnvHumid,
                    MinSoilMoist: f.PlantIdentification.MinSoilMoist,
                    MaxSoilMoist: f.PlantIdentification.MaxSoilMoist,
                    AdditionalInfo: f.PlantIdentification.AdditionalInfo,
                    IdentifiedAt: f.PlantIdentification.IdentifiedAt,
                    Notes: f.PlantIdentification.Notes,
                    IsFavorite: true
                ),
                CreatedAt: f.CreatedAt
            )).ToList();

            return Ok(new FavoriteListResponse(
                Success: true,
                Message: "Favorites retrieved successfully",
                Favorites: favoriteDtos
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving favorites");
            return StatusCode(500, new { message = "An error occurred while retrieving favorites" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddFavorite(
        [FromBody] AddFavoriteRequest request,
        [FromHeader(Name = "X-Firebase-UID")] string? firebaseUid)
    {
        try
        {
            var userId = await this.GetUserIdFromFirebaseUidAsync(_userRepository, firebaseUid);

            if (userId == null)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var plantIdentification = await _plantIdentificationRepository.GetByIdAsync(request.PlantIdentificationId);

            if (plantIdentification == null)
            {
                return NotFound(new { message = "Plant identification not found" });
            }

            if (plantIdentification.UserId != userId.Value)
            {
                return Forbid();
            }

            var existing = await _favoriteRepository.GetByUserAndPlantAsync(userId.Value, request.PlantIdentificationId);

            if (existing != null)
            {
                return BadRequest(new { message = "Plant is already in favorites" });
            }

            var favorite = new Favorite
            {
                UserId = userId.Value,
                PlantIdentificationId = request.PlantIdentificationId,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _favoriteRepository.CreateAsync(favorite);

            var favoriteDto = new FavoriteDto(
                Id: saved.Id,
                PlantIdentificationId: saved.PlantIdentificationId,
                PlantInfo: new PlantIdentificationDto(
                    Id: plantIdentification.Id,
                    UserId: plantIdentification.UserId,
                    PlantName: plantIdentification.PlantName,
                    ScientificName: plantIdentification.ScientificName,
                    SimilarImages: plantIdentification.SimilarImages,
                    Category: plantIdentification.Category,
                    Probability: plantIdentification.Probability,
                    Description: plantIdentification.Description,
                    CareTips: plantIdentification.CareTips,
                    MinTemp: plantIdentification.MinTemp,
                    MaxTemp: plantIdentification.MaxTemp,
                    MinLightLux: plantIdentification.MinLightLux,
                    MaxLightLux: plantIdentification.MaxLightLux,
                    MinEnvHumid: plantIdentification.MinEnvHumid,
                    MaxEnvHumid: plantIdentification.MaxEnvHumid,
                    MinSoilMoist: plantIdentification.MinSoilMoist,
                    MaxSoilMoist: plantIdentification.MaxSoilMoist,
                    AdditionalInfo: plantIdentification.AdditionalInfo,
                    IdentifiedAt: plantIdentification.IdentifiedAt,
                    Notes: plantIdentification.Notes,
                    IsFavorite: true
                ),
                CreatedAt: saved.CreatedAt
            );

            return Ok(new FavoriteResponse(
                Success: true,
                Message: "Added to favorites successfully",
                Data: favoriteDto
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding favorite");
            return StatusCode(500, new { message = "An error occurred while adding to favorites" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFavorite(
        int id,
        [FromHeader(Name = "X-Firebase-UID")] string? firebaseUid)
    {
        try
        {
            var userId = await this.GetUserIdFromFirebaseUidAsync(_userRepository, firebaseUid);

            if (userId == null)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var deleted = await _favoriteRepository.DeleteAsync(id, userId.Value);

            if (!deleted)
            {
                return NotFound(new { message = "Favorite not found" });
            }

            return Ok(new { success = true, message = "Removed from favorites successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing favorite");
            return StatusCode(500, new { message = "An error occurred while removing favorite" });
        }
    }
}
