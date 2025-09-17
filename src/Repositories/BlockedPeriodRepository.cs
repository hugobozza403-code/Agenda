using AGENDA.Models;
using MongoDB.Driver;
using AGENDA.Settings;

namespace AGENDA.Repositories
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

        public async Task<bool> IsBlockedDayAsync(Evento newEvent)
        {
            var count = 0;
            var lst = await GetByUserIdAsync(newEvent.UserId);
            if (lst == null || lst.Count == 0)
            {
                return false;
            }

            // Verifica bloqueios por data
            count = lst.Where(x => x.Type == BlockType.DateRange).
                Count(x => x.StartDate <= newEvent.StartDate
                    && x.EndDate >= newEvent.EndDate);

            if (count > 0)
            {
                return true;
            }

            // Verifica bloqueios por dia da semana
            count = lst.Where(x => x.Type == BlockType.WeekDays).
                Count(x => x.BlockedDays != null
                    && x.BlockedDays.Contains(newEvent.StartDate.DayOfWeek));

            if (count > 0)
            {
                return true;
            }

            // Verifica bloqueios por horário
            count = lst.Where(x => x.Type == BlockType.TimeRange).
                Count(x => x.StartTime <= TimeOnly.FromDateTime(newEvent.StartDate)
                    && x.EndTime >= TimeOnly.FromDateTime(newEvent.StartDate));

            if (count > 0)
            {
                return true;
            }

            return false;
        }

        public async Task<List<BlockedPeriod>> GetByUserIdAsync(long userId)
        {
            var filter = Builders<BlockedPeriod>.Filter.Eq(h => h.UserId, userId);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}
