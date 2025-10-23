using FloraGuide.API.Models.DTOs;

namespace FloraGuide.API.Services.Interfaces;

public interface IFlowerIdentificationService
{
    Task<FlowerIdentificationListResponse> IdentifyFlowerAsync(string imageBase64);
    Task<FlowerDetailResponse> GetPlantDetailsAsync(FlowerIdentificationResponse plant);

    Task<FlowerIdentificationListResponse> GetPlantSearchedAsync(string searchedName);
}