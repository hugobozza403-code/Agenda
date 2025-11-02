namespace AgendaApi.Repositories
{
    using AgendaApi.Models;

    /// <summary>
    /// Interface for project configuration repository operations.
    /// </summary>
    public interface IProjectConfigurationRepository
    {
        /// <summary>
        /// Gets all project configurations.
        /// </summary>
        Task<List<ProjectConfiguration>> GetAllAsync();

        /// <summary>
        /// Gets a project configuration by its ID.
        /// </summary>
        Task<ProjectConfiguration?> GetByIdAsync(string id);

        /// <summary>
        /// Gets a project configuration by project ID.
        /// </summary>
        Task<ProjectConfiguration?> GetByProjectIdAsync(long projectId);

        /// <summary>
        /// Creates a new project configuration.
        /// </summary>
        Task<ProjectConfiguration> CreateAsync(ProjectConfiguration configuration);

        /// <summary>
        /// Updates an existing project configuration.
        /// </summary>
        Task<ProjectConfiguration?> UpdateAsync(string id, ProjectConfiguration configuration);

        /// <summary>
        /// Deletes a project configuration by its ID.
        /// </summary>
        Task DeleteAsync(string id);

        /// <summary>
        /// Gets all active project configurations.
        /// </summary>
        Task<List<ProjectConfiguration>> GetActiveConfigurationsAsync();
    }
}