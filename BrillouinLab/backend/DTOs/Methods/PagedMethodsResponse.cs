namespace BrillouinRecommendation.DTOs.Methods;

public sealed record PagedMethodsResponse(
    IReadOnlyList<MethodResponse> Items,
    int Page,
    int PageSize,
    long TotalCount);
