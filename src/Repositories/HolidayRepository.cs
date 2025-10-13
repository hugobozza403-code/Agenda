
using AGENDA.Models;
using MongoDB.Driver;
using AGENDA.Settings;

namespace AGENDA.Repositories
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly IMongoCollection<Holiday> _collection;

        public HolidayRepository(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _collection = database.GetCollection<Holiday>("Holidays");
        }

        public async Task<Holiday> CreateAsync(Holiday holiday)
        {
            await _collection.InsertOneAsync(holiday);
            return holiday;
        }

        public async Task<List<Holiday>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Holiday?> GetByIdAsync(string id)
        {
            var filter = Builders<Holiday>.Filter.Eq(h => h.Id, id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<Holiday?> UpdateAsync(string id, Holiday holiday)
        {
            var filter = Builders<Holiday>.Filter.Eq(h => h.Id, id);
            await _collection.ReplaceOneAsync(filter, holiday);
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(string id)
        {
            var filter = Builders<Holiday>.Filter.Eq(h => h.Id, id);
            await _collection.DeleteOneAsync(filter);
        }

        public async Task<bool> IsHolidayAsync(DateOnly date)
        {            
            var filter = Builders<Holiday>.Filter.And(
                Builders<Holiday>.Filter.Eq(h => h.Month, date.Month),
                Builders<Holiday>.Filter.Eq(h => h.Day, date.Day)
            );
            return await _collection.Find(filter).AnyAsync();
        }

        public async Task<List<Holiday>> GetByDateAsync(DateOnly date)
        {
            var filter = Builders<Holiday>.Filter.And(
                Builders<Holiday>.Filter.Eq(h => h.Month, date.Month),
                Builders<Holiday>.Filter.Eq(h => h.Day, date.Day)
            );
            return await _collection.Find(filter).ToListAsync();
        }
    }
}
