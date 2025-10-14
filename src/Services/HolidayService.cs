using AgendaApi.Models;
using AgendaApi.Repositories;

namespace AgendaApi.Services
{
    public class HolidayService
    {
        private readonly IHolidayRepository _repository;

        public HolidayService(IHolidayRepository repository)
        {
            _repository = repository;
        }

        public async Task<Holiday> CreateAsync(Holiday holiday)
        {
            return await _repository.CreateAsync(holiday);
        }

        public async Task<List<Holiday>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Holiday?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Holiday?> UpdateAsync(string id, Holiday holiday)
        {
            return await _repository.UpdateAsync(id, holiday);
        }

        public async Task DeleteAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<bool> IsHolidayAsync(DateOnly date)
        {
            return await _repository.IsHolidayAsync(date);
        }

        public async Task<List<Holiday>> GetByDateAsync(DateOnly date)
        {
            return await _repository.GetByDateAsync(date);
        }
    }
}
