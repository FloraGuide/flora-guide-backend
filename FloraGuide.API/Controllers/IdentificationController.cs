using Microsoft.AspNetCore.Mvc;
using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Models.Entities;
using FloraGuide.API.Repositories.Interfaces;
using FloraGuide.API.Extensions;

namespace FloraGuide.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IdentificationController : ControllerBase
{
    private readonly IPlantIdentificationRepository _plantIdentificationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly ILogger<IdentificationController> _logger;

    public IdentificationController(
        IPlantIdentificationRepository plantIdentificationRepository,
        IUserRepository userRepository,
        IFavoriteRepository favoriteRepository,
        ILogger<IdentificationController> logger)
    {
        _plantIdentificationRepository = plantIdentificationRepository;
        _userRepository = userRepository;
        _favoriteRepository = favoriteRepository;
        _logger = logger;
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveIdentification(
        [FromBody] SaveIdentificationRequest request,
        [FromHeader(Name = "X-Firebase-UID")] string? firebaseUid)
    {
        try
        {
            var userId = await this.GetUserIdFromFirebaseUidAsync(_userRepository, firebaseUid);

            if (userId == null)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            if (string.IsNullOrWhiteSpace(request.ScientificName))
            {
                return BadRequest(new { message = "Scientific name is required" });
            }

            var plantIdentification = new PlantIdentification
            {
                UserId = userId.Value,
                PlantName = request.PlantName,
                ScientificName = request.ScientificName,
                SimilarImages = request.SimilarImages,
                Category = request.Category,
                Probability = request.Probability,
                Description = request.Description,
                CareTips = request.CareTips,
                MinTemp = request.MinTemp,
                MaxTemp = request.MaxTemp,
                MinLightLux = request.MinLightLux,
                MaxLightLux = request.MaxLightLux,
                MinEnvHumid = request.MinEnvHumid,
                MaxEnvHumid = request.MaxEnvHumid,
                MinSoilMoist = request.MinSoilMoist,
                MaxSoilMoist = request.MaxSoilMoist,
                AdditionalInfo = request.AdditionalInfo,
                Notes = request.Notes,
                IdentifiedAt = DateTime.UtcNow
            };

            var saved = await _plantIdentificationRepository.CreateAsync(plantIdentification);

            var dto = new PlantIdentificationDto(
                Id: saved.Id,
                UserId: saved.UserId,
                PlantName: saved.PlantName,
                ScientificName: saved.ScientificName,
                SimilarImages: saved.SimilarImages,
                Category: saved.Category,
                Probability: saved.Probability,
                Description: saved.Description,
                CareTips: saved.CareTips,
                MinTemp: saved.MinTemp,
                MaxTemp: saved.MaxTemp,
                MinLightLux: saved.MinLightLux,
                MaxLightLux: saved.MaxLightLux,
                MinEnvHumid: saved.MinEnvHumid,
                MaxEnvHumid: saved.MaxEnvHumid,
                MinSoilMoist: saved.MinSoilMoist,
                MaxSoilMoist: saved.MaxSoilMoist,
                AdditionalInfo: saved.AdditionalInfo,
                IdentifiedAt: saved.IdentifiedAt,
                Notes: saved.Notes,
                IsFavorite: false
            );

            return Ok(new SaveIdentificationResponse(
                Success: true,
                Message: "Plant identification saved successfully",
                Data: dto
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving plant identification");
            return StatusCode(500, new { message = "An error occurred while saving identification" });
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromHeader(Name = "X-Firebase-UID")] string? firebaseUid,
        [FromQuery] int pageSize = 50,
        [FromQuery] int skip = 0)
    {
        try
        {
            var userId = await this.GetUserIdFromFirebaseUidAsync(_userRepository, firebaseUid);

            if (userId == null)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var history = await _plantIdentificationRepository.GetUserHistoryAsync(userId.Value, pageSize, skip);

            var historyDtos = new List<PlantIdentificationDto>();
            foreach (var item in history)
            {
                var isFavorite = await _favoriteRepository.IsFavoriteAsync(userId.Value, item.Id);

                historyDtos.Add(new PlantIdentificationDto(
                    Id: item.Id,
                    UserId: item.UserId,
                    PlantName: item.PlantName,
                    ScientificName: item.ScientificName,
                    SimilarImages: item.SimilarImages,
                    Category: item.Category,
                    Probability: item.Probability,
                    Description: item.Description,
                    CareTips: item.CareTips,
                    MinTemp: item.MinTemp,
                    MaxTemp: item.MaxTemp,
                    MinLightLux: item.MinLightLux,
                    MaxLightLux: item.MaxLightLux,
                    MinEnvHumid: item.MinEnvHumid,
                    MaxEnvHumid: item.MaxEnvHumid,
                    MinSoilMoist: item.MinSoilMoist,
                    MaxSoilMoist: item.MaxSoilMoist,
                    AdditionalInfo: item.AdditionalInfo,
                    IdentifiedAt: item.IdentifiedAt,
                    Notes: item.Notes,
                    IsFavorite: isFavorite
                ));
            }

            return Ok(new IdentificationHistoryResponse(
                Success: true,
                Message: "History retrieved successfully",
                History: historyDtos
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving history");
            return StatusCode(500, new { message = "An error occurred while retrieving history" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIdentification(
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

            var deleted = await _plantIdentificationRepository.DeleteAsync(id, userId.Value);

            if (!deleted)
            {
                return NotFound(new { message = "Identification not found" });
            }

            return Ok(new { success = true, message = "Identification deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting identification");
            return StatusCode(500, new { message = "An error occurred while deleting identification" });
        }
    }
}
