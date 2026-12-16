using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BrillouinRecommendation.Models;

public sealed class MicroscopyImage
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("fileName")]
    public string FileName { get; set; } = string.Empty;

    [BsonElement("dimensions")]
    public int Dimensions { get; set; } = 2;

    // Pixel counts along each axis, for example [512, 512] for a 2D image.
    [BsonElement("resolution")]
    public List<int> Resolution { get; set; } = [];

    [BsonElement("noiseDescription")]
    public string NoiseDescription { get; set; } = string.Empty;

    [BsonElement("fileReference")]
    public string FileReference { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
