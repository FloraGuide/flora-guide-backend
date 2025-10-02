namespace FloraGuide.API.Models.DTOs;

public record FlowerIdentificationRequest(
    string ImageBase64
);

public record FlowerIdentificationResponse(
    bool Success,
    string? PlantName,
    double? Probability,
    string? ScientificName,
    string? Message
);

public record PlantIdApiResponse(
    bool IsPlant,
    double PlantProbability,
    string? PlantName,
    double? IdentificationProbability,
    string? ScientificName
);