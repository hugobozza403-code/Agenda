using System.ComponentModel.DataAnnotations;
using AGENDA.Models;

namespace YourApp.Models.DTOs
{
    /// <summary>
    /// DTO for blocking a date range for a user/project.
    /// </summary>
    public class DateRangeBlockDto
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
        /// Start date of the block.
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// End date of the block.
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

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
                Type = BlockType.DateRange,
                StartDate = StartDate,
                EndDate = EndDate,
                UserId = UserId,
                ProjectId = ProjectId,
                Reason = Reason,
                CreatedAt = CreatedAt
            };
        }
    }
}
