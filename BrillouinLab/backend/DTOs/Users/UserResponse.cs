using BrillouinRecommendation.Models;

namespace BrillouinRecommendation.DTOs.Users;

public sealed record UserResponse(
    string Id,
    string Email,
    string DisplayName,
    string ResearchArea,
    string Role,
    DateTime CreatedAt)
{
    public static UserResponse FromUser(User user) => new(
        user.Id,
        user.Email,
        user.DisplayName,
        user.ResearchArea,
        user.Role,
        user.CreatedAt);
}
