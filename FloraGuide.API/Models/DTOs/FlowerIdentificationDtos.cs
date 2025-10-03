namespace FloraGuide.API.Models.DTOs;

public record FlowerIdentificationRequest(
    string ImageBase64
);

public record FlowerIdentificationResponse(
    bool Success,
    string? PlantName,
    double? Probability,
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

public record PlantIdApiResponse(
    bool IsPlant,
    double PlantProbability,
    string? PlantName,
    double? IdentificationProbability,
    string? ScientificName
);

public record PlantDetailsResponse(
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
