namespace AGENDA.Controllers
{
    using AGENDA.Models;
    using AGENDA.Services;
    using Microsoft.AspNetCore.Http.HttpResults;
    using Microsoft.AspNetCore.Mvc;
    using System;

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
            existing.Duration = dto.Duration;

            try
            {
                await _service.UpdateEventAsync(id, existing);
                Console.WriteLine("Event updated successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error updating event: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error updating event: {ex.Message}");
                return Conflict(new { message = ex.Message });
            }

            Console.WriteLine("Returning updated event.");
            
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

        /// <summary>
        /// Retorna os horários disponíveis para um dia específico, considerando eventos e bloqueios.
        /// </summary>
        /// <param name="date">Data no formato YYYY-MM-DD.</param>
        /// <param name="userId">ID do usuário.</param>
        /// <param name="projectId">ID do projeto.</param>
        /// <param name="minIntervalMinutes">Intervalo mínimo entre horários (em minutos). Default: 30.</param>
        /// <param name="limit">Quantidade máxima de horários a retornar (Top N). Default: 3.</param>
        /// <param name="sequential">Se verdadeiro, retorna os primeiros horários em ordem crescente; se falso, retorna horários aleatórios. Default: true.</param>
        /// <param name="workStart">Início da janela de trabalho (HH:mm). Default: 08:00.</param>
        /// <param name="workEnd">Fim da janela de trabalho (HH:mm). Default: 18:00.</param>
        /// <returns>Objeto com a data e lista de horários disponíveis (HH:mm).</returns>
        [HttpGet("available-slots")]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery] string date,
            [FromQuery] long? userId,
            [FromQuery] long projectId,
            [FromQuery] int minIntervalMinutes = 30,
            [FromQuery] int limit = 3,
            [FromQuery] bool sequential = true,
            [FromQuery] string? workStart = null,
            [FromQuery] string? workEnd = null)
        {
            if (!DateOnly.TryParse(date, out var dateOnly))
            {
                return BadRequest(new { message = "Parâmetro 'date' inválido. Use o formato YYYY-MM-DD." });
            }

            // ProjectId deve ser positivo. userId é opcional: nulo/<=0 significa agenda por projeto.
            if (projectId <= 0)
            {
                return BadRequest(new { message = "Parâmetro 'projectId' deve ser positivo." });
            }

            if (minIntervalMinutes <= 0)
            {
                return BadRequest(new { message = "Parâmetro 'minIntervalMinutes' deve ser maior que zero." });
            }

            if (limit <= 0)
            {
                return BadRequest(new { message = "Parâmetro 'limit' deve ser maior que zero." });
            }

            TimeOnly startTime;
            TimeOnly endTime;

            if (!string.IsNullOrWhiteSpace(workStart))
            {
                if (!TimeOnly.TryParse(workStart, out startTime))
                {
                    return BadRequest(new { message = "Parâmetro 'workStart' inválido. Use o formato HH:mm." });
                }
            }
            else
            {
                startTime = new TimeOnly(8, 0);
            }

            if (!string.IsNullOrWhiteSpace(workEnd))
            {
                if (!TimeOnly.TryParse(workEnd, out endTime))
                {
                    return BadRequest(new { message = "Parâmetro 'workEnd' inválido. Use o formato HH:mm." });
                }
            }
            else
            {
                endTime = new TimeOnly(18, 0);
            }

            if (startTime >= endTime)
            {
                return BadRequest(new { message = "'workStart' deve ser menor que 'workEnd'." });
            }
            if (dateOnly < DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest(new { message = "Data já passou da data atual" });
            }
            try
            {
                var slots = await _service.GetAvailableSlotsAsync(dateOnly, userId, projectId, minIntervalMinutes, limit, sequential, startTime, endTime);

                return Ok(new
                {
                    date = dateOnly.ToString("yyyy-MM-dd"),
                    availableSlots = slots.Select(t => t.ToString("HH:mm")).ToList()
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Projeto não encontrado." });
            }
        }
    }
}
