namespace FloraGuide.API.Models.DTOs;

public record AddFavoriteRequest(
    int PlantIdentificationId
);

public record FavoriteDto(
    int Id,
    int PlantIdentificationId,
    PlantIdentificationDto PlantInfo,
    DateTime CreatedAt
);

public record FavoriteListResponse(
    bool Success,
    string Message,
    List<FavoriteDto> Favorites
);

public record FavoriteResponse(
    bool Success,
    string Message,
    FavoriteDto? Data
);
