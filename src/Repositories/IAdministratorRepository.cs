using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaApi.Models;

namespace AgendaApi.Repositories
{
    public interface IAdministratorRepository
    {
        Task<Administrator> CreateAsync(Administrator administrator);
        Task<List<Administrator>> GetByProjectIdAsync(string projectId);
        Task<Administrator?> GetByIdAsync(string id);
    }
}
