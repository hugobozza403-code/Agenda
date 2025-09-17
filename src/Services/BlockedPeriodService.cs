using System.Collections.Generic;
using System.Threading.Tasks;
using AGENDA.Models;
using AGENDA.Repositories;
using YourApp.Models.DTOs;

namespace AGENDA.Services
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
                throw new ArgumentException("StartTime deve ser menor que EndTime");
            }

            var model = new BlockedPeriod
            {
                UserId = dto.UserId,
                ProjectId = dto.ProjectId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,                
            };
            return _repository.CreateAsync(model);
            
        }
        public Task<BlockedPeriod> CreateAsync(DateRangeBlockDto dto)
        {
            if (dto.StartDate >= dto.EndDate)
            {
                throw new ArgumentException("StartDate deve ser menor que EndDate");
            }

            var model = new BlockedPeriod
            {
                UserId = dto.UserId,
                ProjectId = dto.ProjectId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,                
            };
            return _repository.CreateAsync(model);
        }
        public Task<BlockedPeriod> CreateAsync(DayOfWeekBlockDto dto)
        {
            var model = new BlockedPeriod
            {
                UserId = dto.UserId,
                ProjectId = dto.ProjectId,
                BlockedDays = dto.BlockedDays
            };
            return _repository.CreateAsync(model);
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
    }
}
