namespace AgendaApi.Services
{
    using AgendaApi.Models;
    using AgendaApi.Repositories;

    /// <summary>
    /// Service for managing project configurations.
    /// </summary>
    public class ProjectConfigurationService
    {
        private readonly IProjectConfigurationRepository _configurationRepository;

        public ProjectConfigurationService(IProjectConfigurationRepository configurationRepository)
        {
            _configurationRepository = configurationRepository;
        }

        /// <summary>
        /// Gets all project configurations.
        /// </summary>
        public async Task<List<ProjectConfiguration>> GetAllConfigurationsAsync()
        {
            return await _configurationRepository.GetAllAsync();
        }

        /// <summary>
        /// Gets a project configuration by its ID.
        /// </summary>
        public async Task<ProjectConfiguration?> GetConfigurationByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID da configuração não pode ser nulo ou vazio.", nameof(id));
            }
            return await _configurationRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Gets a project configuration by project ID.
        /// </summary>
        public async Task<ProjectConfiguration?> GetConfigurationByProjectIdAsync(long projectId)
        {
            return await _configurationRepository.GetByProjectIdAsync(projectId);
        }

        /// <summary>
        /// Gets the configuration for a project, or returns default configuration if none exists.
        /// </summary>
        public async Task<ProjectConfiguration> GetOrCreateDefaultConfigurationAsync(long projectId, string projectName = "")
        {
            var configuration = await _configurationRepository.GetByProjectIdAsync(projectId);
            
            if (configuration == null)
            {
                // Create default configuration for the project
                configuration = new ProjectConfiguration
                {
                    ProjectId = projectId,
                    ProjectName = string.IsNullOrEmpty(projectName) ? $"Projeto {projectId}" : projectName,
                    MaxSimultaneousEvents = 1, // Default behavior - only one event per time slot
                    AllowOverlappingEvents = false,
                    MinimumGapBetweenEvents = 0,
                    IsActive = true
                };
                
                configuration = await _configurationRepository.CreateAsync(configuration);
            }
            
            return configuration;
        }

        /// <summary>
        /// Creates a new project configuration.
        /// </summary>
        public async Task<ProjectConfiguration> CreateConfigurationAsync(ProjectConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration), "A configuração não pode ser nula.");
            }

            // Check if configuration already exists for this project
            var existingConfig = await _configurationRepository.GetByProjectIdAsync(configuration.ProjectId);
            if (existingConfig != null)
            {
                throw new InvalidOperationException($"Já existe uma configuração ativa para o projeto {configuration.ProjectId}.");
            }

            return await _configurationRepository.CreateAsync(configuration);
        }

        /// <summary>
        /// Updates an existing project configuration.
        /// </summary>
        public async Task<ProjectConfiguration?> UpdateConfigurationAsync(string id, ProjectConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration), "A configuração não pode ser nula.");
            }

            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID da configuração não pode ser nulo ou vazio.", nameof(id));
            }

            return await _configurationRepository.UpdateAsync(id, configuration);
        }

        /// <summary>
        /// Deletes a project configuration by its ID.
        /// </summary>
        public async Task DeleteConfigurationAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID da configuração não pode ser nulo ou vazio.", nameof(id));
            }
            await _configurationRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Gets all active project configurations.
        /// </summary>
        public async Task<List<ProjectConfiguration>> GetActiveConfigurationsAsync()
        {
            return await _configurationRepository.GetActiveConfigurationsAsync();
        }

        /// <summary>
        /// Checks if a project allows multiple simultaneous events.
        /// </summary>
        public async Task<bool> AllowsMultipleSimultaneousEventsAsync(long projectId)
        {
            var configuration = await GetConfigurationByProjectIdAsync(projectId);
            return configuration?.MaxSimultaneousEvents != 1;
        }

        /// <summary>
        /// Gets the maximum number of simultaneous events allowed for a project.
        /// </summary>
        public async Task<int> GetMaxSimultaneousEventsAsync(long projectId)
        {
            var configuration = await GetConfigurationByProjectIdAsync(projectId);
            return configuration?.MaxSimultaneousEvents ?? 1; // Default to 1 if no configuration
        }
    }
}