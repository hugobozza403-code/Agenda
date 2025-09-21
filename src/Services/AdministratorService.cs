
using AGENDA.Models;
using AGENDA.Repositories;

namespace AGENDA.Services
{
    public class AdministratorService
    {
        private readonly IAdministratorRepository _repository;

        public AdministratorService(IAdministratorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Administrator> CreateAsync(Administrator administrator)
        {
            return await _repository.CreateAsync(administrator);
        }

        public async Task<List<Administrator>> GetByProjectIdAsync(long projectId)
        {
            return await _repository.GetByProjectIdAsync(projectId);
        }

        public async Task<Administrator?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Administrator?> UpdateAsync(string id, Administrator item)
        {
            return await _repository.UpdateAsync(id, item);
        }

        public async Task DeleteEventAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }        
    }
}
