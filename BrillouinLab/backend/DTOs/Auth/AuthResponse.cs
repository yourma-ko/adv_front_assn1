using BrillouinRecommendation.DTOs.Users;

namespace BrillouinRecommendation.DTOs.Auth;

public sealed record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc,
    UserResponse User);
