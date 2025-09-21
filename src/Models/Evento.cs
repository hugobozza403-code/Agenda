namespace AGENDA.Models
{
    using System.ComponentModel.DataAnnotations;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    /// <summary>
    /// Represents an event in the agenda system.
    /// </summary>
    public class Evento
    {
        /// <summary>
        /// Gets or sets the unique identifier of the event.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the event.
        /// </summary>
        [BsonElement("event_title")]
        [Required]
        public string Title { get; set; } = null!;

        /// <summary>
        /// Gets or sets the description of the event.
        /// </summary>
        [BsonElement("event_description")]        
        public string Description { get; set; } = null!;

        /// <summary>
        /// Gets or sets the start date/time of the event.
        /// </summary>
        [BsonElement("event_start_date")]
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets the end date/time of the event (calculated) with StartDate and Duration.
        /// </summary>
        [BsonIgnore]
        public DateTime EndDate => StartDate.AddMinutes(Duration);

        /// <summary>
        /// Gets or sets the duration of the event in minutes.
        /// </summary>
        [BsonElement("event_duration")]
        [Required]
        public long Duration { get; set; }

        /// <summary>
        /// Gets or sets the status of the event.
        /// </summary>
        [BsonElement("event_status")]
        [Required, MinLength(1)]
        public string Status { get; set; } = null!;

        /// <summary>
        /// Gets or sets the identifier of the project associated with the event.
        /// </summary>
        [BsonElement("project_id")]
        [Required]
        public long ProjectId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user associated with the event.
        /// </summary>
        [BsonElement("user_id")]
        [Required]
        public long UserId { get; set; }

        /// <summary>
        /// Gets or sets additional attributes for the event.
        /// </summary>
        [BsonElement("extra_attributes")]
        public Dictionary<string, string>? ExtraAttributes { get; set; } = new();

        /// <summary>
        /// Gets or sets the color of the event.
        /// </summary>
        [BsonElement("event_color")]
        public string? Color { get; set; }

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}