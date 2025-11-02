namespace AgendaApi.Controllers
{
    using AgendaApi.Models;
    using AgendaApi.Services;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controller for managing project configurations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectConfigurationController : ControllerBase
    {
        private readonly ProjectConfigurationService _configurationService;

        public ProjectConfigurationController(ProjectConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        /// <summary>
        /// Gets all project configurations.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ProjectConfiguration>>> GetAllConfigurations()
        {
            try
            {
                var configurations = await _configurationService.GetAllConfigurationsAsync();
                return Ok(configurations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a project configuration by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectConfiguration>> GetConfigurationById(string id)
        {
            try
            {
                var configuration = await _configurationService.GetConfigurationByIdAsync(id);
                if (configuration == null)
                {
                    return NotFound($"Configuração com ID {id} não encontrada.");
                }
                return Ok(configuration);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a project configuration by project ID.
        /// </summary>
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<ProjectConfiguration>> GetConfigurationByProjectId(long projectId)
        {
            try
            {
                var configuration = await _configurationService.GetOrCreateDefaultConfigurationAsync(projectId);
                return Ok(configuration);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new project configuration.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProjectConfiguration>> CreateConfiguration([FromBody] ProjectConfiguration configuration)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdConfiguration = await _configurationService.CreateConfigurationAsync(configuration);
                return CreatedAtAction(nameof(GetConfigurationById), new { id = createdConfiguration.Id }, createdConfiguration);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing project configuration.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectConfiguration>> UpdateConfiguration(string id, [FromBody] ProjectConfiguration configuration)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedConfiguration = await _configurationService.UpdateConfigurationAsync(id, configuration);
                if (updatedConfiguration == null)
                {
                    return NotFound($"Configuração com ID {id} não encontrada.");
                }
                return Ok(updatedConfiguration);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a project configuration by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteConfiguration(string id)
        {
            try
            {
                await _configurationService.DeleteConfigurationAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets all active project configurations.
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<List<ProjectConfiguration>>> GetActiveConfigurations()
        {
            try
            {
                var configurations = await _configurationService.GetActiveConfigurationsAsync();
                return Ok(configurations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a restaurant configuration template.
        /// </summary>
        [HttpPost("restaurant-template")]
        public async Task<ActionResult<ProjectConfiguration>> CreateRestaurantTemplate([FromBody] CreateRestaurantTemplateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var configuration = new ProjectConfiguration
                {
                    ProjectId = request.ProjectId,
                    ProjectName = request.ProjectName ?? $"Restaurante {request.ProjectId}",
                    MaxSimultaneousEvents = request.MaxReservations,
                    AllowOverlappingEvents = true, // Restaurantes geralmente permitem sobreposição
                    MinimumGapBetweenEvents = 0,
                    IsActive = true,
                    ExtraConfiguration = new Dictionary<string, object>
                    {
                        { "type", "restaurant" },
                        { "table_capacity", request.TableCapacity ?? 4 },
                        { "reservation_duration", request.ReservationDuration ?? 120 }
                    }
                };

                var createdConfiguration = await _configurationService.CreateConfigurationAsync(configuration);
                return CreatedAtAction(nameof(GetConfigurationById), new { id = createdConfiguration.Id }, createdConfiguration);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Request model for creating a restaurant configuration template.
    /// </summary>
    public class CreateRestaurantTemplateRequest
    {
        public long ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int MaxReservations { get; set; } = 10;
        public int? TableCapacity { get; set; }
        public int? ReservationDuration { get; set; }
    }
}