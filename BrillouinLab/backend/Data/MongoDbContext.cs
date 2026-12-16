using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Data;

public sealed class MongoDbContext
{
    public IMongoCollection<User> Users { get; }

    public IMongoCollection<ProcessingMethod> ProcessingMethods { get; }

    public IMongoCollection<Interaction> Interactions { get; }

    public IMongoCollection<MicroscopyImage> MicroscopyImages { get; }

    public MongoDbContext(IMongoDatabase database)
    {
        Users = database.GetCollection<User>("users");
        ProcessingMethods = database.GetCollection<ProcessingMethod>("processingMethods");
        Interactions = database.GetCollection<Interaction>("interactions");
        MicroscopyImages = database.GetCollection<MicroscopyImage>("microscopyImages");
    }
}
