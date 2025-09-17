using System.ComponentModel.DataAnnotations;
using AGENDA.Models;
using AGENDA.Services;
using Microsoft.AspNetCore.Mvc;
using YourApp.Models.DTOs;

namespace AGENDA.Controllers
{
    /// <summary>
    /// Controller responsible for managing blocked periods.
    /// </summary>
    [ApiController]
    [Route("api/blockedperiods")]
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
        [HttpGet("{id}")]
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
        [HttpPost("weekdayblock")]        
        public async Task<IActionResult> Create([FromBody] DayOfWeekBlockDto dto)
        {         
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Registers a new blocked date range.
        /// </summary>
        /// <param name="dto">Blocked period data.</param>
        /// <returns>Created blocked period.</returns>
        [HttpPost("date-block")]
        public async Task<IActionResult> Create([FromBody] DateRangeBlockDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Registers a new blocked time rnage.
        /// </summary>
        /// <param name="dto">Blocked period data.</param>
        /// <returns>Created blocked period.</returns>
        [HttpPost("time-range-block")]
        public async Task<IActionResult> Create([FromBody] TimeRangeBlockDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing blocked period.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <param name="blockedPeriod">Updated blocked period data.</param>
        /// <returns>Updated blocked period or NotFound.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] BlockedPeriod blockedPeriod)
        {
            var updated = await _service.UpdateAsync(id, blockedPeriod);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a blocked period by its ID.
        /// </summary>
        /// <param name="id">Blocked period ID.</param>
        /// <returns>NoContent.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
