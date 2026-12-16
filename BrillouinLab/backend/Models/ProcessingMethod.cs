using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BrillouinRecommendation.Models;

public sealed class ProcessingMethod
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("nameNormalized")]
    public string NameNormalized { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("category")]
    public string Category { get; set; } = string.Empty;

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = [];

    [BsonElement("supportedDimensions")]
    public List<int> SupportedDimensions { get; set; } = [];

    [BsonElement("supportedNoiseTypes")]
    public List<string> SupportedNoiseTypes { get; set; } = [];

    // Catalog parameter values are descriptions, not executable algorithm settings.
    [BsonElement("parameters")]
    public Dictionary<string, string> Parameters { get; set; } = [];

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
