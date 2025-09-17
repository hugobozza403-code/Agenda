using System.ComponentModel.DataAnnotations;
using AGENDA.Models;

namespace YourApp.Models.DTOs
{
    public class TimeRangeBlockDto
    {
        /// <summary>
        /// Unique identifier for the block day.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// User identifier.
        /// </summary>        
        public long UserId { get; set; } = 0;

        /// <summary>
        /// Identifier of the project associated with this.
        /// </summary>
        public long ProjectId { get; set; }

        /// <summary>
        /// Start time range within the day.
        /// </summary>
        [Required] 
        public TimeOnly StartTime { get; set; }

        /// <summary>
        /// End time range within the day.
        /// </summary>
        [Required] 
        public TimeOnly EndTime { get; set; }

        /// <summary>
        /// Reason for the block.
        /// </summary>
        [Required]
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date/time.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public BlockedPeriod ToBlockedPeriod()
        {
            return new BlockedPeriod
            {
                Type = BlockType.TimeRange,
                StartTime = StartTime,
                EndTime = EndTime,
                UserId = UserId,
                ProjectId = ProjectId,
                Reason = Reason,
                CreatedAt = CreatedAt
            };
        }
    }
}
