using BrillouinRecommendation.Data;
using BrillouinRecommendation.DTOs.Methods;
using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Services;

public sealed class MethodService(MongoDbContext context, RecommendationService recommendations)
{
    public Task<PagedMethodsResponse> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        FindPageAsync(Builders<ProcessingMethod>.Filter.Empty, page, pageSize, cancellationToken);

    public Task<PagedMethodsResponse> SearchAsync(
        SearchMethodsRequest request,
        CancellationToken cancellationToken)
    {
        var builder = Builders<ProcessingMethod>.Filter;
        var filters = new List<FilterDefinition<ProcessingMethod>>();

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            filters.Add(builder.Text(request.Query.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            filters.Add(builder.Eq(method => method.Category, request.Category.Trim().ToLowerInvariant()));
        }

        if (!string.IsNullOrWhiteSpace(request.Tag))
        {
            filters.Add(builder.AnyEq(method => method.Tags, request.Tag.Trim().ToLowerInvariant()));
        }

        if (request.Dimension.HasValue)
        {
            filters.Add(builder.AnyEq(method => method.SupportedDimensions, request.Dimension.Value));
        }

        if (!string.IsNullOrWhiteSpace(request.NoiseType))
        {
            filters.Add(builder.AnyEq(method => method.SupportedNoiseTypes, request.NoiseType.Trim().ToLowerInvariant()));
        }

        var filter = filters.Count == 0 ? builder.Empty : builder.And(filters);
        return FindPageAsync(filter, request.Page, request.PageSize, cancellationToken);
    }

    public async Task<ProcessingMethod?> GetByIdAsync(string id, CancellationToken cancellationToken) =>
        await context.ProcessingMethods.Find(method => method.Id == id).FirstOrDefaultAsync(cancellationToken);

    public async Task<ProcessingMethod> CreateAsync(SaveMethodRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var name = request.Name.Trim();
        var method = new ProcessingMethod
        {
            Name = name,
            NameNormalized = name.ToUpperInvariant(),
            Description = request.Description.Trim(),
            Category = request.Category.Trim().ToLowerInvariant(),
            Tags = NormalizeValues(request.Tags),
            SupportedDimensions = request.SupportedDimensions.Distinct().OrderBy(dimension => dimension).ToList(),
            SupportedNoiseTypes = NormalizeValues(request.SupportedNoiseTypes),
            Parameters = new Dictionary<string, string>(request.Parameters),
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.ProcessingMethods.InsertOneAsync(method, cancellationToken: cancellationToken);
        recommendations.Invalidate();
        return method;
    }

    public async Task<ProcessingMethod?> UpdateAsync(
        string id,
        SaveMethodRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var update = Builders<ProcessingMethod>.Update
            .Set(method => method.Name, name)
            .Set(method => method.NameNormalized, name.ToUpperInvariant())
            .Set(method => method.Description, request.Description.Trim())
            .Set(method => method.Category, request.Category.Trim().ToLowerInvariant())
            .Set(method => method.Tags, NormalizeValues(request.Tags))
            .Set(method => method.SupportedDimensions, request.SupportedDimensions.Distinct().OrderBy(dimension => dimension).ToList())
            .Set(method => method.SupportedNoiseTypes, NormalizeValues(request.SupportedNoiseTypes))
            .Set(method => method.Parameters, new Dictionary<string, string>(request.Parameters))
            .Set(method => method.UpdatedAt, DateTime.UtcNow);

        var updated = await context.ProcessingMethods.FindOneAndUpdateAsync(
            method => method.Id == id,
            update,
            new FindOneAndUpdateOptions<ProcessingMethod> { ReturnDocument = ReturnDocument.After },
            cancellationToken);
        recommendations.Invalidate();
        return updated;
    }

    public async Task<DeleteMethodResult> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var hasInteractions = await context.Interactions.Find(interaction => interaction.MethodId == id)
            .AnyAsync(cancellationToken);
        if (hasInteractions)
        {
            return DeleteMethodResult.HasInteractions;
        }

        var result = await context.ProcessingMethods.DeleteOneAsync(method => method.Id == id, cancellationToken);
        recommendations.Invalidate();
        return result.DeletedCount == 0 ? DeleteMethodResult.NotFound : DeleteMethodResult.Deleted;
    }

    private async Task<PagedMethodsResponse> FindPageAsync(
        FilterDefinition<ProcessingMethod> filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await context.ProcessingMethods.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var methods = await context.ProcessingMethods.Find(filter)
            .SortBy(method => method.NameNormalized)
            .ThenBy(method => method.Id)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedMethodsResponse(
            methods.Select(MethodResponse.FromMethod).ToList(), page, pageSize, totalCount);
    }

    private static List<string> NormalizeValues(IEnumerable<string> values) => values
        .Select(value => value.Trim().ToLowerInvariant())
        .Distinct(StringComparer.Ordinal)
        .ToList();
}

public enum DeleteMethodResult
{
    Deleted,
    NotFound,
    HasInteractions
}
