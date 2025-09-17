using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaApi.Models;
using MongoDB.Driver;
using AgendaApi.Settings;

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

        public async Task<List<Administrator>> GetByProjectIdAsync(string projectId)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.ProjectId, projectId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<Administrator?> GetByIdAsync(string id)
        {
            var filter = Builders<Administrator>.Filter.Eq(a => a.Id, id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
    }
}
