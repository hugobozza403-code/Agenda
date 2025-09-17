namespace AgendaApi.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AgendaApi.Models;

    public interface IAgendaRepository
    {
        Task<List<Evento>> GetAllAsync();
        Task<Evento?> GetByIdAsync(string id);
        Task<Evento?> CreateAsync(Evento item);
        Task<Evento?> UpdateAsync(string id, Evento item);
        Task DeleteAsync(string id);
        Task<List<Evento>> GetByProjectIdAsync(long projectId);
        Task<List<Evento>> GetByUserIdAsync(long userId);
        Task<List<Evento>> GetByUserIdAndProjectIdAsync(long userId, long projectId);
        Task<List<Evento>> GetByExtraAttributeAsync(string key, string value);

    }

}
