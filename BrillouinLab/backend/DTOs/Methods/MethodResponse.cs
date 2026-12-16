using BrillouinRecommendation.Models;

namespace BrillouinRecommendation.DTOs.Methods;

public sealed record MethodResponse(
    string Id,
    string Name,
    string Description,
    string Category,
    IReadOnlyList<string> Tags,
    IReadOnlyList<int> SupportedDimensions,
    IReadOnlyList<string> SupportedNoiseTypes,
    IReadOnlyDictionary<string, string> Parameters,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static MethodResponse FromMethod(ProcessingMethod method) => new(
        method.Id,
        method.Name,
        method.Description,
        method.Category,
        method.Tags,
        method.SupportedDimensions,
        method.SupportedNoiseTypes,
        method.Parameters,
        method.CreatedAt,
        method.UpdatedAt);
}
