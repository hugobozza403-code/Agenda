namespace AgendaApi.Models
{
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
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique identifier of the user associated with the administrator.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique identifier of the project associated with the administrator.
        /// </summary>
        public string ProjectId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name of the administrator.
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of the administrator.
        /// </summary>
        public string Sobrenome { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the administrator.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the phone number of the administrator.
        /// </summary>
        public string Telefone { get; set; } = string.Empty;

    }
}
