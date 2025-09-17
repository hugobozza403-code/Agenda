using System.Collections.Generic;
using System.Threading.Tasks;
using AGENDA.Models;

namespace AGENDA.Repositories
{
    public interface IAdministratorRepository
    {
        Task<Administrator> CreateAsync(Administrator administrator);
        Task<List<Administrator>> GetByProjectIdAsync(string projectId);
        Task<Administrator?> GetByIdAsync(string id);
    }
}
