using AgendaApi.DTOs;
using AgendaApi.Models;
using AgendaApi.Services;
using Microsoft.AspNetCore.Mvc;
namespace AgendaApi.Controllers
{
    /// <summary>
    /// Controller responsible for administrator operations.
    /// </summary>
    [ApiController]
    [Route("api/administrator")]
    public class AdministratorController : ControllerBase
    {
        private readonly AdministratorService _service;

        /// <summary>
        /// Initializes a new instance of <see cref="AdministratorController"/>.
        /// </summary>
        /// <param name="service">Administrator service.</param>    
        public AdministratorController(AdministratorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Registers a new administrator for a project.
        /// </summary>
        /// <param name="administrator">Administrator data.</param>
        /// <returns>Created administrator.</returns>        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdministratorUpsertRequest request)
        {
            var validationErrors = request.Validate();
            if (validationErrors.Count > 0)
            {
                return BadRequest(new { message = "Dados inválidos para salvar membro.", errors = validationErrors });
            }

            try
            {
                var administrator = request.ToAdministrator();
                var created = await _service.CreateAsync(administrator);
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
        /// Lists all administrators for a project.
        /// </summary>
        /// <param name="projectId">Project ID.</param>
        /// <returns>List of project administrators.</returns>
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProjectId(long projectId)
        {
            var admins = await _service.GetByProjectIdAsync(projectId);
            if (admins == null || admins.Count == 0) return NotFound();
            return Ok(admins);
        }

        /// <summary>
        /// Gets an administrator by its ID.
        /// </summary>
        /// <param name="id">Administrator ID.</param>
        /// <returns>Administrator found or NotFound.</returns>        
        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> GetById(string id)
        {
            var admin = await _service.GetByIdAsync(id);
            if (admin == null) return NotFound();
            return Ok(admin);
        }

        /// <summary>
        /// Updates an existing administrator.
        /// </summary>
        /// <param name="id">The unique identifier of the administrator to update.</param>
        /// <param name="dto">The administrator data transfer object containing updated details.</param>
        /// <returns>The updated administrator.</returns>
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] AdministratorUpsertRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Id) && id != request.Id)
            {
                return BadRequest(new { message = "ID in the URL does not match ID in the body." });
            }

            var validationErrors = request.Validate();
            if (validationErrors.Count > 0)
            {
                return BadRequest(new { message = "Dados inválidos para salvar membro.", errors = validationErrors });
            }

            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            try
            {
                var administrator = request.ToAdministrator(existing);
                var updatedAdmin = await _service.UpdateAsync(id, administrator);
                if (updatedAdmin == null)
                {
                    return NotFound();
                }
                return Ok(updatedAdmin);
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
    }
}
