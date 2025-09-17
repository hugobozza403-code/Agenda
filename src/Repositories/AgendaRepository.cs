namespace AgendaApi.Repositories
{
    using AgendaApi.Models;
    using AgendaApi.Settings;
    using MongoDB.Driver;

    public class AgendaRepository : IAgendaRepository
    {
        private readonly IMongoCollection<Evento> _collection;

        public AgendaRepository(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var db = client.GetDatabase(settings.DatabaseName);
            _collection = db.GetCollection<Evento>(settings.CollectionName);
        }

        public async Task<List<Evento>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Evento?> GetByIdAsync(string id)
        {
            return await _collection.Find(a => a.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Evento?> CreateAsync(Evento item)
        {
            await _collection.InsertOneAsync(item);
            return item;
        }

        public async Task<Evento?> UpdateAsync(string id, Evento item)
        {
            item.Id = id;
            await _collection.ReplaceOneAsync(a => a.Id == id, item);
            return item;
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(a => a.Id == id);
        }

        public async Task<List<Evento>> GetByUserIdAsync(long userId)
        {
            return await _collection.Find(a => a.UserId == userId).ToListAsync();
        }

        public async Task<List<Evento>> GetByProjectIdAsync(long projectId)
        {
            return await _collection.Find(a => a.ProjectId == projectId).ToListAsync();
        }

        public async Task<List<Evento>> GetByUserIdAndProjectIdAsync(long userId, long projectId)
        {
            return await _collection.Find(a => a.UserId == userId && a.ProjectId == projectId).ToListAsync();
        }

        public async Task<List<Evento>> GetByExtraAttributeAsync(string key, string value)
        {
            var filter = Builders<Evento>.Filter.Eq($"extra_attributes.{key}", value);
            return await _collection.Find(filter).ToListAsync();
        }
    }

}