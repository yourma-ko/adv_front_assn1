using BrillouinRecommendation.Data;
using BrillouinRecommendation.DTOs.Users;
using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Services;

public sealed class UserService(MongoDbContext context)
{
    public async Task<User?> GetByIdAsync(string userId, CancellationToken cancellationToken) =>
        await context.Users.Find(user => user.Id == userId).FirstOrDefaultAsync(cancellationToken);

    public async Task<User?> UpdateProfileAsync(
        string userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var update = Builders<User>.Update
            .Set(user => user.DisplayName, request.DisplayName.Trim())
            .Set(user => user.ResearchArea, request.ResearchArea?.Trim() ?? string.Empty);

        return await context.Users.FindOneAndUpdateAsync(
            user => user.Id == userId,
            update,
            new FindOneAndUpdateOptions<User> { ReturnDocument = ReturnDocument.After },
            cancellationToken);
    }
}
