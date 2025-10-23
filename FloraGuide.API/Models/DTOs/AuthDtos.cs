namespace FloraGuide.API.Models.DTOs;

public record RegisterRequest(
    string Username,
    string Email,
    string Password
);

public record LoginRequest(
    string Username,
    string Password
);

public record AuthResponse(
    string Token,
    string Message,
    string? FirebaseUid = null
);

public record FirebaseAuthResponse(
    string IdToken,
    string Email,
    string RefreshToken,
    string ExpiresIn,
    string LocalId
);