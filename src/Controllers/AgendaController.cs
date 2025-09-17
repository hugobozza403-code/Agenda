namespace AgendaApi.Controllers
{
    using System.Diagnostics.CodeAnalysis;
    using AgendaApi.Models;
    using AgendaApi.Service;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller responsible for managing agenda-related operations.
    /// </summary>
    [ApiController]
    [Route("api/agenda")]
    public class AgendaController : ControllerBase
    {
        private readonly AgendaService _service;

        public AgendaController(AgendaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retrieves all events.
        /// </summary>
        /// <returns>A list of all events.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllEventsAsync();
            return Ok(items);
        }

        /// <summary>
        /// Retrieves an event by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the event.</param>
        /// <returns>The event with the specified identifier.</returns>
        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> GetById(string id)
        {
            var item = await _service.GetEventByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        /// <summary>
        /// Retrieves events associated with a specific project.
        /// </summary>
        /// <param name="projectId">The identifier of the project.</param>
        /// <returns>A list of events for the specified project.</returns>
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProjectId(long projectId)
        {
            var items = await _service.GetEventsByProjectIdAsync(projectId);
            if (items == null || items.Count == 0) return NotFound();
            return Ok(items);
        }

        /// <summary>
        /// Retrieves events associated with a specific user.
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>A list of events for the specified user.</returns>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(long userId)
        {
            var items = await _service.GetEventsByUserIdAsync(userId);
            if (items == null || items.Count == 0) return NotFound();
            return Ok(items);
        }

        /// <summary>
        /// Retrieves events by a specific extra attribute key and value.
        /// </summary>
        /// <param name="key">The key of the extra attribute.</param>
        /// <param name="value">The value of the extra attribute.</param>
        /// <returns>A list of events matching the specified extra attribute.</returns>
        [HttpGet("extra-attribute/{key}/{value}")]
        public async Task<IActionResult> GetByExtraAttribute(string key, string value)
        {
            try
            {
                var items = await _service.GetEventsByExtraAttributeAsync(key, value);
                if (items == null || items.Count == 0) 
                {
                    return NotFound(new { message = $"Nenhum evento encontrado com {key}={value}" });
                }
                return Ok(items);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }        

        /// <summary>
        /// Creates a new event.
        /// </summary>
        /// <param name="dto">The event data transfer object containing event details.</param>
        /// <returns>The created event.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Evento dto)
        {
            try
            {
                await _service.CreateEventAsync(dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// Updates an existing event.
        /// </summary>
        /// <param name="id">The unique identifier of the event to update.</param>
        /// <param name="dto">The event data transfer object containing updated details.</param>
        /// <returns>The updated event.</returns>
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] Evento dto)
        {
            var existing = await _service.GetEventByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.StartDate = dto.StartDate;
            existing.Status = dto.Status;
            existing.ProjectId = dto.ProjectId;
            existing.UserId = dto.UserId;
            existing.ExtraAttributes = dto.ExtraAttributes;

            try
            {
                await _service.UpdateEventAsync(id, existing);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }            
            
            return Ok(dto);
        }

        /// <summary>
        /// Deletes an event by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the event to delete.</param>
        /// <returns>No content if the deletion is successful.</returns>
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetEventByIdAsync(id);
            if (existing == null) return NotFound();
            await _service.DeleteEventAsync(id);
            return NoContent();
        }
    }
}
