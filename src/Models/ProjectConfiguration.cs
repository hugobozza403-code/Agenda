namespace AgendaApi.Models
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents the configuration settings for a specific project.
    /// </summary>
    public class ProjectConfiguration
    {
        /// <summary>
        /// Gets or sets the unique identifier of the configuration.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the project identifier this configuration applies to.
        /// </summary>
        [BsonElement("project_id")]
        [Required]
        public long ProjectId { get; set; }

        /// <summary>
        /// Gets or sets the project name for easier identification.
        /// </summary>
        [BsonElement("project_name")]
        [Required]
        public string ProjectName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the maximum number of simultaneous events allowed for the same time slot.
        /// Default is 1 (original behavior). Set to 0 for unlimited.
        /// </summary>
        [BsonElement("max_simultaneous_events")]
        [Range(0, int.MaxValue, ErrorMessage = "O número máximo de eventos simultâneos deve ser maior ou igual a 0.")]
        public int MaxSimultaneousEvents { get; set; } = 1;

        /// <summary>
        /// Gets or sets whether this project allows overlapping events.
        /// When true, events can overlap in time. When false, strict time validation applies.
        /// </summary>
        [BsonElement("allow_overlapping_events")]
        public bool AllowOverlappingEvents { get; set; } = false;

        /// <summary>
        /// Gets or sets the minimum duration between events in minutes.
        /// Only applies when AllowOverlappingEvents is false.
        /// </summary>
        [BsonElement("minimum_gap_between_events")]
        [Range(0, int.MaxValue, ErrorMessage = "O intervalo mínimo entre eventos deve ser maior ou igual a 0.")]
        public int MinimumGapBetweenEvents { get; set; } = 0;

        /// <summary>
        /// Gets or sets additional configuration attributes specific to the project type.
        /// </summary>
        [BsonElement("extra_configuration")]
        public Dictionary<string, object>? ExtraConfiguration { get; set; } = new();

        /// <summary>
        /// Gets or sets whether this configuration is active.
        /// </summary>
        [BsonElement("is_active")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the last update date/time.
        /// </summary>
        [BsonElement("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}