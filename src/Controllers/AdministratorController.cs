using AGENDA.Models;
using Microsoft.AspNetCore.Mvc;
using AGENDA.Services;
namespace AGENDA.Controllers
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
        public async Task<IActionResult> Create([FromBody] Administrator administrator)    
        {
            var created = await _service.CreateAsync(administrator);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Lists all administrators for a project.
        /// </summary>
        /// <param name="projectId">Project ID.</param>
        /// <returns>List of project administrators.</returns>
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProjectId(string projectId)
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var admin = await _service.GetByIdAsync(id);
            if (admin == null) return NotFound();
            return Ok(admin);
        }
    }
}
