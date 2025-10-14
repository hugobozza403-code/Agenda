using AgendaApi.Models;
using AgendaApi.Settings;
using MongoDB.Driver;

namespace AgendaApi.Repositories
{
    public class AdministratorRepository : IAdministratorRepository
    {
        private readonly IMongoCollection<Administrator> _collection;

        public AdministratorRepository(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _collection = database.GetCollection<Administrator>("Administrators");
        }

        public async Task<Administrator> CreateAsync(Administrator administrator)
        {
            await _collection.InsertOneAsync(administrator);
            return administrator;
        }

        public async Task<List<Administrator>> GetByProjectIdAsync(long projectId)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.ProjectId, projectId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<Administrator?> GetByIdAsync(string id)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.Id, id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<Administrator?> UpdateAsync(string id, Administrator administrator)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.Id, id);
            await _collection.ReplaceOneAsync(filter, administrator);
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(string id)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.Id, id);
            await _collection.DeleteOneAsync(filter);
        }
    }
}
