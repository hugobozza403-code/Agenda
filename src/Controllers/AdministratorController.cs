using AGENDA.Models;
using Microsoft.AspNetCore.Mvc;

namespace AGENDA.Controllers
{    
    /// <summary>
    /// Controller responsável por operações de administradores de projetos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AdministratorController : ControllerBase
    {
        private readonly Services.AdministratorService _service;

        /// <summary>
        /// Inicializa uma nova instância do <see cref="AdministratorController"/>.
        /// </summary>
        /// <param name="service">Serviço de administradores.</param>    
        public AdministratorController(Services.AdministratorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Cadastra um novo administrador para um projeto.
        /// </summary>
        /// <param name="administrator">Dados do administrador.</param>
        /// <returns>Administrador criado.</returns>        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Models.Administrator administrator)    
        {
            var created = await _service.CreateAsync(administrator);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Lista todos os administradores de um projeto.
        /// </summary>
        /// <param name="projectId">ID do projeto.</param>
        /// <returns>Lista de administradores do projeto.</returns>
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProjectId(string projectId)
        {
            var admins = await _service.GetByProjectIdAsync(projectId);
            if (admins == null || admins.Count == 0) return NotFound();
            return Ok(admins);
        }

        /// <summary>
        /// Busca um administrador pelo seu ID.
        /// </summary>
        /// <param name="id">ID do administrador.</param>
        /// <returns>Administrador encontrado ou NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var admin = await _service.GetByIdAsync(id);
            if (admin == null) return NotFound();
            return Ok(admin);
        }
    }
}
