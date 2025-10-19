namespace FloraGuide.API.Models.DTOs;

public record SaveIdentificationRequest(
    string? PlantName,
    string ScientificName,
    string? SimilarImages,
    string? Category,
    double? Probability,
    string? Description,
    string? CareTips,
    double? MinTemp,
    double? MaxTemp,
    double? MinLightLux,
    double? MaxLightLux,
    double? MinEnvHumid,
    double? MaxEnvHumid,
    double? MinSoilMoist,
    double? MaxSoilMoist,
    string? AdditionalInfo,
    string? Notes
);

public record PlantIdentificationDto(
    int Id,
    int UserId,
    string? PlantName,
    string ScientificName,
    string? SimilarImages,
    string? Category,
    double? Probability,
    string? Description,
    string? CareTips,
    double? MinTemp,
    double? MaxTemp,
    double? MinLightLux,
    double? MaxLightLux,
    double? MinEnvHumid,
    double? MaxEnvHumid,
    double? MinSoilMoist,
    double? MaxSoilMoist,
    string? AdditionalInfo,
    DateTime IdentifiedAt,
    string? Notes,
    bool IsFavorite
);

public record IdentificationHistoryResponse(
    bool Success,
    string Message,
    List<PlantIdentificationDto> History
);

public record SaveIdentificationResponse(
    bool Success,
    string Message,
    PlantIdentificationDto? Data
);
