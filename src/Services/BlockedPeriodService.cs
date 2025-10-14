using AgendaApi.Models;
using AgendaApi.Models.DTOs;
using AgendaApi.Repositories;

namespace AgendaApi.Services
{
    public class BlockedPeriodService
    {

        private readonly IBlockedPeriodRepository _repository;

        public BlockedPeriodService(IBlockedPeriodRepository repository)
        {
            _repository = repository;
        }

        public Task<BlockedPeriod> CreateAsync(TimeRangeBlockDto dto)
        {
            if (dto.StartTime >= dto.EndTime)
            {
                Console.WriteLine("StartTime: " + dto.StartTime + " - EndTime: " + dto.EndTime);
                throw new ArgumentException("StartTime deve ser menor que EndTime");
            }

            return _repository.CreateAsync(dto.ToBlockedPeriod());

        }
        public Task<BlockedPeriod> CreateAsync(DateRangeBlockDto dto)
        {
            if (dto.StartDate >= dto.EndDate)
            {
                throw new ArgumentException("StartDate deve ser menor que EndDate");
            }

            return _repository.CreateAsync(dto.ToBlockedPeriod());
        }
        public Task<BlockedPeriod> CreateAsync(DayOfWeekBlockDto dto)
        {
            return _repository.CreateAsync(dto.ToBlockedPeriod());
        }

        public async Task<BlockedPeriod?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<BlockedPeriod?> UpdateAsync(string id, BlockedPeriod blockedDay)
        {

            return await _repository.UpdateAsync(id, blockedDay);
        }

        public async Task DeleteAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<BlockedPeriod>> GetByUserIdAsync(long userId)
        {
            return await _repository.GetByUserIdAsync(userId);
        }

        // Novo método: busca períodos bloqueados pelo ProjectId
        public async Task<List<BlockedPeriod>> GetByProjectIdAsync(long projectId)
        {
            return await _repository.GetByProjectIdAsync(projectId);
        }
    }
}
