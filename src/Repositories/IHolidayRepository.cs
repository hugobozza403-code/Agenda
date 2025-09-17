using System.Collections.Generic;
using System.Threading.Tasks;
using AGENDA.Models;

namespace AGENDA.Repositories
{
    public interface IHolidayRepository
    {
        Task<Holiday> CreateAsync(Holiday holiday);
        Task<List<Holiday>> GetAllAsync();
        Task<Holiday?> GetByIdAsync(string id);
        Task<Holiday?> UpdateAsync(string id, Holiday holiday);
        Task DeleteAsync(string id);
        Task<bool> IsHolidayAsync(DateOnly date);
        Task<List<Holiday>> GetByDateAsync(DateOnly startDate);
    }
}
