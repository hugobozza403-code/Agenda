using AgendaApi.Models;
using AgendaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgendaApi.Controllers
{
    /// <summary>
    /// Controller responsible for managing holidays.
    /// </summary>
    [ApiController]
    [Route("api/holiday")]
    public class HolidayController : ControllerBase
    {
        private readonly HolidayService _service;

        /// <summary>
        /// Initializes a new instance of <see cref="HolidayController"/>.
        /// </summary>
        /// <param name="service">Holiday service.</param>
        public HolidayController(HolidayService service)
        {
            _service = service;
        }

        /// <summary>
        /// Returns all registered holidays.
        /// </summary>
        /// <returns>List of holidays.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var holidays = await _service.GetAllAsync();
            return Ok(holidays);
        }

        /// <summary>
        /// Returns a holiday by its ID.
        /// </summary>
        /// <param name="id">Holiday ID.</param>
        /// <returns>Holiday found or NotFound.</returns>
        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> GetById(string id)
        {
            var holiday = await _service.GetByIdAsync(id);
            if (holiday == null) return NotFound();
            return Ok(holiday);
        }

        /// <summary>
        /// Registers a new holiday.
        /// </summary>
        /// <param name="holiday">Holiday data.</param>
        /// <returns>Created holiday.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Holiday holiday)
        {
            try
            {
                var created = await _service.CreateAsync(holiday);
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
        /// Updates an existing holiday.
        /// </summary>
        /// <param name="id">Holiday ID.</param>
        /// <param name="holiday">Updated holiday data.</param>
        /// <returns>Updated holiday or NotFound.</returns>
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] Holiday holiday)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Name = holiday.Name;
            existing.Day = holiday.Day;
            existing.Month = holiday.Month;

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
        /// Deletes a holiday by its ID.
        /// </summary>
        /// <param name="id">Holiday ID.</param>
        /// <returns>NoContent.</returns>
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
