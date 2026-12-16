using BrillouinRecommendation.Models;

namespace BrillouinRecommendation.DTOs.Interactions;

public sealed record InteractionResponse(
    string Id,
    string UserId,
    string MethodId,
    string? ImageId,
    InteractionAction Action,
    int? Rating,
    DateTime CreatedAt)
{
    public static InteractionResponse FromInteraction(Interaction interaction) => new(
        interaction.Id,
        interaction.UserId,
        interaction.MethodId,
        interaction.ImageId,
        interaction.Action,
        interaction.Rating,
        interaction.CreatedAt);
}
