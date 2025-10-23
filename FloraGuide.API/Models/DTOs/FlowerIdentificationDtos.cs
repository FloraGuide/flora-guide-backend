namespace FloraGuide.API.Models.DTOs;

public record FlowerIdentificationRequest(
    string ImageBase64
);

public record FlowerDetailResponse(
    string? PlantName,
    string? ScientificName,
    string? SimilarImages,
    string? Message,
    string? Category ,
    double? MinTemp,
    double? MaxTemp,
    double? MinSoilMoist,
    double? MaxSoilMoist,
    double? MinEnvHumid,
    double? MaxEnvHumid,
    double? MinLightLux,
    double? MaxLightLux
);

public record FlowerIdentificationListResponse(
    bool Success,
    string? Message,
    List<FlowerIdentificationResponse> Plants
);

public  record FlowerIdentificationResponse(
    double Probability,
    string? ScientificName,
    string? SimilarImages,
    string? PlantName
);

public record PlantIdApiResponse(
    bool IsPlant,
    double PlantProbability,
    string? PlantName,
    double? IdentificationProbability,
    string? ScientificName
);

public record PlantBookDetailsResponse(
    string? Alias,
    string? Category,
    string? DisplayPid,
    double? MinTemp,
    double? MaxTemp,
    double? MinSoilMoist,
    double? MaxSoilMoist,
    double? MinEnvHumid,
    double? MaxEnvHumid,
    double? MinLightLux,
    double? MaxLightLux,
    string? CommonName
);

public class SearchRequest
{
    public string SearchedName { get; set; } = string.Empty;
}