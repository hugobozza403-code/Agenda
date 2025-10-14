using AgendaApi.Models;
using AgendaApi.Settings;
using MongoDB.Driver;

namespace AgendaApi.Repositories
{
    public class BlockedPeriodRepository : IBlockedPeriodRepository
    {
        private readonly IMongoCollection<BlockedPeriod> _collection;

        public BlockedPeriodRepository(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _collection = database.GetCollection<BlockedPeriod>("BlockedPeriod");
        }

        public async Task<BlockedPeriod> CreateAsync(BlockedPeriod blockedDay)
        {
            await _collection.InsertOneAsync(blockedDay);
            return blockedDay;
        }

        public async Task<List<BlockedPeriod>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<BlockedPeriod?> GetByIdAsync(string id)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.Id, id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<BlockedPeriod?> UpdateAsync(string id, BlockedPeriod blockedDay)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.Id, id);
            await _collection.ReplaceOneAsync(filter, blockedDay);
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(string id)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.Id, id);
            await _collection.DeleteOneAsync(filter);
        }

        public async Task<List<BlockedPeriod>> GetByUserIdAsync(long userId)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.UserId, userId);
            return await _collection.Find(filter).ToListAsync();
        }

        // New method: get blocked periods by projectId
        public async Task<List<BlockedPeriod>> GetByProjectIdAsync(long projectId)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.ProjectId, projectId);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}
