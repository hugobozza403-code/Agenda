namespace AgendaApi.Models
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    public class NotificationRouting
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        [BsonElement("project_id")]
        public long ProjectId { get; set; }

        [BsonElement("user_id")]
        public long? UserId { get; set; }

        [BsonElement("numbers")]
        public List<string> Numbers { get; set; } = new();

        [BsonElement("is_active")]
        public bool IsActive { get; set; } = true;
    }
}