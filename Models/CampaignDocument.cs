using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Crowdfunding_Platform2.Models;

public class CampaignDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("target_amount")]
    public decimal TargetAmount { get; set; }

    [BsonElement("current_amount")]
    public decimal CurrentAmount { get; set; }

    [BsonElement("deadline")]
    public DateTime Deadline { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = "PendingVerification";

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}