namespace AGENDA.Repositories
{
    using AGENDA.Models;
    using AGENDA.Settings;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IBlockedPeriodRepository
    {
        Task<BlockedPeriod> CreateAsync(BlockedPeriod BlockedPeriod);
        Task<List<BlockedPeriod>> GetByUserIdAsync(long userId);
        Task<BlockedPeriod?> GetByIdAsync(string id);
        Task<BlockedPeriod?> UpdateAsync(string id, BlockedPeriod BlockedPeriod);
        Task DeleteAsync(string id);
        Task<bool> IsBlockedDayAsync(Evento newEvent);
    }
}