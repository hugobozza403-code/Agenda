using AgendaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgendaApi.Controllers
{    
    /// <summary>
    /// Controller responsável por operações de administradores de projetos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AdministratorController : ControllerBase
    {
        private readonly Services.AdministratorService _service;

        public AdministratorController(Services.AdministratorService service)
    /// <summary>
    /// Inicializa uma nova instância do <see cref="AdministratorController"/>.
    /// </summary>
    /// <param name="service">Serviço de administradores.</param>
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Models.Administrator administrator)
    /// <summary>
    /// Cadastra um novo administrador para um projeto.
    /// </summary>
    /// <param name="administrator">Dados do administrador.</param>
    /// <returns>Administrador criado.</returns>
        {
            var created = await _service.CreateAsync(administrator);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProjectId(string projectId)
    /// <summary>
    /// Lista todos os administradores de um projeto.
    /// </summary>
    /// <param name="projectId">ID do projeto.</param>
    /// <returns>Lista de administradores do projeto.</returns>
        {
            var admins = await _service.GetByProjectIdAsync(projectId);
            if (admins == null || admins.Count == 0) return NotFound();
            return Ok(admins);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
    /// <summary>
    /// Busca um administrador pelo seu ID.
    /// </summary>
    /// <param name="id">ID do administrador.</param>
    /// <returns>Administrador encontrado ou NotFound.</returns>
        {
            var admin = await _service.GetByIdAsync(id);
            if (admin == null) return NotFound();
            return Ok(admin);
        }

    }
}
