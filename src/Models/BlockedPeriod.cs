using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AGENDA.Models
{
    /// <summary>
    /// Represents a blocked day or time for a user.
    /// </summary>
    public class BlockedPeriod
    {
        /// <summary>
        /// Unique identifier for the block day.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } = string.Empty;

        /// <summary>
        /// User identifier.
        /// </summary>
        [BsonElement("user_id")]        
        public long? UserId { get; set; } = 0;

        /// <summary>
        /// Identifier of the project associated with this.
        /// </summary>
        [BsonElement("project_id")]
        public long? ProjectId { get; set; }

        /// <summary>
        /// Start date of the block.
        /// </summary>
        public DateOnly? StartDate { get; set; }

        /// <summary>
        /// End date of the block.
        /// </summary>
        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// Start time range within the day.
        /// </summary>
        public TimeOnly? StartTime { get; set; }

        /// <summary>
        /// End time range within the day.
        /// </summary>
        public TimeOnly? EndTime { get; set; }

        /// <summary>
        /// Block specific days of the week.
        /// </summary>
        public List<DayOfWeek>? BlockedDays { get; set; } = new();

        /// <summary>
        /// Reason for the block.
        /// </summary>
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Type of block.
        /// </summary>
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [BsonRepresentation(BsonType.String)] 
        public BlockType Type { get; set; }
    }
    
    /// <summary>
    /// Enumeration for block types.
    /// </summary>
    public enum BlockType
    {
        [JsonPropertyName("timerange")]
        TimeRange,
        
        [JsonPropertyName("daterange")]
        DateRange,
        
        [JsonPropertyName("weekdays")]
        WeekDays
    }
}
