namespace AgendaApi.Repositories
{
    using AgendaApi.Models;
    using AgendaApi.Settings;
    using Microsoft.Extensions.Options;
    using MongoDB.Driver;

    /// <summary>
    /// Repository for project configuration operations using MongoDB.
    /// </summary>
    public class ProjectConfigurationRepository : IProjectConfigurationRepository
    {
        private readonly IMongoCollection<ProjectConfiguration> _configurations;

        public ProjectConfigurationRepository(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _configurations = mongoDatabase.GetCollection<ProjectConfiguration>("ProjectConfigurations");
        }

        /// <summary>
        /// Gets all project configurations.
        /// </summary>
        public async Task<List<ProjectConfiguration>> GetAllAsync()
        {
            return await _configurations.Find(_ => true).ToListAsync();
        }

        /// <summary>
        /// Gets a project configuration by its ID.
        /// </summary>
        public async Task<ProjectConfiguration?> GetByIdAsync(string id)
        {
            return await _configurations.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets a project configuration by project ID.
        /// </summary>
        public async Task<ProjectConfiguration?> GetByProjectIdAsync(long projectId)
        {
            return await _configurations.Find(x => x.ProjectId == projectId && x.IsActive).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Creates a new project configuration.
        /// </summary>
        public async Task<ProjectConfiguration> CreateAsync(ProjectConfiguration configuration)
        {
            configuration.CreatedAt = DateTime.UtcNow;
            configuration.UpdatedAt = DateTime.UtcNow;
            await _configurations.InsertOneAsync(configuration);
            return configuration;
        }

        /// <summary>
        /// Updates an existing project configuration.
        /// </summary>
        public async Task<ProjectConfiguration?> UpdateAsync(string id, ProjectConfiguration configuration)
        {
            configuration.UpdatedAt = DateTime.UtcNow;
            await _configurations.ReplaceOneAsync(x => x.Id == id, configuration);
            return configuration;
        }

        /// <summary>
        /// Deletes a project configuration by its ID.
        /// </summary>
        public async Task DeleteAsync(string id)
        {
            await _configurations.DeleteOneAsync(x => x.Id == id);
        }

        /// <summary>
        /// Gets all active project configurations.
        /// </summary>
        public async Task<List<ProjectConfiguration>> GetActiveConfigurationsAsync()
        {
            return await _configurations.Find(x => x.IsActive).ToListAsync();
        }
    }
}