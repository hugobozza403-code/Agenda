using AgendaApi.Models;

namespace AgendaApi.Repositories
{
    public interface IAdministratorRepository
    {
        Task<Administrator> CreateAsync(Administrator administrator);
        Task<List<Administrator>> GetByProjectIdAsync(long projectId);
        Task<Administrator?> GetByIdAsync(string id);
        Task<Administrator?> UpdateAsync(string id, Administrator administrator);
        Task DeleteAsync(string id);
    }
}
