namespace AGENDA.Models
{
    using System.ComponentModel.DataAnnotations;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    
    /// <summary>
    /// Represents a holiday with an identifier, date, and name.
    /// </summary>
    public class Holiday
    {
        /// <summary>
        /// Gets or sets the unique identifier for the holiday.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the day of the holiday.
        /// </summary>
        [Required, Range(1, 31)]
        public int Day { get; set; }

        /// <summary>
        /// Gets or sets the month of the holiday.
        /// </summary>
        [Required, Range(1, 12)]
        public int Month { get; set; }

        /// <summary>
        /// Gets or sets the name of the holiday.
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
