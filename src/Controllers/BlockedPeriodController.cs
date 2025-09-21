using AGENDA.Models;
using AGENDA.Services;
using Microsoft.AspNetCore.Mvc;
using AGENDA.Models.DTOs;

namespace AGENDA.Controllers
{
    /// <summary>
    /// Controller responsible for managing blocked periods.
    /// </summary>
    [ApiController]
    [Route("api/blocked-periods")]
    public class BlockedPeriodController : ControllerBase
    {
        private readonly BlockedPeriodService _service;

        /// <summary>
        /// Initializes a new instance of <see cref="BlockedPeriodController"/>.
        /// </summary>
        /// <param name="service">Blocked periods service.</param>
        public BlockedPeriodController(BlockedPeriodService service)
        {
            _service = service;
        }

        /// <summary>
        /// Returns a blocked period by its ID.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <returns>Blocked period found or NotFound.</returns>
        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> GetById(string id)
        {
            var blocked = await _service.GetByIdAsync(id);
            if (blocked == null) return NotFound();
            return Ok(blocked);
        }

        /// <summary>
        /// Registers a new blocked days of week range.
        /// </summary>
        /// <param name="dto">Blocked period data.</param>
        /// <returns>Created blocked period.</returns>
        [HttpPost("day-of-week-block")]
        public async Task<IActionResult> Create([FromBody] DayOfWeekBlockDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Registers a new blocked date range.
        /// </summary>
        /// <param name="dto">Blocked period data.</param>
        /// <returns>Created blocked period.</returns>
        [HttpPost("date-block")]
        public async Task<IActionResult> Create([FromBody] DateRangeBlockDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Registers a new blocked time range.
        /// </summary>
        /// <param name="dto">Blocked period data.</param>
        /// <returns>Created blocked period.</returns>
        [HttpPost("time-range-block")]
        public async Task<IActionResult> Create([FromBody] TimeRangeBlockDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }       
        }

        /// <summary>
        /// Updates an existing blocked period.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <param name="dto">Updated blocked period data.</param>
        /// <returns>Updated blocked period or NotFound.</returns>
        [HttpPut("date-range/{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] DateRangeBlockDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Reason = dto.Reason;
            existing.UserId = dto.UserId;
            existing.ProjectId = dto.ProjectId;

            try
            {
                var updated = await _service.UpdateAsync(id, existing);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing blocked period.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <param name="blockedPeriod">Updated blocked period data.</param>
        /// <returns>Updated blocked period or NotFound.</returns>
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] BlockedPeriod blockedPeriod)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.StartDate = blockedPeriod.StartDate;
            existing.EndDate = blockedPeriod.EndDate;
            existing.StartTime = blockedPeriod.StartTime;
            existing.EndTime = blockedPeriod.EndTime;
            existing.BlockedDays = blockedPeriod.BlockedDays;
            existing.Reason = blockedPeriod.Reason;
            existing.UserId = blockedPeriod.UserId;
            existing.ProjectId = blockedPeriod.ProjectId;
            existing.Type = blockedPeriod.Type;

            var updated = await _service.UpdateAsync(id, existing);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        /// <summary>
        /// Updates an existing blocked period.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <param name="dto">Updated blocked period data.</param>
        /// <returns>Updated blocked period or NotFound.</returns>
        [HttpPut("day-of-week/{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] DayOfWeekBlockDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Reason = dto.Reason;
            existing.UserId = dto.UserId;
            existing.ProjectId = dto.ProjectId;
            existing.BlockedDays = dto.BlockedDays;
            
            try
            {
                var updated = await _service.UpdateAsync(id, existing);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing blocked period.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <param name="dto">Updated blocked period data.</param>
        /// <returns>Updated blocked period or NotFound.</returns>
        [HttpPut("time-range/{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] TimeRangeBlockDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Reason = dto.Reason;
            existing.UserId = dto.UserId;
            existing.ProjectId = dto.ProjectId;
            existing.StartTime = dto.StartTime;
            existing.EndTime = dto.EndTime;
            
            try
            {
                var updated = await _service.UpdateAsync(id, existing);
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes a blocked period by its ID.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <returns>NoContent.</returns>
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();            
            
            await _service.DeleteAsync(id);
            return NoContent();
        }
        
        /// <summary>
        /// Retrieves blocked period associated with a specific user.
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>A list of blocked periods for the specified user.</returns>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(long userId)
        {
            var items = await _service.GetByUserIdAsync(userId);
            Console.WriteLine(items);
            Console.WriteLine($"Items count: {items?.Count}");
            if (items == null || items.Count == 0) return NotFound();
            Console.WriteLine("Returning items.");
            return Ok(items);
        }   

    }
}
