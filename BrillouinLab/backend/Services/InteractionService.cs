using BrillouinRecommendation.Data;
using BrillouinRecommendation.DTOs.Interactions;
using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Services;

public sealed class InteractionService(MongoDbContext context, RecommendationService recommendations)
{
    public Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken) =>
        context.Users.Find(user => user.Id == userId).AnyAsync(cancellationToken);

    public async Task<InteractionCreationResult> CreateAsync(
        string userId,
        CreateInteractionRequest request,
        CancellationToken cancellationToken)
    {
        if (!await UserExistsAsync(userId, cancellationToken))
        {
            return new InteractionCreationResult(InteractionCreationStatus.UserNotFound);
        }

        var methodExists = await context.ProcessingMethods.Find(method => method.Id == request.MethodId)
            .AnyAsync(cancellationToken);
        if (!methodExists)
        {
            return new InteractionCreationResult(InteractionCreationStatus.MethodNotFound);
        }

        var imageId = string.IsNullOrWhiteSpace(request.ImageId) ? null : request.ImageId;
        if (imageId is not null)
        {
            var imageExists = await context.MicroscopyImages
                .Find(image => image.Id == imageId && image.UserId == userId)
                .AnyAsync(cancellationToken);
            if (!imageExists)
            {
                return new InteractionCreationResult(InteractionCreationStatus.ImageNotFound);
            }
        }

        var interaction = new Interaction
        {
            UserId = userId,
            MethodId = request.MethodId,
            ImageId = imageId,
            Action = request.Action!.Value,
            Rating = request.Rating,
            CreatedAt = DateTime.UtcNow
        };

        await context.Interactions.InsertOneAsync(interaction, cancellationToken: cancellationToken);
        recommendations.Invalidate();
        return new InteractionCreationResult(InteractionCreationStatus.Created, interaction);
    }

    public async Task<Interaction?> GetByIdAsync(string userId, string id, CancellationToken cancellationToken) =>
        await context.Interactions.Find(interaction => interaction.Id == id && interaction.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<MyRatingsResponse> GetRatingsAsync(string userId, CancellationToken cancellationToken)
    {
        var records = await context.Interactions
            .Find(x => x.UserId == userId && x.Action == InteractionAction.Rating && x.Rating != null)
            .SortByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
        var latest = records.GroupBy(x => x.MethodId).Select(g => g.First()).ToList();
        if (latest.Count == 0) return new MyRatingsResponse([], 0);
        var ids = latest.Select(x => x.MethodId).ToList();
        var methods = await context.ProcessingMethods
            .Find(Builders<ProcessingMethod>.Filter.In(x => x.Id, ids)).ToListAsync(cancellationToken);
        var names = methods.ToDictionary(x => x.Id);
        var items = latest.Select(x => new MyRatingResponse(x.MethodId,
            names.TryGetValue(x.MethodId, out var method) ? method.Name : "Unavailable method",
            names.TryGetValue(x.MethodId, out var entry) ? entry.Category : string.Empty,
            x.Rating!.Value, x.CreatedAt)).ToList();
        return new MyRatingsResponse(items, items.Count);
    }

    public async Task<PagedInteractionsResponse> GetHistoryAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var filter = Builders<Interaction>.Filter.Eq(interaction => interaction.UserId, userId);
        var totalCount = await context.Interactions.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var interactions = await context.Interactions.Find(filter)
            .SortByDescending(interaction => interaction.CreatedAt)
            .ThenByDescending(interaction => interaction.Id)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedInteractionsResponse(
            interactions.Select(InteractionResponse.FromInteraction).ToList(), page, pageSize, totalCount);
    }
}

public enum InteractionCreationStatus
{
    Created,
    UserNotFound,
    MethodNotFound,
    ImageNotFound
}

public sealed record InteractionCreationResult(
    InteractionCreationStatus Status,
    Interaction? Interaction = null);

public sealed record MyRatingResponse(string MethodId, string Name, string Category, int Rating, DateTime UpdatedAt);
public sealed record MyRatingsResponse(IReadOnlyList<MyRatingResponse> Items, int TotalCount);
