namespace AGENDA.Repositories
{
    using AGENDA.Models;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IBlockedPeriodRepository
    {
        Task<BlockedPeriod> CreateAsync(BlockedPeriod BlockedPeriod);
        Task<List<BlockedPeriod>> GetByUserIdAsync(long userId);
        Task<BlockedPeriod?> GetByIdAsync(string id);
        Task<BlockedPeriod?> UpdateAsync(string id, BlockedPeriod BlockedPeriod);
        Task DeleteAsync(string id);
        Task<List<BlockedPeriod>> GetByProjectIdAsync(long projectId);
    }
}