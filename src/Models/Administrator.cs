namespace AGENDA.Models
{
    using System.ComponentModel.DataAnnotations;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    /// <summary>
    /// Represents an administrator in the agenda system.
    /// </summary>    
    public class Administrator
    {
        /// <summary>
        /// Gets or sets the unique identifier of the administrator.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique identifier of the user associated with the administrator.
        /// </summary>
        [BsonElement("user_id")]
        [Required]
        public long UserId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the project associated with the administrator.
        /// </summary>
        [BsonElement("project_id")]
        [Required]
        public long ProjectId { get; set; }

        /// <summary>
        /// Gets or sets the first name of the administrator.
        /// </summary>
        [Required, MinLength(2)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of the administrator.
        /// </summary>
        [Required, MinLength(2)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the administrator.
        /// </summary>
        [Required]
        [EmailAddress]  
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the phone number of the administrator.
        /// </summary>
        [Required]
        [Phone]
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
