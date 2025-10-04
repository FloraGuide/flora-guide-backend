using FloraGuide.API.Models.DTOs;

namespace FloraGuide.API.Services.Interfaces;

public interface IFlowerIdentificationService
{
    Task<FlowerIdentificationResponse> IdentifyFlowerAsync(string imageBase64);
}