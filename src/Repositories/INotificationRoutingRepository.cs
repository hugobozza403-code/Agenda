namespace AgendaApi.Repositories
{
    using AgendaApi.Models;

    public interface INotificationRoutingRepository
    {
        Task<NotificationRouting?> GetByUserAndProjectAsync(long userId, long projectId);
        Task<NotificationRouting?> GetByUserAsync(long userId);
        Task<NotificationRouting?> GetByProjectAsync(long projectId);
        Task<NotificationRouting> CreateAsync(NotificationRouting routing);
        Task<NotificationRouting?> UpdateAsync(string id, NotificationRouting routing);
        Task DeleteAsync(string id);
    }
}