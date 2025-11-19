namespace AgendaApi.Repositories
{
    using AgendaApi.Models;
    using AgendaApi.Settings;
    using Microsoft.Extensions.Options;
    using MongoDB.Driver;

    public class NotificationRoutingRepository : INotificationRoutingRepository
    {
        private readonly IMongoCollection<NotificationRouting> _collection;

        public NotificationRoutingRepository(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _collection = mongoDatabase.GetCollection<NotificationRouting>("NotificationRouting");
        }

        public async Task<NotificationRouting?> GetByUserAndProjectAsync(long userId, long projectId)
        {
            return await _collection.Find(x => x.UserId == userId && x.ProjectId == projectId && x.IsActive).FirstOrDefaultAsync();
        }

        public async Task<NotificationRouting?> GetByUserAsync(long userId)
        {
            return await _collection.Find(x => x.UserId == userId && x.IsActive).FirstOrDefaultAsync();
        }

        public async Task<NotificationRouting?> GetByProjectAsync(long projectId)
        {
            return await _collection.Find(x => x.ProjectId == projectId && x.IsActive).FirstOrDefaultAsync();
        }

        public async Task<NotificationRouting> CreateAsync(NotificationRouting routing)
        {
            await _collection.InsertOneAsync(routing);
            return routing;
        }

        public async Task<NotificationRouting?> UpdateAsync(string id, NotificationRouting routing)
        {
            await _collection.ReplaceOneAsync(x => x.Id == id, routing);
            return routing;
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.Id == id);
        }
    }
}