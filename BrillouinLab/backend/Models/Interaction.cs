using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BrillouinRecommendation.Models;

public sealed class Interaction
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("methodId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string MethodId { get; set; } = string.Empty;

    [BsonElement("imageId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public string? ImageId { get; set; }

    [BsonElement("action")]
    [BsonRepresentation(BsonType.String)]
    public InteractionAction Action { get; set; }

    [BsonElement("rating")]
    [BsonIgnoreIfNull]
    public int? Rating { get; set; }

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
