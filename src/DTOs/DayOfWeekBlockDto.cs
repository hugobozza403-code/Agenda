using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AGENDA.Models;

namespace AGENDA.Models.DTOs
{
    /// <summary>
    /// DTO for blocking specific days of week for a user/project.
    /// </summary>
    public class DayOfWeekBlockDto
    {
        /// <summary>
        /// Unique identifier for the block.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// User identifier.
        /// </summary>
        public long UserId { get; set; } = 0;

        /// <summary>
        /// Project identifier.
        /// </summary>
        public long ProjectId { get; set; }

        /// <summary>
        /// List of blocked weekdays (e.g., Monday, Tuesday).
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Pelo menos um dia da semana deve ser selecionado")]        
        public List<DayOfWeek> BlockedDays { get; set; } = new();

        /// <summary>
        /// Reason for the block.
        /// </summary>
        [Required]
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Creation date/time.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public BlockedPeriod ToBlockedPeriod()
        {
            return new BlockedPeriod
            {
                Type = BlockType.WeekDays,
                BlockedDays = BlockedDays,
                UserId = UserId,
                ProjectId = ProjectId,
                Reason = Reason,
                CreatedAt = CreatedAt
            };
        }
    }
}
