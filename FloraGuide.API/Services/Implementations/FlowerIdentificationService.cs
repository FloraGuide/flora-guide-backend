using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Services.Interfaces;

namespace FloraGuide.API.Services.Implementations;

public class FlowerIdentificationService : IFlowerIdentificationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _plantIdApiKey;

    public FlowerIdentificationService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _plantIdApiKey = configuration["PlantId:ApiKey"] 
            ?? throw new InvalidOperationException("PlantId API Key not configured");
    }

    public async Task<FlowerIdentificationResponse> IdentifyFlowerAsync(string imageBase64)
    {
        try
        {
            // TODO: Implement Plant.id API call here
            // 1. Create request body with imageBase64
            // 2. Call Plant.id API: https://api.plant.id/v3/identification
            // 3. Parse response
            // 4. Check if plant is detected
            // 5. Extract first suggestion (name, probability, scientific name)
            // 6. Return FlowerIdentificationResponse

            await Task.Delay(100); // Simulate API call
            
            return new FlowerIdentificationResponse(
                Success: false,
                PlantName: null,
                Probability: null,
                ScientificName: null,
                Message: "Implementation pending - TODO"
            );
        }
        catch (Exception ex)
        {
            return new FlowerIdentificationResponse(
                Success: false,
                PlantName: null,
                Probability: null,
                ScientificName: null,
                Message: $"Error: {ex.Message}"
            );
        }
    }
}