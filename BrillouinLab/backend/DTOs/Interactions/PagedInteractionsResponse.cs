namespace BrillouinRecommendation.DTOs.Interactions;

public sealed record PagedInteractionsResponse(
    IReadOnlyList<InteractionResponse> Items,
    int Page,
    int PageSize,
    long TotalCount);
