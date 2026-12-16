using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Data;

public sealed class IndexInitializer(
    MongoDbContext context,
    ILogger<IndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await context.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(user => user.EmailNormalized),
                new CreateIndexOptions
                {
                    Name = "ux_users_email_normalized",
                    Unique = true
                }),
            cancellationToken: cancellationToken);

        var methodKeys = Builders<ProcessingMethod>.IndexKeys;
        await context.ProcessingMethods.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<ProcessingMethod>(
                    methodKeys.Ascending(method => method.NameNormalized),
                    new CreateIndexOptions { Name = "ix_methods_name_normalized" }),
                new CreateIndexModel<ProcessingMethod>(
                    methodKeys.Ascending(method => method.Category)
                        .Ascending(method => method.NameNormalized),
                    new CreateIndexOptions { Name = "ix_methods_category_name" }),
                new CreateIndexModel<ProcessingMethod>(
                    methodKeys.Text(method => method.Name)
                        .Text(method => method.Description),
                    new CreateIndexOptions { Name = "ix_methods_name_description_text" }),
                new CreateIndexModel<ProcessingMethod>(
                    methodKeys.Ascending(method => method.Tags),
                    new CreateIndexOptions { Name = "ix_methods_tags" })
            },
            cancellationToken: cancellationToken);

        var interactionKeys = Builders<Interaction>.IndexKeys;
        await context.Interactions.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<Interaction>(
                    interactionKeys.Ascending(interaction => interaction.UserId)
                        .Descending(interaction => interaction.CreatedAt),
                    new CreateIndexOptions { Name = "ix_interactions_user_created_at" }),
                new CreateIndexModel<Interaction>(
                    interactionKeys.Ascending(interaction => interaction.MethodId)
                        .Ascending(interaction => interaction.Action),
                    new CreateIndexOptions { Name = "ix_interactions_method_action" })
            },
            cancellationToken: cancellationToken);

        await context.MicroscopyImages.Indexes.CreateOneAsync(
            new CreateIndexModel<MicroscopyImage>(
                Builders<MicroscopyImage>.IndexKeys.Ascending(image => image.UserId)
                    .Descending(image => image.CreatedAt),
                new CreateIndexOptions { Name = "ix_images_user_created_at" }),
            cancellationToken: cancellationToken);

        logger.LogInformation("MongoDB collections and indexes initialized.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
